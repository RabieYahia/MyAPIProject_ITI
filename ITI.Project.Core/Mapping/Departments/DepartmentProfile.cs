using AutoMapper;
using ITI.Project.Core.DTOs.Department;
using ITI.Project.Core.DTOs.Students;
using Microsoft.Extensions.Options;
using ProjectITI.MVC.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Project.Core.Mapping.Departments
{
    public class DepartmentProfile: Profile
    {
        public DepartmentProfile()
        {
             
            CreateMap<Department, DepartmentDto>()
          .ForMember(d => d.Count, Options => Options.MapFrom(S => S.Students.Count))
           .ForMember(d => d.StudentsName, o => o.MapFrom(s => s.Students.Select(st => st.Name)));
            CreateMap<DepartmentDto, Department>(); 


        }
    }
}
