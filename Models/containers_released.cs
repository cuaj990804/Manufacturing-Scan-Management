using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CRUD_QRVALIDATE.Models
{
    public class containers_released
    {
        [Key]
        public int ID { get; set; }
        public string container_PartNumber { get; set; }
        public string container_master { get; set; }
        public string container_EmployeeNumber { get; set; }
        public string containers_customer { get; set; }
        public int container_StandardPack { get; set; }
        public TimeSpan container_Time { get; set; }
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [Column(TypeName = "date")]
        public DateTime container_Date { get; set; }
        public int containers_Partials { get; set; }
        public string containers_Status { get; set; }
        public string container_wo { get; set; }
    }
}
