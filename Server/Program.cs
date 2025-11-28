var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Choose wisely: \n /snake for snake\n /tetris for tetris\n /tictac for tictac");
app.MapGet("/snake", () => "Snake game");
app.MapGet("/tetris", () => "Tetris game");
app.MapGet("/tictac", () => "Tic tac toe game");

app.Run();
