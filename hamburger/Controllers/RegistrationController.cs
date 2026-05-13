using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using hamburger.Models;

namespace hamburger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        [HttpPost]

        public async Task<IActionResult> Registration(User user)
        {
            using (var cx=new BamburgershopContext())
            {
                try
                {
                    if (cx.Users.FirstOrDefault(f => f.FelhasznaloNev == user.FelhasznaloNev) != null)
                    {
                        return Ok("Létezik ilyen felhasználónév!");
                    }
                    if (cx.Users.FirstOrDefault(f => f.Email == user.Email) != null)
                    {
                        return Ok("Létezik ilyen email cím!");
                    }
                    user.Jogosultsag = 1;
                    user.Aktiv = 0;
                    user.Hash = Program.CreateSHA256(user.Hash);
                    await cx.Users.AddAsync(user);
                    await cx.SaveChangesAsync();
                    string emailTargy = "Regisztráció a .... rendszerbe.";

                    // A $@ lehetővé teszi a többsoros stringet és a változó behelyettesítést
                    string emailTorzs = $@"
                    <div style=""font-family:Arial,sans-serif;background-color:#f5f5f5;color:#004c4c"">
                        <div style=""max-width:600px;margin:auto;padding:20px;border:1px solid #166b6b;border-radius:10px"">
                            <h2 style=""color:#166b6b"">Regisztráció a valamilyen oldalra</h2>
                            <h3>Kedves {user.TeljesNev}!</h3>
                            <p>
                                A regisztráció befejezéséhez kattints
                                <a style=""font-size: 16px; font-weight: bold; color: #166b6b"" 
                                   href=""https://localhost:7179/api/registration?userName={user.FelhasznaloNev}&email={user.Email}"" 
                                   target=""_blank"">ide</a>!
                            </p>
                            <p>Üdvözlettel,<br>Team Company</p>
                            <p style=""font-size:12px;color:#004c4c"">Kérem ne válaszoljon erre az emailre, ez egy automatikusan generált üzenet.</p>
                            <div class=""yj6qo""></div>
                            <div class=""adL""></div>
                        </div>
                        <div class=""adL""></div>
                    </div>";

                    // A metódus meghívása
                    Program.SendEmail(user.Email, emailTargy, emailTorzs);
                    return Ok("Sikeres regisztráció. A regisztrációt fejezze be az email címére küldött link segítségével.");
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }

        [HttpGet]

        public async Task<IActionResult> ActivateAccount(string userName, string email)
        {
            using (var cx=new BamburgershopContext())
            {
                try
                {
                    User? user=cx.Users.FirstOrDefault(f=>f.FelhasznaloNev==userName&&f.Email==email);
                    if (user == null)
                    {
                        return Ok("Sikertelen regisztráció. Nincs ilyen felhasználónév!");
                    }
                    else
                    {
                        if (user.Aktiv !=0)
                        {
                            return Ok("A regisztráció befejezése már megtörtént...");
                        }
                        else
                        {
                            user.Aktiv = 1;
                            cx.Users.Update(user);
                            await cx.SaveChangesAsync();
                            return Ok("Sikeres aktiválás");
                        }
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
