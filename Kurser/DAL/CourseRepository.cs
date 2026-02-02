using Kurser.Models;
using System.Collections.Generic;
using System.Linq;

namespace Kurser.DAL
{
    public class CourseRepository
    {
        private static List<ModelCourse> courses = new List<ModelCourse>
        {
            new ModelCourse
            {
                Id = 1,
                Title = "ASP.NET MVC",
                Teacher = "Hans Hansen",
                DurationInWeeks = 5,
                Description = "Introduktion til ASP.NET MVC"
            },
            new ModelCourse
            {
                Id = 2,
                Title = "C# Grundlæggende",
                Teacher = "Lise Larsen",
                DurationInWeeks = 3,
                Description = "Grundlæggende C# programmering"
            },
            new ModelCourse
            {
                Id = 3,
                Title = "Entity Framework Core",
                Teacher = "Lars Pedersen",
                DurationInWeeks = 3,
                Description = "Dataadgang og ORM med Entity Framework Core"
            },
            new ModelCourse
            {
                Id = 4,
                Title = "ASP.NET Web API",
                Teacher = "Anne Mikkelsen",
                DurationInWeeks = 4,
                Description = "Opbygning af RESTful Web API’er med ASP.NET"
            },
            new ModelCourse
            {
                Id = 6,
                Title = "Azure Fundamentals",
                Teacher = "Peter Holm",
                DurationInWeeks = 2,
                Description = "Introduktion til cloud-koncepter og Microsoft Azure"
            }

        };

        public List<ModelCourse> GetAll()
        {
            return courses;
        }

        public ModelCourse? GetById(int id)
        {
            return courses.FirstOrDefault(c => c.Id == id);
        }
    }
}
