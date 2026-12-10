namespace SpaceBattle;

public sealed class RegisterIoCDependencyCommandInjectableCommand : ICommand
{
    public void Execute()
    {
        Ioc.Register("Commands.CommandInjectable", args => new CommandInjectableCommand());
    }
}