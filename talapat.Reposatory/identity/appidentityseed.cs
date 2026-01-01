using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using talabatDomain.core.models.identity;

namespace talapat.Reposatory.identity
{
    public static class appidentityseed
    {
        public static async Task seeduserasync(UserManager<appuser> usermanger)
        {
            if (!usermanger.Users.Any())
            {
                var user = new appuser()
                {
                    displayname = "youssefkhaled",
                    Email = "youssef@gmail.com",
                    UserName = "youssef",
                    PhoneNumber = "01113742815",
                };
                await usermanger.CreateAsync(user, "Pa$$w0rd");
            }
        }
    }
}
