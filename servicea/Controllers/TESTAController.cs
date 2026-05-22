using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace servicea.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TESTAController : ControllerBase
    {
        private readonly IHttpClientFactory _httpclient;

        public TESTAController(IHttpClientFactory httpclient)
        {
            _httpclient = httpclient;
        }

        [HttpGet]
        [Route("hello")]
        public ActionResult hello()
        {
            return Ok("Hello from service A");
        }
        [HttpGet]
        [Route("callgreetings")]
        public async Task<ActionResult> callgreetings()
        {
            var http = _httpclient.CreateClient();
            string response = await http.GetStringAsync("https://localhost:7002/api/TESTB/greetme");
            return Ok(response);
        }
    }
}
