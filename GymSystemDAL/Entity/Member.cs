using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Entity
{
    public class Member:GymUser
    {
        #region Property
        //JoinDate==CreatedAt

        public string Photo { get; set; } = null!;
        #endregion


        #region Relationships

        #region Member has Health Record

        public HealthRecord HealthRecord { get; set; } = null!;
        #endregion

        #region Member has memberships

        public ICollection<Membership> Memberships { get; set; }
        #endregion

        #region Member - Sessions

        public ICollection<MemberSession> Sessions { get; set; }
        #endregion

        #endregion
    }
}
