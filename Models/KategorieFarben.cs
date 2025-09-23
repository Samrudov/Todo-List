using System.Collections.Generic;

namespace Todo.Models
{
    public class KategorieFarben
    {
        public static readonly Dictionary<string, string> Farben = new()
    {
        { "Haus", "#ff6f61" },
        { "Studium", "#ffb061" },
        { "Arbeit", "#b3ff61" },
        { "Familie", "#5b36ff" },
        { "Wochenende", "#61b3ff" },
        { "Urlaub", "#bd61ff" }
    };
    }
}
