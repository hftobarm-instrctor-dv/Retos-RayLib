using Raylib_cs;

namespace MiJuego
{
    internal class Arbol
    {
        private readonly Kart kart;
        private readonly Rectangle areaColision;
        private bool colisiona;

        public Arbol(Kart kart, float x, float y)
        {
            this.kart = kart;
            areaColision = new Rectangle(x, y, 80, 140);
        }

        public void Actualizar()
        {
            colisiona = Raylib.CheckCollisionRecs(kart.AreaColision, areaColision);
        }

        public void Draw()
        {
            Color colorArbol = colisiona ? Color.Red : Color.Green;

            Raylib.DrawRectangle((int)areaColision.X + 32, (int)areaColision.Y + 70, 16, 70, Color.Brown);
            Raylib.DrawCircle((int)areaColision.X + 40, (int)areaColision.Y + 55, 35, colorArbol);
            Raylib.DrawCircle((int)areaColision.X + 15, (int)areaColision.Y + 75, 25, colorArbol);
            Raylib.DrawCircle((int)areaColision.X + 65, (int)areaColision.Y + 75, 25, colorArbol);
        }
    }
}
