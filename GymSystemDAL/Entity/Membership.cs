using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Entity
{
    public class Membership:BaseEntity
    {
        #region Property


        public DateTime EndDate { get; set; }


        // BUSSINESS RULE #6: Membership status is computed: "Active"
        // if EndDate > Now, else "Expired"
        public string Status
        {
            get
            {
                if (EndDate <= DateTime.Now)
                    return "Expired";
                else
                    return "Active";
            }
        }
            #endregion

            #region Navigation
               public int MemberId { get; set; }
        public Member Member { get; set; } = null!;


        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;
        #endregion
    


    }
}
