using System.ComponentModel.DataAnnotations;

namespace CRUD_QRVALIDATE.DTO
{
    public class CustomerDTO
    {
        [Key]
        public int customer_id { get; set; }
        public string Customer { get; set; }
        public string customer_name { get; set; }
        public string customer_number { get; set; }
        public string customer_suppliernumber { get; set; }
        public string customer_plantnumber { get; set; }
        public string customer_address1 { get; set; }
        public string customer_address2 { get; set; }
       
    }
}
