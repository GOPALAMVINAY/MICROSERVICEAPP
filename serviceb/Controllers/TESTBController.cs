using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace serviceb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TESTBController : ControllerBase
    {
        private readonly IHttpClientFactory _httpclient;
        public TESTBController(IHttpClientFactory httpclient)
        {
            _httpclient = httpclient;
        }
        [HttpGet]
        [Route("greetme")]
        public ActionResult greetme()
        {
            return Ok("Hello from service B");
        }
        [HttpGet]
        [Route("callhello")]
        public async Task<ActionResult> callhello()
        {
            var http = _httpclient.CreateClient();
            string response =  await http.GetStringAsync("https://localhost:7001/api/TESTA/hello");
            return Ok(response);
        }
    }
}
