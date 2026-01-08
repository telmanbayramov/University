using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using University.DAL.Repositories.Abstract;
using GroupEntity = University.Entities.Group;
using University.Entities.DTOs.GroupDto;
using Microsoft.Identity.Client;
using University.Entities;
using System.Net;
using University.DAL.Repositories.Concrete.EFCore;
using University.DAL.UnitOfWork.Abstract;
namespace University.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public GroupController(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork=unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<List<GetGroupDto>>> GetAllGroups(int page = 1, int size = 10)
        {
            var groups = await _unitOfWork.GroupRepository.GetAllPaginatedAsync(page, size);

            var groupDtos = _mapper.Map<List<GetGroupDto>>(groups);

            return Ok(groupDtos);
        }

        [HttpGet]
        public async Task<ActionResult<GetGroupDto>>GetByIdGroup(int id)
        {
            var group=await _unitOfWork.GroupRepository.Get(g=>g.Id==id);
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
            await _unitOfWork.GroupRepository.AddAsync(group);
            _unitOfWork.SaveChangesAsync();
            return Ok();
        }
    
        [HttpPut]
        public async Task<IActionResult> UpdateGroup(int id, UpdateGroupDto updateGroupDto)
        {
            var group = await _unitOfWork.GroupRepository.Get(g => g.Id == id);
            if (group!= null)
            {
                group.Name = updateGroupDto.Name;
                group.Description = updateGroupDto.Description;
                group.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.SaveChangesAsync();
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
            var group = await _unitOfWork.GroupRepository.Get(g=>g.Id==id);
            if (group == null)
            {
                return NotFound();
            }
            _unitOfWork.GroupRepository.Delete(group.Id);
            _unitOfWork.SaveChangesAsync();
            return NoContent();
        }
    }
}