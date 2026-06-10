# DI.Lab — Laboratorio de Dependency Injection en .NET 10

Proyecto de conferencia que demuestra los principales patrones de DI del contenedor de ASP.NET Core.

## Arrancar la API

```bash
cd DI.Lab.Api
dotnet run
```

La URL base aparece en los logs (`http://localhost:5XXX`).

## Ejecutar los tests

```bash
dotnet test
```

---

## Guía de la demo — endpoints y conceptos

| # | Comando | Qué observar | Concepto demostrado |
|---|---------|--------------|---------------------|
| 1 | `curl -X POST http://localhost:5000/orders -H "Content-Type: application/json" -d "{\"email\":\"test@demo.com\",\"total\":99.99}"` | 201 con la orden; logs `[DECORATOR]` interceptando SaveAsync y `[PAYMENT]` cobrando | **Constructor Injection** + **Decorator** + **Repository Pattern** |
| 2 | `curl http://localhost:5000/orders/{id}` | 200 con la orden o 404 | **Abstracción vía interfaz** — el endpoint no sabe si hay un Decorator |
| 3 | `curl http://localhost:5000/lifetimes` *(llamar 3–5 veces)* | Singleton: mismo `instanceId` siempre, `count` acumula. Scoped: mismo ID por request, `count` se reinicia. Transient: IDs distintos en cada campo | **Service Lifetimes**: Singleton vs Scoped vs Transient |
| 4 | `curl -X POST "http://localhost:5000/notify?channel=console"` | Log con prefijo `[CONSOLE]` | **Keyed Services** — resolución por clave de string en runtime |
| 5 | `curl -X POST "http://localhost:5000/notify?channel=sendgrid"` | Log con prefijo `[SENDGRID]` | **Keyed Services** — misma interfaz, otra implementación |
| 6 | `curl http://localhost:5000/decorator-demo` | Logs `[DECORATOR] SaveAsync(...) →`, `[DECORATOR] SaveAsync(...) ← done [Xms]` | **Decorator Pattern** — cross-cutting concern transparente |
| 7 | Iniciar la app con una sección `Email` inválida en `appsettings.json` | La app falla al arrancar con mensaje de validación claro | **Options Pattern** + `ValidateOnStart()` |

---

## Lección clave: Lifetimes

```
GET /lifetimes   ← llamar varias veces
```

```json
{
  "resolución_1": {
    "singleton":  { "instanceId": "AAA", "count": 5 },
    "scoped":     { "instanceId": "BBB", "count": 1 },
    "transient":  { "instanceId": "CCC", "count": 1 }
  },
  "resolución_2": {
    "singleton":  { "instanceId": "AAA", "count": 6 },  // ← mismo ID, count sigue
    "scoped":     { "instanceId": "BBB", "count": 2 },  // ← mismo ID dentro del request
    "transient":  { "instanceId": "DDD", "count": 1 }   // ← ID DISTINTO, nueva instancia
  },
  "conclusiones": {
    "singleton_mismo_id":  true,
    "scoped_mismo_id":     true,
    "transient_mismo_id":  false   // ← siempre false
  }
}
```

---

## Estructura del proyecto

```
DI.Lab.sln
├── DI.Lab.Domain/          # Entidades, interfaces, OrderService
│   ├── Entities/           # Order, Customer, OrderStatus
│   ├── Interfaces/         # IOrderRepository, IEmailService, IPaymentGateway, IRequestCounter
│   └── Services/           # OrderService (Constructor Injection)
├── DI.Lab.Infrastructure/  # Implementaciones concretas
│   ├── Repositories/       # InMemoryOrderRepository
│   ├── Email/              # FakeEmailService ("console"), SendGridFakeEmailService ("sendgrid")
│   ├── Payment/            # FakePaymentGateway (100ms delay)
│   ├── Decorators/         # LoggingOrderRepository (Scrutor Decorator)
│   ├── Counter/            # RequestCounterService + SingletonCounter/ScopedCounter/TransientCounter
│   └── Options/            # EmailOptions, PaymentOptions (con validación)
├── DI.Lab.Api/             # Minimal API .NET 10
│   └── Program.cs          # Registro de servicios + 5 endpoints
└── DI.Lab.Tests/           # xUnit + Moq
    ├── OrderServiceTests.cs
    └── InMemoryOrderRepositoryTests.cs
```

---

## Patrones demostrados

| Patrón | Dónde | Detalle |
|--------|-------|---------|
| Constructor Injection | `OrderService` | Deps declaradas en primary constructor, resueltas por el contenedor |
| Repository Pattern | `IOrderRepository` / `InMemoryOrderRepository` | Abstracción sobre el almacén de datos |
| Decorator Pattern | `LoggingOrderRepository` + Scrutor | Agrega logging sin tocar la implementación original |
| Keyed Services | `FakeEmailService` / `SendGridFakeEmailService` | Misma interfaz, distintas claves (`"console"`, `"sendgrid"`) |
| Service Lifetimes | `SingletonCounter` / `ScopedCounter` / `TransientCounter` | Los tres lifetimes del contenedor, comparados en vivo |
| Options Pattern | `EmailOptions` / `PaymentOptions` | Config tipada con validación en startup via Data Annotations |
| Scope Validation | `ValidateScopes = true` + `ValidateOnBuild = true` | Detecta captive dependencies en tiempo de build, no en producción |
