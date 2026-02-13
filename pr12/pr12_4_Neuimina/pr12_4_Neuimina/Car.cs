using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr12_4_Neuimina
{
    internal class Car
    {
        public int nomer { get; set; }
        public double ObBak { get; set; } = 50;
        public double Benzin { get; set; } = 50;
        public double Rashod { get; set; } = 50;
        public double Probeg { get; set; } = 50;
        public double Zapravka(double litri)
        {
            double svobodno = ObBak - Benzin;
            if (litri <= svobodno)
            {
                Benzin += litri;
                return 0;
            }
            else
            {
                Benzin = ObBak;
                return litri - svobodno;
            }
        }

        public string Ehat(double km)
        {
            double nado = (km / 100) * Rashod;
            if (nado <= Benzin)
            {
                Benzin -= nado;
                Probeg += km;
            }
            else
            {
                double skolko = (Benzin / Rashod) * 100;
                Probeg += skolko;
                Benzin = 0;
                return "Не доехали" + (km - skolko) + " км";
            }
            if (Probeg >= 1000 && (Probeg - km) < 1000)
            {
                Rashod += 0.1;
                return "Расход увеличился на 0.1, Поездка завершена";
            }
            return "Поездка завершена";
        }
        public bool NadoZapravka()
        {
            return Benzin < ObBak * 0.1;
        }
    }
}
