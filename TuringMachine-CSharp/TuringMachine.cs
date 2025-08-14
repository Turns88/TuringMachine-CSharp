namespace TuringMachine_CSharp;

public class TuringMachine(List<int> tape)
{
    private int CurrentValue { get; set; }
    private  List<int> Tape = tape;
    private List<int> TapeList {get; set; } = [];
    public ITuringMachineState CurrentState { get; set; } = new TuringMachineStateA();

    public List<int> Process()
    {
        //create an iterator
        IEnumerator<int> pointer = tape.GetEnumerator();
        
        while (pointer.MoveNext())
        {
            CurrentValue = pointer.Current;
            CurrentState.Transition(CurrentValue);
            TapeList.Add(CurrentValue);
        }
        

        return TapeList;

    }

    public void Start()
    {
        IEnumerator<int> pointer = tape.GetEnumerator();
        while (CurrentState != new TuringMachineStateC() && pointer.MoveNext())
        {
            Console.WriteLine($"I am in State:{CurrentState}\nThe current value is: {CurrentValue}");
            CurrentValue = pointer.Current;
            CurrentState = CurrentState.Transition(CurrentValue);
        }
        Console.WriteLine($"I have finished!\nMy end state is: {CurrentState}");
    }

}