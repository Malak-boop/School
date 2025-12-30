using Microsoft.EntityFrameworkCore;
using Schoo.DataBase;
using Schoo.Models;
using Schoo.Repository.Irepo;

namespace Schoo.Repository.repo
{
    public class TeacherRepo : GenericRepo<Teacher>, ITeacherRepo
    {
        private readonly AppDbContext _context;

        public TeacherRepo(AppDbContext context):base(context) 
        {
            _context = context;
        }

        public async Task<Teacher> GetTeacherId(int id)
        {
            return await _context.Teachers.Include(o => o.subject).FirstOrDefaultAsync(o => o.Id == id);
        }
    }
}
