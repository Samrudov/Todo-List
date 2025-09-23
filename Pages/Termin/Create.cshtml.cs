using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Todo.Models;
using Todo.Services;
using System.Collections.Generic;

namespace Todo.Pages.Termin
{
    public class CreateModel : PageModel
    {
        private readonly JsonService _service;

        public CreateModel(JsonService service)
        {
            _service = service;
        }

        [BindProperty]
        public Todo.Models.Termin Termin { get; set; } 

        public void OnGet()
        {

        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var termine = _service.GetAll();
            Termin.Id = termine.Count > 0 ? termine[^1].Id + 1 : 1;
            termine.Add(Termin);
            _service.SaveAll(termine);

            return RedirectToPage("/Termin/Index");
        }
    }
}