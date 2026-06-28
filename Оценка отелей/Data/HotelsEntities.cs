using System.Data.Entity;

namespace Оценка_отелей.Data
{
    public partial class HotelsEntities : DbContext
    {
        public HotelsEntities() : base("name=HotelsEntities")
        {
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Hotel> Hotels { get; set; }
        public virtual DbSet<Review> Reviews { get; set; }
    }
}
