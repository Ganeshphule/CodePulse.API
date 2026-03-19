using CodePulse.API.Models.Domain;
using CodePulse.API.Models.DTO;
using CodePulse.API.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository _imageRepository;
        public ImagesController(IImageRepository imageRepository) 
        {
            _imageRepository= imageRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllImages()
        {
            var image= await _imageRepository.GetAllImages();

            var response=new List<BlogImageDto>();
            foreach (var item in image)
            {
                response.Add(new BlogImageDto
                {
                    Id = item.Id,
                    FileName = item.FileName,
                    Url = item.Url,
                    Title = item.Title,
                    DateCreated = item.DateCreated,
                    FileExtension = item.FileExtension
                });
            }
            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> UploadImage(IFormFile file, [FromForm] string fileName, [FromForm] string title)
        {
            ValidateFileUpload(file);
            if (ModelState.IsValid)
            {

                var blogImage = new BlogImage
                {
                  FileExtension = Path.GetExtension(file.FileName).ToLower(),
                  FileName = fileName,
                  Title=title,
                  DateCreated = DateTime.Now,
                };
                blogImage=await _imageRepository.Upload(file,blogImage);

                var response = new BlogImageDto
                {
                Id=blogImage.Id,
                FileName=blogImage.FileName,
                Url=blogImage.Url,
                Title=blogImage.Title,
                DateCreated= blogImage.DateCreated,
                FileExtension= blogImage.FileExtension,
                };
                return Ok(response);
            }
            return BadRequest();
        }
        
        private void ValidateFileUpload(IFormFile file)
        {
            var allowedExtension = new string[] { ".jpg", ".jpeg", ".png" };
            if (!allowedExtension.Contains(Path.GetExtension(file.FileName).ToLower()))
            {
                ModelState.AddModelError("file", "unsuported file format");
            }
            if (file.Length > 10485760)
            {
                ModelState.AddModelError("file", "File Size Not Valid More than 10MB");
            }
        }
    }
}
