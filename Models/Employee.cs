using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplication1.Validation;

namespace WebApplication1.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [StringLength(20)] // var
        [MaxLength(20)]
        [MinLength(3)]
        [Required]
        //[Unique]
        public string Name { get; set; }
        //[RegularExpression("(+201|01|00201)[0125][0-9]{8}")]
        //public string Phone { get; set; }

        [Range(8000, 20000)]
        [Required]
        public int Salary { get; set; }
        [Range(18,32)]
        [Required]
        public int Age { get; set; }
        [ForeignKey("Demartment")]
        [Required]
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}
