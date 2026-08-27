using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Entity
{
    public class Session:BaseEntity
    {
        #region Property
        public string Description { get; set; } = null!;
        public int Capacity { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; } 
        #endregion

        #region Relationship


        #region Category-Session


        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        #endregion

        #region Trainer-Session

        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; } = null!;
        #endregion

        #region Member-Session

        public ICollection<MemberSession> MemberSessions { get; set; }
        #endregion
        #endregion
    }
}
