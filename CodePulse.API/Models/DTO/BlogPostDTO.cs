namespace CodePulse.API.Models.DTO
{
    public class BlogPostDTO
    {
        public Guid Id { get; set; }
        public String Title { get; set; }
        public String ShortDescription { get; set; }
        public String Content { get; set; }
        public String FeaturedImageURL { get; set; }
        public String URLHandle { get; set; }
        public DateTime PublishedDate { get; set; }
        public String Author { get; set; }
        public bool IsVisible { get; set; }

        public List<CategoryDTO> Categories { get; set; } = new List<CategoryDTO>();
    }
}
