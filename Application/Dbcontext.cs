namespace forum.Application;
using Microsoft.EntityFrameworkCore;
using forum.DomainEntities;
using forum.DomainEntities.Aggregate.Order;
using forum.DomainEntities.Aggregate.Order.OrderValueObjects;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using forum.DomainEntities.Aggregate.Product;
public  class Dbcontext : DbContext
{
    
    public Dbcontext(DbContextOptions<Dbcontext> options) : base(options)
    {}
    DbSet<OutboxMessage> OutboxMessages { get; set; }
    DbSet<User> User { get; set; }
    DbSet<Topic> Topics { get; set; }
    DbSet<Messages> Messages { get; set; } 
    public DbSet<Order> Orders { get; set; }
    private DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Product> Products { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Relations between entities for our project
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
            .OnDelete(DeleteBehavior.Cascade); //= ok
        
        modelBuilder.Entity<User>()
            .HasMany(u => u.Messages)
            .WithOne(m => m.User)
            .HasForeignKey(u=>u.UserId)
            .OnDelete(DeleteBehavior.Cascade); //= ok 
        
        modelBuilder.Entity<Topic>()
            .HasMany(t => t.MessagesOfTopics)
            .WithOne(m => m.Topic)
            .HasForeignKey(u=>u.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<OutboxMessage>()
            .HasKey(o => o.MessageId)
            .HasName("OutboxMessage");
        
        


        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Dbcontext).Assembly);
    }
    
}

public class OrderConfigure : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.CustomerId);
        builder.Property(o => o.CustomerId).ValueGeneratedOnAdd();
        builder.Metadata.FindNavigation(nameof(Order.OrderItems)).SetPropertyAccessMode(PropertyAccessMode.Field);
        builder.Metadata.FindNavigation(nameof(Order.User)).SetPropertyAccessMode(PropertyAccessMode.Field);
        
        builder.HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(u=>u.OrderIds)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(o => o.OrderItems)
            .HasField("_orderItems");
        //builder.HasMany(o => o.OrderItems)
            //.WithOne(u=>u.order)
            
            //.HasForeignKey(u=>u.ProductIdFK)
            //.OnDelete(DeleteBehavior.Cascade);
    }
    
}
public class ConfigureOrderItem : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        // Имя таблицы в слоновой бд
        builder.ToTable("OrderItems");


        builder.HasKey(o => o.Id);


        builder.HasOne(o => o.Products)
            .WithMany() 
            .HasForeignKey(o => o.OrderId) 
            .OnDelete(DeleteBehavior.Restrict); 
        
        builder.HasIndex("OrderId", nameof(OrderItem.ProductId))
            .HasDatabaseName("IX_OrderItems_OrderId_ProductId");
    }
}