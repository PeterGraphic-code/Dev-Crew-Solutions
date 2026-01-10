using System.Collections.Generic;
public class GestionReservation
{
    private List<Reservation> reservations;

    public GestionReservation()
    {
        reservations = new List<Reservation>();
    }

    public void AjouterReservation(Reservation reservation)
    {
        reservations.Add(reservation);
        Console.WriteLine("Réservation ajoutée.");
    }

    public void SupprimerReservation(int idReservation)
    {
        var reservation = reservations.FirstOrDefault(r => r.IdReservation == idReservation);
        if (reservation != null)
        {
            reservations.Remove(reservation);
            Console.WriteLine("Réservation supprimée.");
        }
        else
        {
            Console.WriteLine("Réservation non trouvée.");
        }
    }

    public void AfficherToutesReservations()
    {
        foreach (var reservation in reservations)
        {
            reservation.AfficherInfo();
        }
    }
}