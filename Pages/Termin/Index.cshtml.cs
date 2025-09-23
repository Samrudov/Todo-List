using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Todo.Models;
using Todo.Services;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace Todo.Pages.Termin
{
    public class IndexModel : PageModel
    {
        private readonly JsonService _service;

        public IndexModel(JsonService service)
        {
            _service = service;
        }


        // Filter nach Kategorie (über GET-Anfrage)
        [BindProperty(SupportsGet = true)]
        public string? KategorieFilter { get; set; }

        // Liste der gefilterten und sortierten Termine
        public List<Todo.Models.Termin> Termine { get; set; } = new();


        // Textsuche im Titel oder in der Beschreibung
        [BindProperty(SupportsGet = true)]
        public string? Filter { get; set; }

        // Filter nach Datum
        [BindProperty(SupportsGet = true)]
        public DateTime? DateFilter { get; set; }

        // Sortierreihenfolge ("date_asc" oder "date_desc")
        [BindProperty(SupportsGet = true)]
        public string? SortOrder { get; set; }

        public void OnGet()
        {
            // Alle Termine laden
            var alleTermine = _service.GetAll();

            // Nach Kategorie filtern
            if (!string.IsNullOrEmpty(KategorieFilter))
            {
                alleTermine = alleTermine.FindAll(t => t.Kategorie == KategorieFilter);
            }

            // Nach Datum filtern
            if (DateFilter.HasValue)
            {
                alleTermine = alleTermine.FindAll(t => t.Datum.Date == DateFilter.Value.Date);
            }
            // Nach Stichwort in Titel oder Beschreibung filtern
            if (!string.IsNullOrEmpty(Filter))
            {
                alleTermine = alleTermine.FindAll(t =>
                    (t.Titel != null && t.Titel.Contains(Filter, StringComparison.OrdinalIgnoreCase)) ||
                    (t.Beschreibung != null && t.Beschreibung.Contains(Filter, StringComparison.OrdinalIgnoreCase))
                );
            }

            // Nach Datum sortieren
            if (!string.IsNullOrEmpty(SortOrder))
            {
                switch (SortOrder.ToLower())
                {
                    case "date_desc":
                        alleTermine.Sort((a, b) => b.Datum.CompareTo(a.Datum));
                        break;
                    case "date_asc":
                    default:
                        alleTermine.Sort((a, b) => a.Datum.CompareTo(b.Datum));
                        break;
                }
            }
            else
            {
                // Standardmäßig aufsteigend sortieren
                alleTermine.Sort((a, b) => a.Datum.CompareTo(b.Datum));
            }

            // Gefilterte und sortierte Liste speichern
            Termine = alleTermine;
        }
        // Termin mit gegebener ID löschen und zur aktuellen Ansicht zurückkehren
        public IActionResult OnPostDelete(int id, string view)
        {
            _service.Delete(id);
            return RedirectToPage(new { view = view ?? "card" });
        }
        // Alle Termine als JSON-Datei exportieren
        public IActionResult OnGetExport()
        {
            var termine = _service.GetAll();
            var json = JsonSerializer.Serialize(termine, new JsonSerializerOptions { WriteIndented = true });
            var bytes = System.Text.Encoding.UTF8.GetBytes(json);
            return File(bytes, "application/json", "termine-export.json");
        }
        // Termine aus einer hochgeladenen JSON-Datei importieren
        public IActionResult OnPostImport(IFormFile importFile)
        {
            if (importFile != null && importFile.Length > 0)
            {
                using (var stream = new StreamReader(importFile.OpenReadStream()))
                {
                    var json = stream.ReadToEnd();
                    var termine = JsonSerializer.Deserialize<List<Todo.Models.Termin>>(json); // Fully qualified name
                    if (termine != null)
                    {
                        _service.SaveAll(termine);// Importierte Termine speichern
                    }
                }
            }
            return RedirectToPage();
        }
    }
}