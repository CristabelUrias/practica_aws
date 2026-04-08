using System.ComponentModel.DataAnnotations;

namespace AwsAspNetApp.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Email { get; set; } = "";
    }
}
