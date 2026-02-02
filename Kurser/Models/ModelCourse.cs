namespace Kurser.Models
{
    public class ModelCourse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Teacher { get; set; }
        public int DurationInWeeks { get; set; }
        public string Description { get; set; }
    }
}
