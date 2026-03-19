namespace CodePulse.API.Models.Domain
{
    public class BlogPost
    {
        public Guid Id { get; set; }
        public String Title { get; set; }
        public String ShortDescription { get; set; }
        public String Content { get; set; }
        public String FuturedImageURL { get; set; }
        public String URLHandler { get; set; }
        public DateTime PublishedDate { get; set; }
        public String Auther { get; set; }
        public bool IsVisible { get; set; }

        public ICollection<Category>  Categories { get; set; }
    }
}
