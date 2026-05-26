using System.ComponentModel.DataAnnotations.Schema;

namespace CRUD_QRVALIDATE.Models
{
    public class JulianTestView
    {
        public int ID { get; set; }
        [Column("Julian Code")]
        public string JulianCode { get; set; }
        [Column("Base Code")]
        public string BaseCode { get; set; }
        public string julian_PartNumber { get; set; }
        public string julian_Customer { get; set; }
        public string julian_EmployeeNumber { get; set; }
        public DateTime julian_Date { get; set; }
        public TimeSpan julian_Time { get; set; }
        public string julian_MasterCode { get; set; }
        public string julian_Test { get; set; }
    }
}
