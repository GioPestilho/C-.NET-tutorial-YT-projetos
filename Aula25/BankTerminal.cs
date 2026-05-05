namespace Aula25
{
    public class BankTerminal
    {
        public void Start()
        {
            BankOperations bank = new BankOperations();
            int choice;
            Console.WriteLine("\nBem-vindo ao terminal bancário!");
            do
            {
                DisplayMenu();
                Console.Write("\nEscolha uma opção: ");
                if (int.TryParse(Console.ReadLine(), out choice))
                {
                    switch (choice)
                    {
                        case 1:
                            bank.CheckBalance();
                            break;
                        case 2:
                            bank.Deposit();
                            break;
                        case 3:
                            bank.Withdraw();
                            break;
                        case 4:
                            Console.WriteLine("Obrigado por usar o terminal bancário. Até logo!");
                            break;
                        default:
                            Console.WriteLine("Opção inválida. Por favor, tente novamente.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Por favor, insira um número.");
                }
            } while (choice != 4);
        }
        public void DisplayMenu()
        {
            Console.WriteLine("1. Verificar saldo");
            Console.WriteLine("2. Depositar dinheiro");
            Console.WriteLine("3. Saque");
            Console.WriteLine("4. Sair");
        }
    }
}
