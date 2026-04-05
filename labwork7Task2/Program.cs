using System;

namespace Labwork7
{
    public class BankTerminal
    {
        public Action<int> OnMoneyWithdraw;
        public void Withdraw(int amount)
        {
            Console.WriteLine($"[Термінал] Спроба зняття: {amount} грн.");
            OnMoneyWithdraw?.Invoke(amount);
        }
    }
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var terminal = new BankTerminal();
            terminal.OnMoneyWithdraw += amt => Console.WriteLine($"SMS: Знято {amt} грн.");
            
            terminal.OnMoneyWithdraw = null; 
            
            terminal.OnMoneyWithdraw?.Invoke(999999);

            terminal.Withdraw(100);
        }
    }
}