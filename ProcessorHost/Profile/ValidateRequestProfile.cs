using Gostify.Domain.Model;
using ProcessorHost.Dto;

namespace ProcessorHost.Profile;

public class ValidateRequestProfile : AutoMapper.Profile
{
    public ValidateRequestProfile()
    {
        CreateMap<ValidateRequest, GostifyTask>()
            .ForMember(dest => dest.Payload, opt => opt.MapFrom(src => src.Payload))
            .ForMember(dest => dest.GostType, opt => opt.MapFrom(src => src.GostType))
            .ReverseMap();

        CreateMap<ValidateResponse, GostifyServiceResult>()
            .ForMember(dest => dest.Errors, opt => opt.MapFrom(src => src.Errors))
            .ForMember(dest => dest.ValidPercentage, opt => opt.MapFrom(src => src.ValidPercentage))
            .ForMember(dest => dest.Errors, opt => opt.MapFrom(src => src.Errors))
            .ReverseMap();
    }
}