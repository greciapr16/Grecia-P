namespace diagrama3.Models
{
    using Microsoft.Ajax.Utilities;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    using System.Drawing;
    using System.Web.UI.WebControls;

    public partial class User
    {
        public User()
        {
            this.Role = "Practicante";
        }
        public User(string Name, string Email, string Password, string Role)
        {
            this.Name = Name;
            this.Email = Email;
            this.Password = Password;
            this.Role = Role == "" || Role == null ? "Practicante" : Role;
        }

        [Key]
        public int Id_user { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [StringLength(10)]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; }
    }
}