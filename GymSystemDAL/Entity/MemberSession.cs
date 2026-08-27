using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Entity
{ 
    public class MemberSession:BaseEntity
    {
        #region Property
        public bool IsAttended { get; set; }
        #endregion
        #region Navigation 
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;


        public int SessionId { get; set; }
        public Session Session { get; set; } = null!; 
        #endregion


    }
}
