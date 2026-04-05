using System;

namespace Labwork7
{
    public class BankTerminal
    {
        public event Action<int> OnMoneyWithdraw;

        public void Withdraw(int amount)
        {
            Console.WriteLine($"[Термінал] Спроба зняття суми: {amount} грн.");
            OnMoneyWithdraw?.Invoke(amount);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var terminal = new BankTerminal();

            terminal.OnMoneyWithdraw += amt => 
                Console.WriteLine($"[SMS] З вашого рахунку знято {amt} грн.");

            terminal.Withdraw(100);
        }
    }
}