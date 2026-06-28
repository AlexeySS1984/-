using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Оценка_отелей.Data
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
    }

    [Table("Hotels")]
    public class Hotel
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }

        public override string ToString() => $"{Name} ({City})";
    }

    [Table("Reviews")]
    public class Review
    {
        [Key]
        public int Id { get; set; }
        public int HotelId { get; set; }
        public int UserId { get; set; }
        public int CleanlinessRating { get; set; }
        public int ServiceRating { get; set; }
        public int ComfortRating { get; set; }
        public int LocationRating { get; set; }
        public string Comment { get; set; }
        public DateTime ReviewDate { get; set; }

        [ForeignKey("HotelId")]
        public virtual Hotel Hotel { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
