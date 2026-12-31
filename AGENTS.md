# Guia para agentes — `assinatura-service` (FIAP X)

Bounded context de planos, assinaturas e limites do sistema FIAP X. Org [`fiap-x-vcosta`](https://github.com/fiap-x-vcosta).

## Antes de mudar código

1. Não inventar requisito fora do [`docs`](https://github.com/fiap-x-vcosta/docs) + decisões já publicadas na org.
2. **Git:** nunca commit/push direto em `main` — branch → PR → merge humano (ver [`.cursor/rules/git-workflow.mdc`](.cursor/rules/git-workflow.mdc)).
3. Naming: proibida a string que combina o produto com “videos” em camel/kebab/snake.
4. README autocontido na org — sem links para material fora do Git da org.
5. Canon de produto: [`fiap-x-vcosta/docs`](https://github.com/fiap-x-vcosta/docs). **ADRs só no `docs`**.

## Layout

| Peça | Papel |
|------|--------|
| `src/Domain` | `Plano`, `Assinatura`, `PlanoVigencia`, `AssinaturaVigencia` |
| `src/Application` | Casos de uso MediatR + ports |
| `src/Infrastructure` | EF Core |
| `src/Api` | Health, Swagger; Controllers `SystemApi/` (`assinaturas`, `limites`, `historico`, `planos`) |
| `tests/UnitTests` | Unitários (gate Coverlet 80% line/branch por assembly) |
| `tests/IntegrationTests` | HTTP + Testcontainers Postgres |
| `docs/modelo-de-dados.md` | ER + seed |
| `terraform/` | Cloud SQL + SM `assinatura-service-app-config` |
| `k8s/` | ClusterIP + WI + SQL proxy; sem HTTPRoute público |
| `Dockerfile` | BuildKit + secret `nuget_token` |
| `docker-compose.yml` | Postgres 16 (5436) + API (profile `app`, 8088) |
| `docs/requestly/` | Collection Requestly (só `records`) |
| `.github/workflows/` | `ci-dotnet` + `ci-terraform`; `build-push`; `deploy` / `tf-*` manuais |
| `nuget.config` | `building-blocks` → GitHub Packages (`%NUGET_AUTH_TOKEN%`) |

Dependências apontam para dentro. Sem comentários narrativos em C#. Sem HTTPRoute público neste serviço. Apply/destroy GCP só com confirmação humana. Smoke canônico via e2e.

## Comandos

```bash
export NUGET_AUTH_TOKEN=… # PAT read:packages (GitHub Packages)
dotnet restore assinatura-service.sln
dotnet build assinatura-service.sln -c Release
dotnet test tests/UnitTests/UnitTests.csproj -c Release \
  /p:CollectCoverage=true \
  /p:CoverletOutputFormat=cobertura \
  /p:Include=[Domain]*%2c[Application]*%2c[Infrastructure]*%2c[Api]* \
  /p:ExcludeByFile=**/Program.cs%2c**/ServiceCollectionExtensions.cs%2c**/WebApplicationExtensions.cs%2c**/Migrations/**/*.cs%2c**/AppDbContextFactory.cs \
  /p:Threshold=80 \
  /p:ThresholdType=line%2Cbranch \
  /p:ThresholdStat=minimum
dotnet test tests/IntegrationTests/IntegrationTests.csproj -c Release

cd terraform
terraform fmt -check
terraform init -backend=false
terraform validate
```
