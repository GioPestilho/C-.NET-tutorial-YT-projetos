namespace Aula11;

public class Program
{
    public static void Main()
    {

        //Ex 1:
        //bool boolValue = true;

        //switch (boolValue)
        //{
        //    case true:
        //        Console.WriteLine("O valor é true");
        //        break;

        //    case false:
        //        Console.WriteLine("O valor é false");
        //        break;
        //}


        //Ex 2:
        //Console.WriteLine("========Dia da Semana===========");
        //Console.WriteLine("Digite um número de 1 a 7: ");
        //int dayOfWeek = Convert.ToInt32(Console.ReadLine());

        //switch (dayOfWeek)
        //{
        //    case 1:
        //        Console.WriteLine("O dia da semana é Domingo");
        //        break;
        //    case 2:
        //        Console.WriteLine("O dia da semana é Segunda-feira");
        //        break;
        //    case 3:
        //        Console.WriteLine("O dia da semana é Terça-feira");
        //        break;
        //    case 4:
        //        Console.WriteLine("O dia da semana é Quarta-feira");
        //        break;
        //    case 5:
        //        Console.WriteLine("O dia da semana é Quinta-feira");
        //        break;
        //    case 6:
        //        Console.WriteLine("O dia da semana é Sexta-feira");
        //        break;
        //    case 7:
        //        Console.WriteLine("O dia da semana é Sábado");
        //        break;
        //    default:
        //        Console.WriteLine("Número inválido. Por favor, digite um número de 1 a 7.");
        //        break;

        //}

        //Ex 3:
        Console.WriteLine("=======Desempenho Escolar==========");
        Console.WriteLine("Digite sua nota: ");
        int score = Convert.ToInt32(Console.ReadLine());

        switch (score)
        {
            case 10:
            case 9:
                Console.WriteLine("Ótimo");
                break;

            case 8: 
            case 7:
                Console.WriteLine("Bom");
                break;

            case 6:
                Console.WriteLine("Regular");
                break;

            case 5:
                Console.WriteLine("Ruim");
                break;

            case 0:
                Console.WriteLine("Tu é um fracasso, muito burro slk, morra menó");
                break;

            default:
                Console.WriteLine("Horrível");
                break;
        }
    }
}