using POS_SYSTEM.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_SYSTEM.Domain.Entities
{
    public class Subscription : BaseEntity
    {
        public Guid SubscriptionId { get; set; }

        public Guid TenantId { get; set; }

        public int UserLimit { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
