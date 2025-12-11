using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _231915boborolMVCCRUDOPERATION.Models
{
    /// <summary>
    /// Student Model - Table: 231915boborolSTUDENT
    /// </summary>
    [Table("231915boborolSTUDENT")]
    public class _231915boborolSTUDENTMODEL
    {
        [Key]
        [Column("STUDENTID")]
        [Display(Name = "Student ID")]
        public int StudentId { get; set; }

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

        [Required(ErrorMessage = "Birthday is required")]
        [Column("BDAY")]
        [DataType(DataType.Date)]
        [Display(Name = "Birthday")]
        public DateTime Birthday { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [Column("GENDER")]
        [StringLength(10)]
        [Display(Name = "Gender")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course is required")]
        [Column("COURSEID")]
        [Display(Name = "Course")]
        public int CourseId { get; set; }

        // Navigation property
        [ForeignKey("CourseId")]
        public virtual _231915boborolCOURSEMODEL? Course { get; set; }

        // Computed property for full name
        [NotMapped]
        public string FullName => $"{LastName}, {FirstName} {(string.IsNullOrEmpty(MiddleName) ? "" : MiddleName[0] + ".")}".Trim();
    }
}
