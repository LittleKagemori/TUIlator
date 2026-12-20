using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

var app = Application.Create();
var window = new Window() { Title = "Hello World (Esc to quit)" };


var label = new Label()
{
    Text = "Hello, Terminal.Gui v2!",
    X = Pos.Center(),
    Y = Pos.Center()
};

var equationOutput = new TextField()
{
    // ReadOnly = true,
    X = Pos.Center(),
    Y = Pos.Top(window),
    Width = Dim.Fill()
};


var resultOutput = new TextField()
{
    // ReadOnly = true,
    X = Pos.Center(),
    Y = Pos.Bottom(equationOutput),
    Width = Dim.Fill()
};

app.Init();
window.Add(label, equationOutput, resultOutput);
app.Run(window);



