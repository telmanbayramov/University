using AutoMapper;
using University.Entities;
using University.Entities.DTOs.GroupDto;

namespace University.Profiles
{
    public class GroupProfile:Profile
    {
        public GroupProfile()
        {
            CreateMap<Group, GetGroupDto>();
            CreateMap<CreateGroupDto,Group>();
            CreateMap<UpdateGroupDto,Group>();
        }
    }
}
