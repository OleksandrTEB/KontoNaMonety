namespace KontoNaMonety
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Tworzenie konta
            KontoBankowe kontoBankowe = new KontoBankowe();
            KontoBankowe kontoBankowe2 = new KontoBankowe();

            // Tworzenie automatu do wpłat
            Wplatomat woplatomat = new Wplatomat();

            Bankomat bankomat = new Bankomat();

            KoloryKonsoli kolory = new KoloryKonsoli();



            // Main
            woplatomat.WrzucMonete(kontoBankowe, "5");
            woplatomat.WrzucMonety(kontoBankowe, "0.5 0,2 0,2 0,2");
            woplatomat.WrzucMonete(kontoBankowe, "2");
            woplatomat.WrzucMonete(kontoBankowe, "1");

            bankomat.ZaladujMonety(101, 5);
            bankomat.ZaladujMonety(1, 5);
            bankomat.ZaladujMonety(10, 2);
            bankomat.ZaladujMonety(10, 1);
            bankomat.ZaladujMonety(2, 0.2m);
            bankomat.ZaladujMonety(6, 0.1m);

            kontoBankowe.StanKonta();

            bankomat.Wyplac(kontoBankowe, 5.5m);

            kontoBankowe.StanKonta();

            bankomat.Wyplac(kontoBankowe, 1000000);

            bankomat.Wyplac(kontoBankowe, 0.7m);

            kontoBankowe.StanKonta();
            kontoBankowe.SumaWplat();
            Console.WriteLine($"Maksamalna suma wplaty: {kontoBankowe.MaksumalnaSumaWplaty()}");
            Console.WriteLine($"Maksamalna suma wplaty: {kontoBankowe2.MaksumalnaSumaWplaty()}");
        }
    }
}