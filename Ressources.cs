using System;
using System.Collections.Generic;
using System.Text;
using Systeme_de_gestion_de_Reservation.Enums;

namespace Systeme_de_gestion_de_Reservation.Models
{
    public class Ressources
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Responsable { get; set; }
        public string Contact { get; set; }
        public TypeRessource Type { get; set; }


        public Ressources(int id , string nom , string responsable , string contact , TypeRessource type)
        {
            Id = id;
            Nom = nom;
            Responsable = responsable;
            Contact = contact;
            Type = type;
        }
        public virtual string Afficherinfos()
        {
            return $"{Type} : {Nom} (Responsable:{Responsable}) Contact {Contact}";
        }
    }
}
