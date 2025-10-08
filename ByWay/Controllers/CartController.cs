using AutoMapper;
using ByWay.Core.Services.Contracts;
using ByWay.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ByWay.APIs.DTOs.CourseDtos;
using ByWay.APIs.ErrorHandling;
using ByWay.Core.Entities;
using ByWay.Core.Specifications.CourseSpecifications;
using ByWay.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using ByWay.Core.Specifications.CartSpecifications;
using Microsoft.AspNetCore.Authorization;
using ByWay.Core.Constants;
using ByWay.APIs.DTOs.CartDtos;
using Microsoft.Extensions.Caching.Memory;
using Azure.Identity;

namespace ByWay.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUploadImageService _uploadImageService;
        private readonly ICacheService _cacheService;

        public CartController(UserManager<AppUser> userManager,
                              IUnitOfWork unitOfWork, 
                              IMapper mapper, 
                              IUploadImageService uploadImageService,
                              ICacheService cacheService)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _uploadImageService = uploadImageService;
            _cacheService = cacheService;
        }

       
        [HttpPost("Courses/{courseId:int}")]
        [Authorize(Roles = nameof(RolesConstants.User))]
        public async Task<ActionResult> AddToCart(int courseId)
        {
            // get current userId
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized));

            // Check Existing course
            var courseExists = await _unitOfWork.Repository<Course>().GetAsync(courseId);
            if (courseExists == null)
                return NotFound(new ApiResponse(StatusCodes.Status404NotFound, "Course not found"));

            // Check Existing cart
            var cartSpecs = new CartSpecifications(userId);
            var existingCartFromDb = await _unitOfWork.Repository<Cart>().GetWithSpecAsync(cartSpecs);

            Cart cart;

            if (existingCartFromDb == null)
            {
                // first time ==> will create new cart 
                cart = new Cart 
                { 
                    UserId = userId
                };

                cart = await _unitOfWork.Repository<Cart>().AddWithSaveAsync(cart);
            }
            else
            {
                // Already Existing cart
                cart = existingCartFromDb;
            }

            var cartCourse = new CartCourse
            {
                CartId = cart.Id,
                CourseId = courseId
            };

            // check if course is exist in cart 
            var checkCourseExistingSpecs = new CheckCourseExistingSpecifications(cartCourse.CartId,cartCourse.CourseId);

            var existingCourse = await _unitOfWork.Repository<CartCourse>().GetWithSpecAsync(checkCourseExistingSpecs);
            if (existingCourse != null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Course is already exist in cart"));

            await _unitOfWork.Repository<CartCourse>().AddAsync(cartCourse);
            await _unitOfWork.CompleteAsync();
            _cacheService.RemoveCache(CacheKeys.Cart(userId));

            var countSpecs = new CartCoursesSpecifications(cart.Id);
            var cartCoursesCount = await _unitOfWork.Repository<CartCourse>().GetCountWitSpecAsync(countSpecs);

            return Ok(new
            {
                status = StatusCodes.Status200OK,
                message = "Course added to cart",
                cartCourseCount = cartCoursesCount
            });
        }


        [HttpGet("Courses")]
        [Authorize(Roles = nameof(RolesConstants.User))]
        public async Task<ActionResult<IReadOnlyList<CartDto>>> GetCourses()
        {
            // get current userId
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized));

            // Get Cached
            string cacheKey = CacheKeys.Cart(userId);

            var cachedCart = _cacheService.GetCache<CartDto>(cacheKey);
            if (cachedCart != null)
                return Ok(cachedCart);

            // get cart id 
            var cartSpecs = new CartSpecifications(userId);
            var existingCartFromDb = await _unitOfWork.Repository<Cart>().GetWithSpecAsync(cartSpecs);
            if (existingCartFromDb == null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest,"Cart Is Empty"));


            // get course list from cart
            var cartCoursesSpecs = new CartCoursesSpecifications(existingCartFromDb.Id);
            var cartCourses = await _unitOfWork.Repository<CartCourse>().GetAllWithSpecAsync(cartCoursesSpecs, c => new CourseCardDto()
            {
                Id = c.Course.Id,
                Name = c.Course.Name,
                ImageUrl = _uploadImageService.getRelativePath(c.Course.ImageUrl),
                Level = c.Course.Level,
                Cost = c.Course.Cost,
                TotalHours = c.Course.TotalHours,
                TotalLectures = c.Course.Contents.Sum(content => content.LecturesNumber),
                Rate = c.Course.Rate,
                InstructorName = c.Course.Instructor.Name,
                CategoryName = c.Course.Category.Name
            });

            if (cartCourses == null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Cart Is Empty"));

            var price = cartCourses.Sum(c => c.Cost);
            var Tax = price * 0.15m;

            var cartDto = new CartDto
            {
                Courses = cartCourses.ToList(),
                Price = price,
                Tax = Tax,
                Total = price + Tax
            };

            // Set Cache
            _cacheService.SetCache(cacheKey, cartDto, TimeSpan.FromHours(10));

            return Ok(cartDto);
        }

        [HttpGet("Count")]
        [Authorize(Roles = nameof(RolesConstants.User))]
        public async Task<ActionResult<int>> GetCoursesCount()
        {
            // get current userId
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized));

            // Get Cached
            string cacheKey = CacheKeys.Cart(userId);

            var cachedCart = _cacheService.GetCache<CartDto>(cacheKey);
            if (cachedCart != null)
                return Ok(cachedCart.Courses.Count());

            // get cart id 
            var cartSpecs = new CartSpecifications(userId);
            var existingCartFromDb = await _unitOfWork.Repository<Cart>().GetWithSpecAsync(cartSpecs);
            if (existingCartFromDb == null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Cart Is Empty"));


            var countSpecs = new CartCoursesSpecifications(existingCartFromDb.Id);
            var cartCoursesCount = await _unitOfWork.Repository<CartCourse>().GetCountWitSpecAsync(countSpecs);

            return Ok(cartCoursesCount);
        }


        [HttpGet("IsAddedToCart/{courseId:int}")]
        [Authorize(Roles = nameof(RolesConstants.User))]
        public async Task<ActionResult<bool>> CheckCourseIsAddedTOCart(int courseId)
        {
            // get current userId
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized));

            // get cart id 
            var cartSpecs = new CartSpecifications(userId);
            var existingCartFromDb = await _unitOfWork.Repository<Cart>().GetWithSpecAsync(cartSpecs);
            if (existingCartFromDb == null)
                return Ok(false);

            // check if course is exist in cart 
            var checkCourseExistingSpecs = new CheckCourseExistingSpecifications(existingCartFromDb.Id, courseId);

            var existingCourse = await _unitOfWork.Repository<CartCourse>().GetWithSpecAsync(checkCourseExistingSpecs);
            if (existingCourse != null)
                return Ok(true);

            return Ok(false);
        }


        [HttpDelete("Courses/{courseId:int}")]
        [Authorize(Roles = nameof(RolesConstants.User))]
        public async Task<ActionResult> RemoveCourseFromCart(int courseId)
        {
            // get current userId
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized));

            // get cart id 
            var cartSpecs = new CartSpecifications(userId);
            var CartFromDb = await _unitOfWork.Repository<Cart>().GetWithSpecAsync(cartSpecs);
            if (CartFromDb == null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Cart Is Empty"));

            // access many-many table ==> CartCourse and remove the row
            var checkCourseExistingSpecs = new CheckCourseExistingSpecifications(CartFromDb.Id, courseId);
            var cartCourse = await _unitOfWork.Repository<CartCourse>().GetWithSpecAsync(checkCourseExistingSpecs);
            if (cartCourse == null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Course Not In Cart"));

            _unitOfWork.Repository<CartCourse>().Delete(cartCourse);
            await _unitOfWork.CompleteAsync();
            _cacheService.RemoveCache(CacheKeys.Cart(userId));

            var countSpecs = new CartCoursesSpecifications(CartFromDb.Id);
            var cartCoursesCount = await _unitOfWork.Repository<CartCourse>().GetCountWitSpecAsync(countSpecs);

            return Ok(new
            {
                status = StatusCodes.Status200OK,
                message = "Course removed from cart",
                cartCourseCount = cartCoursesCount
            });
        }
    }
}
