using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Entity
{
    public class Category:BaseEntity
    {
        #region Property
        public string CategoryName { get; set; } = null!; 
        #endregion

        #region Relationships


        #region Category-Session

        public ICollection<Session> Sessions { get; set; }
        #endregion
        #endregion
    }
}
