using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace POS_SYSTEM.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public Guid? TenantId { get; set; }

        public string UserCode { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}
