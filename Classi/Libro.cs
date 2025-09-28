namespace Esame_Minimal_API.Classi
{
    public class Libro
    {
        public int Id { get; set; }
        public string? Titolo { get; set; } = null!;
        public string? Genere { get; set; }
        public int Anno { get; set; }
        public List<Autore> Autore { get; set; } = new List<Autore>();
    }
}
