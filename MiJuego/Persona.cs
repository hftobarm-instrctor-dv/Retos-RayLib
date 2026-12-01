using System.Numerics;
using Raylib_cs;

namespace MiJuego
{
    internal class Persona : MedioDeTransporte
    {
        public Persona(Vector2 posicion, float velocidad)
            : base(posicion, velocidad)
        {
        }

        public override void Moverse()
        {
            Posicion = new Vector2(Posicion.X + Velocidad, Posicion.Y);
        }

        public override void Dibujar()
        {
            Raylib.DrawCircle((int)Posicion.X, (int)Posicion.Y - 20, 8, Color.Blue);
            Raylib.DrawLine((int)Posicion.X, (int)Posicion.Y - 12, (int)Posicion.X, (int)Posicion.Y + 12, Color.Blue);
            Raylib.DrawLine((int)Posicion.X, (int)Posicion.Y - 5, (int)Posicion.X - 10, (int)Posicion.Y + 5, Color.Blue);
            Raylib.DrawLine((int)Posicion.X, (int)Posicion.Y - 5, (int)Posicion.X + 10, (int)Posicion.Y + 5, Color.Blue);
            Raylib.DrawLine((int)Posicion.X, (int)Posicion.Y + 12, (int)Posicion.X - 8, (int)Posicion.Y + 25, Color.Blue);
            Raylib.DrawLine((int)Posicion.X, (int)Posicion.Y + 12, (int)Posicion.X + 8, (int)Posicion.Y + 25, Color.Blue);
        }
    }
}
