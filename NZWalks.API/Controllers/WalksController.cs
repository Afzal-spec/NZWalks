using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IWalkRepository walkRepository;

        public WalksController(IMapper mapper, IWalkRepository walkRepository)
        {
            this.mapper = mapper;
            this.walkRepository = walkRepository;
        }
        //create walk
        //post: /api/walks
        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] AddWalkRequestDto addWalkRequestDto)
        {
            var walkDomainModal = mapper.Map<Walk>(addWalkRequestDto);
            await walkRepository.CreateAsync(walkDomainModal);
            return Ok(mapper.Map<WalkDto>(walkDomainModal));           
        }

        //get walks
        [HttpGet]

        public async Task<IActionResult> GetAll([FromQuery] string? filterOn, [FromQuery] string? filterQuery,
            [FromQuery] string? sortBy, [FromQuery] bool? isAscending, 
            [FromQuery] int pageNumber=1, [FromQuery] int pageSize=1000)
        {
            var walksDomainModel = await walkRepository.GetAllAsync(filterOn, filterQuery, 
                sortBy, isAscending ?? true, pageNumber, pageSize);

            //throw new Exception("this is a custom exception");

            return Ok(mapper.Map<List<WalkDto>>(walksDomainModel));
        }

        //get walk by id
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var walkDomainModal = await walkRepository.GetByIdAsync(id);
            if(walkDomainModal == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<WalkDto>(walkDomainModal));
        }

        //update walk by id
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        public async Task<IActionResult> Update([FromRoute] Guid id, UpdateWalkRequestDto updateWalkRequestDto)
        {
                var WalkDomainModal = mapper.Map<Walk>(updateWalkRequestDto);
                WalkDomainModal = await walkRepository.UpdateAsync(id, WalkDomainModal);
                if(WalkDomainModal == null)
                {
                    return NotFound();
                }
                return Ok(mapper.Map<WalkDto>(WalkDomainModal));
        }

        //delete walk y  id
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var deltedWalkDomain = await walkRepository.DeleteAsync(id); 
            if(deltedWalkDomain == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<WalkDto>(deltedWalkDomain));
        }
    }
}
