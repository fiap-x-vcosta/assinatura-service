using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BuildingBlocks.Http.Auth;
using Domain;
using Infrastructure.Database;
using IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.SystemApi;

[Collection(nameof(IntegrationFixture))]
public sealed class HistoricoTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Get_TrocaDePlanoEEdicaoDeLimites_NaoAlteramMesesEncerrados()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var plano = $"hist-{Guid.NewGuid():N}";
        var limites = new
        {
            nome = plano,
            maxUploadMbMes = 100,
            maxVideoMb = 50,
            maxZipsRetidosMb = 80,
            maxRetencaoDias = 10,
            classePrioridade = 3
        };
        await SendAsync(HttpMethod.Post, "/system/assinatura/planos", limites);
        await SendAsync(HttpMethod.Put, $"/system/assinatura/assinaturas/{userId}", new { plano });
        await RecuarDatasAsync(userId, plano, DateTime.UtcNow.AddMonths(-2));

        // Act
        await SendAsync(
            HttpMethod.Put,
            $"/system/assinatura/planos/{plano}",
            limites with { maxUploadMbMes = 999 });
        var aposEdicao = await GetMesesAsync(userId);
        await SendAsync(
            HttpMethod.Put,
            $"/system/assinatura/assinaturas/{userId}",
            new { plano = PlanosPadrao.NomeMaximo });
        await SendAsync(HttpMethod.Delete, $"/system/assinatura/planos/{plano}");
        var aposTroca = await GetMesesAsync(userId);

        // Assert
        Assert.Equal([(plano, 999), (plano, 100), (plano, 100)], aposEdicao);
        Assert.Equal([(PlanosPadrao.NomeMaximo, 1048576), (plano, 100), (plano, 100)], aposTroca);
    }

    [Fact]
    public async Task Get_AssinaturaNova_DevolveSoOMesCorrente()
    {
        // Arrange
        var userId = Guid.NewGuid();
        await SendAsync(HttpMethod.Post, "/system/assinatura/assinaturas", new { userId });

        // Act
        var response = await SendAsync(HttpMethod.Get, $"/system/assinatura/historico/{userId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(userId, body.GetProperty("userId").GetGuid());
        var mes = Assert.Single(body.GetProperty("meses").EnumerateArray());
        Assert.Matches(@"^\d{4}-\d{2}$", mes.GetProperty("mes").GetString());
        Assert.Equal(PlanosPadrao.NomeMinimo, mes.GetProperty("plano").GetString());
    }

    [Fact]
    public async Task Get_SemAssinatura404_MesesInvalido400_SemChave401()
    {
        // Arrange
        var path = $"/system/assinatura/historico/{Guid.NewGuid()}";

        // Act
        var semAssinatura = await SendAsync(HttpMethod.Get, path);
        var mesesInvalido = await SendAsync(HttpMethod.Get, $"{path}?meses=13");
        var semChave = await _client.GetAsync(path);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, semAssinatura.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, mesesInvalido.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, semChave.StatusCode);
    }

    private async Task RecuarDatasAsync(Guid userId, string plano, DateTime desde)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Assinaturas.Where(a => a.UserId == userId)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.CriadaEm, desde));
        await db.AssinaturaVigencias.Where(v => v.UserId == userId)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.Desde, desde));
        await db.PlanoVigencias.Where(v => v.Plano == plano)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.Desde, desde));
    }

    private async Task<List<(string Plano, int MaxUploadMbMes)>> GetMesesAsync(Guid userId)
    {
        var response = await SendAsync(HttpMethod.Get, $"/system/assinatura/historico/{userId}");
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("meses").EnumerateArray()
            .Select(m => (m.GetProperty("plano").GetString()!, m.GetProperty("maxUploadMbMes").GetInt32()))
            .ToList();
    }

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, object? body = null)
    {
        using var request = new HttpRequestMessage(method, path);
        request.Headers.Add(ServiceKeyAuthorizeAttribute.HeaderName, CustomWebApplicationFactory.ServiceAuthKey);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return await _client.SendAsync(request);
    }
}
