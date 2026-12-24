using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly IRegionRepository _regionRepository;

        public RegionsController(IRegionRepository regionRepository)
        {
            this._regionRepository = regionRepository;
        }

        // Get All Regions
        // Get https://localhost:portnumber/api/regions
        [HttpGet]
        public async Task<IActionResult> GetAll() 
        {
            var regionsDomain = await _regionRepository.GetAllAsync();
            
           var regionsDto = new List<RegionDto>();

            foreach (var region in regionsDomain) 
            {
                regionsDto.Add(new RegionDto()
                {
                    Id = region.Id,
                    Name = region.Name,
                    Code = region.Code,
                    RegionImageUrl = region.RegionImageUrl
                });
             }

           return Ok(regionsDto);
        }

        // Get single region by Id
        // Get: https://localhost:portnumber/regions/{id}
        [HttpGet("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var RegionDomainModel = await _regionRepository.GetByIdAsync(id);
            
            if (RegionDomainModel == null)
            {
                return NotFound();
            }

            var regionDto = new RegionDto()
            {
                Id = RegionDomainModel.Id,
                RegionImageUrl = RegionDomainModel.RegionImageUrl,
                Code = RegionDomainModel.Code,
                Name = RegionDomainModel.Name                
            };

            return Ok(regionDto);
        }

        // Post to Create Region
        // Post: https://localhost:portnumber/regions
        [HttpPost]
        public async Task<IActionResult> Create ([FromBody] AddRegionRequestDto region)
        {
            var RegionDomainModel = new Region()
            {
                Code = region.Code,
                RegionImageUrl = region.RegionImageUrl,
                Name = region.Name
            };

            await _regionRepository.CreateAsync(RegionDomainModel);

            var regionDto = new RegionDto
            {
                Id = RegionDomainModel.Id,
                Code = RegionDomainModel.Code,
                Name = RegionDomainModel.Name,
                RegionImageUrl = RegionDomainModel.RegionImageUrl
            };

            return CreatedAtAction(nameof(GetById), new { id = regionDto.Id }, regionDto);
        }

        // PUT Update Region
        // PUT : https://localhost:portnumber/region/{id}
        [HttpPut("{id:Guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegionRequestDto region) 
        {
          
            var regionDomainModel = new Region() 
            { 
                Code = region.Code,
                Name = region.Name,
                RegionImageUrl = region.RegionImageUrl,
            };

            regionDomainModel = await _regionRepository.UpdateAsync(id, regionDomainModel);

            if (regionDomainModel == null)
            {
                return NotFound();
            }

            var regionDto = new RegionDto
            {
                Id = regionDomainModel.Id,
                Code = regionDomainModel.Code,
                Name = regionDomainModel.Name,
                RegionImageUrl = regionDomainModel.RegionImageUrl
            };

            return Ok(regionDto);
        }

        // HttpDelete Delete Region
        // HttpDelete : https://portnumber/regions/{id}
        [HttpDelete("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var RegionDomainModel = await _regionRepository.DeleteAsync(id);

            if (RegionDomainModel == null)
            {
                return NotFound();
            }

            var result = _regionRepository.DeleteAsync(id);

            var regionDto = new RegionDto
            {
                Id = RegionDomainModel.Id,
                Code = RegionDomainModel.Code,
                Name = RegionDomainModel.Name,
                RegionImageUrl = RegionDomainModel.RegionImageUrl
            };

            return Ok(regionDto);
        }

    }
}
