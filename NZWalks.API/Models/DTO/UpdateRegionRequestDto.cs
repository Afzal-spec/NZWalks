using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTO
{
    public class UpdateRegionRequestDto
    {
        [Required]
        [MinLength(3, ErrorMessage = "Code has to be min of 3 chars")]
        [MaxLength(3, ErrorMessage = "Code has to be max of 3 chars")]
        public string Code { get; set; }
        [Required]
        [MaxLength(3, ErrorMessage = "Code has to be max of 100 chars")]
        public string Name { get; set; }
        public string? RegionImageUrl { get; set; }
    }
}
