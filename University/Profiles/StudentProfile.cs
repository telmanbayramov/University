using AutoMapper;
using University.Entities;
using University.Entities.DTOs.StudentDto;

namespace University.Profiles
{
    public class StudentProfile:Profile
    {
        public StudentProfile()
        {
            CreateMap<Student, GetStudentDto>();
            CreateMap<CreateStudentDto,Student>();
            CreateMap<UpdateStudentDto,Student>();
        }
    }
}
