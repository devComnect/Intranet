using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Projeto.Entities
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(80, ErrorMessage = "Não pode exceder os 80 caracteres")]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }

        


    }
}
