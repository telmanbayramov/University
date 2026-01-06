using AutoMapper;
using University.Entities.Auth;
using University.Entities.DTOs.Auth;

namespace University.Profiles
{
    public class AuthProfile:Profile
    {
        public AuthProfile()
        {
            CreateMap<RegisterDto, AppUser<Guid>>();
        }
    }
}
