using POS_SYSTEM.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_SYSTEM.Domain.Entities
{
    public class UserBranch : BaseEntity
    {
        public Guid UserBranchId { get; set; }

        public Guid UserId { get; set; }

        public Guid BranchId { get; set; }
    }
}
