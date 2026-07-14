using FluentValidation;
using forum.Application;
using forum.Application._Repo;
using forum.Application.ApplicationHandlers;
using forum.Application.ApplicationUnitOfWork;
using forum.Application.InfrastructureContracts;
using forum.Application.Outbox.OutboxCreator;
using forum.DomainEntities;
using forum.DomainEntities.IRepositories.Order;
using forum.DomainEntities.IRepositories.Product;
using forum.DomainEntities.IRepositories.User;
using forum.Presentation;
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
builder.Services.AddScoped<UnitOfWork>();
builder.Services.AddScoped<CreateOutbox>();

builder.Services.AddScoped<RegisterUserHandler>();

builder.Services.
    AddScoped<IOrderCreateRepository, OrderCreateRepository>();

builder.Services.
    AddScoped<IUserRepository, UserRepository>();        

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


builder.Services.AddControllers();

    //var rabbitUrl = builder.Configuration.GetValue<string>("RabbitMQ");


    //p.UseRabbitMq(new Uri(rabbitUrl)).AutoProvision(); // - автотип, строка подключения. 

    builder.Host.UseWolverine(p =>
    {
        

        var rabbitUrl = builder.Configuration.GetValue<string>("RabbitMQ");

        var rabbitMq = p.UseRabbitMq(new Uri(rabbitUrl)).AutoProvision();
        rabbitMq.AutoPurgeOnStartup(); 


        rabbitMq.DeclareExchange("OrderExchange", exchange => { exchange.ExchangeType = ExchangeType.Topic; });

        rabbitMq.BindExchange("OrdersExchange").ToQueue("ordersQueue", "ordersTopic");

        rabbitMq.DeclareExchange("usersExchange", exchange => { exchange.ExchangeType = ExchangeType.Topic; });
        rabbitMq.BindExchange("usersExchange").ToQueue("usersQueue", "usersTopic");


        p.PublishMessage<OrderCreatedEvent>()
            .ToRabbitExchange("ordersExchange")
            .CustomizeOutgoing(po => po.TopicName = "ordersTopic");

        p.PublishMessage<IntegrationUserContract>()
            .ToRabbitExchange("usersExchange")
            .CustomizeOutgoing(usa => usa.TopicName = "usersTopic");
    });


var app = builder.Build();
app.MapGet("/", () => "Welcome to test are!!!! Nice to see you, dev");
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.MapControllers();
app.Run();