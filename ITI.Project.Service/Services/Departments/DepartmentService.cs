using AutoMapper;
using ITI.Project.Core;
using ITI.Project.Core.DTOs.Department;
using ITI.Project.Core.DTOs.Students;
using ITI.Project.Core.Services.Contract;
using ProjectITI.MVC.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Project.Service.Services.Departments
{
    public class DepartmentService : IDepartmentServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public DepartmentService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<DepartmentDto> GetAllDepartment()
        {
            return _mapper.Map<IEnumerable<DepartmentDto>>(_unitOfWork.Repository<Department>().GetAll());
        }

        public DepartmentDto GetDepartmentById(int id)
        {
            var department = _unitOfWork.Repository<Department>().Get(id);
          var deptmapped =   _mapper.Map<DepartmentDto>(department);
            return deptmapped;

        }

        public void Add(DepartmentDto departmentDto)
        {
            var department02 = _mapper.Map<Department>(departmentDto);
            _unitOfWork.Repository<Department>().Add(department02);
            _unitOfWork.Complete();

        }

        public void Delete(int id)
        {
            var department = _unitOfWork.Repository<Department>().Get(id);
            if (department != null)
            {
                _unitOfWork.Repository<Department>().Delete(department);
                _unitOfWork.Complete();
            }
        }

        

        public void Update(DepartmentDto departmentDto)
        {
            var departmet = _mapper.Map<Department>(departmentDto);
            _unitOfWork.Repository<Department>().Update(departmet);
            _unitOfWork.Complete();
        }
    }
}
