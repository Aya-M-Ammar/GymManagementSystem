using GymSystemDAL.Entity.Enum;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Entity
{
    public abstract class GymUser:BaseEntity
    {
        #region Property
        public string Name { get; set; }
        public string Email { get; set; }

        public string Phone { get; set; }

        public DateOnly DateOfBirth { get; set; }

        public Gender Gender { get; set; }


        public Address Address { get; set; } 
        #endregion


    }



    [Owned]
    public class Address
    {
        public int BuildingNumber { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
    }
}
