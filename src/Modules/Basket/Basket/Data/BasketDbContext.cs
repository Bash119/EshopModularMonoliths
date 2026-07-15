




namespace Basket.Data;

public class BasketDbContext:DbContext
{
    public BasketDbContext(DbContextOptions<BasketDbContext> options) : base(options)
    {
    }
    public DbSet<ShoppingCart> ShoppingCarts => Set<ShoppingCart>();
    public DbSet<ShoppingCartItem> ShoppingCartItems => Set<ShoppingCartItem>();
     protected override void OnModelCreating(ModelBuilder builder)
    {
       
        builder.HasDefaultSchema("basket");
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(builder);
        //modelBuilder.Entity<ShoppingCart>(entity =>
        //{
        //    entity.HasKey(e => e.Id);
        //    entity.Property(e => e.UserName).IsRequired();
        //    entity.HasMany(e => e.Items)
        //        .WithOne()
        //        .HasForeignKey(i => i.ShoppingCartId)
        //        .OnDelete(DeleteBehavior.Cascade);
        //});
        //modelBuilder.Entity<ShoppingCartItem>(entity =>
        //{
        //    entity.HasKey(e => e.Id);
        //    entity.Property(e => e.ProductId).IsRequired();
        //    entity.Property(e => e.Quantity).IsRequired();
        //    entity.Property(e => e.Color).IsRequired();
        //    entity.Property(e => e.Price).IsRequired();
        //    entity.Property(e => e.ProductName).IsRequired();
        //});
    }
}
