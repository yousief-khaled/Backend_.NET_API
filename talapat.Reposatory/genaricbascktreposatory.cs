using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using StackExchange.Redis;
using talabatDomain.core.interfase;
using talabatDomain.core.models;

namespace talapat.Reposatory
{
    public class genaricbascktreposatory : IBacktreposatoryinterface
    {
        private readonly IDatabase _databse;

        public genaricbascktreposatory(IConnectionMultiplexer redis) {
            _databse = redis.GetDatabase();
        }    
        public async Task<bool> deletebasket(string basketid)
        {
            return await _databse.KeyDeleteAsync(basketid);
           
        }

        public async Task<customerbackt?> geetbasket(string basketid)
        {
            var basket = await _databse.StringGetAsync(basketid);

            return basket.IsNull ? null : JsonSerializer.Deserialize<customerbackt>(basket);
        }

        public async Task<customerbackt?> updatebasket(customerbackt customerbackt)
        {
       var jasonbasket = JsonSerializer.Serialize(customerbackt);

         var creatorupdated=  await _databse.StringSetAsync(customerbackt.Id, jasonbasket, TimeSpan.FromDays(1));
            if (!creatorupdated) return null;
            return await geetbasket(customerbackt.Id);
        }
    }
}
