using POS_SYSTEM.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_SYSTEM.Domain.Entities
{
    public class Tenant : BaseEntity
    {
        public Guid TenantId { get; set; }

        public string BusinessName { get; set; } = null!;

        public string? BusinessType { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
