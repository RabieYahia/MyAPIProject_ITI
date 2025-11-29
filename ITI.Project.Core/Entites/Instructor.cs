using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectITI.MVC.DAL.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public string? Image { get; set; }
        public DateTime HiringDate { get; set; }
        public string Address { get; set; }

        public int? DeptId { get; set; }
        public Department Department { get; set; }

        public ICollection<InstructorCourse> InstructorCourses { get; set; } = new HashSet<InstructorCourse>();


    }
}
