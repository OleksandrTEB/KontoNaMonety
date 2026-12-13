using System.Globalization;

namespace KontoNaMonety
{
    internal abstract class Automat
    {
        protected abstract string Nazwa { get; }
        protected List<Moneta> _pojemnik;
        protected KoloryKonsoli _kolory;

        protected Automat(int _iloscKazdegoNominaluWPojemniku)
        {
            _pojemnik = new List<Moneta>();

            _pojemnik.Add(new Moneta(5, _iloscKazdegoNominaluWPojemniku));
            _pojemnik.Add(new Moneta(2, _iloscKazdegoNominaluWPojemniku));
            _pojemnik.Add(new Moneta(1, _iloscKazdegoNominaluWPojemniku));
            _pojemnik.Add(new Moneta(0.5m, _iloscKazdegoNominaluWPojemniku));
            _pojemnik.Add(new Moneta(0.2m, _iloscKazdegoNominaluWPojemniku));
            _pojemnik.Add(new Moneta(0.1m, _iloscKazdegoNominaluWPojemniku));

            _kolory = new KoloryKonsoli();
        }

        public void Wyplac(KontoBankowe konto, decimal kwota)
        {
            if (konto.Wyplac(kwota))
            {
                if (CzyDaSieWyplacic(kwota))
                {
                    decimal pierwszaKwota = kwota;

                    foreach (Moneta moneta in _pojemnik)
                    {
                        while (kwota >= moneta.WartoscMonety && moneta.Ilosc > 0)
                        {
                            kwota -= moneta.WartoscMonety;
                            moneta.Ilosc--;
                        }
                    }

                    _kolory.Konsola($"Wyplacono: {pierwszaKwota} zl", ConsoleColor.Green);
                }
            }
            else
            {
                _kolory.Konsola("Nieudana wypłata, niewystarcza środków na koncie!", ConsoleColor.DarkRed);
            }
        }

        public bool CzyDaSieWyplacic(decimal kwota)
        {
            List<Moneta> pojemnikDoLiczenia = new List<Moneta>();

            foreach (Moneta m in _pojemnik)
            {
                pojemnikDoLiczenia.Add(new Moneta(m));
            }

            foreach (Moneta moneta in pojemnikDoLiczenia)
            {
                if (moneta.Ilosc > 0)
                {
                    while (kwota >= moneta.WartoscMonety && moneta.Ilosc > 0)
                    {
                        kwota -= moneta.WartoscMonety;
                        moneta.Ilosc--;
                    }
                }
            }

            if (kwota > 0)
            {
                _kolory.Konsola("Niewystarcza srodkuw w bankomacie!", ConsoleColor.DarkRed);
                return false;
            }

            return true;
        }

        protected bool ParsowanieMonety(string moneta, out decimal wartoscMonety)
        {
            moneta = moneta.Replace(",", ".");

            if (decimal.TryParse(moneta, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out wartoscMonety))
            {
                return true;
            }

            _kolory.Konsola("Nieudany odczyt monety.", ConsoleColor.DarkRed);
            return false;
        }

        protected bool CzyJestTakaMoneta(decimal moneta)
        {
            foreach (Moneta objektMonety in _pojemnik)
            {
                if (objektMonety.WartoscMonety == moneta)
                {
                    if ((objektMonety.Ilosc + 1) > objektMonety.MaxIlosc)
                    {
                        _kolory.Konsola($"Moneta o nominale: {objektMonety.WartoscMonety} zł nie zmiania stanu konta.", ConsoleColor.Red);
                        _kolory.Konsola($"Zwrucono monete o nominale: {objektMonety.WartoscMonety} zł", ConsoleColor.Red);
                        return false;
                    }
                    else
                    {
                        objektMonety.Ilosc++;
                        _kolory.Konsola($"Przyjęto monetę: {moneta} zł", ConsoleColor.Green);
                        return true;
                    }
                }
            }

            _kolory.Konsola("Monety o takim nominale nie istnieje!", ConsoleColor.DarkRed);
            return false;
        }

        protected void PokazMonety(string nazwa)
        {
            _kolory.Konsola($"\nMonety w {nazwa}:", ConsoleColor.DarkBlue);

            Moneta.PokazMonetyWpojemniku(_pojemnik);
        }
    }
}