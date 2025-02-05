using System.Linq;
using AutoMapper;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;

namespace CodeTrails.Business.Mapper
{
    public class BlogArticleMapper : Profile
    {
        public BlogArticleMapper()
        {
            CreateMap<BlogArticleResource, BlogArticleTranslation>()
                .ForPath(x => x.BlogArticle.BlogArticleId, x => x.MapFrom(y => y.BlogArticleId))
                .ForPath(x => x.BlogArticle.IsActive, x => x.MapFrom(y => y.IsActive))
                .ForPath(x => x.BlogArticle.ArticlesToCategories, x => x.MapFrom(y => y.ArticlesToCategories.Select(z => new BlogArticleToBlogCategory() { BlogCategoryId = z, BlogArticleId = y.BlogArticleId }).ToList()))
                .ForPath(x => x.BlogArticle.BlogCategoryId, x => x.MapFrom(y => y.BlogCategoryId))
                .ReverseMap();

            CreateMap<Seo, SeoResource>().ReverseMap();
            CreateMap<BlogArticleTranslation, BlogArticleResource>()
                .ForPath(x => x.ArticlesToCategories, y => y.MapFrom(z => z.BlogArticle.ArticlesToCategories.Select(q => q.BlogCategoryId).ToList()))
                .ForPath(x => x.BlogCategoryId, x => x.MapFrom(y => y.BlogArticle.BlogCategoryId))
                .ForPath(x => x.IsActive, x => x.MapFrom(y => y.BlogArticle.IsActive))
                .ForPath(x => x.Seo, x => x.MapFrom(y => y.Seo))
                ;

            CreateMap<BlogArticle, BlogArticleResource>()
                //.ForMember(x => x.Seo, x => x.MapFrom(y => new Core.Models.SharedEntities.Seo()))
                .ForPath(x => x.IsActive, x => x.MapFrom(y => y.IsActive))
                .ForPath(x => x.ArticlesToCategories, y => y.MapFrom(z => z.ArticlesToCategories.Select(q => q.BlogCategoryId).ToList()))
                .ReverseMap();
        }
    }
}
