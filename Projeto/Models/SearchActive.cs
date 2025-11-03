using System.ComponentModel.DataAnnotations.Schema;


namespace Projeto.Models
{

    [Table ("SearchActive")]
    public class SearchActive
    {
        public int SearchActiveId { get; set; }

        public Active Active { get; set; }

        public string SearchId { get; set; }
    }
}
