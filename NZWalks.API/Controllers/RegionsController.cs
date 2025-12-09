using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;
using System.Text.Json;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;
        private readonly ILogger<RegionsController> logger;

        public RegionsController(NZWalksDbContext dbContext, 
            IRegionRepository regionRepository, 
            IMapper mapper, ILogger<RegionsController> logger)
        {
            this.dbContext = dbContext;
            this.regionRepository = regionRepository;
            this.mapper = mapper;
            this.logger = logger;
        }
        [HttpGet]
        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetAll()
        {
            //get data from db - domain modals
            //var regions = await dbContext.Regions.ToListAsync();
            //map domain models to Dtos
            //logger.LogInformation("getallregions method was invoked");

            var regions = await regionRepository.GetAllAsync();

            //var regionDto = new List<RegionDto>();
            //foreach (var region in regions) 
            //{
            //    regionDto.Add(new RegionDto()
            //    {
            //        Id = region.Id,
            //        Code = region.Code,
            //        Name = region.Name,
            //        RegionImageUrl = region.RegionImageUrl,
            //    });
            //}
            //return dtos
            //logger.LogInformation($"getallregions method was finished{JsonSerializer.Serialize(regions)}");


            var regionDto = mapper.Map<List<RegionDto>>(regions);

            return Ok(regionDto);
        }

        //get region by id
        [HttpGet]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetById(Guid id)
        {

            //var region = dbContext.Regions.Find(id);
            //get region domain modal from database
            //var region = await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);

            var region = await regionRepository.GetByIdAsync(id);
            if (region == null)
            {
                return NotFound();
            }
            //map domain modal to dto
            var regionDto = mapper.Map<RegionDto>(region);
            return Ok(regionDto);
        }

        //post to create new region
        [HttpPost]
        [ValidateModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create([FromBody] AddRegionRequestDto addRegionRequestDto)
        {
            var regionDomainModel = mapper.Map<Region>(addRegionRequestDto);

            //await dbContext.Regions.AddAsync(regionDomainModel);
            //await dbContext.SaveChangesAsync();

            regionDomainModel = await regionRepository.CreateAsync(regionDomainModel);

            var regionDto = mapper.Map<RegionDto>(regionDomainModel);

            return CreatedAtAction(nameof(GetById), new { id = regionDomainModel.Id }, regionDto);
        }

        //update region
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody]UpdateRegionRequestDto updateRegionRequestDto)
        {
            //var regionDomain = await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
            //var regionDomainModel = new Region
            //{
            //    Code = updateRegionRequestDto.Code,
            //    Name = updateRegionRequestDto.Name,
            //    RegionImageUrl = updateRegionRequestDto.RegionImageUrl
            //};
                var regionDomainModel = mapper.Map<Region>(updateRegionRequestDto);
                var regionDomain = await regionRepository.UpdateAsync(id, regionDomainModel);
                if(regionDomain == null)
                {
                    return NotFound();
                }
                //regionDomain.Code = updateRegionRequestDto.Code;
                //regionDomain.Name = updateRegionRequestDto.Name;
                //regionDomain.RegionImageUrl = updateRegionRequestDto.RegionImageUrl;

                //await dbContext.SaveChangesAsync();

                //var regiondto = new RegionDto
                //{
                //    Id = regionDomain.Id,
                //    Name = regionDomain.Name,
                //    Code = regionDomain.Code,
                //    RegionImageUrl = regionDomain.RegionImageUrl
                //};

                var regionDto = mapper.Map<RegionDto>(regionDomain);

                return Ok(regionDto);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            //var regionDomain = await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);

            var regionDomain = await regionRepository.DeleteAsync(id);


            if(regionDomain == null)
            {
                return NotFound();
            }

            //dbContext.Regions.Remove(regionDomain);
            //await dbContext.SaveChangesAsync();

            var regionDto = mapper.Map<RegionDto>(regionDomain);

            return Ok();

        }

    }
}
