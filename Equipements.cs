using System;
using System.Collections.Generic;
using System.Text;
using Systeme_de_gestion_de_Reservation.Enums;

namespace Systeme_de_gestion_de_Reservation.Models
{
    public class Equipements:Ressources
    {
        public string Description { get; set; }
        public Equipements(int id, string nom, string responsable, string contact, string description)
              :base (id,nom, responsable, contact, TypeRessource.Equipement)
        {
            Description = description;
        }
        public override string Afficherinfos()
        {
            return base.Afficherinfos() + $"Description : {Description}";
        }
    }

}
