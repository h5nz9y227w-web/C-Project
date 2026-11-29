using CLibrary.Helpers;

namespace CLibrary.Menus;

public record Option(string Label, Action Run);

public abstract class Menu
{
    protected abstract string Title { get; }

    protected abstract Option[] Options { get; }

    protected virtual string BackLabel => "Back";

    protected virtual bool PauseAfterChoice => true;

    public void Run()
    {
        while (true)
        {
            Option[] options = Options;

            Console.Clear();
            Ui.Line($"===== {Title} =====\n");
            Ui.Block(options.Select((o, i) => $"{i + 1}. {o.Label}").Append($"0. {BackLabel}"));
            Ui.Line();

            int choice = Input.ReadInt("Choose: ", 0);
            if (choice == 0)
                return;

            if (choice > options.Length)
                Ui.Line("Wrong choice.");
            else
                options[choice - 1].Run();

            if (PauseAfterChoice)
                Input.Pause();
        }
    }
}
