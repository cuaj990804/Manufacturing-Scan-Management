using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRUD_QRVALIDATE.Models
{
    public class Issues
    {
        [Key]
        public int issues_id { get; set; }
        public string issues_customer { get; set; }
        public string issues_master_code { get; set; }
        public string issues_juliana_code { get; set; }
        public string issues_auditor_employee_number { get; set; }
        public string issues_supervisor_employee_number { get; set; }
        public string issues_description { get; set; }
        //[Column (TypeName = "time(0)")]
        public TimeSpan issues_hour { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Column(TypeName = "date")]
        public DateTime issues_date { get; set; }
    }
}
