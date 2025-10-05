using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Security.Claims;
using System.Text.Json;
using AutoMapper;
using ByWay.APIs.DTOs;
using ByWay.APIs.DTOs.CourseDtos;
using ByWay.APIs.DTOs.InstructorDtos;
using ByWay.APIs.ErrorHandling;
using ByWay.Core;
using ByWay.Core.Constants;
using ByWay.Core.Entities;
using ByWay.Core.Entities.Identity;
using ByWay.Core.Services.Contracts;
using ByWay.Core.Specifications.CourseSpecifications;
using ByWay.Core.Specifications.InstructorSpecifications;
using ByWay.Core.Specifications.OrderSpecifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders.Composite;

namespace ByWay.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUploadImageService _uploadImageService;
        private readonly ICacheService _cacheService;
        private readonly UserManager<AppUser> _userManager;

        public CourseController(IUnitOfWork unitOfWork,
                                IMapper mapper,
                                IUploadImageService uploadImageService,
                                ICacheService cacheService,
                                UserManager<AppUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _uploadImageService = uploadImageService;
            _cacheService = cacheService;
            _userManager = userManager;
        }

        // For Admin
        [HttpGet("{id:int}")]
        [Authorize(Roles = nameof(RolesConstants.Admin))]
        public async Task<ActionResult<CourseToReturnDto>> Get(int id)
        {
            var courseSpecs = new CourseWithContentSpecification(id);

            var course = await _unitOfWork.Repository<Course>().GetWithSpecAsync(courseSpecs);
            if (course == null)
                return NotFound(new ApiResponse(StatusCodes.Status404NotFound, "Course not found."));

            var result = _mapper.Map<CourseToReturnDto>(course);
            return Ok(result);
        }

        // For Admin
        [HttpGet("ForDashboard")]
        [Authorize(Roles = nameof(RolesConstants.Admin))]
        public async Task<ActionResult<Pagination<CourseCardDto>>> GetAll([FromQuery] CourseDashboardSpecParams courseSpecParams)
        {
            var spec = new CourseForDashboardSpecification(courseSpecParams);

            var courses = await _unitOfWork.Repository<Course>().GetAllWithSpecAsync(spec, c => new CourseCardDto
            {
                Id = c.Id,
                Name = c.Name,
                ImageUrl = _uploadImageService.getRelativePath(c.ImageUrl),
                Level = c.Level,
                Cost = c.Cost,
                TotalHours = c.TotalHours,
                TotalLectures = c.Contents.Sum(content => content.LecturesNumber),
                Rate = c.Rate,
                InstructorName = c.Instructor.Name,
                CategoryName = c.Category.Name
            });

            var result = _mapper.Map<IReadOnlyList<CourseCardDto>>(courses);

            var countSpec = new CoursesCountSpecification(courseSpecParams);
            var count = await _unitOfWork.Repository<Course>().GetCountWitSpecAsync(countSpec);

            return Ok(new Pagination<CourseCardDto>(courseSpecParams.PageSize, courseSpecParams.PageIndex, result, count));
        }

        // For User
        [HttpGet("ForUser")]
        //[Authorize(Roles = nameof(RolesConstants.User))]
        public async Task<ActionResult<Pagination<CourseCardDto>>> GetAll([FromQuery] CourseForUserSpecParams courseSpecParams)
        {
            var spec = new CourseForUserSpecifications(courseSpecParams);

            var courses = await _unitOfWork.Repository<Course>().GetAllWithSpecAsync(spec, c => new CourseCardDto
            {
                Id = c.Id,
                Name = c.Name,
                ImageUrl = _uploadImageService.getRelativePath(c.ImageUrl),
                Level = c.Level,
                Cost = c.Cost,
                TotalHours = c.TotalHours,
                TotalLectures = c.Contents.Sum(content => content.LecturesNumber),
                Rate = c.Rate,
                InstructorName = c.Instructor.Name,
                CategoryName = c.Category.Name
            });

            var result = _mapper.Map<IReadOnlyList<CourseCardDto>>(courses);

            var countSpec = new CoursesCountForUserSpecification(courseSpecParams);
            var count = await _unitOfWork.Repository<Course>().GetCountWitSpecAsync(countSpec);

            return Ok(new Pagination<CourseCardDto>(courseSpecParams.PageSize, courseSpecParams.PageIndex, result, count));
        }


        // For User
        [HttpGet("Top")]
        //[Authorize(Roles = nameof(RolesConstants.User))]
        public async Task<ActionResult<IReadOnlyList<CourseCardDto>>> GetTopCourses()
        {
            var spec = new TopCoursesSpecification();
            var courses = await _unitOfWork.Repository<Course>().GetAllWithSpecAsync(spec, c => new CourseCardDto
            {
                Id = c.Id,
                Name = c.Name,
                ImageUrl = _uploadImageService.getRelativePath(c.ImageUrl),
                Level = c.Level,
                Cost = c.Cost,
                TotalHours = c.TotalHours,
                TotalLectures = c.Contents.Sum(content => content.LecturesNumber),
                Rate = c.Rate,
                InstructorName = c.Instructor.Name,
                CategoryName = c.Category.Name
            });

            return Ok(courses);
        }

        // For User
        [HttpGet("Details/{id:int}")]
        //[Authorize(Roles = nameof(RolesConstants.User))]
        public async Task<ActionResult<CourseDetailsWithRelatedDto>> GetCourseDetails(int id)
        {
            var courseDetailsSpecs = new CourseDetailsSpecifications(id);

            var courseDetails = await _unitOfWork.Repository<Course>().GetWithSpecAsync(courseDetailsSpecs, c => new CourseDetailsDto
            {
                Id = c.Id,
                Name = c.Name,
                ImageUrl = _uploadImageService.getRelativePath(c.ImageUrl),
                Level = c.Level,
                Cost = c.Cost,
                Description = c.Description,
                Certification = c.Certification,
                Rate = c.Rate,
                TotalHours = c.TotalHours,
                TotalLectures = c.Contents.Sum(content => content.LecturesNumber),
                CategoryId = c.Category.Id,
                CategoryName = c.Category.Name,
                CategoryImage = _uploadImageService.getRelativePath(c.Category.ImageUrl),
                InstructorName = c.Instructor.Name,
                InstructorImage = _uploadImageService.getRelativePath(c.Instructor.ImageUrl),
                InstructorJobTitle = c.Instructor.JobTitle,
                InstructorDescription = c.Instructor.Description,
                InstructorCourses = c.Instructor.Courses.Count(),
                InstructorStudents = c.Instructor.Courses.SelectMany(course => course.OrderCourses).Count(),
                Contents = c.Contents.Select(content => new ContentDto
                {
                    Name = content.Name,
                    LecturesNumber = content.LecturesNumber,
                    Time = content.Time
                }).ToList(),


            });

            if (courseDetails == null)
                return NotFound(new ApiResponse(StatusCodes.Status404NotFound, "Course not found."));

            // Related Courses
            var relatedCoursesSpecs = new RelatedCoursesSpecifications(courseDetails.CategoryId, id);
            
            var relatedCourses = await _unitOfWork.Repository<Course>().GetAllWithSpecAsync(relatedCoursesSpecs, c => new CourseCardDto
            {
                Id = c.Id,
                Name = c.Name,
                ImageUrl = _uploadImageService.getRelativePath(c.ImageUrl),
                Level = c.Level,
                Cost = c.Cost,
                TotalHours = c.TotalHours,
                TotalLectures = c.Contents.Sum(content => content.LecturesNumber),
                Rate = c.Rate,
                InstructorName = c.Instructor.Name,
                CategoryName = c.Category.Name
            });

            var courseDetailsWithRelatedDto = new CourseDetailsWithRelatedDto
            {
                Course = courseDetails,
                RelatedCourses = relatedCourses?.ToList() ?? new List<CourseCardDto>()
            };

            return Ok(courseDetailsWithRelatedDto);
        }

        // For Admin
        [HttpGet("Count")]
        [Authorize(Roles = nameof(RolesConstants.Admin))]
        public async Task<ActionResult<int>> GetCount()
        {
            var coursesNumber = await _unitOfWork.Repository<Course>().GetCountAsync();

            return Ok(new
            {
                count = coursesNumber
            });
        }

        // For Admin
        [HttpPost]
        [Authorize(Roles = nameof(RolesConstants.Admin))]
        public async Task<ActionResult> Add([FromForm] CourseDto courseDto)
        {
            if (courseDto == null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Invalid course data."));

            // validate contents
            List<ContentDto>? deserializedContents;
            try
            {
                deserializedContents = JsonSerializer.Deserialize<List<ContentDto>>(courseDto.ContentsJson);
            }
            catch
            {
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Invalid contents format."));
            }

            if (deserializedContents == null || !deserializedContents.Any())
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "At least one content is required."));

            foreach (var content in deserializedContents)
                Validator.ValidateObject(content, new ValidationContext(content), true);

            // Upload image
            var (success, message, path) = await _uploadImageService.UploadFileAsync(courseDto.ImageFile, "Courses", User);
            if (!success)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, message));

            var contents = _mapper.Map<List<Content>>(deserializedContents);

            var course = _mapper.Map<Course>(courseDto);

            course.ImageUrl = path;
            course.Contents = contents;

            await _unitOfWork.Repository<Course>().AddAsync(course);
            await _unitOfWork.CompleteAsync();

            return Ok(new ApiResponse(StatusCodes.Status200OK, "Course created successfully."));
        }

        // For Admin
        [HttpPut("{id:int}")]
        [Authorize(Roles = nameof(RolesConstants.Admin))]
        public async Task<ActionResult> Update(int id, [FromForm] CourseForUpdateDto courseDto)
        {
            if (courseDto == null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Invalid course data."));

            // Check if the course is buyed before 
            var orderCourseSpecs = new OrderCourseSpecicfications(id);
            var orderCourse = await _unitOfWork.Repository<OrderCourse>().GetWithSpecAsync(orderCourseSpecs);
            if (orderCourse != null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Course is buyed, can't be updated"));

            var courseWithContentsSpecs = new CourseWithContentsSpecifications(id);
            var courseFromDb = await _unitOfWork.Repository<Course>().GetWithSpecAsync(courseWithContentsSpecs);
            if (courseFromDb == null)
                return NotFound(new ApiResponse(StatusCodes.Status404NotFound, "Course not found."));

            // Check for new image
            if (courseDto.ImageFile != null)
            {
                // Delete old image if exists
                if (!string.IsNullOrEmpty(courseFromDb.ImageUrl))
                    await _uploadImageService.DeleteFile(courseFromDb.ImageUrl);

                var (success, message, path) = await _uploadImageService.UploadFileAsync(courseDto.ImageFile, "Courses", User);
                if (!success)
                    return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, message));

                courseFromDb.ImageUrl = path;
            }

            // Validate contents
            List<ContentDto>? deserializedContents = null;
            if (!string.IsNullOrEmpty(courseDto.ContentsJson))
            {
                try
                {
                    deserializedContents = JsonSerializer.Deserialize<List<ContentDto>>(courseDto.ContentsJson);
                }
                catch
                {
                    return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Invalid contents format."));
                }

                if (deserializedContents == null || !deserializedContents.Any())
                    return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "At least one content is required."));

                foreach (var content in deserializedContents)
                    Validator.ValidateObject(content, new ValidationContext(content), true);

                var contents = _mapper.Map<List<Content>>(deserializedContents);
                courseFromDb.Contents = contents;
            }

            // Map updates
            courseFromDb = _mapper.Map(courseDto, courseFromDb);

            _unitOfWork.Repository<Course>().Update(courseFromDb);
            await _unitOfWork.CompleteAsync();

            // Remove cached cart 
            _cacheService.RemoveByPrefix(CacheCategories.Cart);

            return Ok(new ApiResponse(StatusCodes.Status200OK, "Course updated successfully."));
        }

        // For Admin
        [HttpDelete("{id:int}")]
        [Authorize(Roles = nameof(RolesConstants.Admin))]
        public async Task<ActionResult> Delete(int id)
        {
            var course = await _unitOfWork.Repository<Course>().GetAsync(id);
            if (course == null)
                return NotFound(new ApiResponse(StatusCodes.Status404NotFound, "Course not found."));

            // Check if the course is buyed before 
            var orderCourseSpecs = new OrderCourseSpecicfications(id);
            var orderCourse = await _unitOfWork.Repository<OrderCourse>().GetWithSpecAsync(orderCourseSpecs);
            if (orderCourse != null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Course is buyed, can't be updated"));

            // Delete image if exists
            if (!string.IsNullOrEmpty(course.ImageUrl))
                await _uploadImageService.DeleteFile(course.ImageUrl);

            _unitOfWork.Repository<Course>().Delete(course);
            await _unitOfWork.CompleteAsync();

            // Remove cached cart 
            _cacheService.RemoveByPrefix(CacheCategories.Cart);

            return Ok(new ApiResponse(StatusCodes.Status200OK, "Course deleted successfully."));
        }
    }
}
