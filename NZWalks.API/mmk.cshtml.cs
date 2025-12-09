using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API
{
    public class mmkModel : PageModel
    {
        private readonly NZWalks.API.Data.NZWalksDbContext _context;

        public mmkModel(NZWalks.API.Data.NZWalksDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Difficulty Difficulty { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Difficulties.Add(Difficulty);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
