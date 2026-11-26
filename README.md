# Design Patterns em C#

[![CI](https://github.com/yagogabrielfso/csharp-design-patterns/actions/workflows/ci.yml/badge.svg)](https://github.com/yagogabrielfso/csharp-design-patterns/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-latest-239120?logo=csharp)
![xUnit](https://img.shields.io/badge/testes-xUnit-5E1F87)

Padrões de projeto do catálogo GoF aplicados a problemas de um **e-commerce**: pagamento, frete, desconto, carrinho, status do pedido e relatórios.
Cada padrão resolve um problema concreto e tem testes que mostram o comportamento esperado.

## Padrões

| Categoria | Padrão | Problema resolvido no exemplo | Código | Testes |
|---|---|---|---|---|
| Criacional | **Factory Method** | Escolher o processador de pagamento (Pix ou cartão) sem acoplar o fluxo de pagamento a ele | [PaymentService.cs](src/DesignPatterns/Creational/FactoryMethod/PaymentService.cs) | [testes](tests/DesignPatterns.Tests/Creational/FactoryMethodTests.cs) |
| Criacional | **Builder** | Montar um pedido com vários campos opcionais e só entregá-lo válido | [OrderBuilder.cs](src/DesignPatterns/Creational/Builder/OrderBuilder.cs) | [testes](tests/DesignPatterns.Tests/Creational/BuilderTests.cs) |
| Estrutural | **Adapter** | Usar uma API legada de frete (gramas e XML) atrás de uma interface moderna | [ShippingAdapter.cs](src/DesignPatterns/Structural/Adapter/ShippingAdapter.cs) | [testes](tests/DesignPatterns.Tests/Structural/AdapterTests.cs) |
| Estrutural | **Decorator** | Adicionar cache com expiração e log a um repositório sem alterá-lo | [ProductRepository.cs](src/DesignPatterns/Structural/Decorator/ProductRepository.cs) | [testes](tests/DesignPatterns.Tests/Structural/DecoratorTests.cs) |
| Estrutural | **Facade** | Fazer o checkout com uma chamada, escondendo estoque, pagamento, frete e notificação | [CheckoutFacade.cs](src/DesignPatterns/Structural/Facade/CheckoutFacade.cs) | [testes](tests/DesignPatterns.Tests/Structural/FacadeTests.cs) |
| Comportamental | **Strategy** | Aplicar cupons de desconto sem um `switch` que cresce a cada promoção | [DiscountStrategies.cs](src/DesignPatterns/Behavioral/Strategy/DiscountStrategies.cs) | [testes](tests/DesignPatterns.Tests/Behavioral/StrategyTests.cs) |
| Comportamental | **Observer** | Avisar e-mail e estoque quando um pedido é feito, sem que o pedido conheça os dois | [OrderEvents.cs](src/DesignPatterns/Behavioral/Observer/OrderEvents.cs) | [testes](tests/DesignPatterns.Tests/Behavioral/ObserverTests.cs) |
| Comportamental | **Chain of Responsibility** | Validar um pedido em etapas independentes que param no primeiro erro | [OrderValidation.cs](src/DesignPatterns/Behavioral/ChainOfResponsibility/OrderValidation.cs) | [testes](tests/DesignPatterns.Tests/Behavioral/ChainOfResponsibilityTests.cs) |
| Comportamental | **State** | Controlar as transições de status do pedido e bloquear as inválidas | [OrderStates.cs](src/DesignPatterns/Behavioral/State/OrderStates.cs) | [testes](tests/DesignPatterns.Tests/Behavioral/StateTests.cs) |
| Comportamental | **Command** | Desfazer e refazer ações no carrinho | [CartCommands.cs](src/DesignPatterns/Behavioral/Command/CartCommands.cs) | [testes](tests/DesignPatterns.Tests/Behavioral/CommandTests.cs) |
| Comportamental | **Template Method** | Exportar o mesmo relatório de vendas em CSV e em Markdown | [SalesReportExporter.cs](src/DesignPatterns/Behavioral/TemplateMethod/SalesReportExporter.cs) | [testes](tests/DesignPatterns.Tests/Behavioral/TemplateMethodTests.cs) |

## Detalhes de cada padrão

### Factory Method
`PaymentService` define o fluxo (validar valor, calcular taxa, autorizar) e declara `CreateProcessor()`. Cada subclasse decide qual processador criar. Para aceitar um novo meio de pagamento, basta criar uma subclasse, sem tocar no fluxo.

### Builder
`OrderBuilder` tem uma API fluente (`ForCustomer().AddItem().ShipTo().Build()`). Os campos inválidos são rejeitados na hora, e `Build()` só devolve o pedido se ele tiver cliente, itens e endereço. O construtor de `Order` é `internal`, então não dá para criar um pedido incompleto por fora.

### Adapter
`LegacyFreightAdapter` implementa `IShippingCalculator` e converte nos dois sentidos: quilos para gramas e CEP sem hífen na ida, XML para `ShippingQuote` na volta. O resto do sistema não sabe que o serviço legado existe.

### Decorator
`CachedProductRepository` e `LoggingProductRepository` implementam `IProductRepository` e recebem outro `IProductRepository`, então podem ser empilhados em qualquer ordem. O cache usa `TimeProvider`, o que permite testar a expiração sem esperar o tempo passar. É a mesma ideia de pôr Redis na frente de um repositório.

### Facade
`CheckoutFacade.PlaceOrder()` coordena quatro serviços na ordem certa: estoque, cálculo de frete, cobrança, reserva e notificação. Se o pagamento for recusado, o estoque não é tocado.

### Strategy
Cada regra de desconto implementa `IDiscountStrategy`. `PriceCalculator` recebe um dicionário de cupom para estratégia, e as estratégias podem ser compostas: `MinimumPurchaseDiscount` envolve outra estratégia.

### Observer
`OrderPublisher.Subscribe()` devolve um `IDisposable` para cancelar a inscrição, no mesmo modelo do `IObservable<T>` do .NET. Isso evita vazamento de memória por observadores esquecidos.

### Chain of Responsibility
Cada validador herda de `OrderValidator` e chama o próximo só se passar. A ordem da corrente é montada fora dos validadores, e um novo validador entra sem alterar os existentes. É o mesmo desenho do pipeline de middlewares do ASP.NET Core.

### State
Cada estado (`PendingState`, `PaidState`...) só sobrescreve as transições que permite. As demais lançam `InvalidOperationException`. `Order` delega para o estado atual e guarda o histórico.

### Command
`AddItemCommand` e `RemoveItemCommand` sabem executar e desfazer. `RemoveItemCommand` guarda quanto realmente removeu, para que o desfazer não devolva mais do que existia. `CartInvoker` mantém as pilhas de desfazer e refazer.

### Template Method
`SalesReportExporter.Export()` fixa o roteiro (ordenar, cabeçalho, linhas, rodapé) e deixa só a formatação para as subclasses. `IncludeTotal` é um gancho opcional, que o CSV desliga.

## E o Singleton?
Ele ficou de fora de propósito. Em aplicações .NET modernas, a forma recomendada de ter uma única instância é registrar o serviço no contêiner de injeção de dependência com `AddSingleton`. Isso mantém a classe testável e evita estado global.

## Como rodar

Pré-requisito: [.NET SDK 10](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/yagogabrielfso/csharp-design-patterns.git
cd csharp-design-patterns
dotnet test
```

## Estrutura

```
src/DesignPatterns/
├── Creational/      Factory Method, Builder
├── Structural/      Adapter, Decorator, Facade
└── Behavioral/      Strategy, Observer, Chain of Responsibility, State, Command, Template Method
tests/DesignPatterns.Tests/   testes xUnit, na mesma divisão
```

## Referências
- *Design Patterns: Elements of Reusable Object-Oriented Software*, Gamma, Helm, Johnson e Vlissides.
- [Refactoring.Guru: Design Patterns](https://refactoring.guru/design-patterns)
