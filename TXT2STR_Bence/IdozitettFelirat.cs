using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Txt2srt
{
    internal class IdozitettFelirat
    {
        public IdozitettFelirat(string idozites, string felirat)
        {
            this.idozites = idozites;
            this.felirat = felirat;
        }

        public string idozites { get; set; }
        public string felirat { get; set; }




        public override string ToString()
        {
            return $"{idozites} {felirat}";
        }


        public int szavakszama()
        {
            return felirat.Split(' ').Length;
        }

        public string SrtIdozites()
        {
            string[] idozitesreszek = idozites.Split(':', '-');
            int percc = int.Parse(idozitesreszek[0]);
            int masodpercc = int.Parse(idozitesreszek[1]);
            int ezredmasodpercc = int.Parse(idozitesreszek[2]);
            return $"{percc / 60:00}:{percc % 60:00}:{masodpercc:00},{ezredmasodpercc * 10:000}";
        }
    }
}
