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

Raylib.InitWindow(1000, 800, "winterProject");
Raylib.SetTargetFPS(60);
Color white = new Color(255, 255, 255);
Color black = new Color(0, 0, 0);

while (!Raylib.WindowShouldClose())
{
    Vector2 mouse = Raylib.GetMousePosition();
    Raylib.BeginDrawing();
    Raylib.ClearBackground(black);
    Raylib.DrawCircleV(mouse, 25, white);
    Raylib.EndDrawing();
}

Console.ReadLine();