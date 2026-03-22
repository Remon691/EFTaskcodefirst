using System;
using System.Collections.Generic;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Models
{
    public enum ContentType
    {
        Application,
        Pdf,
        Zip

    }
    internal class HomeworkSubmissions
    {
        public int HomeworkId { get; set; }
        public string Content { get; set; }
        public ContentType ContentType { get; set; }
        public DateTime SubmissionTime { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public Courses Courses { get; set; }


    }
}
