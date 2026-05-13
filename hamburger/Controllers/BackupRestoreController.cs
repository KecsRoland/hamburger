using hamburger.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace hamburger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BackupRestoreController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public BackupRestoreController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [Route("Backup/{fileName}")]
        [HttpGet]
        public async Task<ActionResult> SQLBackup(string fileName)
        {
            string hibaUzenet = "";
            using (var context = new BamburgershopContext())
            {
                string sqlDataSource = context.Database.GetConnectionString()!;
                MySqlCommand command = new MySqlCommand();
                MySqlBackup backup = new MySqlBackup(command);
                using (MySqlConnection myConnection = new MySqlConnection(sqlDataSource))
                {
                    try
                    {
                        command.Connection = myConnection;
                        myConnection.Open();
                        var filePath = "SQLBackupRestore/" + fileName;
                        backup.ExportToFile(filePath);
                        myConnection.Close();
                        if (System.IO.File.Exists(filePath))
                        {
                            var bytes = await System.IO.File.ReadAllBytesAsync(filePath);
                            if (bytes[0] == 45 && bytes[1] == 45)
                            {
                                return File(bytes, "text/plain", Path.GetFileName(filePath));
                            }
                            else
                            {
                                hibaUzenet = "Az adatbázis szerver niztosan fut?";
                                byte[] a = new byte[hibaUzenet.Length];
                                for (int i = 0; i < hibaUzenet.Length; i++)
                                {
                                    a[i] = Convert.ToByte(hibaUzenet[i]);
                                }
                                return File(a, "text/plain", "Error.txt");
                            }
                        }
                        else
                        {
                            hibaUzenet = "Nincs ilyen file!";
                            byte[] a = new byte[hibaUzenet.Length];
                            for (int i = 0; i < hibaUzenet.Length; i++)
                            {
                                a[i] = Convert.ToByte(hibaUzenet[i]);
                            }
                            return File(a, "text/plain", "Error.txt");
                        }

                    }
                    catch (Exception ex)
                    {
                        hibaUzenet = ex.Message;
                        byte[] a = new byte[hibaUzenet.Length];
                        for (int i = 0; i < hibaUzenet.Length; i++)
                        {
                            a[i] = Convert.ToByte(hibaUzenet[i]);
                        }
                        return File(a, "text/plain", "Error.txt");
                    }
                }
            }
        }

        [Route("Restore")]
        [HttpPost]

        public JsonResult SQLRestore()
        {
            try
            {
                var contex = new BamburgershopContext();
                string sqlDataSource = contex.Database.GetConnectionString()!;
                var httpRequest = Request.Form;
                var postedFile = httpRequest.Files[0];
                string fileName = postedFile.FileName;
                var filePath = _env.ContentRootPath + "/SQLBackupRestore" + fileName;
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    postedFile.CopyTo(stream);
                }

                MySqlCommand command = new MySqlCommand();
                MySqlBackup restore = new MySqlBackup(command);
                using (MySqlConnection mySqlConnection = new MySqlConnection(sqlDataSource))
                {
                    try
                    {
                        command.Connection = mySqlConnection;
                        mySqlConnection.Open();
                        restore.ImportFromFile(filePath);
                        System.IO.File.Delete(filePath);
                        return new JsonResult("A visszaállítás sikeresen lefutott.");
                    }
                    catch
                    {
                        return new JsonResult("Mentésfájl sikeresen feltöltve. Az sql szerver nem érhető el!");
                    }
                }
            }
            catch (Exception)
            {
                return new JsonResult("Nincs kiválasztva mentés fájl!");
            }
        }
    }
}
