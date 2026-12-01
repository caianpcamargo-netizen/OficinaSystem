# PIM IV — Fase 1: Definição da Solução

> Documento de referência para as Fases 2 (código) e 3 (documentação ABNT).
> Base: Manual do PIM IV — ADS 2026/2 + análise completa do OficinaSystem atual.

## 0. Decisões tomadas

| Tema | Decisão |
|---|---|
| Mobile | **.NET MAUI** (C#), Android como alvo principal |
| Público do app | **Cliente + Mecânico** (perfis diferentes no mesmo app) |
| Arquitetura | **Camadas em projetos separados** (Domain / Application / Infrastructure / Web / Api / Mobile) |
| Nuvem/DevOps | **Plano escrito + Dockerfile/docker-compose + pipeline CI no GitHub Actions** |
| Melhoria extra | **Módulo de Estoque e Custo** (saldo, movimentações, margem por peça, lucro real) |

---

## 1. Visão geral da solução

```
                 ┌──────────────────────┐
                 │   SQL Server (BD)    │  procedures, triggers, views
                 └──────────▲───────────┘
                            │ EF Core
                 ┌──────────┴───────────┐
                 │  Infrastructure      │  DbContext, repositórios, Identity
                 └──────────▲───────────┘
                 ┌──────────┴───────────┐
                 │  Application         │  serviços (OS, Estoque, Análise)
                 └──────────▲───────────┘
                 ┌──────────┴───────────┐
                 │  Domain              │  entidades + regras de negócio
                 └──────────────────────┘
          ▲                                  ▲
┌─────────┴─────────┐              ┌─────────┴─────────┐
│  Web (MVC)        │              │  Api (REST + JWT) │◄──── Mobile (.NET MAUI)
│  Admin + portais  │              │  Swagger          │      Cliente / Mecânico
└───────────────────┘              └───────────────────┘
```

Site e API usam **as mesmas regras** (camada Application), então o que o cliente
aprova no celular aparece na hora no site, e vice-versa.

---

## 2. Estrutura da solução (Etapa 6 — Arquitetura)

```
OficinaSystem.sln
├─ src/
│  ├─ OficinaSystem.Domain          Entidades, enums, regras (ex.: OrdemServico.Aprovar()),
│  │                                interfaces de repositório. Sem dependência externa.
│  ├─ OficinaSystem.Contracts       DTOs de request/response compartilhados entre Api e Mobile.
│  ├─ OficinaSystem.Application     Serviços: OrdemServicoService, EstoqueService,
│  │                                AnaliseService, NotificacaoService. Validações.
│  ├─ OficinaSystem.Infrastructure  EF Core (DbContext, migrations), repositórios,
│  │                                Identity, scripts SQL (procedures/triggers), arquivos.
│  ├─ OficinaSystem.Web             MVC atual (admin, portal mecânico, portal cliente).
│  ├─ OficinaSystem.Api             Web API REST, autenticação JWT, Swagger.
│  └─ OficinaSystem.Mobile          App .NET MAUI.
├─ tests/
│  └─ OficinaSystem.Tests           xUnit: regras do fluxo da O.S. e do estoque.
├─ database/                        Script SQL completo, MER, modelos lógico/físico.
├─ docs/                            Este documento e material do PIM.
├─ docker-compose.yml
└─ .github/workflows/ci.yml
```

Conceitos de POO a evidenciar no texto: encapsulamento (status só muda via métodos
da entidade), herança/abstração (entidade base, interfaces de repositório),
polimorfismo (estratégias de cálculo/notificação), injeção de dependência.

---

## 3. Correções obrigatórias do sistema atual

| # | Problema | Correção |
|---|---|---|
| 1 | Margem de 30% aplicada 2x nas peças | Nova regra de preço (ver §5) |
| 2 | Mão de obra usa valor/hora atual (não congela) | Gravar `ValorHoraAplicado` na O.S. |
| 3 | Receita por mês usa data de abertura | Novo campo `DataConclusao` |
| 4 | Ano do veículo não é salvo no cadastro | Corrigir `[Bind]` + validação no cliente |
| 5 | Orçamento enviado sem diagnóstico / 0 horas | Validação no serviço |
| 6 | Mecânico pode aprovar, excluir e ver tudo | Mecânico só age nas O.S. dele, sem aprovar/excluir |
| 7 | Editar O.S. troca status livremente | Status só muda pelas ações do fluxo |
| 8 | Excluir cliente/veículo apaga O.S. (cascata) | `Restrict` + exclusão lógica (`Ativo`) |
| 9 | Excluir mecânico/peça em uso dá erro 500 | Bloquear com mensagem / desativar |
| 10 | Senha admin fixa, seed demo sempre, sem lockout | Config/secrets, seed só em Development, lockout ligado |
| 11 | Telas de Veículos em inglês/sem estilo | Refazer no padrão visual |
| 12 | Código morto | Remover/aproveitar |

---

## 4. Etapa 4 — Web + API REST

### Web (MVC) — mantém e melhora
- Área administrativa: dashboard, cadastros, O.S., **novo módulo Estoque**.
- Portais do mecânico e do cliente (mesmas funções do app).

### API REST (`/api/v1`)
Autenticação: **JWT** com perfil (role) no token. Documentação: **Swagger/OpenAPI**.

| Método | Rota | Perfil | Função |
|---|---|---|---|
| POST | `/auth/login` | todos | Retorna token JWT + perfil |
| GET | `/auth/me` | todos | Dados do usuário logado |
| GET | `/cliente/ordens` | Cliente | Minhas O.S. |
| GET | `/cliente/ordens/{id}` | Cliente | Detalhe + orçamento |
| POST | `/cliente/ordens/{id}/aprovar` | Cliente | Aprova orçamento |
| POST | `/cliente/ordens/{id}/reprovar` | Cliente | Reprova com justificativa |
| POST | `/cliente/ordens/{id}/avaliacao` | Cliente | Nota + comentário após conclusão |
| GET | `/ordens/{id}/historico` | Cliente/Mecânico | Linha do tempo de status |
| GET | `/mecanico/ordens` | Mecânico | O.S. atribuídas |
| GET | `/mecanico/ordens/{id}` | Mecânico | Detalhe |
| PUT | `/mecanico/ordens/{id}/diagnostico` | Mecânico | Diagnóstico + horas → envia p/ aprovação |
| POST | `/mecanico/ordens/{id}/pecas` | Mecânico | Adiciona peça (valida estoque) |
| DELETE | `/mecanico/ordens/{id}/pecas/{itemId}` | Mecânico | Remove peça |
| POST | `/mecanico/ordens/{id}/iniciar` | Mecânico | Inicia execução |
| POST | `/mecanico/ordens/{id}/concluir` | Mecânico | Conclui |
| POST | `/mecanico/ordens/{id}/fotos` | Mecânico | Upload de foto (câmera) |
| GET | `/pecas?busca=` | Mecânico | Catálogo com saldo em estoque |
| GET | `/sync?desde={data}` | Cliente/Mecânico | Alterações desde a última sincronização |

Segurança: HTTPS, JWT com expiração, política de senha, bloqueio após tentativas,
autorização por perfil **e por dono do registro**, CORS, validação de entrada,
segredos fora do código (User Secrets / variáveis de ambiente), rate limiting no login.

---

## 5. Módulo de Estoque e Custo (melhoria extra)

### Regra de preço (corrige o bug da margem dupla)
- Cada peça tem **`MargemLucro` (%)** própria (padrão 30%).
- Preço de venda da peça = custo × (1 + margem).
- Na O.S. o item congela **custo e preço de venda** no momento em que é adicionado.
- Mão de obra = horas × `ValorHoraAplicado` (congelado).
- **Total = peças (venda) + mão de obra** — sem margem extra por cima.
- **Lucro da O.S.** = total − custo das peças − (opcional) custo da mão de obra.

### Estoque
- `Peca`: `QuantidadeEstoque`, `EstoqueMinimo`, `MargemLucro`, `Ativo`.
- Tabela `MovimentacaoEstoque`: Entrada, Saída, Ajuste, Estorno — com data, quantidade,
  custo unitário, usuário e O.S. de origem.
- **Baixa automática** quando a O.S. é **aprovada**; **estorno** se for cancelada depois.
- Não deixa aprovar se faltar peça (aviso para o mecânico/admin).
- Entrada de mercadoria atualiza saldo e **custo médio** da peça.
- Alerta de **estoque abaixo do mínimo** no dashboard e na API.
- Novos indicadores: lucro por mês, margem média, peças paradas, valor em estoque.

---

## 6. Etapa 5 — App Mobile (.NET MAUI)

Padrão **MVVM** (CommunityToolkit.Mvvm), `HttpClient` para a API, token em
`SecureStorage`, cache local em **SQLite**.

### Telas
| Perfil | Telas |
|---|---|
| Comum | Splash → **Login** → (direciona pelo perfil) · Perfil/Sair |
| Cliente | **Minhas O.S.** · **Detalhe/Orçamento** (aprovar/reprovar) · **Linha do tempo** · **Avaliar serviço** |
| Mecânico | **Minhas O.S.** · **Detalhe** · **Diagnóstico** (busca de peças com saldo, horas) · **Fotos** (câmera) · Iniciar/Concluir |

### Fluxo de navegação
```
Login ─┬─ Cliente ─► Minhas O.S. ─► Detalhe ─┬─► Aprovar / Reprovar
       │                                     ├─► Linha do tempo
       │                                     └─► Avaliar (se concluída)
       └─ Mecânico ► Minhas O.S. ─► Detalhe ─┬─► Diagnóstico (peças + horas)
                                             ├─► Fotos (câmera)
                                             └─► Iniciar / Concluir
```

### Sincronização
- Dados baixados ficam no SQLite → app abre e mostra as O.S. mesmo sem internet.
- Ações feitas offline (mecânico) vão para uma **fila de pendências** e são enviadas
  quando a conexão volta. Puxar para atualizar (pull-to-refresh) + `/sync?desde=`.

---

## 7. Etapa 7 — Banco de Dados

### Novas tabelas / campos
- `Pecas` + `QuantidadeEstoque`, `EstoqueMinimo`, `MargemLucro`, `Ativo`
- `MovimentacoesEstoque` (nova)
- `OrdensServicos` + `ValorHoraAplicado`, `DataAprovacao`, `DataConclusao`, `NotaAvaliacao`
- `OrdemServicoPecas` + `CustoUnitario`
- `HistoricoStatusOS` (nova — preenchida por trigger)
- `FotosOrdemServico` (nova — substitui `CaminhoFotoPecas`)
- `Proprietarios` + `NomeSocial`, `ConsentimentoLGPD`, `DataConsentimento`
- `Veiculos`/`Mecanicos` + `Ativo` (exclusão lógica)

### Triggers
| Trigger | Função |
|---|---|
| `trg_OS_HistoricoStatus` | Grava cada mudança de status em `HistoricoStatusOS` (auditoria / linha do tempo) |
| `trg_OS_MovimentaEstoque` | Ao aprovar: gera saídas de estoque; ao cancelar uma aprovada: estorno |
| `trg_Movimentacao_AtualizaSaldo` | Atualiza `Pecas.QuantidadeEstoque` a cada movimentação |
| `trg_OSPeca_BloqueiaAlteracao` | Impede alterar peças de O.S. já aprovada |

### Procedures
| Procedure | Função |
|---|---|
| `sp_ReceitaLucroPorMes(@Meses)` | Receita, custo e lucro mensais (dashboard) |
| `sp_ProdutividadeMecanicos(@Inicio, @Fim)` | O.S. e horas por mecânico |
| `sp_PecasAbaixoMinimo` | Alerta de reposição |
| `sp_EntradaEstoque(@PecaId, @Qtd, @Custo, @UsuarioId)` | Entrada + custo médio |
| `sp_ResumoOrdemServico(@Id)` | Orçamento completo (usado em PDF/relatório) |

Também: **views** (`vw_OrdemServicoResumo`), **índices** (`Status`, `DataAbertura`,
`MecanicoId`, `ProprietarioId`), MER, modelo lógico, modelo físico e
**script SQL completo** em `database/`.

---

## 8. Etapa 3 — Responsabilidade social, diversidade e inclusão

Já existe: VLibras, skip-link, aria-labels, idioma pt-BR.

A incluir:
- Botão de **alto contraste** e **aumento de fonte** (web e app).
- Campo **nome social** no cadastro de clientes.
- **Linguagem simples** nas telas do cliente (explicar o orçamento sem jargão).
- App com suporte a **leitor de tela** (SemanticProperties no MAUI) e tamanhos de fonte do sistema.
- **Termo de consentimento LGPD** e política de privacidade real.
- Texto: combate à discriminação (atendimento padronizado e transparente, orçamento
  igual para todos), cidadania digital (cliente acompanha e decide pelo celular).

---

## 9. Etapa 8 — Nuvem e DevOps

Entregáveis práticos:
- `Dockerfile` (Web e Api) + `docker-compose.yml` (Web + Api + SQL Server).
- **GitHub Actions**: build + testes a cada push/PR; build da imagem Docker.
- Endpoint `/health` (health checks) na Web e na Api.

Plano escrito (sem custo obrigatório):
- Azure App Service (Web e Api) ou Azure Container Apps · Azure SQL Database ·
  Azure Blob Storage (fotos) · Application Insights (monitoramento) · Key Vault (segredos).
- Escalabilidade: escala horizontal automática do App Service, índices no banco.
- Segurança: HTTPS, Key Vault, firewall do banco, backups automáticos.

---

## 10. Etapa 9 — Gestão ágil

- **Scrum + Kanban** no **GitHub Projects** (colunas: Backlog · A fazer · Em andamento · Revisão · Concluído).
- Product Backlog em histórias de usuário (“Como cliente, quero aprovar o orçamento pelo celular...”).
- Sprints sugeridas (ajustar ao prazo de entrega):

| Sprint | Entrega |
|---|---|
| 1 | Correções + reestruturação em camadas |
| 2 | Estoque e custo + banco (triggers/procedures) |
| 3 | API REST + JWT + Swagger |
| 4 | App MAUI — login + perfil Cliente |
| 5 | App MAUI — perfil Mecânico + fotos + sincronização |
| 6 | Docker + CI + acessibilidade + documentação |

---

## 11. Próximos passos

1. Confirmar pendências (abaixo).
2. Fase 2: executar na ordem das sprints.
3. Fase 3: documento ABNT (capa, resumo, abstract, sumário, introdução,
   desenvolvimento 20–30 p., conclusão, referências).

### Pendências
- [ ] Documento do PIM III (base das Etapas 1 e 2)
- [ ] Prazo de entrega → fechar datas das sprints
- [ ] Individual ou grupo (nomes/RAs para a capa)
- [ ] Confirmar regra de preço do §5
