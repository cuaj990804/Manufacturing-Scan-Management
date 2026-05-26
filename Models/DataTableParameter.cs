namespace CRUD_QRVALIDATE.Models
{
    public class DataTableParameter
    {
        public int draw { get; set; }
        public int start { get; set; }
        public int length { get; set; }
        public DataTableSearch search { get; set; }
    }
    public class DataTableSearch
    {
        public string value { get; set; }
    }
}
