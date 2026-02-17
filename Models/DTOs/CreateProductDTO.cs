
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagment.Models.DTOs
{
    public class CreateProductDTO
    {
        [DefaultValue("Test")]
        public string Nombre { get; set; }
        [Required]
        public string Descripcion { get; set; } = string.Empty;
        [Required]
        public decimal Precio { get; set; }
        [Required]
        public int Stock { get; set; }
        [Required]
        public DateTime Fecha { get; set; }
        [Required]
        public bool Activo { get; set; }
    }
}