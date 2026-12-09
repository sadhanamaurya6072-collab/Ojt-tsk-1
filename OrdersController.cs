using BookStoreApi.Data;
using BookStoreApi.Models;
using BookStoreApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly BookService _books;

    public OrdersController(BookService books) => _books = books;

    // POST api/orders  -> one transaction over Orders, OrderItems and Books
    [HttpPost]
    public async Task<ActionResult<OrderResult>> Place(OrderRequest request)
    {
        try
        {
            var result = await _books.PlaceOrderAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.OrderId }, result);
        }
        catch (OrderRejectedException ex)   // already rolled back
        {
            return Conflict(new { error = ex.Message });
        }
    }

    // GET api/orders/5  -> connected model (JOIN + SqlDataReader)
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDetailsDto>> GetById(int id)
    {
        var order = await _books.GetOrderAsync(id);
        return order is null ? NotFound() : Ok(order);
    }
}
