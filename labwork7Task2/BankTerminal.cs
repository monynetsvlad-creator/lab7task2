
    public class BankTerminal
    {
        
        public event Action<int> OnMoneyWithdraw;

        public void Withdraw(int amount)
        {
            Console.WriteLine($"[Термінал] Спроба зняття суми: {amount} грн.");
            OnMoneyWithdraw?.Invoke(amount);
        }
    }
