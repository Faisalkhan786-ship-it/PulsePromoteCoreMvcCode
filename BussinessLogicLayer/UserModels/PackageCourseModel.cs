using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class PackageCourseModel
    {
        public string Id { get; set; }
        public string CourseTypeId { get; set; }
        public string LinkTypeId { get; set; }
        public string LinkId { get; set; }
        public string CourseName { get; set; }
        public string CourseType { get; set; }
        public string LinkType { get; set; }
        public string VideoLink { get; set; }
        public string LinkDuration { get; set; }
        public string Description { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string ScheduleDate { get; set; }
        public string ScheduleTime { get; set; }
        public bool IsFree { get; set; }
        public bool IsActive { get; set; }
        public string CourseStatus { get; set; }
        public string ImagePath { get; set; }
        public string FormFile { get; set; }
        public string Title { get; set; }
        public string Command { get; set; }
        public string KitCode { get; set; }
        public string Displayorder { get; set; }
        public List<PackageCourseModel> list { get; set; }
        public List<CourseType> listCourseType { get; set; }
        public List<LinkType> listLinkType { get; set; }

    }
    public class CourseType
    {
        public string CourseTypeId { get; set; }
        public string CourseTitle { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string Status { get; set; }
        public List<CourseType> listCourseType { get; set; }
    }
    public class LinkType
    {
        public string LinkTypeId { get; set; }
        public string LinkTitle { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string Status { get; set; }
        public List<LinkType> listLinkType { get; set; }
    }
}
