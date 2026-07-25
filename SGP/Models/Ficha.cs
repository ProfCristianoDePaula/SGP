using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SGP.Models
{
    public class Ficha
    {
        public int Id { get; set; }
        public int Pedido { get; set; }
        [Display(Name = "Ficha")]
        public string NrFicha { get; set; }
        [Display(Name = "Referência")]
        public string Referencia { get; set; }
        [Display(Name = "Quantidade de Pares")]
        public int Pares { get; set; }

        // Foreign keys
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; } // Referencia à tabela Cliente

        [Display(Name = "Calçado")]
        public int TipoId { get; set; }
        public Tipo? Tipo { get; set; } // Referencia à tabela Tipo

        [Display(Name = "Valor Unitário")]
        [DataType(DataType.Currency)]
        public decimal ValorUnitario { get; set; }

        [Display(Name = "Valor Total")]
        [DataType(DataType.Currency)]
        public decimal? ValorTotal { get; set; }

        [Display(Name = "Data de Entrada")]
        [DataType(DataType.Date)]
        public DateTime? DataEntrada { get; set; }

        [Display(Name = "Data de Entrega")]
        [DataType(DataType.Date)]
        public DateTime? DataEntrega { get; set; }

        [Display(Name = "Observações")]
        public string? Observacoes { get; set; }
    }
}
