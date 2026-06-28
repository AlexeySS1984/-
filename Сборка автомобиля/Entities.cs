using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Сборка_автомобиля.Data
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Login { get; set; }

        [Required, MaxLength(100)]
        public string Password { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }
    }

    [Table("CarBodies")]
    public class CarBody
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, MaxLength(50)]
        public string BodyType { get; set; }

        public override string ToString() => $"{Name} ({BodyType})";
    }

    [Table("Engines")]
    public class Engine
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public int Power { get; set; }

        public int CarBodyId { get; set; }

        [ForeignKey("CarBodyId")]
        public virtual CarBody CarBody { get; set; }

        public override string ToString() => $"{Name} — {Power} л.с.";
    }

    [Table("Transmissions")]
    public class Transmission
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, MaxLength(50)]
        public string Type { get; set; }

        public int CarBodyId { get; set; }

        [ForeignKey("CarBodyId")]
        public virtual CarBody CarBody { get; set; }

        public override string ToString() => $"{Name} ({Type})";
    }

    [Table("Wheels")]
    public class Wheel
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public int Size { get; set; }

        public int CarBodyId { get; set; }

        [ForeignKey("CarBodyId")]
        public virtual CarBody CarBody { get; set; }

        public override string ToString() => $"{Name} — R{Size}";
    }

    [Table("Interiors")]
    public class Interior
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, MaxLength(50)]
        public string Material { get; set; }

        public int CarBodyId { get; set; }

        [ForeignKey("CarBodyId")]
        public virtual CarBody CarBody { get; set; }

        public override string ToString() => $"{Name} ({Material})";
    }

    [Table("CarConfigurations")]
    public class CarConfiguration
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public int BodyId { get; set; }

        public int EngineId { get; set; }

        public int TransmissionId { get; set; }

        public int WheelId { get; set; }

        public int InteriorId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool IsPublic { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("BodyId")]
        public virtual CarBody CarBody { get; set; }

        [ForeignKey("EngineId")]
        public virtual Engine Engine { get; set; }

        [ForeignKey("TransmissionId")]
        public virtual Transmission Transmission { get; set; }

        [ForeignKey("WheelId")]
        public virtual Wheel Wheel { get; set; }

        [ForeignKey("InteriorId")]
        public virtual Interior Interior { get; set; }
    }
}
