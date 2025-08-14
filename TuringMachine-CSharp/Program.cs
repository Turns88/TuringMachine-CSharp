// See https://aka.ms/new-console-template for more information
using TuringMachine_CSharp;

List<int> testTape = [1, 0, 0, 1, 0, 1, 0, 0, 0, 0, 0, 1, 1, 0, 1];
TuringMachine myTuringMachine = new TuringMachine(testTape);

myTuringMachine.Start();