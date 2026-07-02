using Customers.DataAccessLayer.Protos;
using Orders.DataAccessLayer.External_Services;
using Orders.DataAccessLayer.Interfaces;
using Orders.PresentationLayer.Services;

var builder = WebApplication.CreateBuilder(args);

// === 1. REGISTRAZIONE DEI SERVIZI ===
builder.Services.AddScoped<ICustomerService, OrderService>();
// REGISTRAZIONE OBBLIGATORIA PER gRPC
builder.Services.AddGrpc();
builder.Services.AddGrpcReflection(); // Mettilo qui fuori così eviti l'errore a monte
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Orders.BusinessLogicLayer.Commands.CreateOrderCommand).Assembly));
builder.Services.AddGrpcClient<CustomerGrpc.CustomerGrpcClient>(options =>
{
    options.Address = new Uri("http://localhost:7001"); // Porta HTTPS corretta
});

// Servizi per i Controller REST (se vuoi mantenerli)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// === 2. CONFIGURAZIONE DELLA PIPELINE (MIDDLEWARE) ===

if (app.Environment.IsDevelopment())
{
    // Abilita la Reflection per Postman
    app.MapGrpcReflectionService();

    // Se vuoi riabilitare Swagger in futuro, basta de-commentare qui:
    
    app.UseSwagger();
    app.UseSwaggerUI();
    
}
//app.MapGrpcReflectionService();
app.UseHttpsRedirection();
app.UseAuthorization();

// === 3. MAPPATURA DEGLI ENDPOINT ===

// Mappa il tuo servizio gRPC
app.MapGrpcService<OrderGrpcService>();

// Mappa i controller REST (se presenti)
app.MapControllers();

app.Run();