using System.Data.Entity;

namespace Сборка_автомобиля.Data
{
    public partial class CarAssemblyEntities : DbContext
    {
        public CarAssemblyEntities() : base("name=CarAssemblyEntities")
        {
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<CarBody> CarBodies { get; set; }
        public virtual DbSet<Engine> Engines { get; set; }
        public virtual DbSet<Transmission> Transmissions { get; set; }
        public virtual DbSet<Wheel> Wheels { get; set; }
        public virtual DbSet<Interior> Interiors { get; set; }
        public virtual DbSet<CarConfiguration> CarConfigurations { get; set; }
    }
}
