using Atividade.Repositories;
using System.ComponentModel.DataAnnotations;
namespace Atividade.Models
{
    public class Projeto
    {

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\S*$", ErrorMessage = "Não pode ter espaço")]
        [Display(Name = "Sigla")]
        [StringLength(50)]
        public string Sigla { get; set; } = string.Empty;

        public bool Status { get; set; }

        [Required]
        [Display(Name = "Ano")]
        public int Ano { get; set; } = DateTime.Now.Year;



    }
}
