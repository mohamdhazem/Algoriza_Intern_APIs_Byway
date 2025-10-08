using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using Microsoft.IdentityModel.Tokens;

namespace ByWay.Repository.Data
{
    public class AppContextSeed
    {
        public static async Task SeedAsync(ApplicationContext context)
        {
            string basePath = Path.Combine(AppContext.BaseDirectory, "Data", "SeedingFiles");

            if (context.Instructors.Count() == 0)
            {
                var instructorsData = File.ReadAllText(Path.Combine(basePath, "Instructors.json"));
                var instructors = JsonSerializer.Deserialize<List<Instructor>>(instructorsData);

                if (instructors?.Count > 0)
                {
                    context.Instructors.AddRange(instructors);
                    await context.SaveChangesAsync();
                }
            }

            if (context.Categories.Count() == 0)
            {
                var categoriesData = File.ReadAllText(Path.Combine(basePath, "Categories.json"));
                var categories = JsonSerializer.Deserialize<List<Category>>(categoriesData);

                if (categories?.Count > 0)
                {
                    context.Categories.AddRange(categories);
                    await context.SaveChangesAsync();
                }
            }

            if (context.Courses.Count() == 0)
            {
                var coursesData = File.ReadAllText(Path.Combine(basePath, "Courses.json"));
                var courses = JsonSerializer.Deserialize<List<Course>>(coursesData);

                if (courses?.Count > 0)
                {
                    context.Courses.AddRange(courses);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
