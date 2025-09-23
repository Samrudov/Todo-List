using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Todo.Models;
using Todo.Services;
using System.Linq;

namespace Todo.Pages.Termin
{
    public class EditModel : PageModel
    {
        private readonly JsonService _service;

        public EditModel(JsonService service)
        {
            _service = service;
        }

        [BindProperty]
        public Todo.Models.Termin Termin { get; set; }

        public IActionResult OnGet(int id)
        {
            Termin = _service.GetAll().FirstOrDefault(t => t.Id == id);
            if (Termin == null)
            {
                return NotFound();
            }
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var termine = _service.GetAll();
            var index = termine.FindIndex(t => t.Id == Termin.Id);
            if (index != -1)
            {
                termine[index].Kategorie = Termin.Kategorie;
                termine[index].Titel = Termin.Titel;
                termine[index].Datum = Termin.Datum;
                termine[index].Beschreibung = Termin.Beschreibung;
                termine[index].IsCompleted = Termin.IsCompleted;
                _service.SaveAll(termine);
            }
            return RedirectToPage("/Termin/Index");
        }

    }
}