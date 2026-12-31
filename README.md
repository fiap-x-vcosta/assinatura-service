# assinatura-service

Bounded context de planos, assinaturas e limites do plano do sistema FIAP X. Org [`fiap-x-vcosta`](https://github.com/fiap-x-vcosta).

Canon de produto: [`docs`](https://github.com/fiap-x-vcosta/docs) — [ADR 008](https://github.com/fiap-x-vcosta/docs/blob/main/adrs/008-assinatura-limites-plano.md).

## Escopo

- Planos identificados por nome único (`minimo`, `padrao`, `maximo`), com os limites na própria oferta
- Uma assinatura por usuário, apontando para o plano; limites efetivos = limites do plano
- Histórico de vigência de planos por usuário e de limites por plano
- Persistência em **PostgreSQL** / Cloud SQL
- Sem object storage, FFmpeg, e-mail ou Pub/Sub
- **Sem smoke próprio** — smoke via orquestração e2e
- **Sem HTTPRoute público** — ClusterIP interno

## Endpoints

| Método | Path | Auth |
|--------|------|------|
| `GET` | `/assinatura/health` | anônimo (`200 OK` com banco; `503` sem) |
| `POST` | `/system/assinatura/assinaturas` | `X-Service-Key` (`201` cria no `minimo`; `200` se já existe) |
| `PUT` | `/system/assinatura/assinaturas/{userId}` | `X-Service-Key` (`201` cria no plano do body; `200` troca o plano; `404` plano inexistente) |
| `GET` | `/system/assinatura/limites/{userId}` | `X-Service-Key` (`200` limites do plano; `404` sem assinatura) |
| `GET` | `/system/assinatura/historico/{userId}?meses=12` | `X-Service-Key` (`200` plano e `maxUploadMbMes` por mês em UTC, do mais recente ao mais antigo; `meses` de 1 a 12, senão `400`; `404` sem assinatura) |
| `GET` | `/system/assinatura/planos` | `X-Service-Key` (array completo, sem paginação) |
| `GET` | `/system/assinatura/planos/{nome}` | `X-Service-Key` (`200`; `404` se não existir) |
| `POST` | `/system/assinatura/planos` | `X-Service-Key` (`201`; `409` se o nome já existir; `400` se limite inválido) |
| `PUT` | `/system/assinatura/planos/{nome}` | `X-Service-Key` (substitui os 5 limites; nome imutável; `404` se não existir) |
| `DELETE` | `/system/assinatura/planos/{nome}` | `X-Service-Key` (`204`; `409` se houver assinante; `404` se não existir) |

## Layout

| Peça | Papel |
|------|--------|
| `src/Domain` | `Plano`, `Assinatura`, `PlanoVigencia`, `AssinaturaVigencia` |
| `src/Application` | Casos de uso MediatR |
| `src/Infrastructure` | EF Core, migrations, seed |
| `src/Api` | Health, Swagger, SystemApi (`assinaturas`, `limites`, `historico`, `planos`) |
| `docs/modelo-de-dados.md` | ER e seed dos planos |
| `tests/UnitTests` | Gate Coverlet ≥ 80% line/branch |
| `tests/IntegrationTests` | HTTP + Testcontainers Postgres |
| `terraform/` | Cloud SQL (`db-f1-micro`) + Secret Manager `assinatura-service-app-config` |
| `k8s/` | Deployment (SQL proxy + Datadog), Service ClusterIP, HPA, KSA — **sem** HTTPRoute público |
| `Dockerfile` | Multi-stage .NET 8 + secret NuGet BuildKit |
| `docker-compose.yml` | Postgres 16 + API (profile `app`) |
| `docs/requestly/` | Collection Requestly (health, assinaturas, limites, histórico, planos) |
| `.github/workflows/` | CI `ci-dotnet` + `ci-terraform` no PR; SonarCloud também no `push` da `main`; `build-push`; `deploy` / `tf-apply` / `tf-destroy` manuais |

## Local

```bash
cp .env.example .env
export NUGET_AUTH_TOKEN=…          # PAT read:packages (docker build)

# Só o Postgres (dotnet run no host)
docker compose up db -d
dotnet run --project src/Api/Api.csproj
# → http://localhost:8080/assinatura/health
# Swagger: http://localhost:8080/swagger

# API + Postgres no Compose (porta 8088)
docker compose --profile app up --build
# → http://localhost:8088/assinatura/health
# Swagger: http://localhost:8088/swagger
```

A connection string não fica em `appsettings.json` de produção. Em Development, `appsettings.Development.json` aponta para Postgres em `localhost:5436`. Portas no host: API `8088`, Postgres `5436`.

Requestly: collection em [`docs/requestly/`](docs/requestly/) (`assinaturaBaseUrl`, `serviceAuthKey`). Defina `assinaturaBaseUrl=http://localhost:8088` no environment. `serviceAuthKey` deve coincidir com `SERVICE_AUTH_KEY` do `.env`. Sem rota pública na GCP — smoke canônico via e2e. Para o critério de edição: POST ou PUT de assinatura, PUT do plano, GET limites.

## Kubernetes

- Namespace `fiap-x`; Service ClusterIP `assinatura-service`; Workload Identity KSA→GSA `assinatura-service@fiap-x-vcosta.iam.gserviceaccount.com`
- Sidecars: Cloud SQL Auth Proxy (privado) + Datadog agent
- **Sem** `HTTPRoute` / `HealthCheckPolicy` — API só interna ao cluster (RNF04; entrada pública pelos BFFs)
- Secret Kubernetes `assinatura-service` (org secrets + SM `assinatura-service-app-config`) no deploy
- `build-push` em push `main`: imagem `assinatura-service` no Artifact Registry
- `deploy` manual, com health check in-cluster em `/assinatura/health`; exige cluster e Cloud SQL ativos
- Binding KSA→GSA criado pelo `tf-apply` do [`infra-k8s`](https://github.com/fiap-x-vcosta/infra-k8s)

## Infra GCP (Terraform)

- Instância Cloud SQL Postgres 16 privada (`db-f1-micro`, ZONAL, backups off)
- Database/usuário `assinatura`
- Secret Manager `assinatura-service-app-config` (JSON):
  - `ConnectionStrings__DefaultConnection` (`Host=127.0.0.1` via Cloud SQL Auth Proxy)
- Apply/destroy: workflows manuais `tf-apply` / `tf-destroy` (custo; apply da janela na orquestração e2e)

```bash
cd terraform
terraform fmt -check
terraform init -backend=false
terraform validate
```

## Restore com `building-blocks`

Autentique o feed GitHub Packages da org (PAT com `read:packages`, sem commitar o token):

```bash
dotnet nuget add source https://nuget.pkg.github.com/fiap-x-vcosta/index.json \
  --name github \
  --username SEU_USUARIO_GITHUB \
  --password SEU_PAT \
  --store-password-in-clear-text
```

O `nuget.config` mapeia o pacote `building-blocks` para o feed `github`.

## Comandos

```bash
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
