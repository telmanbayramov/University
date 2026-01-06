using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using University.DAL.EFCore;
using University.DAL.Repositories.Abstract;
using University.Entities;

namespace University.DAL.Repositories.Concrete.EFCore
{
    public class EFGroupRepository : IGroupRepository
    {
        private readonly AppDbContext _context;

        public EFGroupRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddGroupAsync(Entities.Group group)
        {
            await _context.Groups.AddAsync(group);
        }

        public void DeleteGroup(int id)
        {
            var group = _context.Groups.FirstOrDefault(g => g.Id == id);
            if (group != null)
            {
                _context.Groups.Remove(group);
            }
        }
        public Task<Entities.Group> Get(Expression<Func<Group, bool>> filter, params string[] incudes)
        {
            IQueryable<Group> query = GetQuery(incudes);
            return query.Where(filter).FirstOrDefaultAsync(filter);
        }

        public Task<List<Group>> GetAllGroupAsync(Expression<Func<Group, bool>> filter = null, params string[] incudes)
        {
            IQueryable<Group> query = GetQuery(incudes);
            return filter == null ? query.ToListAsync() : query.Where(filter).ToListAsync();
        }

        public Task<List<Group>> GetAllPaginatedAsync(int page, int size, Expression<Func<Group, bool>> filter = null, params string[] incudes)
        {
            IQueryable<Group> query = GetQuery(incudes);
            return filter == null
                   ? query.Skip((page - 1) * size).Take(size).ToListAsync()
                   : query.Where(filter).Skip((page - 1) * size).Take(size).ToListAsync();
        }

        public void SaveChangesAsync()
        {
            _context.SaveChangesAsync();
        }

        public void UpdateGroup(Entities.Group group)
        {
            _context.Groups.Update(group);

        }
     

        private IQueryable<Group> GetQuery(string[] incudes)
        {
            IQueryable<Group> query = _context.Groups;
            foreach (var include in incudes)
            {
                query = query.Include(include);
            }
            return query;
        }

       
    }
}
