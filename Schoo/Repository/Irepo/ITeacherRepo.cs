using Schoo.Models;

namespace Schoo.Repository.Irepo
{
    public interface ITeacherRepo:IGenericRepo<Teacher>
    {
        Task<Teacher> GetTeacherId(int id);    

    }
}
