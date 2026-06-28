using System.Data.Entity;

namespace Практические_задания.Data
{
    /// <summary>
    /// Контекст данных Entity Framework (ADO.NET Entity Data Model).
    /// В Visual Studio: Add → New Item → ADO.NET Entity Data Model → Generate from Database.
    /// </summary>
    public partial class BarbershopEntities : DbContext
    {
        public BarbershopEntities() : base("name=BarbershopEntities")
        {
        }

        public virtual DbSet<Master> Masters { get; set; }
        public virtual DbSet<Hairstyle> Hairstyles { get; set; }
        public virtual DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Appointment>()
                .Property(a => a.AppointmentTime)
                .HasColumnType("time");
        }
    }
}
