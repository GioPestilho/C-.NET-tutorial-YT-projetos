namespace Aula12;

public class Program
{
    public static void Main()
    {
        //Ex 1:
        //int i = 0;

        //while (i <= 66)
        //{
        //    i++;

        //    switch (i)
        //    {
        //        case 67:
        //            Console.WriteLine("67 67 67 67 HAHAHAHAHA muita aura");
        //            break;
        //        default:
        //            Console.WriteLine(i);
        //            break;
        //    }

        //}

        //Ex 2:
        double budget = 100;

        while (budget > 0)
        {
            Console.WriteLine("Digite o valor do item que deseja comprar:");
            double itemPrice = Convert.ToDouble(Console.ReadLine());
            if (itemPrice <= budget)
            {
                budget -= itemPrice;
                Console.WriteLine($"Item comprado por {itemPrice:C}. Orçamento restante: {budget:C}");
            }
            else
            {
                Console.WriteLine($"Orçamento insuficiente para comprar este item. Orçamento restante: {budget:C}");
            }
        }
    }
}