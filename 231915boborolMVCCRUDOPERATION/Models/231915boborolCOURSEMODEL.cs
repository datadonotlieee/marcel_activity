using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _231915boborolMVCCRUDOPERATION.Models
{
    /// <summary>
    /// Course Model - Table: 231915boborolCOURSE
    /// </summary>
    [Table("231915boborolCOURSE")]
    public class _231915boborolCOURSEMODEL
    {
        [Key]
        [Column("COURSEID")]
        [Display(Name = "Course ID")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Course description is required")]
        [Column("DESCRIPTION")]
        [StringLength(255)]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        // Navigation property
        public virtual ICollection<_231915boborolSTUDENTMODEL>? Students { get; set; }

        // Computed property for student count
        [NotMapped]
        public int StudentCount => Students?.Count ?? 0;
    }
}
