# Good Hamburger API

Sistema de pedidos para a lanchonete Good Hamburger, desenvolvido em C# com ASP.NET Core.

## Funcionalidades

- **Cardápio**: Consulta de itens disponíveis com preços
- **Pedidos**: CRUD completo de pedidos
  - Criar pedido
  - Listar todos os pedidos
  - Consultar pedido por ID
  - Atualizar pedido
  - Remover pedido
- **Cálculo automático de descontos**:
  - Sanduíche + batata + refrigerante → 20% de desconto
  - Sanduíche + refrigerante → 15% de desconto
  - Sanduíche + batata → 10% de desconto
- **Validações**:
  - Impede itens duplicados no pedido
  - Limita a 1 sanduíche, 1 batata e 1 refrigerante por pedido
  - Mensagens de erro claras em português
- **Frontend Blazor**: Interface web para interagir com a API
- **Testes automatizados**: Suíte de testes unitários para validação das regras de negócio

## Cardápio

| Item | Preço | Categoria |
|------|-------|-----------|
| X Burger | R$ 5,00 | Sanduíche |
| X Egg | R$ 4,50 | Sanduíche |
| X Bacon | R$ 7,00 | Sanduíche |
| Batata frita | R$ 2,00 | Acompanhamento |
| Refrigerante | R$ 2,50 | Acompanhamento |

## Tecnologias

- .NET 9.0
- ASP.NET Core Web API
- Blazor WebAssembly (frontend)
- xUnit (testes automatizados)
- Swagger/OpenAPI para documentação

## Como Executar

### Pré-requisitos

- [.NET SDK 9.0](https://dotnet.microsoft.com/download/dotnet/9.0) ou superior

### Passos

1. Clone o repositório:
```bash
git clone <repository-url>
cd desafio-tecnico
```

2. Restaure as dependências:
```bash
dotnet restore
```

3. Execute o projeto:
```bash
cd GoodHamburger.Api
dotnet run
```

A API estará disponível em `http://localhost:5149`.

### Executar Testes

Para executar os testes automatizados:
```bash
dotnet test GoodHamburger.Tests
```

### Executar Frontend Blazor

Para executar o frontend Blazor:
```bash
cd GoodHamburger.Client
dotnet run
```

O frontend estará disponível em `http://localhost:5000` (ou outra porta atribuída automaticamente).

**Importante**: O frontend Blazor precisa que a API esteja rodando em `http://localhost:5149`. Certifique-se de iniciar a API antes do frontend.

### Documentação da API

Com o projeto em execução, acesse o Swagger UI em:
```
https://localhost:5001/swagger
```

## Endpoints

### Cardápio

- `GET /api/menu` - Retorna todos os itens do cardápio

### Pedidos

- `GET /api/orders` - Lista todos os pedidos
- `GET /api/orders/{id}` - Consulta um pedido específico
- `POST /api/orders` - Cria um novo pedido
  ```json
  {
    "items": [1, 4, 5]
  }
  ```
  (onde 1=X Burger, 4=Batata frita, 5=Refrigerante)
- `PUT /api/orders/{id}` - Atualiza um pedido existente
- `DELETE /api/orders/{id}` - Remove um pedido

## Exemplos de Uso

### Criar pedido com desconto de 20% (sanduíche + batata + refrigerante)

```bash
curl -X POST https://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -d '{"items": [1, 4, 5]}'
```

Resposta:
```json
{
  "id": 1,
  "items": [
    {"item": 1, "name": "X Burger", "price": 5.00},
    {"item": 4, "name": "Batata frita", "price": 2.00},
    {"item": 5, "name": "Refrigerante", "price": 2.50}
  ],
  "subtotal": 9.50,
  "discount": 1.90,
  "total": 7.60,
  "createdAt": "2024-04-20T17:00:00"
}
```

### Tentar criar pedido com itens duplicados

```bash
curl -X POST https://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -d '{"items": [1, 1]}'
```

Resposta:
```json
{
  "message": "Itens duplicados não permitidos: X Burger"
}
```

## Decisões de Arquitetura

### Estrutura do Projeto

Organizei o projeto em camadas para manter separação de responsabilidades:

- **Models**: Entidades de domínio (Order, OrderItem, MenuItem, MenuInfo)
- **DTOs**: objetos de transferência de dados para requests/responses da API
- **Services**: Lógica de negócio (MenuService, DiscountService, OrderRepository)
- **Controllers**: Endpoints da API
- **Extensions**: Métodos de extensão para mapeamento entre modelos

### Por que in-memory repository?

Para este desafio, optei por um repositório em memória (`OrderRepository`) usando um Dictionary. Isso simplifica o desenvolvimento e permite testar a API rapidamente sem precisar configurar um banco de dados. Em produção, isso seria substituído por um repository real com Entity Framework Core e um banco como SQL Server ou PostgreSQL.

### Serviços Singleton

Registrei os serviços como Singleton porque:
- `MenuService`: O cardápio é imutável durante a execução
- `DiscountService`: A lógica de desconto não tem estado
- `OrderRepository`: Em memória, precisa compartilhar estado entre requests

### Validação

A validação é feita manualmente nos controllers para mensagens de erro em português e controle granular. Em um projeto maior, usaria FluentValidation ou data annotations.

### Enum para MenuItem

Usei um enum para os itens do cardápio porque:
- Garante type safety
- Facilita a validação
- Mais performático que strings
- Fácil de extender

## O que ficou fora

### Diferenciais implementados

- **✓ Frontend em Blazor**: Implementei uma interface web completa com Blazor WebAssembly, incluindo páginas para visualizar o cardápio, listar pedidos e criar novos pedidos com cálculo automático de descontos.
- **✓ Testes automatizados**: Implementei suíte completa de testes unitários usando xUnit, cobrindo todas as regras de desconto e validações do cardápio (24 testes no total).

### Outras melhorias possíveis

- **Persistência em banco**: Substituir o repositório em memória por Entity Framework Core
- **Autenticação/autorização**: Adicionar autenticação JWT para proteger os endpoints
- **Logging**: Implementar logging estruturado com Serilog
- **Health checks**: Adicionar endpoints de health check
- **Docker**: Criar Dockerfile para containerização
- **CI/CD**: Configurar pipeline de build e deploy
- **Tratamento de concorrência**: Adicionar locking para operações no repositório
- **Pagination**: Implementar paginação na listagem de pedidos
- **Filtros**: Permitir filtrar pedidos por data, valor, etc.

## Estrutura de Arquivos

```
desafio-tecnico/
├── GoodHamburger.Api/                  # API REST
│   ├── Controllers/
│   │   ├── MenuController.cs
│   │   └── OrdersController.cs
│   ├── DTOs/
│   │   ├── CreateOrderRequest.cs
│   │   ├── ErrorResponse.cs
│   │   └── OrderResponse.cs
│   ├── Extensions/
│   │   └── OrderExtensions.cs
│   ├── Models/
│   │   ├── MenuItem.cs
│   │   ├── MenuInfo.cs
│   │   ├── Order.cs
│   │   └── OrderItem.cs
│   ├── Services/
│   │   ├── DiscountService.cs
│   │   ├── MenuService.cs
│   │   └── OrderRepository.cs
│   ├── Program.cs
│   └── GoodHamburger.Api.csproj
├── GoodHamburger.Client/               # Frontend Blazor
│   ├── Layout/
│   │   ├── MainLayout.razor
│   │   └── NavMenu.razor
│   ├── Models/
│   │   ├── MenuItem.cs
│   │   ├── MenuInfo.cs
│   │   ├── Order.cs
│   │   ├── OrderItem.cs
│   │   └── CreateOrderRequest.cs
│   ├── Pages/
│   │   ├── Menu.razor
│   │   ├── Orders.razor
│   │   └── CreateOrder.razor
│   ├── Services/
│   │   └── OrderService.cs
│   ├── Program.cs
│   └── GoodHamburger.Client.csproj
├── GoodHamburger.Tests/                # Testes Automatizados
│   ├── DiscountServiceTests.cs
│   └── MenuServiceTests.cs
└── README.md
```

## Licença

Este projeto foi desenvolvido como parte do desafio técnico da Good Hamburger.
