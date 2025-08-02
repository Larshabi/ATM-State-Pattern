using ATMStateMachine.Interfaces;
using ATMStateMachine.States;

namespace ATMStateMachine
{
    public class ATMMachine : IATMState
    {
        public IATMState AtmMachineState = null;
        public ATMMachine()
        {
            AtmMachineState = new DebitCardNotInsertedState();
        }

        public void InsertDebitCard()
        {
            AtmMachineState.InsertDebitCard();
            if(AtmMachineState is DebitCardNotInsertedState)
            {
                AtmMachineState = new DebitCardInsertedState();
                Console.WriteLine($"ATM Machine internal state has been changed to : {AtmMachineState.GetType().Name}");
            }
        }

        public void EnterPin()
        {
            AtmMachineState.EnterPin();
        }

        public void WithdrawMoney()
        {
            AtmMachineState.WithdrawMoney();
        }

        public void EjectDebitCard()
        {
            AtmMachineState.EjectDebitCard();
            if (AtmMachineState is DebitCardInsertedState)
            {
                AtmMachineState = new DebitCardNotInsertedState();
                Console.WriteLine($"ATM Machine internal state has been changed to : {AtmMachineState.GetType().Name}");
            }
        }
    }
}
