using ATMStateMachine.Interfaces;

namespace ATMStateMachine.States
{
    public class DebitCardInsertedState : IATMState
    {
        public void InsertDebitCard()
        {
            Console.WriteLine("You cannot insert debit card, as debit card is already there!");
        }

        public void EjectDebitCard()
        {
            Console.WriteLine("Card ejected successfully");
        }

        public void EnterPin()
        {
            Console.WriteLine("Pin Inserted successfully");
        }

        public void WithdrawMoney()
        {
            Console.WriteLine("Money withdrawn successfully");
        }
    }
}
