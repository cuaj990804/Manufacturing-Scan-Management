using System.ComponentModel.DataAnnotations;

namespace CRUD_QRVALIDATE.Models
{
    public class Customers
    {
        [Key]
        public int customer_id { get; set; }
        [Required(ErrorMessage = "El campo Cliente es obligatorio.")]
        public string Customer { get; set; }
        [Required(ErrorMessage = "El campo Nombre del cliente es obligatorio.")]
        public string customer_name { get; set; }
        [Required(ErrorMessage = "El campo Numero de Cliente es obligatorio.")]
        public string customer_number { get; set; }
        [Required(ErrorMessage = "El campo Numero de Proveedor es obligatorio.")]
        public string customer_suppliernumber { get; set; }
        public string customer_plantnumber { get; set; }
        [Required(ErrorMessage = "El campo Direccion #1 es obligatorio.")]
        public string customer_address1 { get; set; }
        [Required(ErrorMessage = "El campo Direccion #2 es obligatorio.")]
        public string customer_address2 { get; set; }
        
    }
}

