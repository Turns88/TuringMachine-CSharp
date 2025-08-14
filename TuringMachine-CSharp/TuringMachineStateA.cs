namespace TuringMachine_CSharp;

public class TuringMachineStateA : ITuringMachineState
{


    public ITuringMachineState Transition(int currentValue)
    {
        if (currentValue == 1)
        {
            ITuringMachineState newState = new TuringMachineStateB();
            return newState;

        }
        ITuringMachineState sameState = new TuringMachineStateA();
        return sameState;
    }
}