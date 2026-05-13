using hamburger.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace hamburger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        [HttpPost("{userName},{oldPassword},{newPassword}")]

        public async Task<IActionResult> ChangePassword(string userName, string oldPassword, string newPassword)
        {
            using (var cx = new BamburgershopContext())
            {
                try
                {
                    var user = cx.Users.FirstOrDefault(f => f.FelhasznaloNev == userName);
                    if (user != null)
                    {
                        if (user.Hash == Program.CreateSHA256(oldPassword))
                        {
                            user.Hash = Program.CreateSHA256(newPassword);
                            cx.Users.Update(user);
                            await cx.SaveChangesAsync();
                            return Ok("Sikeres jelszómódosítás.");

                        }
                        else
                        {
                            return BadRequest("Wrong password!");
                        }
                    }
                    else
                    {
                        return BadRequest("User not found!");
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }

        [HttpPost("{email}")]

        public async Task<IActionResult> ResetPassword(string email)
        {
            using (var cx = new BamburgershopContext())
            {
                try
                {
                    User? user = cx.Users.FirstOrDefault(f=>f.Email == email);
                    if (user != null)
                    {
                        string newPassword = Program.GenerateSalt().Substring(0,16);
                        newPassword = "a";//Élesben kivenni!
                        user.Hash= Program.CreateSHA256(Program.CreateSHA256(newPassword+user.Salt));
                        user.Aktiv = 2;//Ha a frontenden bejelentkezik és 2-es az aktiv akkor rákényszerítjük egy azonnali jelszó változtatásra.
                        cx.Users.Update(user);
                        await cx.SaveChangesAsync();
                        Program.SendEmail(user.Email, "Jelszó emlékeztető", $"Új jelszó: {newPassword}");
                        return Ok("Sikeres jelszómódósítás. Email kiküldve.");
                    }
                    else
                    {
                        return BadRequest("Nincs ilyen email");
                    }
                }
                catch (Exception ex)
                { 
                    return BadRequest(ex.Message); 
                }
            }
        }
    }
}
