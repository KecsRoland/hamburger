using hamburger.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace hamburger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpGet("{uId},{id}")]

        public async Task<IActionResult> Get(string uId, int id)
        {
            if (Program.LoggedInUsers.ContainsKey(uId) && Program.LoggedInUsers[uId].Jogosultsag == 9)
            {
                using (var cx = new BamburgershopContext())
                {
                    try
                    {
                        return Ok(await cx.Users.Include(f => f.JogosultsagNavigation).FirstOrDefaultAsync(f => f.Id == id));
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(ex.Message);
                    }
                }
            }
            else
            {
                return BadRequest("Nincs joga a művelethez!");
            }
        }

        [HttpGet("uId,felhasznaloNev")]

        public IActionResult GetNev(string uId, string felhasznaloNev)
        {
            if (Program.LoggedInUsers.ContainsKey(uId) && Program.LoggedInUsers[uId].Jogosultsag > 6)
            {
                using (var cx = new BamburgershopContext())
                {
                    try
                    {
                        return Ok(cx.Users.FirstOrDefault(f => f.FelhasznaloNev == felhasznaloNev));
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(ex.Message);
                    }
                }
            }
            else
            {
                return BadRequest("Nincs joga a művelethez!");
            }
        }

        [HttpPost("{uId}")]

        public async Task<IActionResult> Post(string uId, User user)
        {
            if (Program.LoggedInUsers.ContainsKey(uId) && Program.LoggedInUsers[uId].Jogosultsag == 9)
            {
                using (var cx = new BamburgershopContext())
                {
                    try
                    {
                        cx.Add(user);
                        await cx.SaveChangesAsync();
                        return Ok("Sikeres felhasználó hozzáadás");
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(ex.Message);
                    }
                }
            }
            else
            {
                return BadRequest("Nincs joga a művelethez!");
            }
        }

        [HttpPut("{uId}")]

        public async Task<IActionResult> Put(string uId, User user)
        {
            if (Program.LoggedInUsers.ContainsKey(uId) && Program.LoggedInUsers[uId].Jogosultsag == 9)
            {
                using (var cx = new BamburgershopContext())
                {
                    try
                    {
                        cx.Update(user);
                        await cx.SaveChangesAsync();
                        return Ok("Sikeres felhasználó módosítás");
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(ex.Message);
                    }
                }
            }
            else
            {
                return BadRequest("Nincs joga a művelethez!");
            }

        }

        [HttpDelete("{uId},{id}")]

        public async Task<IActionResult> Delete(string uId, int id)
        {
            if (Program.LoggedInUsers.ContainsKey(uId) && Program.LoggedInUsers[uId].Jogosultsag == 9)
            {
                using (var cx = new BamburgershopContext())
                {
                    try
                    {
                        User user = new User { Id = id };
                        cx.Remove(user);
                        await cx.SaveChangesAsync();
                        return Ok("Sikeres felhasználó törlés.");
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(ex.Message);
                    }
                }
            }
            else
            {
                return BadRequest("Nincs joga a művelethez!");
            }

        }
    }
}
