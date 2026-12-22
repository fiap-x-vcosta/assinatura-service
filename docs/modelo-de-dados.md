# Modelo de dados — `assinatura-service`

Persistência: PostgreSQL (Cloud SQL na GCP; Postgres local nos testes). Planos, versões e assinaturas conforme [ADR 008](https://github.com/fiap-x-vcosta/docs/blob/main/adrs/008-assinatura-limites-plano.md).

## ER

```mermaid
erDiagram
    PLANO {
        uuid Id PK
        varchar Nome UK
    }
    PLANO_VERSAO {
        uuid Id PK
        uuid PlanoId FK
        int Numero
        int MaxUploadMbMes
        int MaxVideoMb
        int MaxZipsRetidosMb
        int MaxRetencaoDias
        int ClassePrioridade
        timestamptz CriadaEm
    }
    ASSINATURA {
        uuid UserId PK
        uuid PlanoId FK
        timestamptz CriadaEm
        timestamptz AtualizadaEm
    }
    PLANO ||--o{ PLANO_VERSAO : versiona
    PLANO ||--o{ ASSINATURA : atribui
```

## `planos`

| Coluna | Tipo | Regras |
|--------|------|--------|
| `Id` | `uuid` | PK |
| `Nome` | `varchar(64)` | único; minúsculas (`minimo`, `padrao`, `maximo`, …) |

## `plano_versoes`

| Coluna | Tipo | Regras |
|--------|------|--------|
| `Id` | `uuid` | PK |
| `PlanoId` | `uuid` | FK `planos`; restrict |
| `Numero` | `int` | ≥ 1; único com `PlanoId`. Vigente = maior `Numero` |
| `MaxUploadMbMes` | `int` | > 0 |
| `MaxVideoMb` | `int` | > 0 e ≤ 1024 (teto técnico RF21) |
| `MaxZipsRetidosMb` | `int` | > 0 |
| `MaxRetencaoDias` | `int` | > 0 |
| `ClassePrioridade` | `int` | ≥ 0; menor = mais prioritário |
| `CriadaEm` | `timestamptz` | versão imutável |

Índice único em (`PlanoId`, `Numero`).

## `assinaturas`

| Coluna | Tipo | Regras |
|--------|------|--------|
| `UserId` | `uuid` | PK; uma assinatura por usuário |
| `PlanoId` | `uuid` | FK `planos`; restrict |
| `CriadaEm` | `timestamptz` | UTC na criação |
| `AtualizadaEm` | `timestamptz` | UTC na troca de plano |

## Seed (versão 1)

| Plano | MaxUploadMbMes | MaxVideoMb | MaxZipsRetidosMb | MaxRetencaoDias | ClassePrioridade |
|-------|---------------:|-----------:|-----------------:|----------------:|-----------------:|
| `minimo` | 2048 | 500 | 1024 | 7 | 2 |
| `padrao` | 20480 | 1024 | 10240 | 30 | 1 |
| `maximo` | 1048576 | 1024 | 524288 | 365 | 0 |

GUIDs fixos na migration inicial.
