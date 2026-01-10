public class Ressource
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public bool EstDisponible { get; set; }
    public Ressource(int id, string nom, bool estDisponible)
    {
        Id = id;
        Nom = nom;
        EstDisponible = estDisponible;
    }
    public void AfficherInfo()
    {
        Console.WriteLine($"ID: {Id}, Nom: {Nom}, Disponible: {EstDisponible}");
    }
}