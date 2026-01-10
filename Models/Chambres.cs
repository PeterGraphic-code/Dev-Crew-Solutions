using System;
using System.Collections.Generic;
using System.Text;
using Systeme_de_gestion_de_Reservation.Enums;

namespace Systeme_de_gestion_de_Reservation.Models
{
    public class Chambres : Ressources
    {
        public bool Cuisine { get; set; }


        public Chambres(int id, string nom, string responsable, string contact, bool cuisine)
             : base(id, nom, responsable, contact, TypeRessource.Chambre)
        {
            Cuisine = cuisine;
        }
        public override string Afficherinfos()
        {
            string kitchen = Cuisine ? "oui" : "nom";
            return base.Afficherinfos() + $"Cuisine {kitchen}";
        }
    }
}

