namespace KontoNaMonety
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Tworzenie konta
            KontoBankowe kontoBankowe = new KontoBankowe();

            Wplatomat wplatomat = new Wplatomat();

            wplatomat.WrzucMonete(kontoBankowe, "5");
        }
    }
}