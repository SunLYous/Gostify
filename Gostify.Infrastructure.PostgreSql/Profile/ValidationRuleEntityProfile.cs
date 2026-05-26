using Gostify.Domain.Model;
using Gostify.Infrastructure.PostgreSql.Entity;

namespace Gostify.Infrastructure.PostgreSql.Profile;

public class ValidationRuleEntityProfile : AutoMapper.Profile
{
    public ValidationRuleEntityProfile()
    {
        CreateMap<ValidationRuleModel, ValidationRuleEntity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(s=> s.Type))
            .ForMember(dest => dest.GostType, opt => opt.MapFrom(s=> s.GostType))
            .ForMember(dest => dest.RulePattern, opt => opt.MapFrom(s=> s.RulePattern))
            .ForMember(dest => dest.ErrorMessage, opt => opt.MapFrom(s=> s.ErrorMessage))
            .ReverseMap();
    }
}