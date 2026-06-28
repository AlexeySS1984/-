using System.Data.Entity;

namespace Сборка_обеда_в_столовой.Data
{
    public partial class CanteenEntities : DbContext
    {
        public CanteenEntities() : base("name=CanteenEntities")
        {
        }

        public virtual DbSet<DishType> DishTypes { get; set; }
        public virtual DbSet<Dish> Dishes { get; set; }
        public virtual DbSet<Combo> Combos { get; set; }
        public virtual DbSet<Seat> Seats { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Combo>()
                .HasMany(c => c.Dishes)
                .WithMany(d => d.Combos)
                .Map(m =>
                {
                    m.ToTable("ComboDishes");
                    m.MapLeftKey("ComboId");
                    m.MapRightKey("DishId");
                });
        }
    }
}
