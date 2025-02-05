using Core.DataAccess.EntityFramework;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfSeoDal : EfEntityRepositoryBase<Seo, MerAppDbContext>, ISeoDal
    {
        private readonly MerAppDbContext _context;
        public EfSeoDal(MerAppDbContext context) : base(context)
        {
            _context = context;
        }

    }
}
