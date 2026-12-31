# Modelo de dados — `assinatura-service`

Persistência: PostgreSQL (Cloud SQL na GCP; Postgres local nos testes). Planos e assinaturas conforme [ADR 008](https://github.com/fiap-x-vcosta/docs/blob/main/adrs/008-assinatura-limites-plano.md).

## ER

```mermaid
erDiagram
    PLANO {
        varchar Nome PK
        int MaxUploadMbMes
        int MaxVideoMb
        int MaxZipsRetidosMb
        int MaxRetencaoDias
        int ClassePrioridade
    }
    ASSINATURA {
        uuid UserId PK
        varchar Plano FK
        timestamptz CriadaEm
        timestamptz AtualizadaEm
    }
    PLANO_HISTORICO {
        bigint Id PK
        varchar Plano
        int MaxUploadMbMes
        int MaxVideoMb
        int MaxZipsRetidosMb
        int MaxRetencaoDias
        int ClassePrioridade
        timestamptz Desde
    }
    ASSINATURA_HISTORICO {
        bigint Id PK
        uuid UserId
        varchar Plano
        timestamptz Desde
    }
    PLANO ||--o{ ASSINATURA : atribui
    PLANO ||--o{ PLANO_HISTORICO : registra
    ASSINATURA ||--|{ ASSINATURA_HISTORICO : registra
```

## `planos`

| Coluna | Tipo | Regras |
|--------|------|--------|
| `Nome` | `varchar(64)` | PK; minúsculas (`minimo`, `padrao`, `maximo`, …) |
| `MaxUploadMbMes` | `int` | > 0 |
| `MaxVideoMb` | `int` | > 0 e ≤ 1024 (teto técnico RF21) |
| `MaxZipsRetidosMb` | `int` | > 0 |
| `MaxRetencaoDias` | `int` | > 0 |
| `ClassePrioridade` | `int` | ≥ 0; menor = mais prioritário |

## `assinaturas`

| Coluna | Tipo | Regras |
|--------|------|--------|
| `UserId` | `uuid` | PK; uma assinatura por usuário |
| `Plano` | `varchar(64)` | FK `planos.Nome`; restrict |
| `CriadaEm` | `timestamptz` | UTC na criação |
| `AtualizadaEm` | `timestamptz` | UTC na troca de plano |

## `assinatura_historico`

Uma linha na criação da assinatura e a cada troca de plano, na mesma transação. Índice em (`UserId`, `Desde`).

| Coluna | Tipo | Regras |
|--------|------|--------|
| `Id` | `bigint` | PK; identity |
| `UserId` | `uuid` | usuário da assinatura |
| `Plano` | `varchar(64)` | nome do plano; sem FK, para sobreviver à exclusão do plano |
| `Desde` | `timestamptz` | UTC; início da vigência |

## `plano_historico`

Uma linha na criação do plano e a cada mudança de limites, na mesma transação. Índice em (`Plano`, `Desde`).

| Coluna | Tipo | Regras |
|--------|------|--------|
| `Id` | `bigint` | PK; identity |
| `Plano` | `varchar(64)` | nome do plano; sem FK, para sobreviver à exclusão do plano |
| `MaxUploadMbMes` … `ClassePrioridade` | `int` | os cinco limites vigentes a partir de `Desde` |
| `Desde` | `timestamptz` | UTC; início da vigência |

As linhas não são alteradas nem removidas. O mês mostra a última vigência iniciada antes do fim dele, em UTC.

A migration `HistoricoVigencia` preenche o histórico inicial: cada assinatura com o plano atual desde `CriadaEm`, e cada plano com os limites atuais desde a assinatura mais antiga. Migration que altere limites do seed também insere a linha em `plano_historico`.

## Seed

| Plano | MaxUploadMbMes | MaxVideoMb | MaxZipsRetidosMb | MaxRetencaoDias | ClassePrioridade |
|-------|---------------:|-----------:|-----------------:|----------------:|-----------------:|
| `minimo` | 2048 | 500 | 1024 | 7 | 2 |
| `padrao` | 20480 | 1024 | 10240 | 30 | 1 |
| `maximo` | 1048576 | 1024 | 524288 | 365 | 0 |

Nomes fixos no seed.
