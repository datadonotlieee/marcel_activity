using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _231915boborolMVCCRUDOPERATION.Models
{
    /// <summary>
    /// User Model - Table: 231915boborolUSER
    /// </summary>
    [Table("231915boborolUSER")]
    public class _231915boborolUSERMODEL
    {
        [Key]
        [Column("USERID")]
        [Display(Name = "User ID")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [Column("FNAME")]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [Column("LNAME")]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Column("MNAME")]
        [StringLength(100)]
        [Display(Name = "Middle Name")]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [Column("PASSWORD")]
        [StringLength(255)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        // Computed property for full name
        [NotMapped]
        public string FullName => $"{FirstName} {MiddleName} {LastName}".Trim();
    }
}
