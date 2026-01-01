using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using talapat.apis.Erors;
using talapat.Reposatory.Data;

namespace talapat.apis.Controllers
{
  
    public class buggycontroller : AibasecontrollerController
    {
        private readonly Dpcontextt _dpcontextt;

        public buggycontroller(Dpcontextt dpcontextt)
        {
            _dpcontextt = dpcontextt;
        }

        [HttpGet("NotFound")]
        public ActionResult GetNoutfoundrequst()
        {
            var product = _dpcontextt.products.Find(100);
            if (product is null) return NotFound(new APiResponse(404));
            return Ok(product);
        }
        [HttpGet("ServerError")]
        public ActionResult GetserverError()
        {
            var product = _dpcontextt.products.Find(100);
            var outt = product.ToString();
            return Ok(outt);
        }
        [HttpGet("BadRequst")]
        public ActionResult GetBadrequst()
        {
            return BadRequest();
        }
        [HttpGet("BadRequst/{id}")]
        public ActionResult  getbadrequstval()
        {
            return Ok();
        }

    }
}
