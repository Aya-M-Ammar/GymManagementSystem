using GymSystemDAL.Entity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Entity
{
    public class Trainer:GymUser
    {
        #region Property
        //HireDate==CreatedAt
        public Specialities Specialities { get; set; } 
        #endregion

        #region Trainer-Session


        public ICollection<Session> Sessions { get; set; }
        #endregion
    }
}
