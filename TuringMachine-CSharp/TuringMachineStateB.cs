namespace TuringMachine_CSharp;

public class TuringMachineStateB : ITuringMachineState
{
    public ITuringMachineState Transition(int currentValue)
    {
        if (currentValue == 1)
        {
            ITuringMachineState newState = new TuringMachineStateC();
            return newState;

        }
        ITuringMachineState sameState = new TuringMachineStateA();
        return sameState;
    }
}