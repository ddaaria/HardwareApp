using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HardwareApp
{
    public class Calculator
    {
        public string Denumire;
        public Procesor ProcInstalat;
        public PlacaDeBaza PlacaInstalata;
        public float PretTotal;
        public string TipCalculator;

        public Calculator()
        {

        }

        public Calculator(string Denumire, Procesor ProcInstalat, PlacaDeBaza PlacaInstalata, string TipCalculator)
        {
            this.Denumire = Denumire;
            this.ProcInstalat = ProcInstalat;
            this.PlacaInstalata = PlacaInstalata;
            PretTotal = ProcInstalat.Pret+PlacaInstalata.Pret;
            this.TipCalculator = TipCalculator;
        }

        public bool EsteCompatibil()
        {
            if (ProcInstalat == null || PlacaInstalata == null)
                return false;
            return ProcInstalat.TipSocket == PlacaInstalata.SocketSuportat;
            
        }
    }
}
