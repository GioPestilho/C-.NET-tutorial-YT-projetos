namespace Aula25
{
    public class BankOperations
    {
        decimal balance = 1000;

        public void CheckBalance()
        {
            Console.WriteLine($"\nSeu saldo é de: R${balance}");
        }
        public void Deposit()
        {
            Console.Write("\nDigite o valor a ser depositado: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Depósito de R${amount} realizado com sucesso. Seu novo saldo é de R${balance}.");
            }
            else
            {
                Console.WriteLine("Valor inválido. Tente novamente mais tarde.");
            }
        }
        public void Withdraw()
        {
            Console.Write("\nInforme o valor a ser retirado: R$");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                if(balance >= amount)
                {
                    balance -= amount;
                    Console.WriteLine($"Saque de R${amount} realizado com sucesso. Seu novo saldo é de R${balance}.");

                }
                else
                {
                    Console.WriteLine("Saldo insuficiente para esta operação.");
                }
            }
            else
            {
                Console.WriteLine("Valor inválido. Tente novamente mais tarde.");
            }
        }
    }
}
