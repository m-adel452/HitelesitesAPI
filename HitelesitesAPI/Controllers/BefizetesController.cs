using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BefizetesController : ControllerBase
    {
        private readonly HitelesitContext _context;

        public BefizetesController(HitelesitContext context)
        {
            _context = context;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_context.Befizetes.ToList());
            }
            catch (Exception ex)
            {
                return StatusCode(400,"Hiba a művelet közben\n" + ex.Message);
            }
        }
    }
}
