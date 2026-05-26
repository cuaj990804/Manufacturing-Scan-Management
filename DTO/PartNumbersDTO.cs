using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using CRUD_QRVALIDATE.Models;

namespace CRUD_QRVALIDATE.DTO
{
    public class PartNumbersDTO
    {
        [Key]
        [Column("partnumber_id")]
        public int partnumber_id { get; set; }

        [Column("partnumber")]
        public string partnumber { get; set; }

        [Column("partnumber_program")]
        public string partnumber_program { get; set; }

        [Column("partnumber_description")]
        public string partnumber_description { get; set; }

        [Column("partnumber_uom")]
        public string partnumber_uom { get; set; }
        [Column("partnumber_po")]
        public string partnumber_po { get; set; }


        [Column("partnumber_revision")]
        public string partnumber_revision { get; set; }

        [Column("partnumber_type")]
        public string partnumber_type { get; set; }

        [Column("partnumber_color")]
        public string partnumber_color { get; set; }

        [Column("partnumber_state")]
        public string partnumber_state { get; set; }

        [Column("customer_id")]
        public int customer_id { get; set; }
        [ForeignKey("customer_id")]
        public CustomerDTO Customer { get; set; }  // Propiedad de navegación

        [Column("supplier_id")]
        public int supplier_id { get; set; }
        [Column("partnumber_test")]
        public string partnumber_test { get; set; }

    }
}
