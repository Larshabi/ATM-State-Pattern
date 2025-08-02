namespace ATMStateMachine.Interfaces
{
    public interface IATMState
    {
        void InsertDebitCard();
        void EnterPin();
        void EjectDebitCard();
        void WithdrawMoney();
    }
}
