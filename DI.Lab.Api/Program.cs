using DI.Lab.Domain.Entities;
using DI.Lab.Domain.Interfaces;
using DI.Lab.Domain.Services;
using DI.Lab.Infrastructure.Counter;
using DI.Lab.Infrastructure.Decorators;
using DI.Lab.Infrastructure.Email;
using DI.Lab.Infrastructure.Options;
using DI.Lab.Infrastructure.Payment;
using DI.Lab.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Detecta errores de lifetime y dependencias faltantes al arrancar la app (no en runtime)
builder.Host.UseDefaultServiceProvider(o =>
{
    o.ValidateScopes = true;
    o.ValidateOnBuild = true;
});

// ── Lifetimes ─────────────────────────────────────────────────────────────────
// La misma clase base RequestCounterService, tres lifetimes distintos → tres tipos distintos
builder.Services.AddSingleton<SingletonCounter>();   // una instancia para toda la app
builder.Services.AddScoped<ScopedCounter>();         // una instancia por HTTP request
builder.Services.AddTransient<TransientCounter>();   // instancia nueva en cada resolución

// ── Repository con Decorator (Scrutor) ────────────────────────────────────────
// Scrutor reemplaza el registro de IOrderRepository por LoggingOrderRepository(InMemoryOrderRepository)
// El consumidor solo ve IOrderRepository; el Decorator es transparente
builder.Services.AddScoped<IOrderRepository, InMemoryOrderRepository>();
builder.Services.Decorate<IOrderRepository, LoggingOrderRepository>();

// ── Keyed Services ────────────────────────────────────────────────────────────
// Dos implementaciones de IEmailService identificadas por clave de string
builder.Services.AddKeyedSingleton<IEmailService, FakeEmailService>("console");
builder.Services.AddKeyedSingleton<IEmailService, SendGridFakeEmailService>("sendgrid");

// IEmailService sin clave para OrderService (que vive en Domain y no conoce claves)
builder.Services.AddSingleton<IEmailService>(sp =>
    sp.GetRequiredKeyedService<IEmailService>("console"));

// ── Otros servicios ───────────────────────────────────────────────────────────
builder.Services.AddScoped<IPaymentGateway, FakePaymentGateway>();
builder.Services.AddScoped<OrderService>();

// ── Options con validación ────────────────────────────────────────────────────
// ValidateDataAnnotations + ValidateOnStart → si falta config requerida, la app no arranca
builder.Services.AddOptions<EmailOptions>()
    .BindConfiguration("Email")
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payment")
    .ValidateDataAnnotations()
    .ValidateOnStart();

var app = builder.Build();

// ═══════════════════════════════════════════════════════════════════════════════
// POST /orders — Constructor Injection en acción: OrderService recibe sus deps del contenedor
// ═══════════════════════════════════════════════════════════════════════════════
app.MapPost("/orders", async (OrderRequest req, OrderService svc) =>
{
    var order = await svc.ProcessOrderAsync(req.Email, req.Total);
    return Results.Created($"/orders/{order.Id}", order);
});

// ═══════════════════════════════════════════════════════════════════════════════
// GET /orders/{id} — IOrderRepository inyectado ya con el Decorator aplicado
// ═══════════════════════════════════════════════════════════════════════════════
app.MapGet("/orders/{id:guid}", async (Guid id, IOrderRepository repo) =>
{
    var order = await repo.GetByIdAsync(id);
    return order is null ? Results.NotFound() : Results.Ok(order);
});

// ═══════════════════════════════════════════════════════════════════════════════
// GET /lifetimes — ENDPOINT ESTRELLA: resuelve los tres counters DOS veces y compara.
// Llámalo varias veces: Singleton acumula Count, Scoped mismo ID por request,
// Transient IDs distintos siempre.
// ═══════════════════════════════════════════════════════════════════════════════
app.MapGet("/lifetimes", (HttpContext ctx) =>
{
    var sp = ctx.RequestServices; // scope del request actual — evita capturar el root container

    // ── Primera resolución ────────────────────────────────────────────────────
    var s1  = sp.GetRequiredService<SingletonCounter>();
    var sc1 = sp.GetRequiredService<ScopedCounter>();
    var t1  = sp.GetRequiredService<TransientCounter>();
    s1.Increment(); sc1.Increment(); t1.Increment();

    // ── Segunda resolución (mismo scope de request) ───────────────────────────
    var s2  = sp.GetRequiredService<SingletonCounter>();
    var sc2 = sp.GetRequiredService<ScopedCounter>();
    var t2  = sp.GetRequiredService<TransientCounter>();
    s2.Increment(); sc2.Increment(); t2.Increment();

    return Results.Ok(new
    {
        requestId      = Guid.NewGuid(),
        resolución_1 = new
        {
            singleton = new { instanceId = s1.InstanceId,  count = s1.Count  },
            scoped    = new { instanceId = sc1.InstanceId, count = sc1.Count },
            transient = new { instanceId = t1.InstanceId,  count = t1.Count  }
        },
        resolución_2 = new
        {
            singleton = new { instanceId = s2.InstanceId,  count = s2.Count  },
            scoped    = new { instanceId = sc2.InstanceId, count = sc2.Count },
            transient = new { instanceId = t2.InstanceId,  count = t2.Count  }
        },
        conclusiones = new
        {
            singleton_mismo_id  = s1.InstanceId == s2.InstanceId,  // siempre true
            scoped_mismo_id     = sc1.InstanceId == sc2.InstanceId, // true dentro del mismo request
            transient_mismo_id  = t1.InstanceId == t2.InstanceId   // siempre false
        }
    });
});

// ═══════════════════════════════════════════════════════════════════════════════
// POST /notify?channel=console|sendgrid — Keyed Services: elige implementación por clave en runtime
// ═══════════════════════════════════════════════════════════════════════════════
app.MapPost("/notify", async (string channel, HttpContext ctx) =>
{
    var sp = ctx.RequestServices;
    IEmailService emailService;
    try
    {
        emailService = sp.GetRequiredKeyedService<IEmailService>(channel);
    }
    catch (InvalidOperationException)
    {
        return Results.BadRequest(new { error = $"Canal desconocido: '{channel}'. Usa 'console' o 'sendgrid'." });
    }
    await emailService.SendAsync("demo@dilab.dev", "Test Notification",
        $"Notificación enviada por canal: {channel}");
    return Results.Ok(new { channel, sent = true });
});

// ═══════════════════════════════════════════════════════════════════════════════
// GET /decorator-demo — observa en los logs cómo LoggingOrderRepository intercepta cada llamada
// ═══════════════════════════════════════════════════════════════════════════════
app.MapGet("/decorator-demo", async (IOrderRepository repo) =>
{
    var order = new Order
    {
        Id            = Guid.NewGuid(),
        CustomerId    = "demo-customer",
        CustomerEmail = "decorator@demo.com",
        Total         = 99.99m,
        Status        = OrderStatus.Completed,
        CreatedAt     = DateTime.UtcNow
    };
    await repo.SaveAsync(order);
    var retrieved = await repo.GetByIdAsync(order.Id);
    return Results.Ok(new { saved = order, retrieved });
});

app.Run();

// ── Request body DTO ──────────────────────────────────────────────────────────
record OrderRequest(string Email, decimal Total);
