using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace hamburger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileUploadController : ControllerBase
    {

        IWebHostEnvironment _env;

        public FileUploadController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [Route("BackendServer")]
        [HttpPost]

        public IActionResult FileUpLoadBackend()
        {
            try
            {
                var HttpRequest = Request.Form;
                var postedFile=HttpRequest.Files[0];
                string fileName = postedFile.FileName;
                string subFolder = "/Files/";
                var filePath= _env.ContentRootPath + subFolder+fileName;
                using (var stream= new FileStream(filePath, FileMode.Create))
                {
                    postedFile.CopyTo(stream);
                }
                return Ok(fileName);
            }
            catch
            {
                return Ok("default.jpg");
            }
        }

        [Route("FtpServer")]
        [HttpPost]

        public async Task<IActionResult> FileUploadFtp()
        {
            try
            {
                var HttpRequest = Request.Form;
                var postedFile = HttpRequest.Files[0];
                string fileName = postedFile.FileName;
                string subFolder = ""; //Pl.: "/Images"

                var url = "ftp://ftp.nethely.hu" + subFolder + "/" + fileName;
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                request.Credentials = new NetworkCredential("balazska", "Balazska");
                request.Method = WebRequestMethods.Ftp.UploadFile;
                await using (Stream stream = request.GetRequestStream())
                {
                    postedFile.CopyToAsync(stream);
                }
                return Ok(fileName);
            }
            catch
            {
                return Ok("default.jpg");
            }
        }

        [HttpGet("{fileName}")]

        public IActionResult WebCheckFileExists(string fileName)
        {

            string fileUrl = "http://images.balazska.nhely.hu/" + fileName;
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = client.Send(new HttpRequestMessage(HttpMethod.Head, fileUrl));
                    if ((int)response.StatusCode >= 200 && (int)response.StatusCode < 300)
                    {
                        return Ok(true);
                    }
                    else
                    {
                        return Ok(false);
                    }
                }
                catch
                {
                    return Ok(false);
                }
            }
        }
    }
}
