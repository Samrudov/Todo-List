using System.Text.Json;
using Todo.Models;

namespace Todo.Services
{
    public class JsonService
    {
        private readonly string filePath = Path.Combine("App_Data", "termine.json");

        // Lädt alle Termine aus der Datei
        public List<Termin> GetAll()
        {
            if (!File.Exists(filePath))
                return new List<Termin>();

            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Termin>>(json) ?? new List<Termin>();
        }


        // Speichert alle Termine in die Datei
        public void SaveAll(List<Termin> termine)
        {
            var json = JsonSerializer.Serialize(termine, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        // Löscht einen Termin nach ID
        public void Delete(int id)
        {
            var termine = GetAll();
            var termin = termine.FirstOrDefault(t => t.Id == id);
            if (termin != null)
            {
                termine.Remove(termin);
                SaveAll(termine);
            }
        }
    }
}
