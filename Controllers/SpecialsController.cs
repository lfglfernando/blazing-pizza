using Microsoft.AspNetCore.Mvc;
using BlazingPizza.Data;
using BlazingPizza.Model;
using Microsoft.EntityFrameworkCore;

namespace BlazingPizza.Controllers;

[ApiController]
[Route("specials")]
public class SpecialsController : ControllerBase
{
    private readonly PizzaStoreContext _db;

    public SpecialsController(PizzaStoreContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IEnumerable<PizzaSpecial>> GetSpecials()
    {
        var list = await _db.Specials.ToListAsync();
        return list.OrderBy(s => s.BasePrice);
    }
}
