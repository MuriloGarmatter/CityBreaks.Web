using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages
{
    public class CreatePropertyModel : PageModel
    {
        private readonly CityBreaksContext _context;

        public CreatePropertyModel(CityBreaksContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Property NewProperty { get; set; }

        public SelectList CityList { get; set; }

        public async Task OnGetAsync()
        {
            var cities = await _context.Cities.ToListAsync();
            CityList = new SelectList(cities, "Id", "Name");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("NewProperty.City");

            if (!ModelState.IsValid)
            {
                var cities = await _context.Cities.ToListAsync();
                CityList = new SelectList(cities, "Id", "Name");
                return Page();
            }

            await _context.Properties.AddAsync(NewProperty);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Index");
        }
    }
}