using University.DAL.Repositories.Abstract;

namespace University.DAL.UnitOfWork.Abstract
{
    public interface IUnitOfWork
    {
        public IGroupRepository GroupRepository { get; }
        Task SaveChangesAsync();

    }
}
