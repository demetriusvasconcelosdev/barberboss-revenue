# BarberBoss pt I

Record barber revenue and export weekly totals.

## Run locally

Use .NET 10 and `dotnet run`. POST JSON to /revenue using the fields in Entry.cs. GET the collection or append a GUID for GET, PUT or DELETE. 

In-memory learning service. The shared ledger exports CSV via /revenue/report?from=2026-01-05. PDF and Excel exports are pending.

## Project structure

Domain owns the Payment model. Application defines the record port. Infrastructure implements concurrent storage and Http maps the endpoints. Program.cs configures dependency injection.

## Verification

Run `dotnet build` and `dotnet run`.

<!-- fluxo -->
## Receita semanal

Registre um corte no dia 5 de janeiro e consulte a semana iniciada nessa data. Confira no CSV a receita diária e o total semanal.

### Regras de negócio

- Cada receita deve ter título, forma de pagamento e valor maior que zero.
- O parâmetro `from` define o primeiro dos sete dias do relatório. Dias sem lançamentos entram com total zero.
- Os registros ficam em memória e as rotas desta versão aceitam acesso sem login.

### Fluxo HTTP verificado

| Etapa | Ação | Requisição | HTTP |
| ---: | --- | --- | ---: |
| 1 | Criar registro | `POST /revenue` | 201 |
| 2 | Listar registros | `GET /revenue` | 200 |
| 3 | Consultar por ID | `GET /revenue/{id}` | 200 |
| 4 | Atualizar dados | `PUT /revenue/{id}` | 204 |
| 5 | Exportar os sete dias em CSV | `GET /revenue/report?from=2026-01-05` | 200 |
| 6 | Remover registro | `DELETE /revenue/{id}` | 204 |

### Swagger e exemplos

O [contrato OpenAPI](docs/fluxo/openapi.json) reúne as operações do exemplo e as respostas da execução local em `http://127.0.0.1:19663`. Para reproduzir a porta da captura, execute `dotnet run --urls http://127.0.0.1:19663`.

<details>
<summary>Abrir o contrato no Swagger UI local</summary>

Na raiz do repositório, execute o comando abaixo e abra [o Swagger UI](http://127.0.0.1:8091). O contêiner serve a documentação. Inicie a aplicação separadamente para consultar as rotas. As chamadas pelo navegador dependem das permissões de origem da API.

```sh
docker run --rm -p 127.0.0.1:8091:8080 \
  -v "$PWD/docs/fluxo:/exemplos:ro" \
  -e SWAGGER_JSON=/exemplos/openapi.json swaggerapi/swagger-ui
```

</details>

**1. Swagger UI com as operações de receita semanal**

![Swagger UI com as operações de receita semanal](docs/fluxo/1.png)

**2. Criar registro no Swagger UI**

![Criar registro no Swagger UI](docs/fluxo/2.png)
<!-- /fluxo -->
