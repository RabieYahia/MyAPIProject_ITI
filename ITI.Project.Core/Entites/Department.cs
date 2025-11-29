using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectITI.MVC.DAL.Models
{
    public enum Branches
    {
        Cairo, Alex, Fayoum
    } 
    public class Department
    {
        public int DeptId { get; set; }
        public string Name { get; set; }
        public string Manger { get; set; }
        public string? Location { get; set; }
        public Branches? Branches { get; set; } 
        public ICollection<Student>? Students { get; set; } = new HashSet<Student>();
        public ICollection<Instructor>? Instructors { get; set; } = new HashSet<Instructor>();

    }
}
