using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Projeto.Entities
{
    public class User
    {
        public int UserId { get; set; }

        [Required, MaxLength(80, ErrorMessage = "Não pode exceder os 80 caracteres")]
        public string? UserName { get; set; }


        [EmailAddress]
        [Required, MaxLength(120)]
        public string? Email { get; set; }

        public string? Password { get; set; }

        


    }
}
