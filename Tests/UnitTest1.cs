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
        List<int> tape = [1, 0, 0, 1, 1, 0, 1, 1, 1];
        TuringMachine tm = new TuringMachine(tape);

    }

    [Test]
    public void Test1()
    {
        int x = 10;
        Assert.That(x, Is.EqualTo(20));
    }
}
