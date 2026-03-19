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
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        //https://localhost:7241/api/Category
        [HttpPost]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> CreateCategory(CreateCategoryRequestDTO request)
        {
            var category = new Category
            {
                Name = request.Name,
                URLHandle = request.URLHandle
            };
            await _categoryRepository.CreateAsync(category);
            var response = new CategoryDTO
            {
                Id = category.Id,
                Name = request.Name,
                URLHandle = request.URLHandle
            };
            return Ok(response);
        }

        [HttpGet]
       
        public async Task<IActionResult> GetAllCategories()
        { 
          var categories= await _categoryRepository.GetAllAsync();

            var response =new List<CategoryDTO>();
            foreach (var category in categories)
            {
               response.Add(new CategoryDTO
                {
                Id=category.Id,
                Name = category.Name,
                URLHandle = category.URLHandle
                });
            }
            return Ok(response);
        }
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetCategoryById([FromRoute]Guid id)
        { 
         var existingCategory= await _categoryRepository.GetById(id);
            if (existingCategory is null)
            { 
                return NotFound();
            }
            var responce = new CategoryDTO {
            Id= existingCategory.Id,
            Name = existingCategory.Name,
            URLHandle = existingCategory.URLHandle
            };
            return Ok(responce);
        }
        [HttpPut]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> EditCategory([FromRoute] Guid id,UpdateCategoryRequestDTO request)
        {
            var category = new Category
            {
            Id=id,
            Name=request.Name,
            URLHandle = request.URLHandle
            };
            category= await _categoryRepository.UpdateAsync(category);
            if (category == null)
            {
                return NotFound();
            }
            var responce = new CategoryDTO
            {
                Id= category.Id,
                Name= category.Name,
                URLHandle = category.URLHandle
            };
            return Ok(responce);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> DeleteCategory([FromRoute] Guid id)
        { 
          var category =await _categoryRepository.DeleteAsync(id);
            if (category is null)
            {
                return NotFound();
            }
            var responce = new CategoryDTO
            { 
            Id=category.Id,
            Name=category.Name,
            URLHandle = category.URLHandle
            };
            return Ok(responce);
        }
    }
}
