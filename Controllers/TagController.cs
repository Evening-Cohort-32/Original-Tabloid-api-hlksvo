using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tabloid.Data;
using Tabloid.Models;
using Tabloid.Models.DTO;

namespace Tabloid.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagController : ControllerBase
{
    private TabloidDbContext _dbContext;

    public TagController(TabloidDbContext context)
    {
        _dbContext = context;
    }

    [HttpGet]
    public IActionResult GetTags()
    {
        return Ok(_dbContext
            .Tags
            .Select(t => new TagDTO
            {
                Id = t.Id,
                Name = t.Name
            })
            .ToList());
    }

    [HttpPost]
    public IActionResult CreateTag(Tag tag)
    {
        if (string.IsNullOrWhiteSpace(tag.Name))
        {
            return (IActionResult)Results.BadRequest("Tag name is required");
        }

        _dbContext.Tags.Add(tag);
        _dbContext.SaveChanges();

        return Created($"/api/tag/{tag.Id}", tag);
    }
}