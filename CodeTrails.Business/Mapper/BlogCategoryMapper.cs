using AutoMapper;
using CodeTrails.Entities.Models;
using CodeTrails.Entities;

namespace CodeTrails.Business.Mapper
{
    public class BlogCategoryMapper : Profile
    {
        public BlogCategoryMapper()
        {
            CreateMap<BlogCategoryResource, BlogCategoryTranslation>()
                .ForPath(x => x.BlogCategory.BlogCategoryId, x => x.MapFrom(y => y.BlogCategoryId))
                .ForPath(x => x.BlogCategory.IsActive, x => x.MapFrom(y => y.IsActive))
                .ForPath(x => x.BlogCategory.MainBlogCategoryId, x => x.MapFrom(y => y.MainBlogCategoryId))
                .ForPath(x => x.Seo, x => x.MapFrom(y => y.Seo));

            CreateMap<BlogCategoryTranslation, BlogCategoryResource>()
                .ForMember(x => x.IsActive, x => x.MapFrom(y => y.BlogCategory.IsActive))
                .ForMember(x => x.BlogCategoryId, x => x.MapFrom(y => y.BlogCategory.BlogCategoryId))
                .ForMember(x => x.MainBlogCategoryId, x => x.MapFrom(y => y.BlogCategory.MainBlogCategoryId))
                .ForMember(x => x.Seo, x => x.MapFrom(y => y.Seo));

            CreateMap<BlogCategory, BlogCategoryResource>()
                .ForMember(x => x.Seo, x => x.MapFrom(y => new Seo()));
            CreateMap<BlogCategoryResource, BlogCategory>();
        }
    }
}
