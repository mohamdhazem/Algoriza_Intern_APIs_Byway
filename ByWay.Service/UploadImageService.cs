using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Services.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace ByWay.Service
{
    public class UploadImageService : IUploadImageService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IConfiguration _configuration;

        public UploadImageService(IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _webHostEnvironment = webHostEnvironment;
            _configuration = configuration;
        }

        public string CombinePath(string relativePath)
        {
            return Path.Combine(_webHostEnvironment.WebRootPath, relativePath.TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        }

        public async Task<(bool Success, string Message)> DeleteFile(string relativePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(relativePath))
                    return (false, "Invalid file path");

                string fullPath = CombinePath(relativePath);

                if (!File.Exists(fullPath))
                    return (false, "File not found");

                await Task.Run(() => File.Delete(fullPath));
                return (true, "File deleted successfully");
            }
            catch (Exception ex)
            {
                return (false, $"Error deleting file: {ex.Message}");
            }
        }

        public string getRelativePath(string absolutePath)
        {
            if (string.IsNullOrEmpty(absolutePath)) 
                return null;

            var baseUrl = _configuration["BaseUrl"];
            return $"{baseUrl}/{absolutePath}";
        }

        public async Task<(bool Success, string Message, string? FilePath)> UploadFileAsync(IFormFile file, string folderName, ClaimsPrincipal? user, string? customFileName = null)
        {
            if (file == null || file.Length == 0)
                return (false, "ImageFile is empty", null);

            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif"};
            var pathExtension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(pathExtension))
                return (false, "Invalid file format. Allowed formats: .jpg, .jpeg, .png, .gif", null);

            // Validate file size (Max 5MB)
            const long maxFileSize = 5 * 1024 * 1024;
            if (file.Length > maxFileSize)
                return (false, "File size must be less than 5MB.", null);

            if (folderName.ToLower() == "courses")
            {
                // Validate image dimensions (Max 700x430 px)
                using (var image = await SixLabors.ImageSharp.Image.LoadAsync(file.OpenReadStream()))
                {
                    if (image.Width > 700 || image.Height > 430)
                    {
                        return (false, "Image dimensions must be at most 700x430 pixels.", null);
                    }
                }
            }

            // Validate folder name
            if (string.IsNullOrWhiteSpace(folderName))
                return (false, "Folder name is required.", null);

            try
            {
                folderName = Path.GetFileName(folderName);

                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, folderName);

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                // Create file name
                string extension = Path.GetExtension(file.FileName);
                string fileName = !string.IsNullOrEmpty(customFileName)
                    ? $"{customFileName}{extension}"
                    : $"{Guid.NewGuid()}{extension}";

                string filePath = Path.Combine(uploadsFolder, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Return relative path for DB
                string relativePath = Path.Combine(folderName, fileName).Replace("\\", "/");

                return (true, "File uploaded successfully", relativePath);
            }
            catch (Exception ex)
            {
                return (false, $"Error uploading file: {ex.Message}", null);
            }

        }
    }
}
