using System.Security.Policy;

namespace hamburger.DTOs
{
    public class LoggedUser
    {
        public string FullName { get; set; }

        public string Email { get; set; }

        public int Permission {  get; set; }

        public string ProfilePicturePath { get; set; }

        public string Token { get; set; }
    }
}
