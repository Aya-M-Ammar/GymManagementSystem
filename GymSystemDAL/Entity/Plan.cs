using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Entity
{
    public class Plan:BaseEntity
    {
        #region Property
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public int DurationDays { get; set; }

        public decimal Price { get; set; }
        public bool IsActive { get; set; } 
        #endregion

        #region Plan has many memberships

        public ICollection<Membership>  Memberships { get; set; }
        #endregion
    }
}
