namespace TuringMachine_CSharp;

public class TuringMachineStateC : ITuringMachineState
    
{
    public ITuringMachineState Transition(int currentValue)
    {
        if (currentValue == 0)
        {
            ITuringMachineState newState = new TuringMachineStateB();
            return newState;
        }
        ITuringMachineState sameState = new TuringMachineStateC();
        return sameState;
    }
}