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
            if (context.Instructors.Count() == 0)
            {
                var instructorsData = File.ReadAllText("../ByWay.Repository/Data/SeedingFiles/Instructors.json");
                var instructors = JsonSerializer.Deserialize<List<Instructor>>(instructorsData);

                if (instructors?.Count > 0)
                {
                    context.Instructors.AddRange(instructors);
                    await context.SaveChangesAsync();
                }
            }

            if (context.Categories.Count() == 0)
            {
                var categoriesData = File.ReadAllText("../ByWay.Repository/Data/SeedingFiles/Categories.json");
                var categories = JsonSerializer.Deserialize<List<Category>>(categoriesData);

                if (categories?.Count > 0)
                {
                    context.Categories.AddRange(categories);
                    await context.SaveChangesAsync();
                }
            }

            if (context.Courses.Count() == 0)
            {
                var coursesData = File.ReadAllText("../ByWay.Repository/Data/SeedingFiles/Courses.json");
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
