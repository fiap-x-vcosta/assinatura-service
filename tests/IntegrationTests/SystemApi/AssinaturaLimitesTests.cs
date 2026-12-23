using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BuildingBlocks.Http.Auth;
using Domain;
using Infrastructure.Database;
using IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.SystemApi;

[Collection(nameof(IntegrationFixture))]
public sealed class AssinaturaLimitesTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_Cria201_SegundoPost200_GetDevolveMinimo()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var primeiro = await PostAssinaturaAsync(userId);
        var segundo = await PostAssinaturaAsync(userId);
        var limites = await GetLimitesAsync(userId);

        // Assert
        Assert.Equal(HttpStatusCode.Created, primeiro.StatusCode);
        Assert.Equal(HttpStatusCode.OK, segundo.StatusCode);
        Assert.Equal(HttpStatusCode.OK, limites.StatusCode);

        var body = await limites.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(userId, body.GetProperty("userId").GetGuid());
        Assert.Equal(PlanosPadrao.MinimoId, body.GetProperty("planoId").GetGuid());
        Assert.Equal(PlanosPadrao.NomeMinimo, body.GetProperty("plano").GetString());
        Assert.Equal(2048, body.GetProperty("maxUploadMbMes").GetInt32());
        Assert.Equal(500, body.GetProperty("maxVideoMb").GetInt32());
        Assert.Equal(1024, body.GetProperty("maxZipsRetidosMb").GetInt32());
        Assert.Equal(7, body.GetProperty("maxRetencaoDias").GetInt32());
        Assert.Equal(2, body.GetProperty("classePrioridade").GetInt32());
        Assert.False(body.TryGetProperty("versao", out _));
    }

    [Fact]
    public async Task Get_SemAssinatura_Retorna404()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var response = await GetLimitesAsync(userId);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_SemChave_Retorna401()
    {
        // Arrange / Act
        var response = await _client.GetAsync($"/system/assinatura/limites/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_AposTrocaDePlanoNoBanco_DevolveMaximo()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var criado = await PostAssinaturaAsync(userId);
        Assert.Equal(HttpStatusCode.Created, criado.StatusCode);

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var assinatura = await db.Assinaturas.FindAsync(userId);
            Assert.NotNull(assinatura);
            assinatura.TrocarPlano(PlanosPadrao.MaximoId);
            await db.SaveChangesAsync();
        }

        // Act
        var limites = await GetLimitesAsync(userId);

        // Assert
        Assert.Equal(HttpStatusCode.OK, limites.StatusCode);
        var body = await limites.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(PlanosPadrao.MaximoId, body.GetProperty("planoId").GetGuid());
        Assert.Equal(PlanosPadrao.NomeMaximo, body.GetProperty("plano").GetString());
        Assert.Equal(0, body.GetProperty("classePrioridade").GetInt32());
        Assert.Equal(1024, body.GetProperty("maxVideoMb").GetInt32());
    }

    private async Task<HttpResponseMessage> PostAssinaturaAsync(Guid userId)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/system/assinatura/assinaturas");
        request.Content = JsonContent.Create(new { userId });
        request.Headers.Add(ServiceKeyAuthorizeAttribute.HeaderName, CustomWebApplicationFactory.ServiceAuthKey);
        return await _client.SendAsync(request);
    }

    private async Task<HttpResponseMessage> GetLimitesAsync(Guid userId)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/system/assinatura/limites/{userId}");
        request.Headers.Add(ServiceKeyAuthorizeAttribute.HeaderName, CustomWebApplicationFactory.ServiceAuthKey);
        return await _client.SendAsync(request);
    }
}
