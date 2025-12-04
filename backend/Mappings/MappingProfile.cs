using AutoMapper;
using Backend.Models.DTOs.Article.Responses;
using Backend.Models.DTOs.Category.Responses;
using Backend.Models.DTOs.User.Responses;
using Backend.Repository.Entities;

namespace Backend.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Article -> ArticleResponse (完整信息，包含内容)
        CreateMap<Article, ArticleResponse>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null))
            .ForMember(dest => dest.AuthorUuid, opt => opt.MapFrom(src => src.User != null ? src.User.Uuid : null))
            .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.User != null ? src.User.NickName : null));

        // Article -> ArticleListItemResponse (列表信息，不包含内容)
        CreateMap<Article, ArticleListItemResponse>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null))
            .ForMember(dest => dest.AuthorUuid, opt => opt.MapFrom(src => src.User != null ? src.User.Uuid : null))
            .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.User != null ? src.User.NickName : null));

        // Article -> AdminArticleListItemResponse (管理员列表信息，包含内容摘要)
        CreateMap<Article, AdminArticleListItemResponse>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null))
            .ForMember(dest => dest.AuthorUuid, opt => opt.MapFrom(src => src.User != null ? src.User.Uuid : null))
            .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.User != null ? src.User.NickName : null))
            .ForMember(dest => dest.Content, opt => opt.MapFrom(src => 
                src.Content.Length > 50 ? src.Content.Substring(0, 50) : src.Content));

        // Category -> CategoryResponse
        CreateMap<Category, CategoryResponse>()
            .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.Parent != null ? src.Parent.Name : null));

        // User -> UserResponse
        CreateMap<User, UserResponse>();
    }
}
