using Schoo.Models;

namespace Schoo.Repository.Irepo
{
    public interface IStudentRepo:IGenericRepo<Student>
    {
        Task<Student> GetStudentById(int id);
    }
}
