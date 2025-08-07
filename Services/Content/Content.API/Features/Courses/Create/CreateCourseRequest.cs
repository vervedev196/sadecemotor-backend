using Content.API.Data.ValueObjects;
using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.Create;

public class CreateCourseRequest : IRequest<Response<CreateCourseResponse>>
{
    public string Title { get; set; }
    public CourseType CourseType { get; set; }
    public string? Url { get; set; }
    public string Description { get; set; }
    public bool IsCertificated { get; set; }
    public Guid TrainerId { get; set; }
    public List<string> WhatWillYouLearn { get; set; }
    public IFormFile? Image { get; set; }
    public string Location { get; set; }
    public Time TotalDuration { get; set; }
    public DateTime? StartDate { get; set; }
    public Money? Price { get; set; }
    public Money? DiscountedPrice { get; set; }
    public CourseStatusType CourseStatus { get; set; }
    public string Slug { get; set; }
    public bool Highlight { get; set; }
    [JsonIgnore] internal string CreatedBy { get; set; }
}
