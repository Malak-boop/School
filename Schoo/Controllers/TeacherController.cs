using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Schoo.Dto.Teacher;
using Schoo.Models;
using Schoo.Repository.Irepo;
using Schoo.Repository.repo;

namespace Schoo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly IGenericRepo<Teacher> _repo;
        private readonly ITeacherRepo _teacherRepo;

        public TeacherController(IGenericRepo<Teacher> repo, ITeacherRepo teacherRepo)
        {
            _repo = repo;
            _teacherRepo = teacherRepo;
        }

        [HttpPost]
        public async Task<IActionResult>AddTeacher(AddTeacherDto dto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var newTeacher = new Teacher
            {
                Email = dto.Email,
                Name = dto.Name,
                SubjectId = dto.SubjectId,
                Phone = dto.Phone

            };
            await _repo.Create(newTeacher);
            await _repo.Save();
            return Ok("Added");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult>GetById(int id)
        {
            var find=await _teacherRepo.GetTeacherId(id);
            var result = new
            {
                 find.Email,
               find.Name,
                find.Phone,
                subject = new
                {
                    find.subject?.Name,
                    find.subject?.Description,
                }
               
            };
            return Ok(result);
        }
    }

}
