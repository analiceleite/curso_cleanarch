# CleanArchMvc

Projeto de estudo de **Clean Architecture** com **ASP.NET Core MVC** e **Entity Framework Core**.

---

## Objetivo de cada camada

```

┌─────────────────────────────────────────────────────┐
│                   WebUI (Apresentação)               │
│  Controllers, Views, Program.cs                      │
│  Depende: Application, IoC                          │
├─────────────────────────────────────────────────────┤
│                 IoC (Injeção de Dependência)          │
│  Registra os serviços no container                   │
│  Depende: Domain, Application, Infra.Data           │
├─────────────────────────────────────────────────────┤
│              Application (Aplicação)                  │
│  Services, DTOs, Mappings, Interfaces dos serviços   │
│  Depende: Domain                                    │
├─────────────────────────────────────────────────────┤
│              Infra.Data (Infraestrutura)              │
│  DbContext, Repositories, Migrations, Configurações  │
│  Depende: Domain                                    │
├─────────────────────────────────────────────────────┤
│              Domain (Domínio)                        │
│  Entities, Validation, Interfaces dos repositórios   │
│  Sem dependências externas                          │
└─────────────────────────────────────────────────────┘
```

---

### 1. `CleanArchMvc.Domain` — Domínio

Camada mais interna do projeto. **Nenhuma outra camada pode depender dela de forma reversa.**

Arquivos principais:
```
Entities/
  Category.cs          → entidade com validação própria
  Product.cs           → entidade com validação própria
  Entity.cs            → classe base com Id genérico

Validation/
  DomainExceptionValidation.cs  → exceção de domínio + helper When()

Interfaces/
  IProductRepository.cs         → contrato do repositório de produto
  ICategoryRepository.cs        → contrato do repositório de categoria
```

Responsabilidades:
- Entidades do negócio (`Product`, `Category`)
- Regras de validação do domínio
- Interfaces dos repositórios (contratos)
- Nenhuma dependência externa (sem EF, sem banco)

---

### 2. `CleanArchMvc.Infra.Data` — Infraestrutura de Dados

Implementa os contratos definidos no Domínio usando Entity Framework Core.

Arquivos principais:
```
Context/
  ApplicationDbContext.cs    → DbContext com DbSet<Category>

Repositories/
  ProductRepository.cs       → implementa IProductRepository
  CategoryRepository.cs      → implementa ICategoryRepository

Migrations/                  → geradas pelo EF Core
```

Responsabilidades:
- Implementação dos repositórios
- Configuração do Entity Framework
- Mapeamento das entidades para tabelas
- Acesso ao banco de dados (SQL Server)

---

### 3. `CleanArchMvc.Application` — Aplicação

Camada responsável pelos **casos de uso** da aplicação.

Arquivos principais:
```
Services/
  ProductService.cs
  CategoryService.cs

DTOs/
  ProductDTO.cs
  CategoryDTO.cs

Mappings/
  DomainToDTOMapping.cs

Interfaces/
  IProductService.cs
  ICategoryService.cs
```

Responsabilidades:
- Orquestrar as regras de negócio
- Chamar os repositórios
- Transformar entidades em DTOs
- Não depende de infraestrutura

---

### 4. `CleanArchMvc.Infra.IoC` — Injeção de Dependência

Centraliza o registro de todas as dependências do projeto.

Arquivos principais:
```
DependencyInjection.cs
```

Responsabilidades:
- Registrar os services, repositórios e contexto no container DI
- Ser referenciado apenas pelo projeto WebUI

Exemplo de registro:
```csharp
services.AddScoped<IProductRepository, ProductRepository>();
services.AddScoped<ICategoryRepository, CategoryRepository>();
services.AddScoped<ApplicationDbContext>();
```

---

### 5. `CleanArchMvc.WebUI` — Apresentação

Interface com o usuário via **ASP.NET Core MVC**.

Arquivos principais:
```
Program.cs                → entrypoint, configura services e middleware

Controllers/
  ProductsController.cs
  CategoriesController.cs

Views/
  Products/
    Index.cshtml, Create.cshtml, Edit.cshtml, Details.cshtml, Delete.cshtml
  Categories/
    Index.cshtml, Create.cshtml, Edit.cshtml, Details.cshtml, Delete.cshtml
```

Responsabilidades:
- Receber requisições HTTP
- Chamar os services da camada Application
- Retornar Views com os dados

---

### 6. `CleanArchMvc.Domain.Tests` — Testes

Testes de unidade focados no **Domínio**.

Arquivos principais:
```
CategoryUnitTest1.cs
ProjectUnitTest1.cs
```

Tecnologias:
- xUnit
- FluentAssertions

Exemplo:
```csharp
[Fact]
public void CreateProduct_WithShortName_ShouldThrowDomainException()
{
    Action action = () => new Product(1, "AB", "Description valid", 9.99m, 10, "image.png");
    action.Should().Throw<DomainExceptionValidation>()
        .WithMessage("Invalid name, too short, minimum 3 characters");
}
```

---

## Fluxo lógico de uma requisição

Exemplo: **listar produtos**

```
Navegador
  │  GET /Products/Index
  ▼
ProductsController.Index()
  │  Chama IProductService
  ▼
ProductService.GetProducts()
  │  Chama IProductRepository
  ▼
ProductRepository.GetProductsAsync()
  │  Consulta banco via EF Core
  ▼
SQL Server
  │  Retorna dados
  ▼
ProductRepository
  │  Retorna ICollection<Product>
  ▼
ProductService
  │  Mapeia Product → ProductDTO
  │  Retorna IEnumerable<ProductDTO>
  ▼
ProductsController
  │  Passa ProductDTO para a View
  ▼
Views/Products/Index.cshtml
  │  Renderiza HTML
  ▼
Navegador exibe a página
```

---

## Diagrama de dependências

```
WebUI ──▶ IoC ──▶ Application ──▶ Domain
                 └──▶ Infra.Data ──▶ Domain
```

Nenhuma camada conhece a camada acima dela.

---

## Commands

```bash
# Build da solution
dotnet build .\CleanArchMvc.slnx

# Rodar testes
dotnet test .\CleanArchMvc.Domain.Tests\CleanArchMvc.Domain.Tests.csproj

# Rodar um teste específico
dotnet test .\CleanArchMvc.Domain.Tests\CleanArchMvc.Domain.Tests.csproj --filter FullyQualifiedName~CreateProduct_WithValidParameters

# Rodar a aplicação
dotnet run --project .\CleanArchMvc.WebUI\CleanArchMvc.WebUI.csproj
```
