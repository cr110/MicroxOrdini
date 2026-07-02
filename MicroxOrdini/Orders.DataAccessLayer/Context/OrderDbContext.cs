using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orders.DataAccessLayer.Configurations;
using Orders.DataAccessLayer.Entities;

namespace Orders.DataAccessLayer.Context
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relazione 1:N tra Order e OrderItem
            modelBuilder.Entity<Order>()
                .HasMany(o => o.Items)
                .WithOne()
                .HasForeignKey(oi => oi.OrderId);

            // Applichiamo le configurazioni dai file separati
            var orderConfig = new OrderConfiguration();

            modelBuilder.ApplyConfiguration<Order>(orderConfig);
            modelBuilder.ApplyConfiguration<OrderItem>(orderConfig);
        }
    }
}
