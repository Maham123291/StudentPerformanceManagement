using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace StudentPerformanceManagement.Models
{
    public class Student
    {
        [Key]
        public int StudentID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [Range(1, 100)]
        public int Age { get; set; }

     
        public virtual ICollection<Result> Results { get; set; } = new List<Result>();
    }
}