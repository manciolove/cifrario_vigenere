namespace cifrario_vigenere
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string frase = "";
            string chiave = "baia";
            string chiaveRipetuta = "";

            Console.Write("Inserisci una frase: ");
            frase = Console.ReadLine();

            string[] parole = frase.Split(' ');
            frase.Trim();

            int cont = 0;

                for (int i = 0; i < frase.Length; i++)
                {
                    chiaveRipetuta = chiaveRipetuta + chiave[cont];
                    cont = cont + 1;

                    if (cont == chiave.Length)
                    {
                        cont = 0;
                    }
                }

            Console.WriteLine(chiaveRipetuta);
        }
    }
}



    

