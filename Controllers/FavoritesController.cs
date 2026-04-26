using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NikiaWebApi.Data;
using NikiaWebApi.Models;

namespace NikiaWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoritesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FavoritesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Favorites
        // GET: api/Favorites/0
        // GET: api/Favorites/1
        [HttpGet("{id?}")]
        public async Task<ActionResult> GetFavorites(int? id)
        {
            if (id == null || id == 0)
            {
                var firstFive = await _context.Favorites
                    .OrderBy(f => f.Id)
                    .Take(5)
                    .ToListAsync();

                return Ok(firstFive);
            }

            var favorite = await _context.Favorites.FindAsync(id);

            if (favorite == null)
            {
                return NotFound();
            }

            return Ok(favorite);
        }

        // POST: api/Favorites
        [HttpPost]
        public async Task<ActionResult<Favorite>> CreateFavorite(Favorite favorite)
        {
            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFavorites), new { id = favorite.Id }, favorite);
        }

        // PUT: api/Favorites/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFavorite(int id, Favorite favorite)
        {
            if (id != favorite.Id)
            {
                return BadRequest();
            }

            _context.Entry(favorite).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FavoriteExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        // DELETE: api/Favorites/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFavorite(int id)
        {
            var favorite = await _context.Favorites.FindAsync(id);

            if (favorite == null)
            {
                return NotFound();
            }

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FavoriteExists(int id)
        {
            return _context.Favorites.Any(f => f.Id == id);
        }
    }
}
