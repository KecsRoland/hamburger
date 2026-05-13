using hamburger.Models;
using Microsoft.AspNetCore.Mvc;

namespace hamburger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OsszetevokController : ControllerBase
    {
        // 1. Lekérdezi az összes összetevőt
        [HttpGet]
        public IActionResult GetAll()
        {
            using (var cx = new BamburgershopContext())
            {
                try
                {
                    var osszetevok = cx.Osszetevoks.ToList();
                    return Ok(osszetevok);
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }

        // 2. ID alapján lekérdezi az összetevő adatait
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            using (var cx = new BamburgershopContext())
            {
                try
                {
                    var osszetevo = cx.Osszetevoks.FirstOrDefault(o => o.Id == id);
                    if (osszetevo == null)
                    {
                        return NotFound("Nincs ilyen azonosítójú összetevő!");
                    }
                    return Ok(osszetevo);
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }

        // 3. Hozzáad új összetevőt
        [HttpPost]
        public async Task<IActionResult> Post(Osszetevok osszetevo)
        {
            using (var cx = new BamburgershopContext())
            {
                try
                {
                    cx.Osszetevoks.Add(osszetevo);
                    await cx.SaveChangesAsync();
                    return Ok("Sikeres összetevő hozzáadás");
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }

        // 4. Módosít meglévő összetevőt
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Osszetevok osszetevo)
        {
            using (var cx = new BamburgershopContext())
            {
                try
                {
                    var meglevoOsszetevo = cx.Osszetevoks.FirstOrDefault(o => o.Id == id);
                    if (meglevoOsszetevo == null)
                    {
                        return NotFound("Nincs ilyen azonosítójú összetevő!");
                    }
                    
                    osszetevo.Id = id;
                    cx.Osszetevoks.Update(osszetevo);
                    await cx.SaveChangesAsync();
                    return Ok("Sikeres összetevő módosítás");
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }

        // 5. Töröl meglévő összetevőt
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using (var cx = new BamburgershopContext())
            {
                try
                {
                    var osszetevo = new Osszetevok { Id = id };
                    cx.Osszetevoks.Remove(osszetevo);
                    await cx.SaveChangesAsync();
                    return Ok("Sikeres összetevő törlés");
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }
    }
}
