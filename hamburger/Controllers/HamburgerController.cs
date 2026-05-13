using hamburger.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace hamburger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HamburgerController : ControllerBase
    {

        [HttpGet]

        public async Task<IActionResult> GetHamburgers()
        {
            using (var cx = new BamburgershopContext())
            {
                try
                {
                    var response = await cx.Hamburgers
                    .Select(h => new
                    {
                        Nev = h.Nev,
                        Ar = h.Ar,
                        HusegPont = h.HusegPont,
                        Osszetevok = h.Herkentyuburgers.Select(hk => new
                        {
                            Nev = hk.Osszetevo.Nev,
                            Mennyiseg = hk.Mennyiseg,
                            Egyseg = hk.MennyisegiEgyseg
                        }).ToList()
                    })
                    .ToListAsync();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return StatusCode(401, ex.Message);
                }
            }
        }
    }
}
