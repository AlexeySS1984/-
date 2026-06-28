using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Сборка_обеда_в_столовой.Data
{
    [Table("DishTypes")]
    public class DishType
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public virtual ICollection<Dish> Dishes { get; set; }

        public override string ToString() => Name;
    }

    [Table("Dishes")]
    public class Dish
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public int TypeId { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        [ForeignKey("TypeId")]
        public virtual DishType DishType { get; set; }

        public virtual ICollection<Combo> Combos { get; set; }

        public override string ToString() => $"{Name} ({Price:C0})";
    }

    [Table("Combos")]
    public class Combo
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        public virtual ICollection<Dish> Dishes { get; set; }

        public override string ToString() => $"{Name} ({Price:C0})";
    }

    [Table("Seats")]
    public class Seat
    {
        [Key]
        public int Id { get; set; }

        public int SeatNumber { get; set; }

        public bool IsOccupied { get; set; }

        public override string ToString() => $"Место №{SeatNumber}";
    }

    [Table("Orders")]
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public int SeatId { get; set; }

        public string PaymentMethod { get; set; }

        public decimal? CashGiven { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime OrderDate { get; set; }

        [ForeignKey("SeatId")]
        public virtual Seat Seat { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }

    [Table("OrderItems")]
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int? DishId { get; set; }

        public int? ComboId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("DishId")]
        public virtual Dish Dish { get; set; }

        [ForeignKey("ComboId")]
        public virtual Combo Combo { get; set; }
    }
}
