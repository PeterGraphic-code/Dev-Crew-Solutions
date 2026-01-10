using System;
using System.Collections.Generic;
using System.Text;
using Systeme_de_gestion_de_Reservation.Enums;
namespace Systeme_de_gestion_de_Reservation.Models
{
    public class Salles:Ressources
    {
        public int Capacity {  get; set; }
        public Salles (int id, string nom, string responsable, string contact, int capacity)
            :base (id, nom, responsable, contact, TypeRessource.Equipement)
        {
            Capacity = capacity;
        }
        public override string Afficherinfos()
        {
            return base.Afficherinfos() + $"Capacity : {Capacity} personne ";
        }
    }
}
