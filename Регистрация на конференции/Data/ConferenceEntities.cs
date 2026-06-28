using System.Data.Entity;

namespace Регистрация_на_конференции.Data
{
    public partial class ConferenceEntities : DbContext
    {
        public ConferenceEntities() : base("name=ConferenceEntities")
        {
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Conference> Conferences { get; set; }
        public virtual DbSet<Registration> Registrations { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Conference>()
                .Property(c => c.StartDate)
                .HasColumnType("date");

            modelBuilder.Entity<Conference>()
                .Property(c => c.EndDate)
                .HasColumnType("date");
        }
    }
}
