using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Практические_задания.Data
{
    [Table("Masters")]
    public class Master
    {
        [Key]
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Specialization { get; set; }

        public override string ToString() => FullName;
    }

    [Table("Hairstyles")]
    public class Hairstyle
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
    }

    [Table("Appointments")]
    public class Appointment
    {
        [Key]
        public int Id { get; set; }
        public int MasterId { get; set; }
        public int? HairstyleId { get; set; }
        public string ClientName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }

        [ForeignKey("MasterId")]
        public virtual Master Master { get; set; }

        [ForeignKey("HairstyleId")]
        public virtual Hairstyle Hairstyle { get; set; }
    }
}
