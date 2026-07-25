using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace SGP.Models
{
    public class ItemFicha
    {
        public int Id { get; set; }

        [Display(Name = "Ficha")]
        public int FichaId { get; set; } // Id é a chave estrangeira para a tabela Ficha
        public Ficha? Ficha { get; set; } // Permite buscar a ficha relacionada a este item

        [Display(Name = "Material")]
        public int MaterialId { get; set; }
        public Material? Material { get; set; }

        [Display(Name = "Cor")]
        public int CorId { get; set; }
        public Cor? Cor { get; set; }
    }
}
