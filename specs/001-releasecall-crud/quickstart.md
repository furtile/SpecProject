# Quickstart: ReleaseCall CRUD

## 1. Preparar ambiente

1. Instalar .NET SDK 10 (ou compativel com `net10.0`).
2. Restaurar dependencias:

```powershell
cd SpecProject
dotnet restore
```

## 2. Configurar banco SQLite

1. Definir connection string em `appsettings.Development.json` (exemplo):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=releasecall.db"
  }
}
```

2. Aplicar migrations (quando criadas):

```powershell
dotnet ef database update
```

## 3. Rodar API

```powershell
dotnet run
```

## 4. Validar Swagger/OpenAPI

1. Abrir endpoint OpenAPI configurado para ambiente de desenvolvimento.
2. Confirmar operacoes CRUD para `ReleaseCall`:
- POST `/api/releasecalls`
- GET `/api/releasecalls`
- GET `/api/releasecalls/{id}`
- PUT `/api/releasecalls/{id}`
- DELETE `/api/releasecalls/{id}`

## 5. Exemplos de payload

### Create

```json
{
  "providerName": "Fornecedor A",
  "lifeQty": 10
}
```

### Update

```json
{
  "providerName": "Fornecedor B",
  "lifeQty": 12
}
```

## 6. Rodar testes xUnit

```powershell
dotnet test
```

Cobertura minima esperada:
- Cadastro gera `Id` e `CreateDate` automaticamente.
- Atualizacao modifica `ModifiedDate` automaticamente.
- Consulta por Guid inexistente retorna nao encontrado.
- Exclusao remove o registro e impede nova consulta positiva.

## 7. Notas de validacao (2026-06-03)

- Build validado com sucesso em `dotnet build SpecProject.slnx -c Debug`.
- Suite completa validada com sucesso em `dotnet test SpecProject.slnx -c Debug`.
- Resultado mais recente: total 9 testes, 9 aprovados, 0 falhas, 0 ignorados.
