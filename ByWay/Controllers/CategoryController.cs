using AutoMapper;
using ByWay.Core.Services.Contracts;
using ByWay.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ByWay.Core.Entities;
using ByWay.APIs.DTOs.CategoryDtos;
using ByWay.Core.Specifications.CategorySpecifications;

namespace ByWay.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUploadImageService _uploadImageService;

        public CategoryController(IUnitOfWork unitOfWork, IMapper mapper, IUploadImageService uploadImageService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _uploadImageService = uploadImageService;
        }

        [HttpGet("Top")]
        public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll() 
        {
            var categorySpecs = new TopCategorySpecifications();

            var categories = await _unitOfWork.Repository<Category>().GetAllWithSpecAsync(categorySpecs, c => new CategoryDto
            {
                Name = c.Name,
                ImageUrl = _uploadImageService.getRelativePath(c.ImageUrl),
                CoursesNumber = c.Courses.Count()
            });

            return Ok(categories);
        }

        [HttpGet("Count")]
        public async Task<ActionResult<int>> GetCount()
        {
            var categoriesNumber = await _unitOfWork.Repository<Category>().GetCountAsync();

            return Ok(new
            {
                count = categoriesNumber
            });
        }
    }
}
