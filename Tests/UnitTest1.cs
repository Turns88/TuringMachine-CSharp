using TuringMachine_CSharp;

namespace Tests;

/*Turing machine
Reads a tape of 1s and 0s (collection) that runs in one direction
There is a tape reader that takes a value from the tape.
Based off the current state and the current value the machine makes an action
The states are A, B, C.
State A & 1 -> State B | State A & 0 -> State A
State B & 1 -> State C | State B & 0 -> State A
State C & 1 -> State End | State C & 0 -> State B
*/

public class TuringMachineTests
{
    [SetUp]
    public void Setup()
    {


    }

    [Test]
    public void CanReturnEachValueOnTape()
    {
        List<int> tape = [1, 0, 0, 1, 1, 0, 1, 1, 1];
        TuringMachine tm = new TuringMachine(tape);
        List<int> output = tm.Process();

        Assert.That(output, Is.EqualTo(tape));
    }
    [Test]
    public void CanTransitionBetweenStateAandB()
    {
        List<int> tape = [1];
        TuringMachine tm = new TuringMachine(tape);
        tm.Start();
        ITuringMachineState actualEndState = tm.CurrentState;
        Assert.That(actualEndState, Is.TypeOf<TuringMachineStateB>());
    }
    [Test]
    public void CanTransitionBetweenStateBandC()
    {
        List<int> tape = [1, 1,1];
        TuringMachine tm = new TuringMachine(tape);
        tm.Start();
        ITuringMachineState actualEndState = tm.CurrentState;
        Assert.That(actualEndState, Is.TypeOf<TuringMachineStateC>());
    }
    [Test]
    public void MachineTerminatesAtStateC()
    {
        List<int> tape = [1, 1,1,0,1];
        TuringMachine tm = new TuringMachine(tape);
        tm.Start();
        ITuringMachineState actualEndState = tm.CurrentState;
        Assert.That(actualEndState, Is.TypeOf<TuringMachineStateC>());
    }
}
