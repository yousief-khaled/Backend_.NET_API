using System.Linq.Expressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using talabatDomain.core.interfase;
using talabatDomain.core.models;
using talapat.apis.Erors;

namespace talapat.apis.Controllers
{

    public class bascketController : AibasecontrollerController
    {
        private readonly IBacktreposatoryinterface _baskcetrepo;

        public bascketController(IBacktreposatoryinterface baskcetrepo)
        {
            _baskcetrepo = baskcetrepo;
        }
        //get or recreeate 
        [HttpGet("{basketid}")]
        public async Task<ActionResult<customerbackt>> Getcustomerbascket(string basketid)
        {
            var basket= await _baskcetrepo.geetbasket(basketid);
            if (basket is null)
            {
                return new customerbackt(basketid);
            }
            return Ok(basket); 
        }

        //update or create
        [HttpPost]
        public async Task<ActionResult<customerbackt>> updateecustomerpasct(customerbackt customerbacket)
        {
            var createdorupdatedbasket= await _baskcetrepo.updatebasket(customerbacket);
            if(createdorupdatedbasket is null)
            {
                return BadRequest(new APiResponse(400));
            }
            return Ok(createdorupdatedbasket);

        }
        //delete
        [HttpDelete]
        public async Task<ActionResult<bool>> deletebacket(string customerbackt)
        {
            
            return await _baskcetrepo.deletebasket(customerbackt); ;
        }
    }
}
