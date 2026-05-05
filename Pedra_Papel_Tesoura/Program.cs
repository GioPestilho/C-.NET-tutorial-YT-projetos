using Pedra_Papel_Tesoura;

namespace jokenpo;

public class Program
{
    public enum Choice
    {
        Pedra,
        Papel,
        Tesoura,
        Sair
    }
    public static void Main()
    {
        Choice userInput;

        Console.WriteLine("Bem-vindo ao jogo Pedra, Papel e Tesoura!\n");
        while (true)
        {
            CPU_choice cpu = new CPU_choice();
            Choice cpuChoice = cpu.choice();

            Console.WriteLine("Escolha: ");
            Console.WriteLine("1 - Pedra");
            Console.WriteLine("2 - Papel");
            Console.WriteLine("3 - Tesoura");
            Console.WriteLine("4 - Sair");
            userInput = (Choice)(int.Parse(Console.ReadLine()) - 1);

            Console.WriteLine("\nA CPU escolheu: " + cpuChoice);
            Console.WriteLine($"E você escolheu: {userInput}. Então isso significa que...\n");

            if (userInput == null)
            {
                Console.WriteLine("Valor inválido. Tente novamente.\n");
                continue;
            }
            else if (userInput == Choice.Sair)
            {
                Console.WriteLine("Você arregou, deu rage quit foi? kk");
                break;
            }
            else if (userInput == cpuChoice)
            {
                Console.WriteLine("Empate!\n");
            }
            else
            {
                switch (userInput)
                {
                    case Choice.Pedra:
                        if (cpuChoice == Choice.Tesoura)
                            Console.WriteLine("Você ganhou!\n");
                        else
                            Console.WriteLine("Você perdeu!\n");
                        break;
                    case Choice.Papel:
                        if (cpuChoice == Choice.Pedra)
                            Console.WriteLine("Você ganhou!\n");
                        else
                            Console.WriteLine("Você perdeu!\n");
                        break;
                    case Choice.Tesoura:
                        if (cpuChoice == Choice.Papel)
                            Console.WriteLine("Você ganhou!\n");
                        else
                            Console.WriteLine("Você perdeu!\n");
                        break;
                }
            }
        }
        
    }
}