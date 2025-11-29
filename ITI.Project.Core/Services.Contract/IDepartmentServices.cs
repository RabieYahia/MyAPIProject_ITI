using ITI.Project.Core.DTOs.Department;
using ITI.Project.Core.DTOs.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Project.Core.Services.Contract
{
    public interface IDepartmentServices
    {
       
        IEnumerable<DepartmentDto> GetAllDepartment();
        DepartmentDto GetDepartmentById(int id);
        void Add(DepartmentDto department);
        void Update(DepartmentDto department);
        void Delete(int id); 
    }
}
