using CodeTrails.Core.Entities;
using Microsoft.EntityFrameworkCore;
using NLog.Filters;
using System.Linq.Expressions;

namespace Core.DataAccess.EntityFramework
{
    public class EfEntityRepositoryBase<TEntity, TContext> : IEntityRepository<TEntity>
     where TEntity : class, IEntity, new()
     where TContext : DbContext
    {
        private readonly TContext context;

        // Dependency Injection ile DbContext alıyoruz
        public EfEntityRepositoryBase(TContext context1)
        {
            context = context1;
        }
        public void Add(TEntity entity)
        {
            //Entry hazır bir metot olup ilgili nesneyi işaretler ve izler.
            var addedEntity = context.Entry(entity);
            //State işaretli nesnenin durumunu kontrol eder ve eklendi olarak yeni durum bildirildi.
            addedEntity.State = EntityState.Added;
            //Context içerisindeki değişiklikler kaydedildi.
            context.SaveChanges();
        }
        //Tüm nesneler getirileceğinden filtre olmamalı, bu nedenle filter=null
        public List<TEntity> GetAll(Expression<Func<TEntity, bool>> filter = null)
        {
            //filtre olmaması durumunda context içerisindeki tüm nesneleri
            //olması durumunda ise filtreye uygun nesneleri getiren LinQ sorgusu.
            return filter == null
                ? context.Set<TEntity>().ToList()
                : context.Set<TEntity>().Where(filter).ToList();
        }

        public void Delete(TEntity entity)
        {
            var deletedEntity = context.Entry(entity);
            deletedEntity.State = EntityState.Deleted;
            context.SaveChanges();
        }

        public TEntity Get(Expression<Func<TEntity, bool>> filter)
        {
            return context.Set<TEntity>().FirstOrDefault(filter);
        }

        public void Update(TEntity entity)
        {
            var updatedEntity = context.Entry(entity);
            updatedEntity.State = EntityState.Modified;
            context.SaveChanges();
        }
    }
}
