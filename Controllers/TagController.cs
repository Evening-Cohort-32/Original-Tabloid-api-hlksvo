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
    //Can add Authorization later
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
    //Can add Authorization later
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

    [HttpDelete("{id}")]
    //Can add Authorization later
    public IActionResult DeleteTag(int id)
    {
        Tag tag = _dbContext
            .Tags
            .SingleOrDefault(t => t.Id == id);

        if (tag == null)
        {
            return NotFound();
        }

        _dbContext.Tags.Remove(tag);
        _dbContext.SaveChanges();

        return NoContent();
    }

    [HttpPut("{id}")]
    // Can add Authorization later (just like the rest of them, what did ya expect?)
    public IActionResult UpdateTag(Tag tag, int id)
    {
        Tag tagToUpdate = _dbContext
            .Tags
            .SingleOrDefault(t => t.Id == id);
        if (tagToUpdate == null)
        {
            return NotFound();
        }
        else if (id != tag.Id)
        {
            return BadRequest();
        }

        tagToUpdate.Name = tag.Name;

        _dbContext.SaveChanges();

        return NoContent();
    }
}