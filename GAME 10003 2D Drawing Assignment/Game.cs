// Include the namespaces (code libraries) you need below.
using Raylib_cs;
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    public class Game
    {
        // Define the variables, like float and Vector2
        float rotation = 0;
        Vector2[] teeth = new Vector2[12];
        Vector2[] triangle = new Vector2[12];

        public void Setup()
        {
            Window.SetTitle("Gear Turns");
            Window.SetSize(400, 400);
        }

        public void Update()
        {
            //When the mouse is clicked, roatate the gear 10f
            if (Input.IsMouseButtonPressed(MouseInput.Left))
            {
                rotation += 10f;
            }

            Window.ClearBackground(Color.LightGray);
            Draw.FillColor = Color.Black;
            Draw.LineColor = Color.Black;
            Draw.Circle(200, 200, 100);

            float centerX = 200;
            float centerY = 200;
            float radius = 100;

            // Draw black square teeth for the gear
            for (int i = 0; i < 12; i++)
            {
                double angle = rotation * Math.PI / 180 + i * Math.PI * 2 / 12;
                float x = centerX + (float)(radius * Math.Cos(angle));
                float y = centerY + (float)(radius * Math.Sin(angle));
                teeth[i] = new Vector2(x, y);
            }

            // Draw white triangles as deep cutouts
            Draw.FillColor = Color.LightGray;
            for (int i = 0; i < 12; i++)
            {
                double angle1 = rotation * Math.PI / 180 + i * Math.PI * 2 / 12;
                double angle2 = rotation * Math.PI / 180 + (i + 1) * Math.PI * 2 / 12;

                float baseRadius = radius - 10;
                Vector2 p1 = new Vector2(centerX + (float)(baseRadius * Math.Cos(angle1)),
                                         centerY + (float)(baseRadius * Math.Sin(angle1)));
                Vector2 p2 = new Vector2(centerX + (float)(baseRadius * Math.Cos(angle2)),
                                         centerY + (float)(baseRadius * Math.Sin(angle2)));

                // Tip pulled much closer to center for longer triangle
                Vector2 tip = new Vector2((p1.X + p2.X + centerX * 6) / 8,
                                          (p1.Y + p2.Y + centerY * 6) / 8);

                Draw.Triangle(p1, p2, tip);
            }

            // Draw black square teeth
            Draw.FillColor = Color.Black;
            for (int i = 0; i < 12; i++)
            {
                Draw.Rectangle(teeth[i].X - 5, teeth[i].Y - 5, 10, 10);
            }
        }
    }
}