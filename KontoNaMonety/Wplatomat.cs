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

        public void WrzucMonety(KontoBankowe konto, string monety)
        {
            string[] tablicaMonet = monety.Split(' ');

            int pryjento = 0, zwrucono = 0;

            foreach (string moneta in tablicaMonet)
            {
                if (!ParsowanieMonety(moneta, out decimal wartoscMonety))
                {
                    zwrucono++;
                    continue;
                }

                if (CzyJestTakaMoneta(wartoscMonety))
                {
                    konto.Wplac(wartoscMonety);
                    pryjento++;
                }
                else
                {
                    zwrucono++;
                }
            }

            _kolory.Konsola($"Pryzjento: {pryjento}, Zwrucono: {zwrucono}\n", ConsoleColor.Magenta);
        }
    }
}