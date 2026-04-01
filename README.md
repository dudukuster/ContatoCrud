# ContactManager API

API REST para gerenciamento de contatos, desenvolvida em **.NET 8** com **Clean Architecture**, **CQRS** e **MediatR**.

## Arquitetura

```
src/
├── ContactManager.Domain          # Entidades, Enums, Interfaces, Exceções
├── ContactManager.Application     # CQRS (Commands/Queries), Validators, DTOs
├── ContactManager.Infrastructure  # EF Core, Repositórios, Migrations
└── ContactManager.WebApi          # Controllers, Middlewares, Config

tests/
├── ContactManager.Domain.Tests       # Testes da entidade Contact
└── ContactManager.Application.Tests  # Testes dos Handlers e Validators
```

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://www.docker.com/products/docker-desktop) (para o SQL Server)

## Como executar

### 1. Subir o banco de dados

```bash
docker-compose up -d
```

Isso inicia um SQL Server 2022 na porta **1433**.

### 2. Rodar a API

```bash
dotnet run --project src/ContactManager.WebApi
```

A API estará disponível em `https://localhost:5001` (ou `http://localhost:5000`).

O Swagger está acessível em: `https://localhost:5001/swagger`

> As migrations são aplicadas automaticamente ao iniciar a aplicação.

### 3. Rodar os testes

```bash
dotnet test
```

## Endpoints

| Método | Rota | Descrição |
|--------|------|-----------|
| `POST` | `/api/contacts` | Criar contato |
| `GET` | `/api/contacts` | Listar todos (ativos) |
| `GET` | `/api/contacts/{id}` | Detalhe do contato |
| `PUT` | `/api/contacts/{id}` | Editar contato |
| `PATCH` | `/api/contacts/{id}/deactivate` | Desativar contato |
| `DELETE` | `/api/contacts/{id}` | Excluir contato |

## Regras de Negócio

- A **idade** é calculada em tempo de execução (não armazenada no banco)
- O contato deve ser **maior de idade** (>= 18 anos)
- A data de nascimento **não pode ser futura**
- Listagem e visualização consideram **apenas contatos ativos**

## Tecnologias

- .NET 8
- Entity Framework Core 8
- MediatR 12 (CQRS)
- FluentValidation
- SQL Server 2022 (Docker)
- xUnit + FluentAssertions + NSubstitute
- Swagger (Swashbuckle)
