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
                        int zmiesciSie = objektMonety.MaxIlosc - objektMonety.Ilosc;
                        int nieZmiescilo = ilosc - zmiesciSie;

                        objektMonety.Ilosc += zmiesciSie;

                        _kolory.Konsola($"Zmiescilo sie tylko: {zmiesciSie} monet", ConsoleColor.Green);
                        _kolory.Konsola($"Nie zmiescilo sie: {nieZmiescilo} monet", ConsoleColor.DarkRed);
                        return;
                    }
                }
            }
        }
    }
}