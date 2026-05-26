using System.ComponentModel.DataAnnotations;

namespace CRUD_QRVALIDATE.DTO
{
    public class SuppliersDTO
    {
        [Key]
        public int supplier_id { get; set; }
        public string supplier_name { get; set; }
        public string supplier_address1 { get; set; }
        public string supplier_address2 { get; set; }
    }
}
