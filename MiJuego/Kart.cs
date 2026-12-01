using Raylib_cs;

namespace MiJuego
{
    internal class Kart
    {
        public float x = 0;

        public float y = 200f;

        public Raylib_cs.Rectangle AreaColision =>
            new Raylib_cs.Rectangle(x, y, 50, 38);


        public void Actualizar()
        {
            const float velocidad = 3f;

            if (Raylib.IsKeyDown(KeyboardKey.W))
                y -= velocidad;

            if (Raylib.IsKeyDown(KeyboardKey.A))
                x -= velocidad;

            if (Raylib.IsKeyDown(KeyboardKey.S))
                x += velocidad;

            if (Raylib.IsKeyDown(KeyboardKey.D))
                y += velocidad;
        }

        public void Draw()
        {
            Raylib.DrawRectangle((int)x, (int)y + 8, 50, 24, Color.Red);

            Raylib.DrawCircle((int)x + 10, (int)y + 8, 7, Color.Black);
            Raylib.DrawCircle((int)x + 40, (int)y + 8, 7, Color.Black);
            Raylib.DrawCircle((int)x + 10, (int)y + 32, 7, Color.Black);
            Raylib.DrawCircle((int)x + 40, (int)y + 32, 7, Color.Black);
        }
    }
}
