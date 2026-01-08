using Microsoft.EntityFrameworkCore;
using University.DAL.EFCore;
using University.DAL.Repositories.Abstract;
using University.DAL.Repositories.Concrete.EFCore;
using University.DAL.UnitOfWork.Abstract;

namespace University.DAL.UnitOfWork.Concrete
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly IGroupRepository _groupRepository;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IGroupRepository GroupRepository => _groupRepository??new EFGroupRepository(_context);

        public async Task SaveChangesAsync()
        {
           await _context.SaveChangesAsync();
        }

      
    }
}
