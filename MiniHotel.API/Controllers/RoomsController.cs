using Microsoft.AspNetCore.Mvc;
using MiniHotel.API.Models;

namespace MiniHotel.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    // Midlertidig liste.
    private static readonly List<Room> _rooms = new()
    {
        new Room { Id = 1, Name = "Enkeltværelse", Description = "Lille og hyggeligt værelse", PricePerNight = 750, Capacity = 1 },
        new Room { Id = 2, Name = "Dobbeltværelse", Description = "Værelse med dobbeltseng", PricePerNight = 1100, Capacity = 2 },
        new Room { Id = 3, Name = "Familieværelse", Description = "Stort værelse til hele familien", PricePerNight = 1600, Capacity = 4 }
    };

    private static int _nextId = 4;

    // GET /api/rooms: hent alle værelser
    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetAll()
    {
        return Ok(_rooms);
    }

    // GET /api/rooms/2: hent et værelse
    [HttpGet("{id}")]
    public ActionResult<Room> GetById(int id)
    {
        var room = _rooms.FirstOrDefault(r => r.Id == id);

        if (room == null)
        {
            return NotFound();
        }

        return Ok(room);
    }

    // POST /api/rooms: opret nyt værelse
    [HttpPost]
    public ActionResult<Room> Create(Room room)
    {
        room.Id = _nextId;
        _nextId++;
        _rooms.Add(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    // PUT /api/rooms/2: ret et værelse
    [HttpPut("{id}")]
    public IActionResult Update(int id, Room updatedRoom)
    {
        var room = _rooms.FirstOrDefault(r => r.Id == id);

        if (room == null)
        {
            return NotFound();
        }

        room.Name = updatedRoom.Name;
        room.Description = updatedRoom.Description;
        room.PricePerNight = updatedRoom.PricePerNight;
        room.Capacity = updatedRoom.Capacity;
        room.IsActive = updatedRoom.IsActive;

        return NoContent();
    }

    // DELETE /api/rooms/2: slet et værelse
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var room = _rooms.FirstOrDefault(r => r.Id == id);

        if (room == null)
        {
            return NotFound();
        }

        _rooms.Remove(room);

        return NoContent();
    }
}