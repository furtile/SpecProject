# Feature Specification: CRUD de ReleaseCall (CI)

**Feature Branch**: `001-crud-releasecall-ci`

**Created**: 2026-06-03

**Status**: Draft

**Input**: User description: "CRUD simples para gerenciar a entidade releaseCall (CI), com busca por ID, listagem, cadastro com Id/CreateDate automáticos, atualização com ModifiedDate automático e exclusão por Guid."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Cadastrar e listar CIs (Priority: P1)

Como usuário da API, quero cadastrar uma nova CI e listar todas as CIs para iniciar o gerenciamento dos registros.

**Why this priority**: Sem cadastro e listagem, não existe fluxo mínimo utilizável para operar a entidade no dia a dia.

**Independent Test**: Pode ser testada de forma independente ao cadastrar uma CI com `ProviderName` e `LifeQty`, depois consultar a lista e verificar se o registro recém-criado está presente com `Id` e `CreateDate` gerados automaticamente.

**Acceptance Scenarios**:

1. **Given** que não existe CI com os mesmos dados, **When** o usuário envia `ProviderName` e `LifeQty` válidos no cadastro, **Then** a API cria a CI com `Id` e `CreateDate` preenchidos automaticamente.
2. **Given** que existem CIs cadastradas, **When** o usuário chama a listagem geral, **Then** a API retorna todas as CIs com os campos definidos pela entidade.

---

### User Story 2 - Consultar e atualizar CI por ID (Priority: P2)

Como usuário da API, quero consultar e atualizar uma CI existente pelo Guid para manter os dados atuais de provedor e quantidade de vida útil.

**Why this priority**: Consultar e atualizar garante manutenção do dado já cadastrado e reduz inconsistência operacional.

**Independent Test**: Pode ser testada de forma independente ao buscar uma CI existente por Guid, alterar `ProviderName` e/ou `LifeQty` e confirmar que `ModifiedDate` foi atualizado automaticamente.

**Acceptance Scenarios**:

1. **Given** que existe uma CI com Guid válido, **When** o usuário consulta por esse Guid, **Then** a API retorna a CI correspondente.
2. **Given** que existe uma CI com Guid válido, **When** o usuário atualiza `ProviderName` e/ou `LifeQty`, **Then** a API persiste as alterações e atualiza `ModifiedDate` automaticamente.

---

### User Story 3 - Excluir CI por ID (Priority: P3)

Como usuário da API, quero excluir uma CI pelo Guid para remover registros que não devem mais permanecer ativos.

**Why this priority**: Exclusão é importante para saneamento de dados, mas depende de cadastro prévio e é menos frequente que consulta e atualização.

**Independent Test**: Pode ser testada de forma independente ao excluir uma CI existente por Guid e validar que uma consulta posterior ao mesmo Guid não encontra mais o registro.

**Acceptance Scenarios**:

1. **Given** que existe uma CI com Guid válido, **When** o usuário solicita exclusão por esse Guid, **Then** a API remove a CI correspondente.

---

### Edge Cases

- Guid informado não existe no banco para consulta, atualização ou exclusão.
- Guid informado está em formato inválido na requisição.
- `ProviderName` é enviado vazio, nulo ou apenas com espaços.
- `LifeQty` é enviado com valor inválido para o domínio (por exemplo, negativo).
- Atualização enviada sem alteração efetiva de `ProviderName` e `LifeQty`.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema MUST permitir cadastrar uma nova CI recebendo apenas `ProviderName` e `LifeQty` como entrada de usuário.
- **FR-002**: O sistema MUST gerar automaticamente `Id` (Guid) e `CreateDate` no momento do cadastro.
- **FR-003**: O sistema MUST retornar uma CI específica quando receber um Guid válido existente.
- **FR-004**: O sistema MUST retornar todas as CIs registradas quando a listagem geral for solicitada.
- **FR-005**: O sistema MUST permitir atualizar `ProviderName` e/ou `LifeQty` de uma CI existente a partir do Guid.
- **FR-006**: O sistema MUST atualizar automaticamente `ModifiedDate` sempre que uma CI for alterada com sucesso.
- **FR-007**: O sistema MUST excluir uma CI existente a partir do Guid informado.
- **FR-008**: O sistema MUST rejeitar requisições com dados inválidos (Guid inválido, `ProviderName` inválido, `LifeQty` inválido) com retorno de erro claro.
- **FR-009**: O sistema MUST retornar resultado consistente de recurso não encontrado quando o Guid não corresponder a nenhum registro existente.

### Non-Functional Requirements *(mandatory)*

- **NFR-001**: O impacto de contrato de API MUST ser documentado para as operações de criação, leitura, atualização e exclusão de CI, incluindo visibilidade em OpenAPI.
- **NFR-002**: O impacto de segurança e configuração MUST ser documentado, incluindo validação de entrada e tratamento seguro de erros.
- **NFR-003**: A observabilidade MUST incluir registros suficientes para rastrear operações de cadastro, consulta, atualização e exclusão sem expor dados sensíveis.
- **NFR-004**: As operações da API MUST manter tempo de resposta adequado para uso operacional, com 95% das requisições concluídas em até 2 segundos sob carga esperada do sistema.

### Key Entities *(include if feature involves data)*

- **ReleaseCall (CI)**: Representa o registro principal gerenciado pela API, contendo `Id`, `CreateDate`, `ModifiedDate`, `ProviderName` e `LifeQty`.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% dos cadastros válidos de CI retornam sucesso com `Id` e `CreateDate` gerados automaticamente.
- **SC-002**: 100% das atualizações válidas de CI atualizam `ModifiedDate` no momento da alteração.
- **SC-003**: Em testes funcionais, ao menos 95% das operações CRUD completas (cadastrar, listar, consultar, atualizar, excluir) são concluídas sem intervenção manual.
- **SC-004**: 95% das requisições de CRUD retornam em até 2 segundos no ambiente alvo de validação.

## Assumptions

- O acesso à API será feito por clientes internos confiáveis do produto.
- O escopo desta feature cobre apenas uma única entidade (`releaseCall`) e não inclui autenticação/autorização adicional além da já existente no projeto.
- O sistema pode definir o valor inicial de `ModifiedDate` como nulo até a primeira atualização bem-sucedida.
- Requisições inválidas recebem mensagens de erro padronizadas já adotadas pelo projeto.
