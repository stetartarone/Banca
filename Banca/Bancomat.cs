using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banca
{
    public class Bancomat
    {
        public string Tessera { get; set; }
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string CodicePin { get; set; }
        public int Saldo { get; set; }
        public int saldofinale { get; set; }
        public int saldoversamento { get; set; }
        public int saldoprelievo { get; set; }

        public Bancomat()
        {

        }
        public void RiceviVersamento(int importoVersamento)
        {
            
            saldoversamento = this.Saldo += importoVersamento;
            Console.WriteLine("Operazione andata a buon fine {0} ", saldoversamento);
        }
        public void TogliPrelievo(int importoPrelievo)
        {
            this.Saldo = saldoversamento;
            saldoprelievo = saldoversamento -= importoPrelievo;
            if (importoPrelievo < this.Saldo)
            {
                Console.WriteLine("Operazione andata a buon fine {0}" , saldoprelievo);
            }
            else
            {
                Console.WriteLine("Il credito non è sufficente");
            }
        }
    }
}

