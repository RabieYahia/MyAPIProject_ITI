using AutoMapper;
using ITI.Project.Core;
using ITI.Project.Core.DTOs.Students;
using ITI.Project.Core.Services.Contract;
using ProjectITI.MVC.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Project.Service.Services.Students
{
    public class StudentService : IStudentServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public StudentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper; 
        }

        public void Add(StudentDto studentDto)
        {
            var student = _mapper.Map<Student>(studentDto);
            _unitOfWork.Repository<Student>().Add(student);
            _unitOfWork.Complete();
        }

        public void Delete(int id)
        {
            var student = _unitOfWork.Repository<Student>().Get(id);
            if(student != null)
            {
                _unitOfWork.Repository<Student>().Delete(student);
                _unitOfWork.Complete();
            }
        }

        public IEnumerable<StudentDto> GetAllStudent()
        {
            return _mapper.Map<IEnumerable<StudentDto>>(_unitOfWork.Repository<Student>().GetAll());

            //var student = _unitOfWork.Repository<Student>().GetAll();
            //var mappedStudent = _mapper.Map<IEnumerable<StudentDto>(student);
            //return mappedStudent;
        }

        public StudentDto GetStudentById(int id)
        {
           var student= _unitOfWork.Repository<Student>().Get(id);
            var mappedstudent = _mapper.Map<StudentDto>(student);
            return mappedstudent;
        }

        public void Update(StudentDto studentDto)
        {
            var student = _mapper.Map<Student>(studentDto);
            _unitOfWork.Repository<Student>().Update(student);
            _unitOfWork.Complete();

        }
    }
}
