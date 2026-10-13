# Correção de vulnerabilidades - Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Corrigir as dependências vulneráveis do repositório, começando pelos riscos críticos e altos, sem quebrar o RoleRolls nem encobrir alertas.

**Architecture:** Separar correções por projeto e cadeia de dependências. Corrigir primeiro o que estiver exposto em produção; aplicar atualizações compatíveis e testar cada lote antes de modernizações maiores. Projetos antigos só serão retirados com confirmação e autorização do usuário.

**Tech Stack:** Angular/Node/npm, ASP.NET Core/.NET 10/NuGet, Spring Boot/Java/Maven e Python para a ficha PDF.

---

## Escopo e evidências

Planejamento solicitado em 08/10/2026, baseado no commit `7610dd0d`. Nenhum pacote foi alterado durante o levantamento. Os caminhos abaixo são relativos à raiz `C:/Git/RoleRolls-Web`, não a `PocketEdition`.

| Área | Resultado observado | Limite da informação |
|---|---|---|
| GitHub, último push | 215 alertas: 12 críticos, 99 altos, 86 moderados e 18 baixos | Snapshot do aviso remoto. A CLI não está autenticada para listar os alertas individuais. |
| `frontend/role-rolls` | npm: 19 pacotes vulneráveis; 3 críticos, 10 altos, 5 moderados e 1 baixo | Auditoria do lockfile, incluindo desenvolvimento. |
| `web` | npm: 128 pacotes vulneráveis; 13 críticos, 68 altos, 35 moderados e 12 baixos | Projeto Angular 18; seu uso atual precisa ser confirmado. |
| `PocketEdition/RoleRollsPocketEdition` | Nenhum pacote vulnerável apontado pelo comando NuGet | Consulta com `--no-restore`; repetir com restauração atualizada antes de concluir. Não cobre falhas do código ou do runtime instalado. |
| `RoleRolls-backend` | MessagePack, Microsoft.OpenApi, OpenTelemetry.Api e exportador OTLP vulneráveis | Consulta NuGet aos ativos já restaurados; há repetições entre projetos. |
| `backend` | POM usa Java 8 e Spring Boot `2.0.3.RELEASE` | Versões lidas do manifesto. Auditoria CVE completa ainda não executada. |
| Gerador PDF | Dependências em `PocketEdition/scripts/loh-ficha/requirements.txt` | Auditoria Python ainda não executada. |

As contagens npm são de pacotes e podem incluir vulnerabilidades herdadas de dependências. Não são CVEs únicos nem devem ser somadas ao aviso do GitHub. Exemplo: `@angular/build` aparece como crítico por depender de `piscina`; não é uma terceira falha independente.

O lockfile atual marca `piscina`, `proxy-addr` e o SDK MCP como dependências de desenvolvimento. Isso reduz sua exposição no site publicado, mas não elimina risco para desenvolvimento e CI. Não foi confirmado quais projetos estão implantados.

## Regras de execução

- Não executar `npm audit fix --force`, `--legacy-peer-deps`, downgrades sugeridos automaticamente ou atualização global de ferramentas como solução genérica. O `--force` permite mudanças fora das faixas declaradas, inclusive majors ([documentação npm](https://docs.npmjs.com/cli/v11/commands/npm-audit/)).
- Não apagar projetos, lockfiles, bancos, histórico ou testes para reduzir a contagem. Não desativar scanners nem dispensar alertas sem justificativa verificável.
- Não criar worktrees. Trabalhar no checkout fornecido e preservar mudanças alheias.
- Atualizar preferencialmente o pacote direto que traz a dependência vulnerável. Override transitivo só quando compatível, justificado e acompanhado de teste.
- Não testar exploração contra produção. Usar testes locais, sem navegador e sem dados reais.
- Cada lote deve ter diff pequeno, auditoria antes/depois e build/testes. Commit e push somente quando solicitados/autorizados; nunca publicar automaticamente em produção.
- Se uma atualização exigir alteração de comportamento, escrever teste de regressão antes do ajuste. Não misturar mudanças de regras LoH com atualização de dependências.

## Task 1: Fechar inventário e prioridade real

**Files:**

- Consultar: todos os manifestos e lockfiles listados acima.
- Criar durante a execução: `PocketEdition/RoleRollsPocketEdition/docs/security/inventario-vulnerabilidades.md`.

- [ ] Obter leitura autenticada dos alertas Dependabot, sem navegador nem tokens no chat; alternativamente, receber exportação JSON do usuário. Usar paginação:

```powershell
gh api --paginate --slurp 'repos/RMTTyszka/RoleRolls-Web/dependabot/alerts?state=open&per_page=100'
```

- [ ] Registrar por alerta: número, GHSA/CVE, pacote, versão resolvida, manifesto, dependência direta/transitiva, produção/desenvolvimento, versão corrigida e exposição comprovada.
- [ ] Confirmar quais dos quatro projetos são usados e onde. Até confirmação, manter todos no escopo; não pressupor que `web` ou Java podem ser descartados.
- [ ] Repetir auditorias npm completas e de produção em **cada** diretório npm:

```powershell
npm.cmd audit --json --package-lock-only --ignore-scripts
npm.cmd audit --json --package-lock-only --ignore-scripts --omit=dev
```

- [ ] Atualizar restauração e consultar NuGet em ambos os conjuntos .NET:

```powershell
dotnet restore PocketEdition/RoleRollsPocketEdition/RoleRollsPocketEdition.csproj
dotnet list PocketEdition/RoleRollsPocketEdition/RoleRollsPocketEdition.csproj package --vulnerable --include-transitive --no-restore --format json
dotnet restore RoleRolls-backend/RoleRolls.sln
dotnet list RoleRolls-backend/RoleRolls.sln package --vulnerable --include-transitive --no-restore --format json
mvn.cmd -f backend/pom.xml dependency:tree
```

- [ ] Classificar P0: críticos/altos com exposição externa comprovada; P1: demais críticos e altos, incluindo ferramentas; P2: moderados e baixos. Registrar condições de exploração, não apenas severidade.

**Saída:** inventário reconciliado com GitHub e ordem de lotes. Não prometer que os 215 alertas estão cobertos individualmente antes desta etapa.

## Task 2: Corrigir cadeias críticas do frontend atual

**Files:** `frontend/role-rolls/package.json` e `frontend/role-rolls/package-lock.json`.

| Cadeia observada | Versão resolvida | Mínimo corrigido para o advisory consultado |
|---|---|---|
| `@angular/build` -> `piscina` | `5.2.0` | [`5.3.2`, na série 5](https://github.com/advisories/GHSA-67c8-pqhq-4rmx) |
| Express -> `proxy-addr` | `2.0.7` | [`2.0.8`](https://github.com/advisories/GHSA-jqcg-44mw-7w3h) |
| `@angular/cli` -> SDK MCP | `1.30.0` | [`1.31.0`, na série 1](https://github.com/advisories/GHSA-6qxp-vccf-f47h) |
| `@angular/router` | `22.1.5` | [`22.2.0`, na série 22; advisory depende de SSR](https://github.com/advisories/GHSA-ff3f-86qr-9cv3) |

Esses mínimos não substituem a checagem dos demais advisories do mesmo pacote.

- [ ] Registrar baseline de build/testes antes de alterações; separar falhas preexistentes de regressões.
- [ ] Confirmar cadeias com `npm.cmd explain piscina proxy-addr @modelcontextprotocol/sdk` e comparar com o lockfile.
- [ ] Fazer primeiro atualização direcionada do lockfile dentro das faixas compatíveis, revisando o diff:

```powershell
npm.cmd update piscina proxy-addr --package-lock-only --ignore-scripts
```

- [ ] Se o pacote pai não permitir versão corrigida, não forçar uma major transitiva. Passar ao lote Angular abaixo e verificar novamente a versão efetivamente resolvida.
- [ ] No diretório `frontend/role-rolls`, aplicar atualização coordenada de Angular 22.1 para 22.2 pelo migrador oficial:

```powershell
npx.cmd --no-install ng update @angular/core@22.2 @angular/cli@22.2
```

Versões existentes no registry durante o levantamento: framework `22.2.1`, CLI/build `22.2.2`. Revalidar no início da execução; respeitar peers de CDK/PrimeNG. Node local `24.19.0` atende ao requisito `^24.15.0` observado. Não mudar Node/npm global sem necessidade.

- [ ] Instalar do lockfile aprovado, rodar build, testes e auditoria:

```powershell
npm.cmd ci
npm.cmd run build
npm.cmd test -- --watch=false
npm.cmd audit --audit-level=high
```

**Aceite do lote:** versões vulneráveis das cadeias tratadas ausentes; nenhum novo crítico/alto; testes/build sem regressões. A auditoria geral pode continuar acusando os pacotes do próximo lote, que devem ser identificados no relatório.

## Task 3: Remover ferramentas obsoletas e tratar demais pacotes npm atuais

**Files:** `frontend/role-rolls/package.json`, `package-lock.json`, `angular.json`, `tsconfig.spec.json` e testes afetados em `src/**/*.spec.ts`.

- [ ] Confirmar ausência de uso de Karma/Jasmine antes de remover pacotes. `angular.json` já usa Vitest e `tsconfig.spec.json` usa `vitest/globals`:

```powershell
rg -n 'karma|jasmine|protractor|spyOn\(' frontend/role-rolls -g '!**/node_modules/**' -g '!package-lock.json' -g '!**/dist/**' -g '!**/.angular/**'
```

- [ ] Havendo uso residual, migrar os testes primeiro. Não aceitar a sugestão de auditoria de baixar Karma para versão 4.
- [ ] Após comprovar não utilização, remover os pacotes de teste legados e atualizar o lockfile. Preservar `vitest`, `jsdom` e testes existentes.
- [ ] Tratar `source-map-js`, `brace-expansion`, `qs`, `fast-uri`, `ip-address`, `hono` e DOMPurify pelo pacote pai/faixa corrigida. Reavaliar os overrides existentes de `hono` e `undici`; não acrescentar override global sem compatibilidade demonstrada.
- [ ] Validar autenticação/interceptor, histórico de cenas e Markdown sanitizado. HTML com `<script>` ou eventos `onerror` deve continuar removido; texto e tabelas legítimas devem permanecer. Executar a suíte Vitest sem navegador.
- [ ] Repetir os quatro comandos de validação da Task 2 e registrar pacote/advisory que ainda exigir outro lote.

**Aceite:** zero crítico/alto no frontend atual, tanto na auditoria completa quanto na de produção; moderados/baixos corrigidos ou com decisão explícita e prazo.

## Task 4: Corrigir dependências .NET por origem

**Files:**

- `RoleRolls-backend/RoleRolls.AppHost/RoleRolls.AppHost.csproj` (SDK Aspire `13.1.0`).
- `RoleRolls-backend/RoleRolls.ServiceDefaults/RoleRolls.ServiceDefaults.csproj`.
- `RoleRolls-backend/RoleRolls.ApiService/RoleRolls.ApiService.csproj`.
- `RoleRolls-backend/RoleRolls.Tests/RoleRolls.Tests.csproj`.
- `RoleRolls-backend/RoleRolls.Web/RoleRolls.Web.csproj` (consome ServiceDefaults).
- Se a restauração confirmar alerta: `PocketEdition/RoleRollsPocketEdition/RoleRollsPocketEdition.csproj`.

- [ ] Identificar origem de MessagePack e OpenAPI antes de adicionar referências diretas:

```powershell
dotnet nuget why RoleRolls-backend/RoleRolls.sln MessagePack
dotnet nuget why RoleRolls-backend/RoleRolls.sln Microsoft.OpenApi
```

- [ ] MessagePack `2.5.192`: atualizar preferencialmente o pai Aspire; mínimo `2.5.301` corrige o advisory LZ4 consultado, mas escolher versão livre de **todos** os advisories retornados. Não trocar para série 3 sem teste de serialização/compatibilidade.
- [ ] OpenAPI `2.0.0`: preferir atualização compatível do pacote pai `Microsoft.AspNetCore.OpenApi`. A série 2 tem correção do advisory consultado em `2.7.5`; não migrar para série 3 só para satisfazer o scanner.
- [ ] OpenTelemetry `1.14.0`: atualizar conjuntamente API, exportador e instrumentações; `1.15.2` é o mínimo do advisory OTLP consultado, não garantia de eliminar os outros. Validar startup, health checks e exportação de traces.
- [ ] Manter `net10.0`. Conferir também runtime/SDK usados no servidor, porque auditoria NuGet não os substitui. Não gerar migrations de banco para atualização que não exija mudança de esquema.
- [ ] Verificar solução, testes e auditoria após cada família de pacotes:

```powershell
dotnet build RoleRolls-backend/RoleRolls.sln
dotnet test RoleRolls-backend/RoleRolls.Tests/RoleRolls.Tests.csproj
dotnet list RoleRolls-backend/RoleRolls.sln package --vulnerable --include-transitive --format json
dotnet build PocketEdition/RoleRollsPocketEdition/RoleRollsPocketEdition.csproj
dotnet test PocketEdition/RoleRollsPocketEdition/RoleRollsPocketEdition.csproj -p:IsTestProject=true
```

Confirmar número de testes executados: o projeto PocketEdition declara `IsTestProject=false`, portanto um comando que descobre zero testes não é validação suficiente. Rodar integrações com infraestrutura de teste, nunca com banco de produção.

**Aceite:** advisories eliminados da árvore restaurada, autenticação e contratos JSON preservados, startup/telemetria funcionando. A skill ASP.NET Core orientou separar updates de pacotes de migrações de plataforma e exigir testes de integração.

## Task 5: Tratar `web` antigo sem atualização indiscriminada

**Files:** `web/package.json`, `package-lock.json`, `angular.json`, configuração do Swagger e testes.

- [ ] Se usado: separar modernização em lotes por major Angular; alinhar framework, CLI, builder, TypeScript e PrimeNG. Não saltar 18 -> 22 com `--force`.
- [ ] Levantar dependentes de `request`, `json-schema`, `form-data`, `loader-utils`, `minimist`, `tar`, `shell-quote`, `socket.io-parser` e `websocket-driver`, que aparecem no grupo crítico local.
- [ ] Tratar Protractor, `ng-swagger-gen`, `postinstall: ngcc` e infraestrutura de testes como migração de ferramentas; preservar cobertura e geração dos clientes API.
- [ ] Rever os scripts que expõem servidor de desenvolvimento em `0.0.0.0` com `--disable-host-check`. Não usar servidor de desenvolvimento para publicar a aplicação.
- [ ] Validar build, testes sem navegador e auditoria por major. Se a suíte atual exigir navegador, preparar alternativa headless em Node e pedir direção antes de contrariar a restrição do usuário.
- [ ] Se não usado: propor retirada em mudança separada, com backup/histórico e confirmação de ausência de deploy/importações. Não remover nada durante este planejamento.

**Aceite:** aplicação preservada e dependências corrigidas; ou retirada autorizada e comprovada, não simples ocultação dos manifests.

## Task 6: Auditar Java e gerador PDF

**Files:** `backend/pom.xml`, fontes/testes Java; `PocketEdition/scripts/loh-ficha/requirements.txt` e eventual lockfile Python dedicado.

- [ ] Java: cruzar `dependency:tree`, Dependabot e relatório OWASP Dependency-Check. Fixar a versão estável do scanner verificada na documentação oficial antes de incluí-lo no POM/CI.
- [ ] Se usado: planejar migração própria de Spring Boot/Java. `2.7.x` é etapa de transição do guia oficial, não destino final declarado seguro; Boot 3 exige Java 17+ e migração `javax` -> `jakarta`. Escolher linha ainda mantida e livre dos advisories no momento da execução.
- [ ] Testar autenticação/JWT, serialização, acesso a dados e APIs com banco descartável. Rodar `mvn.cmd -f backend/pom.xml verify` após cada etapa. Não atualizar isoladamente bibliotecas gerenciadas pelo BOM sem analisar compatibilidade.
- [ ] Se não usado: aplicar a mesma decisão de retirada autorizada da Task 5.
- [ ] Python: resolver dependências em ambiente **dedicado ao gerador**, auditar versões resolvidas e transitivas com `pip-audit`, sem confundir o ambiente global do Codex com os pacotes distribuídos pelo projeto. Registrar versões num lockfile reproduzível.
- [ ] Após update Python, executar a suíte da ficha, regenerar PDF, revisar duas páginas A4 e executar `gerar-ficha.ps1 -Check`. Preservar Mana, Grau, Crescimento, acentos e distinção Esquiva/Evasão.

**Aceite:** relatório Java completo e destino decidido; dependências Python auditadas e ficha idêntica nas regras/layout.

## Task 7: Prevenir retorno dos alertas

**Files a criar na execução:** `.github/dependabot.yml`, `.github/workflows/dependency-audit.yml` e relatório final em `PocketEdition/RoleRollsPocketEdition/docs/security/`.

- [ ] Configurar Dependabot semanal para npm (`/frontend/role-rolls`, `/web` enquanto mantido), NuGet (PocketEdition e todos os cinco projetos .NET de `RoleRolls-backend`), Maven (`/backend` enquanto mantido) e pip (`/PocketEdition/scripts/loh-ficha`). Agrupar famílias coerentes, não todo o repositório em um único update.
- [ ] Criar jobs isolados de auditoria/build/testes usando os comandos das Tasks 1-6. Incluir transitivas e dependências de desenvolvimento; `--omit=dev` é diagnóstico adicional, não o único gate.
- [ ] npm: bloquear críticos/altos com `npm audit --audit-level=high`. NuGet: interpretar JSON e falhar quando houver severidade High/Critical, pois listar alertas pode terminar com exit code zero. Java/Python: conferir disponibilidade dos feeds e tratar falha de consulta como erro, não como relatório limpo.
- [ ] Durante redução do passivo, bloquear imediatamente novos críticos/altos por comparação com baseline. Após limpeza, usar gate absoluto zero para críticos/altos. Exceções de risco exigem responsável, justificativa, mitigação e vencimento.
- [ ] Rodar auditoria periódica além de PRs, porque advisories novos podem surgir sem alteração de código. Usar permissões mínimas e Actions fixadas em revisões verificadas na implementação.
- [ ] Reconsultar Dependabot após merge autorizado em `master` e registrar quais alertas fecharam. Mudança local ou PR aberto não comprova encerramento remoto.

## Ordem recomendada e critério de conclusão

Inventário/exposição -> críticos/altos expostos -> frontend atual em lotes -> .NET -> modernização/retirada autorizada dos antigos -> demais severidades -> prevenção contínua. A confirmação de produção pode antecipar Java ou `web`.

Conclusão exige: nenhum crítico/alto sem tratamento em projetos mantidos; árvore restaurada e lockfiles auditados; build/testes reais sem regressões; demais alertas corrigidos ou exceções explícitas; GitHub reconciliado com os relatórios. Não estimar prazo para todos os 215 alertas antes de fechar inventário e uso dos legados.

## Referências verificadas em 08/10/2026

- [Dependabot: escopo e conteúdo dos alertas](https://docs.github.com/en/code-security/concepts/supply-chain-security/dependabot-alerts).
- [npm audit, metavulnerabilidades e efeitos de --force](https://docs.npmjs.com/cli/v11/commands/npm-audit/).
- [Auditoria NuGet, transitivas e restauração](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-package-list).
- [Piscina: advisory e correções](https://github.com/advisories/GHSA-67c8-pqhq-4rmx).
- [proxy-addr: advisory e correção](https://github.com/advisories/GHSA-jqcg-44mw-7w3h).
- [Angular Router: condição SSR e correções](https://github.com/advisories/GHSA-ff3f-86qr-9cv3).
- [SDK MCP: advisory e correções](https://github.com/advisories/GHSA-6qxp-vccf-f47h).
- [MessagePack/LZ4: advisory e correções](https://github.com/advisories/GHSA-hv8m-jj95-wg3x).
- [Microsoft.OpenApi: advisory e correções por série](https://github.com/advisories/GHSA-v5pm-xwqc-g5wc).
- [OpenTelemetry OTLP: advisory e correção](https://github.com/advisories/GHSA-q834-8qmm-v933).
- [Guia oficial de atualização Angular](https://angular.dev/update-guide).
- [Migração oficial Spring Boot 3](https://github.com/spring-projects/spring-boot/wiki/Spring-Boot-3.0-Migration-Guide).
- [OWASP Dependency-Check para Maven](https://dependency-check.github.io/DependencyCheck/dependency-check-maven/).
- [Configuração do Dependabot](https://docs.github.com/en/code-security/reference/supply-chain-security/dependabot-options-reference).
