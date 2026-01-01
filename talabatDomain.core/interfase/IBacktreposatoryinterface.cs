using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using talabatDomain.core.models;

namespace talabatDomain.core.interfase
{
    public interface IBacktreposatoryinterface
    {
        public Task<customerbackt?> geetbasket(string basketid);
        public Task<customerbackt?> updatebasket(customerbackt customerbackt);
        public Task<bool> deletebasket(string basketid);
    }
}
