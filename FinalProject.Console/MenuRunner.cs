namespace DeliveryConsole;

//Owner: Isaac
//Console menu. Write every line with the TextWriter.
//A null ReadLine result is handled.
//Behavior: Tests/Isaac/ConsoleMenuTests.cs
public class MenuRunner
{
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public MenuRunner(TextReader input, TextWriter output)
    {
        _input = input;
        _output = output;
    }

    public void Run()
    {
        if (_input is null || _output is null)
            throw new ArgumentNullException(nameof(_input));

        throw new NotImplementedException("Tests/Isaac/ConsoleMenuTests.cs");
    }
}
