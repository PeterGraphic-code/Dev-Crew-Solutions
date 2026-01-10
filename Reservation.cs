public class Reservation
{
    public int IdReservation { get; set; }
    public int ClientId { get; set; }
    public int RessourceId { get; set; }
    public DateTime DateReservation { get; set; }
    public string Statut { get; set; }

    // AJOUT : Il faut l'objet Ressource pour vérifier la disponibilité
    public Ressource RessourceAssociee { get; set; }

    public Reservation(int idReservation, int clientId, Ressource ressource, DateTime dateReservation, string statut)
    {
        IdReservation = idReservation;
        ClientId = clientId;
        RessourceAssociee = ressource; // On stocke l'objet complet
        RessourceId = ressource.Id;    // On récupère son ID
        DateReservation = dateReservation;
        Statut = statut;
    }

    public void ConfirmerReservation()
    {
        // Utilisation de RessourceAssociee (l'instance) au lieu de Ressource (la classe)
        if (RessourceAssociee != null && RessourceAssociee.EstDisponible)
        {
            Statut = "Confirmée";
            RessourceAssociee.EstDisponible = false; // On change l'état de l'objet
            Console.WriteLine("Réservation confirmée.");
        }
        else
        {
            Console.WriteLine("La ressource n'est pas disponible.");
        }   
    }

    public void AnnulerReservation()
    {
        Statut = "Annulée";
        if (RessourceAssociee != null)
        {
            RessourceAssociee.EstDisponible = true; // On libère la ressource
        }
        Console.WriteLine("Réservation annulée.");
    }

    public void AfficherInfo()
    {
        Console.WriteLine($"ID Réservation: {IdReservation}, Client ID: {ClientId}, Ressource: {RessourceAssociee?.Nom}, Date: {DateReservation}, Statut: {Statut}");
    }

   public void AfficherReservation()
{
    Console.WriteLine("=====================================");
    Console.WriteLine("        RÉCAPITULATIF DE RÉSERVATION   ");
    Console.WriteLine("=====================================\n");

    Console.WriteLine("Ressource");
    Console.WriteLine("---------");
    Console.WriteLine($"Nom         : {this.Ressource.Nom}");
    Console.WriteLine($"Disponible  : {(this.Ressource.EstDisponible ? "Oui" : "Non")}\n");

    Console.WriteLine("Client");
    Console.WriteLine("------");
    Console.WriteLine($"Nom   : {this.Clients.Nom}");
    Console.WriteLine($"Email : {this.Clients.Email}\n");

    Console.WriteLine("Réservation");
    Console.WriteLine("-----------");
    Console.WriteLine($"Date   : {this.DateReservation:dd MMMM yyyy}");
    Console.WriteLine($"Statut : {this.Statut}");
}


}