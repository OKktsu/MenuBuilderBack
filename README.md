# MenuBuilder API

API REST em **ASP.NET Core (.NET 10)** do MenuBuilder, um sistema de cardápios digitais acessados por QR Code. Restaurantes atualizam o cardápio pelo painel, sem nova publicação.

**[Abrir a demonstração](https://menu-builder-front.vercel.app/login)** · entre com `demo@example.com`, senha `demo1234` · [ver o cardápio público](https://menu-builder-front.vercel.app/menu/cantina-do-largo)

![Painel do MenuBuilder com a prévia do cardápio](docs/tela.webp)

Este repositório é a API. O painel em Angular está em [MenuBuilderFront](https://github.com/OKktsu/MenuBuilderFront).

## O que a API faz
- Cadastro de empresas, funcionários, cargos e convites
- Autenticação com **JWT** e autorização por **permissões de cargo** (policy + handler próprios)
- Cardápios, categorias e itens, com fotos enviadas ao **Cloudinary**
- Cardápio público por slug, com **rate limiting** (60 req/min por IP)
- Sessões de mesa e pedidos, com tela da cozinha

## Stack e arquitetura
- ASP.NET Core Web API, C#
- Entity Framework Core com **PostgreSQL** (Supabase) e migrations
- Repositório e serviço genéricos, middleware global de exceções
- Testes com **xUnit**, FluentAssertions e `WebApplicationFactory` (unitários e de integração)
- CI/CD com **GitHub Actions**

## Como rodar
1. Instale o SDK do .NET 10.
2. Configure as variáveis (ou `appsettings.Development.json`, fora do Git):
   - `ConnectionStrings__SupabaseConnection` (ou `SUPABASE_CONNECTION`)
   - `JwtSettings__SecretKey` (ou `JWT_SECRET_KEY`)
   - `CLOUDINARY_CLOUD_NAME`, `CLOUDINARY_API_KEY`, `CLOUDINARY_API_SECRET`
3. Aplique as migrations: `dotnet ef database update`
4. Rode: `dotnet run`
5. Testes: `dotnet test`
