using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Entity
{
    public class HealthRecord:BaseEntity
    {
        #region Property
        public decimal Height { get; set; }
        public decimal Weight { get; set; }

        public string BloodType { get; set; } = null!;

        public string? Note { get; set; }

        //UpdatedAt==LastUpdate 
        #endregion
    }
}
