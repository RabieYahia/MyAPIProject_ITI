using ITI.Project.Core.DTOs.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Project.Core.Services.Contract
{
    public interface IStudentServices
    {
      IEnumerable<StudentDto> GetAllStudent();
      StudentDto GetStudentById(int id); 
       void Add(StudentDto studentDto);
        void Update(StudentDto studentDto);
        void Delete(int id);
        //void Update(StudentDto studentDto);
        //void Delete(StudentDto studentDto);
       

    }
}
