using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace talabatDomain.core.models.identity
{
 public class appuser : IdentityUser
    {
        public string  displayname { get; set; }
        public address address { get; set; }
    }
}
