using System.Data.Entity;

namespace WebApi01.Models
{
    public class GadgetHubEntities : DbContext
    {
        public GadgetHubEntities() : base("name=GadgetHubEntities") { }

        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Distributor> Distributors { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderFulfillment> OrderFulfillments { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Quotation> Quotations { get; set; }
        public virtual DbSet<User> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
