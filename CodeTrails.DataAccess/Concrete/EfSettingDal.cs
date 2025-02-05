using Core.DataAccess.EntityFramework;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using System.Linq;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfSettingDal : EfEntityRepositoryBase<Settings, MerAppDbContext>, ISettingDal
    {
        private readonly MerAppDbContext _context;
        public EfSettingDal(MerAppDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
