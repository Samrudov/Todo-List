namespace Todo.Models
{
    public class Termin
    {
        public int Id { get; set; }
        public string Titel { get; set; }
        public DateTime Datum { get; set; }
        public string Beschreibung { get; set; }
        public bool IsCompleted { get; set; } // Neues Feld für den Status
        public string Kategorie { get; set; } // Neues Feld für die Kategorie
    }
}