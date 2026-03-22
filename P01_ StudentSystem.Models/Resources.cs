using System;
using System.Collections.Generic;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Models
{
    public enum ResourceType
    {
        Video,
        Presentation,
        Document,
        Other
    }
    internal class Resources
    {
        public int ResourceId { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public ResourceType ResourceType { get; set; }
        public int CourseId {  get; set; }
        public Courses Courses { get; set; }


    }
}
