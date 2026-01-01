using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using talabatDomain.core.models.identity;

namespace talabatDomain.core.services
{
    public interface ItokenServices
    {
        Task<string> GetTokenasync(appuser user, UserManager<appuser> usermanger);
    }
}
