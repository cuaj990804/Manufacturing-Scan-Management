using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CRUD_QRVALIDATE.DTO
{
    public class JuliansDTO
    {
        [Key]
        public int ID { get; set; }
        public string julian_QRCode { get; set; }
        public string julian_PartNumber { get; set; }
        public string julian_Customer { get; set; }
        public string julian_EmployeeNumber { get; set; }
        public string julian_MasterCode { get; set; }
        public string julian_Base { get; set; }
        public TimeSpan julian_Time { get; set; }
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [Column(TypeName = "date")]
        public DateTime julian_date { get; set; }
    }
}
