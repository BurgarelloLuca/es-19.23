namespace es_19._23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> nomi = new List<string>();
            string input;
            do
            {
                Console.Write("Inserisci un nome (o 'fine' per terminare): ");
                while(int.TryParse(input = Console.ReadLine(), out _))
                {
                    Console.Write("Input non valido. Inserisci un nome (o 'fine' per terminare): ");
                }
                if (input.ToLower() != "fine")
                {
                    nomi.Add(input.ToLower());
                    nomi.Sort();
                }
            } while (input.ToLower() != "fine");
            Console.WriteLine("Nomi inseriti in ordine alfabetico:");
            foreach (string nome in nomi)
            {
                Console.WriteLine(nome);
            }

        }
    }
}
