// Spectre Console lib
using Spectre.Console;
// Terminal GUI libs
using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

ConsoleApp();

static void ConsoleApp()
{
    // NOTE: check wtf this is
    using IApplication app = Application.Create();
    using Window window = new() { Title = "Hello, World! (Press ESC to DIE)" };
    using Button buttonTest = new() { };

    // using IDisposable grid = TableData.CreateGrid() {};

    app.Init();

    // {
    //     Text = "Hello, Terminal.Gui v2!",
    //     X = Pos.Center(),
    //     Y = Pos.Center(),
    // };

    // window.Add(label);
    app.Run(window);
}
