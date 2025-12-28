using Auth.Application.Features.Auth.Commands.RegisterUser;
using Auth.Domain.Entities;
using AutoMapper;

namespace Auth.Application.Mapper
{
    public class AuthMappingProfile : Profile
    {
        public AuthMappingProfile()
        {
            CreateMap<RegisterUserCommand, User>()
            .ForMember(dest => dest.UserId, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordSalt, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.RefreshTokens, opt => opt.Ignore());
        }
    }
}
