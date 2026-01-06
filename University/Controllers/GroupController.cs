using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using University.DAL.Repositories.Abstract;
using GroupEntity = University.Entities.Group;
using University.Entities.DTOs.GroupDto;
using Microsoft.Identity.Client;
using University.Entities;
using System.Net;
using University.DAL.Repositories.Concrete.EFCore;
namespace University.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IGroupRepository _groupRepository;

        public GroupController(IMapper mapper, IGroupRepository groupRepository)
        {
            _mapper = mapper;
            _groupRepository = groupRepository;
        }

        [HttpGet]
        public async Task<ActionResult<List<GetGroupDto>>> GetAllGroups(int page = 1, int size = 10)
        {
            var groups = await _groupRepository.GetAllPaginatedAsync(page, size);

            var groupDtos = _mapper.Map<List<GetGroupDto>>(groups);

            return Ok(groupDtos);
        }

        [HttpGet]
        public async Task<ActionResult<GetGroupDto>>GetByIdGroup(int id)
        {
            var group=await _groupRepository.Get(g=>g.Id==id);
            if (group != null)
            {
                return Ok(_mapper.Map<GetGroupDto>(group));
            }
            return BadRequest(new
            {
                status=HttpStatusCode.BadRequest,
                message="Group tapilmadi"
            });
        }
        [HttpPost]
        public async Task<IActionResult> CreateGroup(CreateGroupDto createGroupDto)
        {
            var group = _mapper.Map<Group>(createGroupDto);
            await _groupRepository.AddGroupAsync(group);
            _groupRepository.SaveChangesAsync();
            return Ok();
        }
    
        [HttpPut]
        public async Task<IActionResult> UpdateGroup(int id, UpdateGroupDto updateGroupDto)
        {
            var group = await _groupRepository.Get(g => g.Id == id);
            if (group!= null)
            {
                group.Name = updateGroupDto.Name;
                group.Description = updateGroupDto.Description;
                group.UpdatedAt = DateTime.UtcNow;
                _groupRepository.SaveChangesAsync();
            return Ok();
            }
            return BadRequest(new
            {
                status=HttpStatusCode.BadRequest,
                message="group tapilmadi"
            });
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteGroup(int id)
        {
            var group = await _groupRepository.Get(g=>g.Id==id);
            if (group == null)
            {
                return NotFound();
            }
            _groupRepository.DeleteGroup(group.Id);
            _groupRepository.SaveChangesAsync();
            return NoContent();
        }
    }
}