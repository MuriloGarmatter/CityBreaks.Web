using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages
{
    public class EditPropertyModel : PageModel
    {
        private readonly CityBreaksContext _context;

        public EditPropertyModel(CityBreaksContext context)
        {
            _context = context;
        }

        public Property Property { get; set; }

        public SelectList CityList { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Property = await _context.Properties.FindAsync(id);

            if (Property == null)
            {
                return NotFound();
            }

            var cities = await _context.Cities.ToListAsync();
            CityList = new SelectList(cities, "Id", "Name");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var propertyToUpdate = await _context.Properties.FindAsync(id);

            if (propertyToUpdate == null)
            {
                return NotFound();
            }

            await TryUpdateModelAsync<Property>(
                propertyToUpdate,
                nameof(Property),
                p => p.Name,
                p => p.PricePerNight,
                p => p.CityId);

            ModelState.Remove("Property.City");

            if (ModelState.IsValid)
            {
                await _context.SaveChangesAsync();
                return RedirectToPage("/Index");
            }

            var cities = await _context.Cities.ToListAsync();
            CityList = new SelectList(cities, "Id", "Name");

            Property = propertyToUpdate;

            return Page();
        }
    }
}