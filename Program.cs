using FluentValidation;
using forum.Application;
using forum.Application._Repo;
using forum.Application.ApplicationHandlers;
using forum.Application.ApplicationUnitOfWork;
using forum.DomainEntities;
using forum.DomainEntities.IRepositories.Order;
using forum.DomainEntities.IRepositories.Product;
using forum.DomainEntities.IRepositories.User;
using forum.Presentation;
using forum.Presentation.DTO_s;
using forum.Presentation.DTO_s.Order;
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
    AddScoped<IOrderCreateRepository, OrderCreateRepository>();

builder.Services.
    AddScoped<IUserRepository, UserRepository>();        // ← было пропущено, без этого упадёт с такой же ошибкой про IUserRepository

builder.Services.
    AddScoped<OrderCommandHandler>();

builder.Services.
    AddScoped<IValidator<OrderDto>, OrderDtoValidator>();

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

    
    p.UseRabbitMq(new Uri(rabbitUrl)).AutoProvision(); // - автотип, строка подключения. 

        //-- очередь на публикацию в OrderQueue типа заказа при инициализации через вызов handler в моем будущем orderAPI
    p.PublishMessage<OrderCreatedEvent>()
    .ToRabbitQueue("OrderQueue");
    
    p.PublishMessage<CreatedProductEvent>()
        .ToRabbitQueue("Product-Queue");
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