namespace KontoNaMonety
{
    internal class Wplatomat : Automat
    {
        protected override string Nazwa
        {
            get { return "wplatomat"; }
        }

        public Wplatomat() : base(10)
        {

        }

        // Stwórz metodę WrzucMonete
        public void WrzucMonete(KontoBankowe konto, string moneta)
        {
            if (!ParsowanieMonety(moneta, out decimal wartoscMonety))
            {
                return;
            }

            if (CzyJestTakaMoneta(wartoscMonety))
            {
                konto.Wplac(wartoscMonety);
            }
        }

        //public Wplatomat()
        //{
        //    _tworzeniePojemnika = new PojemnikNaMonety();

        //    _pojemnik = _tworzeniePojemnika.NowyPojemnik(50);

        //    kolory = new KoloryKonsoli();
        //}



        //public void WrzucMonety(KontoBankowe konto, string monety)
        //{
        //    string[] tablicaMonet = monety.Split(' ');

        //    int pryjento = 0, zwrucono = 0;

        //    foreach (string moneta in tablicaMonet)
        //    {
        //        if (!ParsowanieMonety(moneta, out decimal wartoscMonety))
        //        {
        //            zwrucono++;
        //            continue;
        //        }

        //        if (CzyJestTakaMoneta(wartoscMonety))
        //        {
        //            konto.Wplac(wartoscMonety);
        //            pryjento++;
        //        }
        //        else
        //        {
        //            zwrucono++;
        //        }
        //    }

        //    kolory.Konsola($"Pryzjento: {pryjento}, Zwrucono: {zwrucono}\n", ConsoleColor.Magenta);
        //}

        //public bool CzyJestTakaMoneta(decimal moneta)
        //{
        //    foreach (Moneta objektMonety in _pojemnik)
        //    {
        //        if (objektMonety.WartoscMonety == moneta)
        //        {
        //            if ((objektMonety.Ilosc + 1) > objektMonety.MaxIlosc)
        //            {
        //                kolory.Konsola($"Moneta o nominale: {objektMonety.WartoscMonety} zł nie zmiania stanu konta.", ConsoleColor.Red);
        //                kolory.Konsola($"Zwrucono monete o nominale: {objektMonety.WartoscMonety} zł", ConsoleColor.Red);
        //                return false;
        //            }
        //            else
        //            {
        //                objektMonety.Ilosc++;
        //                kolory.Konsola($"Przyjęto monetę: {moneta} zł", ConsoleColor.Green);
        //                return true;
        //            }
        //        }
        //    }

        //    kolory.Konsola("Monety o takim nominale nie istnieje!", ConsoleColor.DarkRed);
        //    return false;
        //}



        //public void PokazMonety()
        //{
        //    kolory.Konsola("\nMonety w automacie:", ConsoleColor.DarkBlue);

        //    Moneta.PokazMonetyWpojemniku(_pojemnik);
        //}
    }
}