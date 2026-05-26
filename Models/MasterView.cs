using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRUD_QRVALIDATE.Models
{
    public class MasterView
    {
        [Column("customer")]
        public string Customer { get; set; }

        [Column("partnumber")]
        public string PartNumber { get; set; }

        [Column("partnumber_program")]
        public string PartNumberProgram { get; set; }

        [Column("partnumber_description")]
        public string PartNumberDescription { get; set; }

        [Column("partnumber_uom")]
        public string PartNumberUOM { get; set; }
        [Column("partnumber_po")]
        public string partnumber_po { get; set; }

        [Column("partnumber_revision")]
        public string PartNumberRevision { get; set; }

        [Column("partnumber_state")]
        public string PartNumberState { get; set; }

        [Column("customer_name")]
        public string CustomerName { get; set; }

        [Column("customer_plantnumber")]
        public string CustomerPlantNumber { get; set; }

        [Column("customer_address")]
        public string CustomerAddress { get; set; }
        [Column("customer_address2")]
        public string customer_address2 { get; set; }

        [Column("supplier_name")]
        public string SupplierName { get; set; }

        [Column("supplier_address")]
        public string SupplierAddress { get; set; }

        [Column("supplier_address2")]
        public string SupplierAddress2 { get; set; }

        [Column("partnumber_type")]
        public string PartNumberType { get; set; }
        
    }
}
