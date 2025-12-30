using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Schoo.Dto.Student;
using Schoo.Models;
using Schoo.Repository.Irepo;

namespace Schoo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IGenericRepo<Student> _repo;
        private readonly IGenericRepo<Teacher> _Teacherrepo;
        private readonly IStudentRepo _studentrepo;

        public StudentController(IGenericRepo<Student> repo, IGenericRepo<Teacher> teacherrepo, IStudentRepo studentrepo)
        {
            _repo = repo;
            _Teacherrepo = teacherrepo;
            _studentrepo = studentrepo;
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent(AddStudentDto dto)
        {
            var newStudent = new Student
            {
                Email=dto.Email,
                Name=dto.Name,
                Laptop=new Laptop
                {
                    Model=dto.Laptop.Model
                },
                teachers=new List<Teacher>(),
            };
            var Teachers = await _Teacherrepo.GetAll();
            var newTeachers = Teachers.Where(o => dto.TeacherIds.Contains(o.Id)).ToList();
            foreach(var o in newTeachers)
            {
                newStudent.teachers.Add(o);
            }
            await _studentrepo.Create(newStudent);
            await _studentrepo.Save();
            return Ok("Added");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult>Update(AddStudentDto dto,int id)
        {
            var find=await _studentrepo.GetStudentById(id);
            if (find == null)
            {
                return NotFound();
            }
            find.Name = dto.Name;
            find.Email = dto.Email;
            find.Laptop.Model = dto.Laptop.Model;
            find.teachers.Clear();
            foreach(var newIds in dto.TeacherIds)
            {
               var findId=await _Teacherrepo.GetById(newIds);
                    find.teachers.Add(findId);
            }
            _studentrepo.Update(find);
            await _studentrepo.Save();
            return Ok("Updated");
        }


    }
}
