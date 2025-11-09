using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentPerformanceManagement.Models
{
    public class Result
    {
        [Key]
        public int ResultID { get; set; }

        [Required(ErrorMessage = "Please select a student")]
        public int StudentID { get; set; }

        [Required(ErrorMessage = "Course name is required")]
        [StringLength(100, ErrorMessage = "Course name cannot exceed 100 characters")]
        public string CourseName { get; set; }

        [Required(ErrorMessage = "Marks are required")]
        [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100")]
        public int Marks { get; set; }

        
        [ForeignKey("StudentID")]
        public virtual Student? Student { get; set; }
    }
}