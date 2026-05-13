using hamburger.DTOs;
using hamburger.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace hamburger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        [HttpGet("GetSalt/{userName}")]

        public IActionResult GetSalt(string userName)
        {
            using (var cx = new BamburgershopContext())
            {
                try
                {
                    User user =cx.Users.FirstOrDefault(f=>f.FelhasznaloNev==userName);
                    if (user == null)
                    {
                        return BadRequest("Nincs ilyen nevű felhasználó!");
                    }
                    return Ok(user.Salt);
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                    //return BadRequest(ex.InnerException.Message);
                }
            }
        }

        [HttpPost]

        public IActionResult Login(LoginDTO loginDTO)
        {
            using (var cx = new BamburgershopContext())
            {
                try
                {
                    User? loggedUser=(cx.Users.FirstOrDefault(f => f.FelhasznaloNev == loginDTO.UserName && f.Hash == Program.CreateSHA256(loginDTO.TmpHash) && f.Aktiv == 1));
                    if (loggedUser == null)
                    {
                        return BadRequest("Hibás jelszó vagy nem aktív!");
                    }
                    else
                    {
                        string token=Guid.NewGuid().ToString();
                        lock (Program.LoggedInUsers)
                        {
                            Program.LoggedInUsers.Add(token, loggedUser);
                        }
                        return Ok(new LoggedUser {FullName=loggedUser.TeljesNev,Email=loggedUser.Email,Permission=loggedUser.Jogosultsag,ProfilePicturePath=loggedUser.ProfilKepUtvonal,Token=token });
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.InnerException.Message);
                }
            }
        }

    }
}
