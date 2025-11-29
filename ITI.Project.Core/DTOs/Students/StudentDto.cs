using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Project.Core.DTOs.Students
{
    public class StudentDto
    {
        public int SSN { get; set; } 
        public string Name { get; set; }
        public string Address { get; set; }
        public string DeptName { get; set; }
        public string MangerName { get; set; }
        public List<string> Skills { get; set; } 
        public int Age { get; set; }  
    }
}
