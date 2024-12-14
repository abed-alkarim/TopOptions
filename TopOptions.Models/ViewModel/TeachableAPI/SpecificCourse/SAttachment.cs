namespace TopOptions.Models.ViewModels.SpecificCourse
{
    public class SAttachment
    {
        public int id { get; set; }
        public string name { get; set; }
        public string kind { get; set; }
        public string url { get; set; }
        public string text { get; set; }
        public int position { get; set; }
        public int? file_size { get; set; }
        public string file_extension { get; set; }
    }
}