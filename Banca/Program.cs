using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Banca
{
    class Program
    {
        //Scelte delle operazioni sullo sportello
        //Metodo che fa scegliere le operazioni da eseguire sullo sportello
        //Se s'inserisce 1 fa un versamento
        //Se s'inserisce 2 fa un prelievo
        //Se s'inserisce 3 fa un versamento
        //Se s'inserisce 4 fa la lista dei movimenti
        //Se s'inserisce 5 esce dallo sportello bancario
        public static void menuOperazioni()
        {
            Console.WriteLine("Scegli Operazione da fare:");
            Console.WriteLine("1 - Versamento");
            Console.WriteLine("2 - Prelievo");
            Console.WriteLine("3 - Saldo");
            Console.WriteLine("4 - Lista Movimenti");
            Console.WriteLine("5 - Esci");
        }
        public static void CodiceTesCodicePin()
        {
            bool riconoscimentopin = false;
            bool tesseraTrovata = false;
            //Elenco delle Utenze del bancomat
            List<Bancomat> banc = new List<Bancomat>();
            //Connessione al Databalse
            SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DbBanca;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "SELECT * FROM Tbl_Utenze";
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Bancomat banc1 = new Bancomat();
                banc1.Tessera = string.Format("{0}", reader["Tessera"]);
                banc1.Nome = string.Format("{0}", reader["Nome"]);
                banc1.Cognome = string.Format("{0}", reader["Cognome"]);
                banc1.CodicePin = string.Format("{0}", reader["CodicePin"]);
                banc1.Saldo = Convert.ToInt32(reader["Saldo"]);
                banc.Add(banc1);
            }
            con.Close();
            do
            {
                Console.WriteLine("Inserisci il numero della tessera");
                string tessera = Console.ReadLine();
                tesseraTrovata = false;
                int i = 0;
                while (i < banc.Count && tesseraTrovata == false)
                {
                    //Effettua il controllo sul numero della tessera
                    //la confronta con quella nel DB.
                    if (tessera == banc[i].Tessera)
                    {
                        Console.WriteLine("La tessera è stata ricosciuta.");
                        Console.WriteLine("\n");
                        Console.WriteLine("Inserisci il pin della tessera");
                        string pin = Console.ReadLine();
                        tesseraTrovata = true;
                        //Eseguo un controllo sul pin
                        if (pin == banc[i].CodicePin)
                        {
                            Console.WriteLine("Pin corretto");
                            riconoscimentopin = true;
                            Console.ReadLine();
                            Console.Clear();
                            Operazioni(banc[i]);
                        }
                        else
                        {
                            Console.WriteLine("Pin sbagliato");
                            Console.ReadLine();
                        }
                    }
                    else
                    {
                        i++;
                    }
                }
            }
            while (riconoscimentopin == false);
        }
        public static void ChiusuraSportello()
        {
            Console.WriteLine("Grazie per aver scelto la nostra Banca \n");
            Console.WriteLine("La lista dei movimenti è stata fatta in {0}: ", DateTime.Now);
        }
        public static void Operazioni(Bancomat bancomat)
        {
            bool cicla = true;
            char scelta = ' ';
            do
            {
                //Richiama il metodo menuOperazioni() dove verranno visualizate
                //le operazioni bancarie che si vogliono effettuare
                menuOperazioni();
                scelta = Convert.ToChar(Console.ReadLine());
                //Inserisce in scelta un valore da 1 a 5 delle operazioni
                //che si vogliono effettuare
                string scegliere;
                switch (scelta)
                {
                    case '1':
                        int importoVersamento;
                        Console.WriteLine("Inserisci il versamento:");
                        importoVersamento = Convert.ToInt32(Console.ReadLine());
                        bancomat.RiceviVersamento(importoVersamento);
                        Console.WriteLine("Vuoi fare altre operazioni? Scrivere Si o No");
                        scegliere = Convert.ToString(Console.ReadLine());
                        if (scegliere == "Si")
                        {
                            Operazioni(bancomat);
                            Console.ReadKey();
                            break;
                        }
                        else
                        {
                            ChiusuraSportello();
                            Console.ReadKey();
                            cicla = false;
                            break;
                        }
                    case '2':
                        int importoPrelievo;
                        Console.WriteLine("Il prelievo e: ");
                        importoPrelievo = Convert.ToInt32(Console.ReadLine());
                        bancomat.TogliPrelievo(importoPrelievo);
                        Console.WriteLine("Vuoi fare altre operazioni? Scrivere Si o No");
                        scegliere = Convert.ToString(Console.ReadLine());
                        if (scegliere == "Si")
                        {
                            Operazioni(bancomat);
                            Console.ReadKey();
                            break;
                        }
                        else
                        {
                            ChiusuraSportello();
                            Console.ReadKey();
                            cicla = false;
                            break;
                        }
                    case '3':
                        Console.WriteLine("Il saldo del conto e di {0} euro: ", bancomat.saldoprelievo);
                        Console.WriteLine("Vuoi fare altre operazioni? Scrivere Si o No");
                        scegliere = Convert.ToString(Console.ReadLine());
                        if (scegliere == "Si")
                        {
                            Operazioni(bancomat);
                            Console.ReadKey();
                            break;
                        }
                        else
                        {
                            ChiusuraSportello();
                            Console.ReadKey();
                            cicla = false;
                            break;
                        }
                    case '4':
                        string descrizione;
                        int importo;
                        int movimenti;
                        Console.WriteLine("\n");
                        Console.WriteLine("Inserisci cinque movimenti");
                        Console.WriteLine("Saldo Iniziale: {0} Euro", bancomat.saldoprelievo);
                        movimenti = 0;
                        int totale = 0;
                        while (movimenti < 5)
                        {
                            Console.WriteLine("\nDescrizione movimento:");
                            descrizione = Convert.ToString(Console.ReadLine());
                            Console.WriteLine("Inserisci l'importo:");
                            importo = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("\nContinua");
                            totale += importo;
                            movimenti++;
                        }
                        if (movimenti == 5)
                        {
                            Console.WriteLine("Hai fatto 5 movimenti in data {0} ", DateTime.Now);
                            bancomat.saldofinale = bancomat.Saldo - totale;
                            Console.WriteLine("Il saldo finale è Euro {0} ", bancomat.saldofinale);
                            Console.WriteLine("Vuoi fare altre operazioni? Scrivere Si o No");
                            scegliere = Convert.ToString(Console.ReadLine());
                            if (scegliere == "Si")
                            {
                                bancomat.Saldo = bancomat.saldofinale;
                                Operazioni(bancomat);
                                Console.ReadKey();
                                break;
                            }
                            else
                            {
                                ChiusuraSportello();
                                Console.ReadKey();
                                cicla = false;
                                break;
                            }
                        }
                        else
                        {
                            break;
                        }
                    case '5':
                        cicla = false;
                        Console.WriteLine("Sei uscito dallo sportello bancario");
                        Console.ReadKey();
                        break;
                    case ' ':
                        Console.WriteLine("Devi inserire una scelta");
                        Console.WriteLine("\n");
                        break;
                }
            }while (cicla);
            Console.ReadKey();
        }
        static void Main(string[] args)
        {
            bool riconoscimentopin = false;
            bool tesseraTrovata = false;
            //Elenco delle Utenze del bancomat
            List<Bancomat> banc = new List<Bancomat>();
            //Connessione al Databalse
            SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DbBanca;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "SELECT * FROM Tbl_Utenze";
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Bancomat banc1 = new Bancomat();
                banc1.Tessera = string.Format("{0}", reader["Tessera"]);
                banc1.Nome = string.Format("{0}", reader["Nome"]);
                banc1.Cognome = string.Format("{0}", reader["Cognome"]);
                banc1.CodicePin = string.Format("{0}", reader["CodicePin"]);
                banc1.Saldo = Convert.ToInt32(reader["Saldo"]);
                banc.Add(banc1);
            }
            con.Close();
            do
            {
                Console.WriteLine("Inserisci il numero della tessera");
                string tessera = Console.ReadLine();
                tesseraTrovata = false;
                int i = 0;
                while (i < banc.Count && tesseraTrovata == false)
                {
                    //Effettua il controllo sul numero della tessera
                    //la confronta con quella nel DB.
                    if (tessera == banc[i].Tessera)
                    {
                        Console.WriteLine("La tessera è stata ricosciuta.");
                        Console.WriteLine("\n");
                        Console.WriteLine("Inserisci il pin della tessera");
                        string pin = Console.ReadLine();
                        tesseraTrovata = true;
                        //Eseguo un controllo sul pin
                        if (pin == banc[i].CodicePin)
                        {
                            Console.WriteLine("Pin corretto");
                            riconoscimentopin = true;
                            Console.ReadLine();
                            Console.Clear();
                            Operazioni(banc[i]);
                        }
                        else
                        {
                            Console.WriteLine("Pin sbagliato");
                            Console.ReadLine();
                        }
                    }
                    else
                    {
                        i++;
                    }
                }
            }
            while (riconoscimentopin == false);
        }
    }
}
