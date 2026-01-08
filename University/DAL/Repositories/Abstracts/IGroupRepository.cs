using System.Linq.Expressions;
using University.Core.DAL.Repositories.Abstract;
using University.Entities;

namespace University.DAL.Repositories.Abstract
{
    public interface IGroupRepository:IRepository<Group>
    {
        //Task<List<Group>> GetAllGroupAsync(Expression<Func<Group, bool>> filter = null, params string[] incudes);
        //Task<List<Group>> GetAllPaginatedAsync(int page, int size, Expression<Func<Group, bool>> filter = null, params string[] incudes);
        //Task<Group> Get(Expression<Func<Group, bool>> filter, params string[] incudes);
        //Task AddGroupAsync(Group group);
        //void UpdateGroup(Group group);
        //void DeleteGroup(int id);
        //void SaveChangesAsync();
    }
}
