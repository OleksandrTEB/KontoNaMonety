using System.Drawing;

namespace KontoNaMonety
{
    internal class Bankomat : Automat
    {
        protected override string Nazwa
        {
            get { return "Bankomat"; }
        }

        public Bankomat() : base(100)
        {
        }

        public void ZaladujMonety(int ilosc, decimal nominal)
        {
            foreach (Moneta objektMonety in _pojemnik)
            {
                if (objektMonety.WartoscMonety == nominal)
                {
                    if ((objektMonety.Ilosc + ilosc) <= objektMonety.MaxIlosc)
                    {
                        objektMonety.Ilosc += ilosc;
                        return;
                    }
                    else
                    {
                        Kolory.Konsola("Za dużo monet!", ConsoleColor.DarkRed);
                        return;
                    }
                }
            }
        }

        //public void Wyplac(KontoBankowe konto, decimal kwota)
        //{
        //    if (konto.Wyplac(kwota))
        //    {
        //        if (CzyDaSieWyplacic(kwota))
        //        {
        //            decimal pierwszaKwota = kwota;

        //            foreach (Moneta moneta in _pojemnik)
        //            {
        //                while (kwota >= moneta.WartoscMonety && moneta.Ilosc > 0)
        //                {
        //                    kwota -= moneta.WartoscMonety;
        //                    moneta.Ilosc--;

        //                    Moneta znalezionaMoneta = _wydaneMonety.Find(m => m.WartoscMonety == moneta.WartoscMonety);
        //                    znalezionaMoneta.Ilosc++;
        //                }
        //            }

        //            _kolory.Konsola($"Wyplacono: {pierwszaKwota} zl", ConsoleColor.Green);
        //        }
        //    }
        //    else
        //    {
        //        _kolory.Konsola("Nieudana wypłata, niewystarcza środków na koncie!", ConsoleColor.DarkRed);
        //    }
        //}

        //public bool CzyDaSieWyplacic(decimal kwota)
        //{
        //    List<Moneta> pojemnikDoLiczenia = new List<Moneta>();

        //    foreach(Moneta m in _pojemnik)
        //    {
        //        pojemnikDoLiczenia.Add(new Moneta(m));
        //    }

        //    foreach(Moneta moneta in pojemnikDoLiczenia)
        //    {
        //        if (moneta.Ilosc > 0)
        //        {
        //            while (kwota >= moneta.WartoscMonety && moneta.Ilosc > 0)
        //            {
        //                kwota -= moneta.WartoscMonety;
        //                moneta.Ilosc--;
        //            }
        //        }
        //    }

        //    if (kwota > 0)
        //    {
        //        _kolory.Konsola("Niewystarcza srodkuw w bankomacie!", ConsoleColor.DarkRed);
        //        return false;
        //    }

        //    return true;
        //}
    }
}
