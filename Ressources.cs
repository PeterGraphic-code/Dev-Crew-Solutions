public class Ressources
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public string EstDisponible { get; set; }


    public Ressources(int id, string Nom, string EstDisponible)
    {
        Id = id;
        this.Nom = Nom;
        this.EstDisponible = EstDisponible;
    }
   
    public void AfficherInfo()
    {
        Console.WriteLine($"ID: {Id}, Nom: {Nom}, EstDisponible: {EstDisponible}");
    }
}