using System.Linq.Expressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using talapat.apis.Erors;

namespace talapat.apis.Controllers
{
    [Route("error/{code}")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi =true)]
    public class ErrorController : ControllerBase
    {
        public ActionResult eror(int code)
        {
            return NotFound(new APiResponse(code) );
        }
    }
}
