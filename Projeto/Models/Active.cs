using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projeto.Models

{
    [Table("Actives")]
    public class Active
    {
        [Key]
        public int ActiveId { get; set; }

        [Required (ErrorMessage = "O nome do ativo deve ser informado")]
        [Display(Name = "Nome do Hardware")]
        public string NameActive { get; set; }

        [Required (ErrorMessage = "O numero de sério do ativo deve ser informado")]
        [Display(Name = "Numero de Série do Hardware")]
        public string Nserie { get; set; }

        [Display (Name ="Caminho da imagem")]
        public string ImgUrl { get; set; }


        public int CategoryId { get; set; }

        
        public string GeneratorId { get; set; }


       
        public DateTime DateCreated { get; set; }

        public DateTime LastUpdate { get; set; }

        public virtual Category Category { get; set; }


      
        

    }

    
}
