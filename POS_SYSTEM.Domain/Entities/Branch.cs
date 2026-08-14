using POS_SYSTEM.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_SYSTEM.Domain.Entities
{
    public class Branch : BaseEntity
    {
        public Guid BranchId { get; set; }

        public Guid TenantId { get; set; }

        public string BranchName { get; set; } = null!;

        public string? BranchCode { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? Pincode { get; set; }

        public string? Phone { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
