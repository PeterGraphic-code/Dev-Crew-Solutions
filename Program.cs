using System;

class Program
{
    static void Main(string[] args)
    {
        Clients client1 = new Clients(1, "Alice Smith", "alice@example.com", "123-456-7890");
        Ressource ressource = new Ressource(1, "Salle de conférence", true);
        Reservation reservation1 = new Reservation(1, client1.Id, ressource, DateTime.Now, "En attente");
        GestionReservation gestionReservation = new GestionReservation();
        reservation1.ConfirmerReservation();
        reservation1.AfficherReservation();
        gestionReservation.AjouterReservation(reservation1);
        gestionReservation.AfficherToutesReservations();
        gestionReservation.SupprimerReservation(reservation1.IdReservation);
        gestionReservation.AfficherToutesReservations();
    }
}