using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BuildingBlocks.Http.Auth;
using Domain;
using IntegrationTests.Infrastructure;

namespace IntegrationTests.SystemApi;

[Collection(nameof(IntegrationFixture))]
public sealed class PlanosAdminTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Listar_IncluiSeed()
    {
        // Arrange / Act
        var response = await SendAsync(HttpMethod.Get, "/system/assinatura/planos");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var nomes = body.EnumerateArray().Select(p => p.GetProperty("nome").GetString()).ToList();
        Assert.Contains(PlanosPadrao.NomeMinimo, nomes);
        Assert.Contains(PlanosPadrao.NomePadrao, nomes);
        Assert.Contains(PlanosPadrao.NomeMaximo, nomes);
    }

    [Fact]
    public async Task Crud_CriaAtualizaExcluiPlanoSemAssinante()
    {
        // Arrange
        var nome = $"tmp{Guid.NewGuid():N}"[..20];

        // Act
        var criado = await SendAsync(
            HttpMethod.Post,
            "/system/assinatura/planos",
            new
            {
                nome,
                maxUploadMbMes = 100,
                maxVideoMb = 50,
                maxZipsRetidosMb = 80,
                maxRetencaoDias = 10,
                classePrioridade = 3
            });
        var duplicado = await SendAsync(
            HttpMethod.Post,
            "/system/assinatura/planos",
            new
            {
                nome,
                maxUploadMbMes = 100,
                maxVideoMb = 50,
                maxZipsRetidosMb = 80,
                maxRetencaoDias = 10,
                classePrioridade = 3
            });
        var obtido = await SendAsync(HttpMethod.Get, $"/system/assinatura/planos/{nome}");
        var atualizado = await SendAsync(
            HttpMethod.Put,
            $"/system/assinatura/planos/{nome}",
            new
            {
                maxUploadMbMes = 200,
                maxVideoMb = 60,
                maxZipsRetidosMb = 90,
                maxRetencaoDias = 11,
                classePrioridade = 1
            });
        var excluido = await SendAsync(HttpMethod.Delete, $"/system/assinatura/planos/{nome}");
        var depois = await SendAsync(HttpMethod.Get, $"/system/assinatura/planos/{nome}");

        // Assert
        Assert.Equal(HttpStatusCode.Created, criado.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicado.StatusCode);
        Assert.Equal(HttpStatusCode.OK, obtido.StatusCode);
        Assert.Equal(HttpStatusCode.OK, atualizado.StatusCode);
        var body = await atualizado.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(200, body.GetProperty("maxUploadMbMes").GetInt32());
        Assert.Equal(60, body.GetProperty("maxVideoMb").GetInt32());
        Assert.Equal(HttpStatusCode.NoContent, excluido.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, depois.StatusCode);
    }

    [Fact]
    public async Task Put_EditarPlano_AtualizaLimitesDoAssinante()
    {
        // Arrange
        var nome = $"edt{Guid.NewGuid():N}"[..20];
        var userId = Guid.NewGuid();
        var criado = await SendAsync(
            HttpMethod.Post,
            "/system/assinatura/planos",
            new
            {
                nome,
                maxUploadMbMes = 100,
                maxVideoMb = 50,
                maxZipsRetidosMb = 80,
                maxRetencaoDias = 10,
                classePrioridade = 3
            });
        Assert.Equal(HttpStatusCode.Created, criado.StatusCode);

        var atribuido = await SendAsync(
            HttpMethod.Put,
            $"/system/assinatura/assinaturas/{userId}",
            new { plano = nome });
        Assert.Equal(HttpStatusCode.Created, atribuido.StatusCode);

        // Act
        var atualizado = await SendAsync(
            HttpMethod.Put,
            $"/system/assinatura/planos/{nome}",
            new
            {
                maxUploadMbMes = 250,
                maxVideoMb = 70,
                maxZipsRetidosMb = 90,
                maxRetencaoDias = 12,
                classePrioridade = 1
            });
        var limites = await SendAsync(HttpMethod.Get, $"/system/assinatura/limites/{userId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, atualizado.StatusCode);
        Assert.Equal(HttpStatusCode.OK, limites.StatusCode);
        var body = await limites.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(nome, body.GetProperty("plano").GetString());
        Assert.Equal(250, body.GetProperty("maxUploadMbMes").GetInt32());
        Assert.Equal(70, body.GetProperty("maxVideoMb").GetInt32());
        Assert.Equal(90, body.GetProperty("maxZipsRetidosMb").GetInt32());
        Assert.Equal(12, body.GetProperty("maxRetencaoDias").GetInt32());
        Assert.Equal(1, body.GetProperty("classePrioridade").GetInt32());
    }

    [Fact]
    public async Task Delete_ComAssinante_Retorna409()
    {
        // Arrange
        var nome = $"del{Guid.NewGuid():N}"[..20];
        var userId = Guid.NewGuid();
        var criado = await SendAsync(
            HttpMethod.Post,
            "/system/assinatura/planos",
            new
            {
                nome,
                maxUploadMbMes = 100,
                maxVideoMb = 50,
                maxZipsRetidosMb = 80,
                maxRetencaoDias = 10,
                classePrioridade = 3
            });
        Assert.Equal(HttpStatusCode.Created, criado.StatusCode);
        var atribuido = await SendAsync(
            HttpMethod.Put,
            $"/system/assinatura/assinaturas/{userId}",
            new { plano = nome });
        Assert.Equal(HttpStatusCode.Created, atribuido.StatusCode);

        // Act
        var excluido = await SendAsync(HttpMethod.Delete, $"/system/assinatura/planos/{nome}");

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, excluido.StatusCode);
    }

    [Fact]
    public async Task Put_AtribuirSemAssinatura_CriaNoPlanoPedido()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var atribuido = await SendAsync(
            HttpMethod.Put,
            $"/system/assinatura/assinaturas/{userId}",
            new { plano = PlanosPadrao.NomePadrao });
        var limites = await SendAsync(HttpMethod.Get, $"/system/assinatura/limites/{userId}");

        // Assert
        Assert.Equal(HttpStatusCode.Created, atribuido.StatusCode);
        Assert.Equal(HttpStatusCode.OK, limites.StatusCode);
        var body = await limites.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(PlanosPadrao.NomePadrao, body.GetProperty("plano").GetString());
        Assert.Equal(1024, body.GetProperty("maxVideoMb").GetInt32());
    }

    [Fact]
    public async Task Put_AtribuirComAssinatura_TrocaPlano()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var post = await SendAsync(
            HttpMethod.Post,
            "/system/assinatura/assinaturas",
            new { userId });
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        // Act
        var atribuido = await SendAsync(
            HttpMethod.Put,
            $"/system/assinatura/assinaturas/{userId}",
            new { plano = PlanosPadrao.NomeMaximo });
        var limites = await SendAsync(HttpMethod.Get, $"/system/assinatura/limites/{userId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, atribuido.StatusCode);
        var body = await limites.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(PlanosPadrao.NomeMaximo, body.GetProperty("plano").GetString());
        Assert.Equal(0, body.GetProperty("classePrioridade").GetInt32());
    }

    [Fact]
    public async Task Put_AtribuirPlanoInexistente_Retorna404()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var response = await SendAsync(
            HttpMethod.Put,
            $"/system/assinatura/assinaturas/{userId}",
            new { plano = "inexistente" });

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_AtualizarPlanoInexistente_Retorna404()
    {
        // Arrange / Act
        var response = await SendAsync(
            HttpMethod.Put,
            "/system/assinatura/planos/inexistente",
            new
            {
                maxUploadMbMes = 100,
                maxVideoMb = 50,
                maxZipsRetidosMb = 80,
                maxRetencaoDias = 10,
                classePrioridade = 3
            });

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_LimiteInvalido_Retorna400()
    {
        // Arrange / Act
        var response = await SendAsync(
            HttpMethod.Post,
            "/system/assinatura/planos",
            new
            {
                nome = $"bad{Guid.NewGuid():N}"[..16],
                maxUploadMbMes = 100,
                maxVideoMb = 2000,
                maxZipsRetidosMb = 80,
                maxRetencaoDias = 10,
                classePrioridade = 3
            });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_SemChave_Retorna401()
    {
        // Arrange / Act
        var response = await _client.GetAsync("/system/assinatura/planos");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string url, object? body = null)
    {
        using var request = new HttpRequestMessage(method, url);
        request.Headers.Add(ServiceKeyAuthorizeAttribute.HeaderName, CustomWebApplicationFactory.ServiceAuthKey);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return await _client.SendAsync(request);
    }
}
