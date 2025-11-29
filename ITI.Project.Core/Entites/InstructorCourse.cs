using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectITI.MVC.DAL.Models
{
    public class InstructorCourse
    {
        public int CourseId { get; set; }
        public Course Course { get; set; }

        public int? InstructorId { get; set; }
        public Instructor Instructor { get; set; }

        public decimal RateHour { get; set; }
    } 
}
