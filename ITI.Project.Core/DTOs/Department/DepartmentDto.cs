using ITI.Project.Core.DTOs.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Project.Core.DTOs.Department
{
    public class DepartmentDto 
    {
        public string Name { get; set; }
        public string Manger { get; set; }
        public int? Count { get; set; }
        public List<string>? StudentsName { get; set; }
    }
}
