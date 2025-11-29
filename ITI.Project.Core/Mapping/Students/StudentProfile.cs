using AutoMapper;
using ITI.Project.Core.DTOs.Students;
using Microsoft.Extensions.Options;
using ProjectITI.MVC.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Project.Core.Mapping.Students
{
    public class StudentProfile:Profile
    {
        public StudentProfile()
        {
            CreateMap<Student, StudentDto>()
                .ForMember(d => d.DeptName, Options => Options.MapFrom(s => s.Department.Name))
                .ForMember(d => d.MangerName, Options => Options.MapFrom(s => s.Department.Manger))
                .ForMember(d => d.Skills, Options => Options.MapFrom(src => new List<string>() { "C# Programming", "ASP.NET Core", "SQL Server" }));

            CreateMap<StudentDto, Student>();
                



        }
    }
}
