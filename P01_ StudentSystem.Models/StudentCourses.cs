using System;
using System.Collections.Generic;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Models
{
    internal class StudentCourses
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public Courses Courses { get; set; }

    }
}
