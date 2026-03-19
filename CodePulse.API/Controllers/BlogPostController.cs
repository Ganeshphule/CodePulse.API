using CodePulse.API.Models.Domain;
using CodePulse.API.Models.DTO;
using CodePulse.API.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogPostController : ControllerBase
    {
        private readonly IBlogPostRepository _blogPostRepository;
        private readonly ICategoryRepository _categoryRepository;

        public BlogPostController(IBlogPostRepository blogPostRepository, ICategoryRepository categoryRepository)
        {
            _blogPostRepository = blogPostRepository;
            _categoryRepository = categoryRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllBlogPost()
        {
            var blogPosts = await _blogPostRepository.GetAllAsync();

            var response = new List<BlogPostDTO>();
            {
                foreach (var blogPost in blogPosts)
                {
                    response.Add(new BlogPostDTO
                    {
                        Id = blogPost.Id,
                        Title = blogPost.Title,
                        Content = blogPost.Content,
                        URLHandle = blogPost.URLHandler,
                        ShortDescription = blogPost.ShortDescription,
                        FeaturedImageURL = blogPost.FuturedImageURL,
                        PublishedDate = blogPost.PublishedDate,
                        Author = blogPost.Auther,
                        IsVisible = blogPost.IsVisible,
                        Categories = blogPost.Categories.Select(x => new CategoryDTO
                        {
                            Id = x.Id,
                            Name = x.Name,
                            URLHandle = x.URLHandle
                        }).ToList()
                    });
                }
            }
            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles ="Writer")]
        public async Task<IActionResult> CreateBlogPost([FromBody] CreateBlogPostRequestDTO request)
        {
            var blogPost = new BlogPost
            {
                Title = request.Title,
                Content = request.Content,
                URLHandler = request.UrlHandle,
                ShortDescription = request.ShortDescription,
                FuturedImageURL = request.FeaturedImageUrl,
                PublishedDate = request.PublishedDate,
                Auther = request.Author,
                IsVisible = request.IsVisible,
                Categories = new List<Category>()
            };
            foreach (var caregoryguid in request.Categories)
            {
                var existingCategory = await _categoryRepository.GetById(caregoryguid);
                if (existingCategory is not null)
                {
                    blogPost.Categories.Add(existingCategory);
                }
            }
            blogPost = await _blogPostRepository.CreateAsync(blogPost);

            var response = new BlogPostDTO
            {
                Id = blogPost.Id,
                Title = blogPost.Title,
                Content = blogPost.Content,
                URLHandle = blogPost.URLHandler,
                ShortDescription = blogPost.ShortDescription,
                FeaturedImageURL = blogPost.FuturedImageURL,
                PublishedDate = blogPost.PublishedDate,
                Author = blogPost.Auther,
                IsVisible = blogPost.IsVisible,
                Categories = blogPost.Categories.Select(x => new CategoryDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    URLHandle = x.URLHandle
                }).ToList()
            };
            return Ok(response);
        }
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetBlogPostById([FromRoute] Guid id)
        {
            var blogPost = await _blogPostRepository.GetIdByAsync(id);
            if (blogPost is null)
            {
                return NotFound();
            }

            var response = new BlogPostDTO
            {
                Id = blogPost.Id,
                Title = blogPost.Title,
                Content = blogPost.Content,
                URLHandle = blogPost.URLHandler,
                ShortDescription = blogPost.ShortDescription,
                FeaturedImageURL = blogPost.FuturedImageURL,
                PublishedDate = blogPost.PublishedDate,
                Author = blogPost.Auther,
                IsVisible = blogPost.IsVisible,
                Categories = blogPost.Categories.Select(x => new CategoryDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    URLHandle = x.URLHandle
                }).ToList()
            };
            return Ok(response);
        }

        [HttpPut]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> UpdateBlogPostById([FromRoute] Guid id, UpdateBlogPostRequestDto request)
        {
            var blogPost = new BlogPost
            {
                Id = id,
                Title = request.Title,
                Content = request.Content,
                URLHandler = request.UrlHandle,
                ShortDescription = request.ShortDescription,
                FuturedImageURL = request.FeaturedImageUrl,
                PublishedDate = request.PublishedDate,
                Auther = request.Author,
                IsVisible = request.IsVisible,
                Categories = new List<Category>()
            };
            foreach (var caregoryguid in request.Categories)
            {
                var existingCategory = await _categoryRepository.GetById(caregoryguid);
                if (existingCategory is not null)
                {
                    blogPost.Categories.Add(existingCategory);
                }
            }
            var updateBlogPost = await _blogPostRepository.UpdateAsync(blogPost);
            if (updateBlogPost == null)
            {
                return NotFound();
            }
            var response = new BlogPostDTO
            {
                Id = blogPost.Id,
                Title = blogPost.Title,
                Content = blogPost.Content,
                URLHandle = blogPost.URLHandler,
                ShortDescription = blogPost.ShortDescription,
                FeaturedImageURL = blogPost.FuturedImageURL,
                PublishedDate = blogPost.PublishedDate,
                Author = blogPost.Auther,
                IsVisible = blogPost.IsVisible,
                Categories = blogPost.Categories.Select(x => new CategoryDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    URLHandle = x.URLHandle
                }).ToList()
            };
            return Ok(response);

        }

        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> DeleteBlogPost([FromRoute] Guid id)
        {
            var deleteBlogPost = await _blogPostRepository.DeleteAsync(id);
            if (deleteBlogPost == null)
            {
                return NotFound();
            }
            var response = new BlogPostDTO
            {
                Id = deleteBlogPost.Id,
                Title = deleteBlogPost.Title,
                Content = deleteBlogPost.Content,
                URLHandle = deleteBlogPost.URLHandler,
                ShortDescription = deleteBlogPost.ShortDescription,
                FeaturedImageURL = deleteBlogPost.FuturedImageURL,
                PublishedDate = deleteBlogPost.PublishedDate,
                Author = deleteBlogPost.Auther,
                IsVisible = deleteBlogPost.IsVisible,
            };
            return Ok(response);
        }

        [HttpGet]
        [Route("{urlHandle}")]
        public async Task<IActionResult> GetBlogPostByUrlHandle([FromRoute] string urlHandle)
        { 
            var blogPost= await _blogPostRepository.GetByUrlHandleAsync(urlHandle);
            if (blogPost is null)
            {
                return NotFound();
            }

            var response = new BlogPostDTO
            {
                Id = blogPost.Id,
                Title = blogPost.Title,
                Content = blogPost.Content,
                URLHandle = blogPost.URLHandler,
                ShortDescription = blogPost.ShortDescription,
                FeaturedImageURL = blogPost.FuturedImageURL,
                PublishedDate = blogPost.PublishedDate,
                Author = blogPost.Auther,
                IsVisible = blogPost.IsVisible,
                Categories = blogPost.Categories.Select(x => new CategoryDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    URLHandle = x.URLHandle
                }).ToList()
            };
            return Ok(response);
        }
    }
}
