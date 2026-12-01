using System.Numerics;
using Raylib_cs;

namespace MiJuego
{
    internal class Helicoptero : MedioDeTransporte
    {
        private readonly float alturaObjetivo;

        public Helicoptero(Vector2 posicion, float velocidad, float alturaObjetivo)
            : base(posicion, velocidad)
        {
            this.alturaObjetivo = alturaObjetivo;
        }

        public override void Moverse()
        {
            if (Posicion.Y > alturaObjetivo)
                Posicion = new Vector2(Posicion.X, Posicion.Y - Velocidad);
            else
                Posicion = new Vector2(Posicion.X + Velocidad, Posicion.Y);
        }

        public override void Dibujar()
        {
            Raylib.DrawEllipse((int)Posicion.X, (int)Posicion.Y, 35, 15, Color.Purple);
            Raylib.DrawRectangle((int)Posicion.X - 8, (int)Posicion.Y - 35, 16, 20, Color.Purple);
            Raylib.DrawLine((int)Posicion.X - 45, (int)Posicion.Y - 40, (int)Posicion.X + 45, (int)Posicion.Y - 40, Color.Black);
            Raylib.DrawLine((int)Posicion.X, (int)Posicion.Y - 35, (int)Posicion.X, (int)Posicion.Y - 40, Color.Black);
        }
    }
}
