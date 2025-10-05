using AutoMapper;
using ByWay.APIs.DTOs;
using ByWay.APIs.DTOs.InstructorDtos;
using ByWay.APIs.ErrorHandling;
using ByWay.APIs.Helpers;
using ByWay.Core;
using ByWay.Core.Constants;
using ByWay.Core.Entities;
using ByWay.Core.Services.Contracts;
using ByWay.Core.Specifications.CourseSpecifications;
using ByWay.Core.Specifications.InstructorSpecifications;
using ByWay.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ByWay.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUploadImageService _uploadImageService;
        private readonly ICacheService _cacheService;

        public InstructorController(IUnitOfWork unitOfWork,
                                    IMapper mapper,
                                    IUploadImageService uploadImageService,
                                    ICacheService cacheService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _uploadImageService = uploadImageService;
            _cacheService = cacheService;
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = nameof(RolesConstants.Admin))]
        public async Task<ActionResult<InstructorToReturnDto>> Get(int id)
        {
            // Get from db
            var instrcutorFromDb = await _unitOfWork.Repository<Instructor>().GetAsync(id);
            if (instrcutorFromDb == null)
                return NotFound(new ApiResponse(StatusCodes.Status404NotFound, "Instructor NotFount."));

            // mapping (include image resolver)
            var instructorToReturnDto = _mapper.Map<Instructor,InstructorToReturnDto>(instrcutorFromDb);

            return Ok(instructorToReturnDto);
        }

        [HttpGet]
        [Authorize(Roles = nameof(RolesConstants.Admin))]
        public async Task<ActionResult<InstructorToReturnDto>> GetAll([FromQuery] InstructorSpecParams instructorSpecParams)
        {
            // Generate Specification object
            var instructorsSpecs = new InstructorsSpecification(instructorSpecParams);

            var instructors = await _unitOfWork.Repository<Instructor>().GetAllWithSpecAsync(instructorsSpecs);
            if (instructors == null)
                return NotFound(new ApiResponse(StatusCodes.Status404NotFound, "Instructors NotFount."));

            var result = _mapper.Map<IEnumerable<InstructorHomeToReturnDto>>(instructors);

            var countSpecs = new InstructorsCountSpecification(instructorSpecParams);

            var count = await _unitOfWork.Repository<Instructor>().GetCountWitSpecAsync(countSpecs);

            return Ok(new Pagination<InstructorHomeToReturnDto>(instructorSpecParams.PageSize,instructorSpecParams.PageIndex, result, count));
        }

        [HttpGet("ForDropDown")]
        [Authorize(Roles = nameof(RolesConstants.Admin))]
        public async Task<ActionResult<IReadOnlyList<InstructorToReturnForDropDownDto>>> GetAll()
        {

            var instructors = await _unitOfWork.Repository<Instructor>().GetAllAsync(i => new InstructorToReturnForDropDownDto
            {
                Id = i.Id,
                Name = i.Name
            });

            if (instructors == null)
                return NotFound(new ApiResponse(StatusCodes.Status404NotFound, "Instructors NotFount."));

            return Ok(instructors);
        }


        [HttpGet("Top")]
        //[Authorize(Roles = nameof(RolesConstants.User))]
        public async Task<ActionResult<TopInstructorsDto>> GetTopInstructors()
        {
            // Generate Specification object
            var instructorsSpecs = new TopInstructorsWithStudentsSpecification();

            var instructors = await _unitOfWork.Repository<Instructor>().GetAllWithSpecAsync(instructorsSpecs, i => new TopInstructorsDto
            {
                Name = i.Name,
                Rate = i.Rate,
                ImageUrl = _uploadImageService.getRelativePath(i.ImageUrl),
                JobTitle = i.JobTitle,
                StudentsNumber = i.Courses.SelectMany(c => c.OrderCourses).Count()
            });

            if (instructors == null)
                return NotFound(new ApiResponse(StatusCodes.Status404NotFound, "Instructors NotFount."));

            return Ok(instructors);
        }

        [HttpGet("Count")]
        [Authorize]
        public async Task<ActionResult<int>> GetCount()
        {
            var instructorNumbers = await _unitOfWork.Repository<Instructor>().GetCountAsync();

            return Ok(new
            {
                count = instructorNumbers
            });
        }


        [HttpPost]
        [Authorize(Roles = nameof(RolesConstants.Admin))]
        public async Task<ActionResult> Add([FromForm] InstructorDto instructorDto)
        {
            if (instructorDto == null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Invalid instructor data."));

            // Handle image
            var (uploadSuccess, uploadMessage, PictureUrlFilePath) = await _uploadImageService.UploadFileAsync(instructorDto.PictureFile, "Instructors", User);
            if (!uploadSuccess)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, uploadMessage));

            // Mapping
            var instructor = _mapper.Map<Instructor>(instructorDto);
            instructor.ImageUrl = PictureUrlFilePath;

            await _unitOfWork.Repository<Instructor>().AddAsync(instructor);
            await _unitOfWork.CompleteAsync();

            return Ok(new ApiResponse(StatusCodes.Status200OK, "Instructor created successfully."));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = nameof(RolesConstants.Admin))]
        public async Task<ActionResult> Update(int id,[FromForm] InstructorDto instructorDto)
        {
            // check if null 
            if (instructorDto == null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Invalid instructor data."));

            // get instructor from db 
            var instrcutorFromDb = await _unitOfWork.Repository<Instructor>().GetAsync(id);
            if (instrcutorFromDb == null)
                return NotFound(new ApiResponse(StatusCodes.Status404NotFound, "Instructor NotFount."));

            // check if new image 
            if (instructorDto.PictureFile != null)
            {
                // Delete old image if it exists
                if (!string.IsNullOrEmpty(instrcutorFromDb.ImageUrl))
                    await _uploadImageService.DeleteFile(instrcutorFromDb.ImageUrl);

                // Upload new image
                var (uploadSuccess, uploadMessage, pictureUrlFilePath) =
                    await _uploadImageService.UploadFileAsync(instructorDto.PictureFile, "Instructors", User);

                if (!uploadSuccess)
                    return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, uploadMessage));

                instrcutorFromDb.ImageUrl = pictureUrlFilePath;
            }

            // mapping 
            instrcutorFromDb = _mapper.Map(instructorDto,instrcutorFromDb);

            // update in db 
            _unitOfWork.Repository<Instructor>().Update(instrcutorFromDb);
            await _unitOfWork.CompleteAsync();

            // Remove Cached Carts
            _cacheService.RemoveByPrefix(CacheCategories.Cart);

            return Ok(new ApiResponse(StatusCodes.Status200OK, "Instructor updated successfully."));

        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = nameof(RolesConstants.Admin))]
        public async Task<ActionResult> Delete(int id)
        {
            // Check if assigned to course
            var instructorCourseSpecs = new InstructorCourseSpecifications(id);
            var instructorCourses = await _unitOfWork.Repository<Course>().GetAllWithSpecAsync(instructorCourseSpecs);
            // if courses is buyed before
            if (instructorCourses != null && instructorCourses.Any(a => a.OrderCourses.Any()))
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Instructor can't delete, Instructor has courses buyed before"));
            
            // Get instructor from db 
            var instructor = await _unitOfWork.Repository<Instructor>().GetAsync(id);
            if (instructor == null)
                return NotFound(new ApiResponse(StatusCodes.Status404NotFound, "Instructor not found."));

            // Delete image 
            if (!string.IsNullOrEmpty(instructor.ImageUrl))
            {
                var (success, message) = await _uploadImageService.DeleteFile(instructor.ImageUrl);
                if (!success)
                    return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, message));
            }

            // Delete course images
            foreach (var course in instructorCourses)
            {
                if (!string.IsNullOrEmpty(course.ImageUrl))
                {
                    var (success, message) = await _uploadImageService.DeleteFile(course.ImageUrl);
                    if (!success)
                        return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, message));
                }
            }

            // Remove from db 
            _unitOfWork.Repository<Instructor>().Delete(instructor);
            await _unitOfWork.CompleteAsync();

            // Remove Cached Carts
            _cacheService.RemoveByPrefix(CacheCategories.Cart);

            return Ok(new ApiResponse(StatusCodes.Status200OK, "Instructor deleted successfully."));

        }
    }
}
