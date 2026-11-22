using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace Entities
{
    public class ApplicationUser: IdentityUser<Guid>
    {
        [StringLength(100)]
        public string firstName { get; set; } = string.Empty;

        [StringLength(100)]
        public string lastName { get; set; } = string.Empty;
        public bool isActive { get; set; }
        public string refreshToken { get; set; } = string.Empty;
        public DateTime refreshTokenExpirationTime { get; set; }
    }
}
