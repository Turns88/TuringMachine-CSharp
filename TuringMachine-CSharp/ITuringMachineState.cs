namespace TuringMachine_CSharp;

public interface ITuringMachineState
{
    public ITuringMachineState Transition(int currentValue);
}