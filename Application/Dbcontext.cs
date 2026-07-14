
using forum.Application.Outbox.OutboxTable;

namespace forum.Application;
using Microsoft.EntityFrameworkCore;
using DomainEntities.Aggregate.Topic;
using DomainEntities.Aggregate.Order;
using DomainEntities;
using DomainEntities.Aggregate.Order.OrderValueObjects;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DomainEntities.Aggregate.Product;
 
public class Dbcontext : DbContext
{
    public Dbcontext(DbContextOptions<Dbcontext> options) : base(options)
    {
    }
 
    public DbSet<OutboxMessage> OutboxMessages { get; set; }
    DbSet<User> User { get; set; }
    DbSet<Topic> Topics { get; set; }
    DbSet<Messages> Messages { get; set; }
    public DbSet<Order> Orders { get; set; }
    private DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Product> Products { get; set; }
 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Dbcontext).Assembly);
 
        modelBuilder.Entity<User>()
            .HasKey(u => u.Id);
 
        modelBuilder.Entity<Messages>()
            .HasKey(m => m.MessageId);
 
        modelBuilder.Entity<Topic>()
            .HasKey(t => t.Topicid);
 
        modelBuilder.Entity<User>()
            .HasMany(u => u.Topics)
            .WithOne(t => t.user)
            .HasForeignKey(u => u.UserID)
            .OnDelete(DeleteBehavior.Cascade);
 
        modelBuilder.Entity<User>()
            .HasMany(u => u.Messages)
            .WithOne(m => m.User)
            .HasForeignKey(u => u.UserId)
            .OnDelete(DeleteBehavior.Cascade);
 
        modelBuilder.Entity<Topic>()
            .HasMany(t => t.MessagesOfTopics)
            .WithOne(m => m.Topic)
            .HasForeignKey(u => u.UserId)
            .OnDelete(DeleteBehavior.Cascade);
 
        modelBuilder.Entity<OutboxMessage>()
            .HasKey(o => o.MessageId)
            .HasName("OutboxMessage");
 
        // Конвертация value-объектов юзера
        modelBuilder.Entity<User>(builder =>
        {
            builder.Property(u => u.Email)
                .HasConversion(
                    email => email.Value,
                    str => Email.Create(str))
                .HasColumnName("Email");

            builder.Property(u => u.Password)
                .HasConversion(
                    password => password.UserPassword,
                    str => Password.Create(str))
                .HasColumnName("Password-value")
                .HasColumnName("PasswordHash");

        });
    }
 
    public class OrderConfigure : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            // ВНИМАНИЕ: было "HasKey(o => o.CustomerId)" — CustomerId назначался
            // первичным ключом заказа, хотя это FK к пользователю. PK заказа — Id.
            builder.HasKey(o => o.Id);
 
            builder.Metadata.FindNavigation(nameof(Order.OrderItems))
                ?.SetPropertyAccessMode(PropertyAccessMode.Field);
 
            builder.Navigation(o => o.OrderItems)
                .HasField("_orderItems");
            builder.HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
 
    public class ConfigureOrderItem : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems");
            builder.HasKey(o => o.Id);
            // builder.HasOne(o => o.Products)
            //     .WithMany()
            //     .HasForeignKey(o => o.FK_id)
            //     .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(nameof(OrderItem.ProductId))
                .HasDatabaseName("IX_OrderItems_ProductId");
        }
    }
}