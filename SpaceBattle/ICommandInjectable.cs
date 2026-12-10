namespace SpaceBattle;

/// <summary>
/// Команда, в которую внедряется другая команда, вызываемая при её Execute.
/// Используется в CommandInjectableCommand (ЛР2, задача 17).
/// </summary>
public interface ICommandInjectable
{
    void Inject(ICommand command);
}
