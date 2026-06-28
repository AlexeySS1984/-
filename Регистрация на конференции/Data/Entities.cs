using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Регистрация_на_конференции.Data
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
        public string Phone { get; set; }
        public string Organization { get; set; }

        public virtual ICollection<Registration> Registrations { get; set; }

        public override string ToString() => FullName;
    }

    [Table("Conferences")]
    public class Conference
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Location { get; set; }
        public string Speaker { get; set; }

        public virtual ICollection<Registration> Registrations { get; set; }

        public override string ToString() => Title;
    }

    [Table("Registrations")]
    public class Registration
    {
        [Key]
        public int Id { get; set; }
        public int ConferenceId { get; set; }
        public int UserId { get; set; }
        public DateTime RegistrationDate { get; set; }

        [ForeignKey("ConferenceId")]
        public virtual Conference Conference { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
