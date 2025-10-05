using System.ComponentModel.Design;
using System.Security.Claims;
using System.Security.Cryptography;
using AutoMapper;
using ByWay.APIs.DTOs.OrderDtos;
using ByWay.APIs.ErrorHandling;
using ByWay.Core;
using ByWay.Core.Constants;
using ByWay.Core.Entities;
using ByWay.Core.Services.Contracts;
using ByWay.Core.Specifications.CartSpecifications;
using ByWay.Core.Specifications.OrderSpecifications;
using MailKit.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MimeKit;

namespace ByWay.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        private readonly IEmailService _emailService;

        public OrderController(IUnitOfWork unitOfWork,
                               IMapper mapper,
                               ICacheService cacheService,
                               IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cacheService;
            _emailService = emailService;
        }

        [HttpPost]
        [Authorize(Roles = nameof(RolesConstants.User))]
        public async Task<IActionResult> CreateOrder([FromBody] OrderDto orderDto)
        {

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                // Add Payment
                var payment = _mapper.Map<Payment>(orderDto.Payment);
                await _unitOfWork.Repository<Payment>().AddWithSaveAsync(payment);

                // Add Order
                var order = _mapper.Map<Order>(orderDto);
                order.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                await _unitOfWork.Repository<Order>().AddAsync(order);
                await _unitOfWork.CompleteAsync();

                // Add Courses List To Order
                //// Check on the course are exist in CartCourse tabel or not
                var cartSpecs = new CartSpecifications(order.UserId);
                var cartCoursesIds = await _unitOfWork.Repository<Cart>().GetWithSpecAsync(cartSpecs, c => c.CartCourses.Select(cc => cc.CourseId));

                if (cartCoursesIds != null && cartCoursesIds.Any())
                {
                    foreach (var cid in cartCoursesIds)
                    {
                        var orderCourse = new OrderCourse
                        {
                            OrderId = order.Id,
                            CourseId = cid
                        };
                        await _unitOfWork.Repository<OrderCourse>().AddAsync(orderCourse);
                    }
                    await _unitOfWork.CompleteAsync();
                }

                // Remove Courses From Cart
                var cartCoursesSpecs = new CartWithCoursesSpecifications(order.UserId);
                var cart = await _unitOfWork.Repository<Cart>().GetWithSpecAsync(cartCoursesSpecs);
                if (cart == null || cart.CartCourses == null)
                    return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, $"Courses not found in the cart"));

                _unitOfWork.Repository<CartCourse>().DeleteRange(cart.CartCourses);
                await _unitOfWork.CompleteAsync();

                // Remove Cached Carts
                _cacheService.RemoveCache(CacheKeys.Cart(User.FindFirstValue(ClaimTypes.NameIdentifier)));

                await transaction.CommitAsync();

                string email = User.FindFirstValue(ClaimTypes.Email);

                await _emailService.SendEmailAsync(email, "🎉 Thank you for your purchase!", "Your courses are now available in your dashboard.\r\nBest of luck on your learning journey 🚀");

                return Ok(new {Message = "Order created successfully" });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest,"Error is occured"));
            }
            
        }

        [HttpGet("Deposit")]
        [Authorize(Roles = nameof(RolesConstants.Admin))]
        public async Task<decimal> GetCurrentMonthTotalAsync()
        {

            var ordersDepositSpecs = new OrdersDepositSpecifications();
            
            var currentMonthOrders = await _unitOfWork.Repository<Order>().GetAllWithSpecAsync(ordersDepositSpecs);

            var currentMonthDeposit = currentMonthOrders.Sum(o => o.TotalPrice + o.Tax);

            return currentMonthDeposit;
        }
    }
}

