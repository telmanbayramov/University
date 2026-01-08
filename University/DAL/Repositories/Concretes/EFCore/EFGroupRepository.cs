using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using University.Core.DAL.Repositories.Concrete.EFCore;
using University.DAL.EFCore;
using University.DAL.Repositories.Abstract;
using University.Entities;

namespace University.DAL.Repositories.Concrete.EFCore
{
    public class EFGroupRepository :EFBaseRepository<Group,AppDbContext>,IGroupRepository /*IGroupRepository*/
    {

        public EFGroupRepository(AppDbContext context):base(context) 
        {
        }
    }
}
