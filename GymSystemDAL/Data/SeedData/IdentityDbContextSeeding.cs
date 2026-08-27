using GymSystemDAL.Entity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Data.SeedData
{
    public static class IdentityDbContextSeeding
    {
        public static bool SeedData(RoleManager<IdentityRole> role, UserManager<ApplicationUser> user)
        {
            try
            {
                var HasRole = role.Roles.Any();
                var HasUser = user.Users.Any();
                if (HasRole && HasUser) return false;
                if (!HasRole)
                {
                    var Roles = new List<IdentityRole>()
                  {
                      new(){Name="SuperAdmin"},
                      new(){Name="Admin"}
                  };
                    foreach (var roleee in Roles)
                    {
                        if (!role.RoleExistsAsync(roleee.Name!).Result)
                        {
                            role.CreateAsync(roleee).Wait();
                        }

                    }

                }

                if (!HasUser)
                {
                    var SuperAdmin = new ApplicationUser()
                    {

                        FName = "Aya",
                        LName = "Ammar",
                        Email = "ayaammar@gmail.com",
                        PhoneNumber = "01056999874",
                        UserName = "Aya_Ammar",


                    };


                    user.CreateAsync(SuperAdmin, "Aya@123456").Wait();

                    user.AddToRoleAsync(SuperAdmin, "SuperAdmin").Wait();


                    var Admin = new ApplicationUser()
                    {

                        FName = " Mostafa",
                        LName = "Fayez",
                        Email = "mostafafayez@gmail.com",
                        PhoneNumber = "01056999586",
                        UserName = "Mostafa_Fayez",


                    };

                    user.CreateAsync(Admin, "Mostafa@123456").Wait();


                    user.AddToRoleAsync(Admin, "Admin").Wait();


                }

                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seed Fail {ex}");
                return false;
            }
        }
    }
}
