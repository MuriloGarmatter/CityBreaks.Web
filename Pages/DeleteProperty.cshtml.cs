using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CityBreaks.Web.Data;

namespace CityBreaks.Web.Pages
{
    public class DeletePropertyModel : PageModel
    {
        private readonly IPropertyService _propertyService;
        private readonly CityBreaksContext _context; 

        public DeletePropertyModel(IPropertyService propertyService, CityBreaksContext context)
        {
            _propertyService = propertyService;
            _context = context;
        }

        public Property Property { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Property = await _context.Properties.FindAsync(id);

            if (Property == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            await _propertyService.DeleteAsync(id);
            return RedirectToPage("/Index");
        }
    }
}