using Microsoft.AspNetCore.Mvc;
using Task_2.Interfaces;
using Task_2.Models;

namespace Task_2.Controllers;

[ApiController]
[Route("books")]
public class BookController : ControllerBase
{
    private readonly IBookService _service;
    public BookController(IBookService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _service.GetById(id);
        return book == null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Book book)
    {
        var result = await _service.Add(book);

        if (!result.Success)
            return BadRequest(result.Error);

        return Created($"books/{result.Result!.Id}", result.Result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Book book)
    {
        book.Id = id;

        var result = await _service.Update(book);

        if (!result.Success)
            return BadRequest(result.Error);

        return Ok(result.Result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        return await _service.Delete(id) ? NoContent() : NotFound();
    }
}