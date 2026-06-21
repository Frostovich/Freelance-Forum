using forum.Application;
using forum.Application._Repo;
using forum.Application.ApplicationHandlers;
using forum.Application.ApplicationUnitOfWork;
using forum.DomainEntities;
using Microsoft.EntityFrameworkCore;
using Wolverine;
using Wolverine.RabbitMQ;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddControllers();

builder.Services
    .AddEndpointsApiExplorer();

builder.Services
    .AddSwaggerGen();





var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<Dbcontext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.
    AddScoped<IProductRepository,  ProductRepository>();

builder.Services.
    AddScoped<ProductCommandHandler>();

builder.Services
    .AddScoped<ForumRepository>();

builder.Services
    .AddSingleton<OutgoingMessages>();

builder.Services.AddScoped<UnitOfWork>();
builder.Services.AddControllers();
builder.Host.UseWolverine(p =>
{
    
    var rabbitUrl = builder.Configuration.GetValue<string>("RabbitMQ");

    
    p.UseRabbitMq(new Uri(rabbitUrl)).AutoProvision();

    p.PublishMessage<OrderCreatedEvent>()
    .ToRabbitQueue("OrderQueue");
});

var app = builder.Build();

    // 2. Теперь накатываем миграцию на абсолютно чистый сервер


app.MapGet("/", () => "Hello World!");
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.MapControllers();
app.Run();