using System.Numerics;
using Raylib_cs;

namespace MiJuego
{
    internal class Bicicleta : MedioDeTransporte
    {
        public Bicicleta(Vector2 posicion, float velocidad)
            : base(posicion, velocidad)
        {
        }

        public override void Moverse()
        {
            Posicion = new Vector2(Posicion.X + Velocidad, Posicion.Y);
        }

        public override void Dibujar()
        {
            Raylib.DrawCircle((int)Posicion.X, (int)Posicion.Y, 12, Color.DarkGray);
            Raylib.DrawCircle((int)Posicion.X + 45, (int)Posicion.Y, 12, Color.DarkGray);
            Raylib.DrawLine((int)Posicion.X, (int)Posicion.Y, (int)Posicion.X + 20, (int)Posicion.Y - 20, Color.Green);
            Raylib.DrawLine((int)Posicion.X + 20, (int)Posicion.Y - 20, (int)Posicion.X + 45, (int)Posicion.Y, Color.Green);
            Raylib.DrawLine((int)Posicion.X, (int)Posicion.Y, (int)Posicion.X + 45, (int)Posicion.Y, Color.Green);
            Raylib.DrawLine((int)Posicion.X + 20, (int)Posicion.Y - 20, (int)Posicion.X + 28, (int)Posicion.Y - 32, Color.Green);
        }
    }
}
