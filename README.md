# Sequor

Aplicação fullstack para gerenciamento e apontamento de produção industrial.

## Funcionalidades

- **Consulta de Ordens** — Lista todas as ordens de produção cadastradas, com seus respectivos produtos e materiais.
- **Consulta de Apontamentos** — Retorna os apontamentos de produção filtrados pelo e-mail do operador.
- **Registro de Apontamento** — Registra um apontamento de produção com validações completas:
  - Validação de e-mail e existência do usuário
  - Validação do código da ordem
  - Verificação de data e hora dentro do período de vigência do usuário
  - Validação de quantidade e material
  - Alerta quando o tempo de ciclo informado é menor que o cadastrado para a ordem

## Tecnologias

**Backend**
- .NET 10 / C# 14
- ASP.NET Core (REST API)
- SQL Server (via Docker)
- Clean Architecture (Domain, Application, Infrastructure, API)
- Mapster (mapeamento de objetos)
- Testes unitários e de integração

**Frontend**
- React 19 + TypeScript
- Vite
- Tailwind CSS
- Axios
- Sonner (notificações toast)

## Frontend

Interface desenvolvida em React com TypeScript, consumindo a API via Axios.

- **Página de Apontamento** — Formulário completo para registrar um apontamento de produção
- **Painel de Resumo da Ordem** — Exibe detalhes do produto e materiais da ordem selecionada
- **Temporizador de Ciclo** — Contador em tempo real do ciclo de produção desde a seleção da ordem
- **Lista de Apontamentos** — Consulta os apontamentos realizados pelo operador
- **Notificações** — Alertas de sucesso, erro e avisos via toast

## Estrutura

```
src/
  backend/
    Sequor.API            → Controllers e configuração da API
    Sequor.Application    → Casos de uso e validações
    Sequor.Domain         → Entidades, repositórios e regras de negócio
    Sequor.Infrastructure → Acesso a dados, migrações e Docker
  shared/
    Sequor.Communication  → Requests e responses (DTOs)
    Sequor.Exceptions     → Mensagens de exceção
  front/
    Sequor-App            → Aplicação React (Vite + Tailwind CSS)

```

## Como executar

**Backend**

1. Defina a senha do SQL Server fora do código, pelas variáveis de ambiente `DockerSqlServer__Password` e `ConnectionStrings__Connection` (a conexão completa, com a mesma senha). Os demais ajustes do container ficam em `appsettings.Development.json`.
2. Execute a API — o container do SQL Server e as migrações são aplicados automaticamente na inicialização.
3. Acesse a documentação via Swagger em `/swagger`.

**Frontend**

1. Acesse a pasta `src/front/Sequor-App`.
2. Crie um arquivo `.env` com a variável `VITE_API_BASE_URL` apontando para a URL da API.
3. Instale as dependências e inicie o servidor de desenvolvimento:
```bash
npm install
npm run dev
```
