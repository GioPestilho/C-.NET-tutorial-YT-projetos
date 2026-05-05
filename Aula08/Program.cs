namespace Aula08
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("==========Operadores Relacionais==========");
            Console.WriteLine("\nDigite um número:");
            int x = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite mais um número:");
            int y = Convert.ToInt32(Console.ReadLine());

            string result;

            //Operador de Igualdade (==)
            if (x == y)
            {
                result = "Os números são iguais.";
               
            }
            else
            {
                result = "Os números são diferentes.";

            }

            Console.WriteLine("\nIgualdade (==): " + result);

            //Operador de Diferença (!=)
            if (x != y)
            {
                result = "Os números são diferentes.";
            }
            else
            {
                result = "Os números são iguais.";
            }

            Console.WriteLine("\nDiferença (!=): " + result);

            //Operador de Maior que (>)
            if (x > y)
            {
                result = "O primeiro número é maior que o segundo.";
            }
            else
            {
                result = "O primeiro número é menor que o segundo.";
            }

            Console.WriteLine("\nMaior que (>): " + result);

            //Operador de Menor que (<)
            if(x < y)
            {
                result = "O segundo número é maior que o primeiro.";
            }
            else
            {
                result = "O segundo número é menor que o primeiro.";
            }

            Console.WriteLine("\nMenor que (<): " + result);

            //Operador de Maior ou Igual a (>=)
            if(x >= y)
            {
                result = "O primeiro número é maior ou igual ao segundo.";
            }
            else
            {
                result = "O primeiro número não é maior ou igual ao segundo.";
            }

            Console.WriteLine("\nMaior ou Igual (>=): " + result);

            //Operador de Menor ou Igual a (<=)
            if (x <= y)
            {
                result = "O primeiro número é menor ou igual ao segundo.";

            }
            else
            {
                result = "O primeiro número não é menor ou igual ao segundo.";
            }

            Console.WriteLine("\nMenor ou Igual (<=): " + result);
        }
    }
}