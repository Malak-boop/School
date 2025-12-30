using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Schoo.Dto.subject;
using Schoo.Models;
using Schoo.Repository.Irepo;

namespace Schoo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly IGenericRepo<Subject> _repo;

        public SubjectController(IGenericRepo<Subject> repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> AddSubject(AddSubjectDto dto)
        {
            var newSubject = new Subject
            {
                Description = dto.Description,
                Name = dto.Name,
            };
            await _repo.Create(newSubject);
            await _repo.Save();
            return Ok("Added");

        }
    }
}
