using Microsoft.EntityFrameworkCore;
using Schoo.DataBase;
using Schoo.Models;
using Schoo.Repository.Irepo;

namespace Schoo.Repository.repo
{
    public class StudentRepo : GenericRepo<Student>, IStudentRepo
    {
        private readonly AppDbContext _context;

        public StudentRepo(AppDbContext context):base(context) 
        {
            _context = context;
        }
        public async Task<Student> GetStudentById(int id)
        {
            return await _context.Students.Include(o => o.Laptop).Include(o => o.teachers).FirstOrDefaultAsync(o => o.Id == id);
        }
    }
}
