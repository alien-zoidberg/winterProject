/*
notes:
    2d game using raylib
    mouse position = player position
    obstacles that obstruct movement
    an enemy that shoots at you
    goal is to dodge for as long as possible
    spawns more enemies as time goes by
    max 8 enemies

Specifics:
    mouse tracking:
    vector2 mouseP = get mouse position
    draw circleV(mouseP, radious 25, color white)
*/
using System.Numerics;
using Raylib_cs;

Raylib.InitWindow(1000, 800, "winterProject"); //width=1000px, height=800px, name="winterProject"
Raylib.SetTargetFPS(60);
Color white = new Color(255, 255, 255);
Color black = new Color(0, 0, 0);

while (!Raylib.WindowShouldClose()) //so long as the window isn't clossed, it will execute the loop
{
    Vector2 mouse = Raylib.GetMousePosition(); //a vector2 position with the same value as the mouse pointer.
    double time = Raylib.GetTime(); //read how long it has been since the window was opend
    int timeElapsed = (int) time;
    string displayedTime = timeElapsed.ToString();
    Raylib.BeginDrawing();
    Raylib.ClearBackground(black);
    Raylib.DrawText(displayedTime, 100, 80, 16, white);
    Raylib.DrawCircleV(mouse, 25, white);
    Raylib.EndDrawing();
}

Console.ReadLine();