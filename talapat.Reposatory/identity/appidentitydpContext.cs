using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using talabatDomain.core.models.identity;

namespace talapat.Reposatory.identity
{
    public class appidentitydpContext : IdentityDbContext<appuser>
    {
        public appidentitydpContext(DbContextOptions<appidentitydpContext> Options) :base(Options) 
        {
        
        
        }
    }
}
