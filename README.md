# Milshop 2.0

Marketplace de anúncios e-commerce desenvolvido por **Nicolas Viana**.

Sistema de classificado/loja virtual onde usuários se cadastram, publicam e gerenciam seus anúncios de produtos, buscam itens com filtros, marcam favoritos e editam seu perfil. Autenticação é feita por e-mail sem senha (token enviado por e-mail), com sessão via **JWT**.

---

## Tecnologias

### Backend
- **.NET 10** / ASP.NET Core Web API
- **Entity Framework Core** + **SQL Server**
- **ASP.NET Core Identity** (usuários e roles, tabelas customizadas)
- Autenticação **JWT Bearer** (Microsoft.AspNetCore.Authentication.JwtBearer)
- **Swagger / OpenAPI** documentação interativa
- Arquitetura em camadas: **Api** → **Core** → **Db**

### Frontend
- **React 19** + **Vite 8** + **TypeScript 6**
- **React Router 7** (rotas protegidas/públicas)
- **oxlint** (linting)
- Arquitetura dividida em camadas: `domain`, `application`, `infrastructure`, `presentation`

---

## Estrutura do projeto

```
Milshop_2.0/
├── Frontend/                 # SPA React
│   └── src/
│       ├── domain/           # Entidades e tipos
│       ├── application/      # Casos de uso / serviços (auth, price, format)
│       ├── infrastructure/   # API client, storage de autenticação
│       └── presentation/     # Páginas, componentes, estilos
└── Backend/
    ├── Milshop.slnx          # Solução .NET
    ├── Milshop_API/          # API, controllers, DI, JWT, hosted services
    ├── Milshop_Core/         # Casos de uso, DTOs, validações (Biz), conversores
    └── Milshop_Db/           # DbContext, modelos, repositórios, script SQL
```

### Projetos .NET

| Projeto | Responsabilidade |
|--------|---------------|
| `Milshop_API` | Controllers, configuração de serviços, autenticação, regras de pipeline |
| `Milshop_Core` | Casos de uso (`UseCase`), DTOs, validações (`Biz`), conversores |
| `Milshop_Db` | `MilshopDbContext`, modelos de entidade, repositórios, script de criação |

---

## Funcionalidades

- **Autenticação por token via e-mail** (registro, envio de código, login sem senha)
- **Cadastro e gestão de usuários / perfil** (CPF, endereço, telefone etc. com validação)
- **CRUD de produtos** (anúncios): criar, editar, excluir, listar os "meus anúncios"
- **Busca e filtros**: pesquisa, categoria, cidade, tipo, faixa de preço com **paginação**
- **Produtos em destaque** (atualizados automaticamente por um serviço em segundo plano)
- **Imagens de produtos** armazenadas em `varbinary(max)`
- **Favoritos** (marcar/desmarcar produto, listar favoritos)
- **Soft delete** em entidades (`Ativo`)
- **Swagger UI** para testar a API em ambiente de desenvolvimento

---

## Endpoints principais

Base: `/api`

| Método | Rota | Descrição | Auth |
|--------|------|-----------|------|
| POST | `/api/Auth/register` | Cadastra usuário e envia token | — |
| POST | `/api/Auth/send-token` | Reenvia código para o e-mail | — |
| POST | `/api/Auth/login-with-token` | Loga com o token e retorna JWT | — |
| GET | `/api/Produto` | Lista/busca produtos com filtros e paginação | — |
| GET | `/api/Produto/destaques` | Produtos em destaque | — |
| GET | `/api/Produto/filtros` | Valores disponíveis para filtros | — |
| GET | `/api/Produto/{id}` | Detalhe do produto | — |
| POST | `/api/Produto` | Cria anúncio | ✔ |
| GET | `/api/Produto/meus` | Meus anúncios | ✔ |
| PUT | `/api/Produto/{id}` | Edita anúncio | ✔ |
| DELETE | `/api/Produto/{id}` | Exclui anúncio | ✔ |
| GET/POST/DELETE | `/api/Favorito` | Lista, adiciona, remove favoritos | ✔ |
| GET/PUT/DELETE | `/api/Usuario/me` | Perfil, atualização e exclusão de conta | ✔ |
| POST | `/api/Upload` | Envio de imagens | ✔ |

> Para ver todos os endpoints com exemplos, execute a API e acesse `/swagger`.

---

## Como executar

### Pré-requisitos
- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (18+)
- SQL Server (instância local)

### 1. Backend

1. Crie o banco de dados. Execute o script de criação:
   `Backend/Milshop_Db/Script/create.sql`
   > O script assume uma instância/bando `milshop2_dev`. Ajuste a connection string conforme necessário.

2. Configure a connection string e o JWT em `Backend/Milshop_API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=SEU_SERVIDOR,PORTA; Database=milshop2_dev; Trusted_Connection=True; TrustServerCertificate=True;"
   }
   ```

3. Execute a API:
   ```bash
   cd Backend/Milshop_API
   dotnet run
   ```
   - HTTP: `http://localhost:5010`
   - Swagger: `http://localhost:5010/swagger`

### 2. Frontend

```bash
cd Frontend
npm install
npm run dev
```

A aplicação abre em `http://localhost:5173`. O Vite faz proxy de `/api` para `http://localhost:5010`.

> O envio de e-mail usa um **serviço mock** que apenas loga o token no console da API. Para envio real, implemente/configure o `IEmailService` e as credenciais SMTP em `appsettings.json`.

---

## Comandos úteis

| Comando | Descrição |
|---------|-----------|
| `npm run dev` | Sobe o frontend (dev) |
| `npm run build` | Faz build de produção |
| `npm run lint` | Roda o oxlint |
| `dotnet run` | Sobe a API |
| `dotnet build` | Compila a solução backend |

---

## Configuração (appsettings.json)

| Chave | Descrição |
|-------|-----------|
| `ConnectionStrings:DefaultConnection` | Connection string do SQL Server |
| `Jwt:Key` | Chave secreta para assinatura do token |
| `Jwt:Issuer` / `Jwt:Audience` | Emissor e público do token |
| `Jwt:ExpireMinutes` | Tempo de expiração do token |
| `Destaques:IntervaloMinutos` / `Quantidade` | Frequência e quantidade de destaques |
| `Smtp` | Configuração de envio real de e-mail (opcional) |