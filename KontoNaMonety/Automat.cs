using System.Globalization;

namespace KontoNaMonety
{
    internal abstract class Automat
    {
        protected abstract string Nazwa { get; }
        protected List<Moneta> _pojemnik;
        protected KoloryKonsoli Kolory;

        protected Automat(int _iloscKazdegoNominaluWPojemniku)
        {
            _pojemnik = new List<Moneta>();

            _pojemnik.Add(new Moneta(5, _iloscKazdegoNominaluWPojemniku));
            _pojemnik.Add(new Moneta(2, _iloscKazdegoNominaluWPojemniku));
            _pojemnik.Add(new Moneta(1, _iloscKazdegoNominaluWPojemniku));
            _pojemnik.Add(new Moneta(0.5m, _iloscKazdegoNominaluWPojemniku));
            _pojemnik.Add(new Moneta(0.2m, _iloscKazdegoNominaluWPojemniku));
            _pojemnik.Add(new Moneta(0.1m, _iloscKazdegoNominaluWPojemniku));

            Kolory = new KoloryKonsoli();
        }

        protected bool ParsowanieMonety(string moneta, out decimal wartoscMonety)
        {
            moneta = moneta.Replace(",", ".");

            if (decimal.TryParse(moneta, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out wartoscMonety))
            {
                return true;
            }

            kolory.Konsola("Nieudany odczyt monety.", ConsoleColor.DarkRed);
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
                        kolory.Konsola($"Moneta o nominale: {objektMonety.WartoscMonety} zł nie zmiania stanu konta.", ConsoleColor.Red);
                        kolory.Konsola($"Zwrucono monete o nominale: {objektMonety.WartoscMonety} zł", ConsoleColor.Red);
                        return false;
                    }
                    else
                    {
                        objektMonety.Ilosc++;
                        kolory.Konsola($"Przyjęto monetę: {moneta} zł", ConsoleColor.Green);
                        return true;
                    }
                }
            }

            kolory.Konsola("Monety o takim nominale nie istnieje!", ConsoleColor.DarkRed);
            return false;
        }
    }
}
