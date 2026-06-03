# Research: CRUD de ReleaseCall (CI)

## Decision 1: Persistencia com Entity Framework Core + SQLite
- Decision: usar Entity Framework Core com provider SQLite para a entidade `ReleaseCall`.
- Rationale: atende ao requisito da constituicao, simplifica setup local e permite evolucao para migrations com baixo atrito.
- Alternatives considered:
  - SQL Server: mais robusto para escala alta, mas adiciona dependencia operacional desnecessaria neste escopo inicial.
  - Dapper com SQLite: menor overhead, porem sem ganhos claros para este CRUD e com mais codigo manual de mapeamento.

## Decision 2: Arquitetura em Camadas no mesmo projeto API
- Decision: adotar separacao por pastas/camadas (`Domain`, `Application`, `Infrastructure`, `Presentation`) dentro do projeto `SpecProject`.
- Rationale: cumpre a regra de separacao estrita de responsabilidades sem forcar, neste momento, multiplos projetos .csproj.
- Alternatives considered:
  - Monolito sem camadas: rejeitado por violar a constituicao.
  - Multiplos projetos fisicos (Domain/Application/Infrastructure separados): valido, mas maior custo inicial para uma feature unica.

## Decision 3: Contrato API OpenAPI como fonte de verdade dos endpoints
- Decision: documentar os endpoints CRUD de `ReleaseCall` via contrato OpenAPI em `contracts/releasecall.openapi.yaml` e manter alinhamento com Swagger em runtime.
- Rationale: reforca API-first, facilita revisao de payloads e padroniza validacao funcional por consumidores.
- Alternatives considered:
  - Documentacao apenas em README: insuficiente para contrato verificavel.
  - Definicao ad-hoc em codigo sem contrato versionado: dificulta rastreabilidade de mudancas.

## Decision 4: Estrategia de testes com xUnit (unit + integration)
- Decision: usar xUnit com dois niveis: testes unitarios de regras de negocio/validacao e testes de integracao para endpoints HTTP.
- Rationale: atende a constituicao (test-backed delivery), cobre regras automaticas (`CreateDate` e `ModifiedDate`) e comportamento HTTP fim a fim.
- Alternatives considered:
  - Apenas testes de integracao: cobertura ruim de regras isoladas.
  - Apenas testes unitarios: nao valida pipeline HTTP nem contratos de resposta.

## Decision 5: Politica de timestamps para a entidade
- Decision: preencher `CreateDate` na criacao e `ModifiedDate` somente em atualizacao bem-sucedida (nulo antes disso).
- Rationale: refletir sem ambiguidade quando houve alteracao real de dados.
- Alternatives considered:
  - Preencher `ModifiedDate` igual a `CreateDate` no cadastro: pode mascarar historico de alteracoes reais.
