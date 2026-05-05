namespace Aula10
{
    public class Program
    {
        public static void Main()
        {
            bool varContinuity = true;

            Console.WriteLine("========Calculadora simples=========");

            while (varContinuity)
            {
                Console.WriteLine("\nDigite o primeiro número: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Digite o segundo número: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                //Seleção da operação
                Console.WriteLine("\nEscolha a operação: ");
                Console.WriteLine("1 - Adição (+)");
                Console.WriteLine("2 - Subtração (-)");
                Console.WriteLine("3 - Multiplicação (*)");
                Console.WriteLine("4 - Divisão (/)");
                int operation = Convert.ToInt32(Console.ReadLine());

                double result = 0;

                //Condições
                if (operation == 1)
                {
                    result = num1 + num2;
                }
                else if (operation == 2)
                {
                    result = num1 - num2;
                }
                else if (operation == 3)
                {
                    result = num2 * num1;
                }
                else if (operation == 4)
                {
                    if (num2 == 0)
                    {
                        Console.WriteLine("Não é possível dividir por zero!");
                        return;
                    }
                    else
                    {
                        result = num1 / num2;
                    }
                }
                else
                {
                    Console.WriteLine("Operação inválida!");
                    return;
                }

                Console.WriteLine($"\nO resultado é: {result}");

                Console.WriteLine("Deseja realizar outra operação? (s/n)");
                string resposta = Console.ReadLine();
                if (resposta.ToLower() != "s")
                {
                    varContinuity = false;
                } 
                else 
                {
                    varContinuity = true;
                }

            }

        }
    }
}