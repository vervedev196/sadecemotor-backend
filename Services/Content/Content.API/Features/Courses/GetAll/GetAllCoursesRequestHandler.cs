using System.Text;
using AutoMapper;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Specifications.Courses;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.GetAll;

public class GetAllCoursesRequestHandler(ICourseRepository courseRepository, IMapper mapper, IDistributedCache distributedCache) : IRequestHandler<GetAllCoursesRequest, PagedResponse<GetAllCoursesResponse>>
{
    public async Task<PagedResponse<GetAllCoursesResponse>> Handle(GetAllCoursesRequest request, CancellationToken cancellationToken)
    {
        var courses = await GetCourseList(request);
        
        if(courses == null)
        {
            return new PagedResponse<GetAllCoursesResponse>([], 0, request.PageIndex, request.PageSize);
        }
        
        if (request.CourseType is { Count: > 0 })
        {
            courses = courses.Where(course => request.CourseType.Contains(course.CourseType));
        }

        if (request.IsFree)
        {
            courses = courses.Where(course => course.Price?.Amount == 0);
        }

        if (request.IsCertificated)
        {
            courses = courses.Where(course => course.IsCertificated);
        }

        if (request.IsUpcoming)
        {
            courses = courses.Where(course => course.StartDate > DateTime.UtcNow).OrderBy(o => o.StartDate);
        }
        else if (request.Order != null)
        {
            switch (request.Order)
            {
                case CourseListOrderType.DateAsc:
                    courses = courses.OrderBy(o => o.CreatedUtc);
                    break;
                case CourseListOrderType.DateDesc:
                    courses = courses.OrderByDescending(o => o.CreatedUtc);
                    break;
                case CourseListOrderType.AlphabeticalAsc:
                    courses = courses.OrderBy(o => o.Title);
                    break;
                case CourseListOrderType.AlphabeticalDesc:
                    courses = courses.OrderByDescending(o => o.Title);
                    break;
                case CourseListOrderType.PriceAsc:
                    courses = courses.OrderBy(o => o.Price.Amount);
                    break;
                case CourseListOrderType.PriceDesc:
                    courses = courses.OrderByDescending(o => o.Price.Amount);
                    break;
                default:
                    courses = courses.OrderByDescending(o => o.CreatedUtc);
                    break;
            }
        }
        var totalCount = courses.Count();
        
        var result = courses.Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize).ToList();
      
        var response =
            new PagedResponse<GetAllCoursesResponse>(result, totalCount, request.PageIndex, request.PageSize);
        return response;
    }
    
    private async Task<IEnumerable<GetAllCoursesResponse>?> GetCourseList(GetAllCoursesRequest request)
    {
        const string cacheKey = "Courses";
        var cache = await distributedCache.GetAsync(cacheKey);
        if (cache != null)
        {
            return JsonConvert.DeserializeObject<List<GetAllCoursesResponse>>(Encoding.Default.GetString(cache));
        }
        var specification = new GetAllCoursesSpecification("CourseAccounts", "Trainer");
        var courses = courseRepository.GetAll(specification).AsEnumerable();
        
        var mappedCourses = mapper.Map<List<GetAllCoursesResponse>>(courses);
        
        var cacheEntryOptions = new DistributedCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromMinutes(10));
        await distributedCache.SetStringAsync(cacheKey, JsonConvert.SerializeObject(mappedCourses, JsonConstants.SerializerSettings), cacheEntryOptions);
        
        return mappedCourses;
    }
}