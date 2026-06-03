# Data Model: ReleaseCall CRUD

## Entity: ReleaseCall

- Description: registro de CI gerenciado pela API.

### Fields

- `Id` (Guid)
  - Primary Key.
  - Gerado automaticamente pelo sistema no cadastro.
  - Imutavel apos criacao.

- `CreateDate` (DateTime)
  - Timestamp de criacao do registro.
  - Gerado automaticamente no cadastro.
  - Imutavel apos criacao.

- `ModifiedDate` (DateTime?)
  - Timestamp da ultima alteracao.
  - Atualizado automaticamente em atualizacao bem-sucedida.
  - Nulo ate a primeira alteracao.

- `ProviderName` (string)
  - Nome do provedor associado a CI.
  - Obrigatorio.
  - Nao pode ser vazio ou apenas espacos.
  - Tamanho recomendado: 1..200 caracteres.

- `LifeQty` (int)
  - Quantidade de vida util associada a CI.
  - Obrigatorio.
  - Deve ser maior ou igual a 0.

## Request/Response Shapes

### CreateReleaseCallRequest
- `ProviderName` (string, required)
- `LifeQty` (int, required)

### UpdateReleaseCallRequest
- `ProviderName` (string, optional)
- `LifeQty` (int, optional)

Regra de atualizacao:
- Pelo menos um campo deve ser informado para update.

### ReleaseCallResponse
- `Id` (Guid)
- `CreateDate` (DateTime)
- `ModifiedDate` (DateTime?)
- `ProviderName` (string)
- `LifeQty` (int)

## State Transitions

- `Created`
  - Entrada: Create request valido.
  - Efeitos: `Id` e `CreateDate` definidos; `ModifiedDate` = null.

- `Updated`
  - Entrada: Update request valido para `Id` existente.
  - Efeitos: altera campos informados e define `ModifiedDate` = now.

- `Deleted`
  - Entrada: Delete para `Id` existente.
  - Efeitos: remove o registro do armazenamento.

## Relationships

- Nenhuma relacao obrigatoria nesta feature (entidade isolada).
