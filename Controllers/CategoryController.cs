using Community_Workshop_Booking.Models;
using Community_Workshop_Booking.Models.CategoryDTO;
using Community_Workshop_Booking.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Community_Workshop_Booking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet("categories")]
    public async Task<ActionResult<List<ReadCategory>>> GetCategories()
    {
        var result = await _categoryService.GetAllCategories();
        return Ok(result);
    }

    
    [HttpGet("category/{id}")]
    public async Task<ActionResult<ReadCategory>> GetCategoryById(int id)
    {
        var category = await _categoryService.GetCategoryById(id);
        if (category == null)
        {
            return NotFound($"Kategoria me id {id} nuk u gjend");
        }
        return Ok(category);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("create-category")]
    public async Task<ActionResult<CreateCategory>> AddCategory([FromBody] CreateCategory categoryDto )
    { 
        var category = await _categoryService.AddCategory(categoryDto);
        return Ok(category);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("update-category/{id}")]
    public async Task<ActionResult<UpdateCategory>> UpdateCategory(int id , [FromBody] UpdateCategory categoryDto)
    {
        var categoryUpdated = await _categoryService.GetCategoryById(id);
        if (categoryUpdated == null)
        {
            return NotFound($"Kategoria me id {id} nuk u gjend");
        }
        await _categoryService.UpdateCategory(id , categoryDto);
        return Ok(categoryUpdated);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("delete-category/{id}")]
    public async Task<ActionResult> DeleteCategory(int id)
    {
        var categoryId = await _categoryService.GetCategoryById(id);
        if (categoryId == null)
        {
            return NotFound($"Kategoria me id {id} nuk u gjend");
        }
        await _categoryService.DeleteCategory(id);
        return NoContent();
    }
    
}