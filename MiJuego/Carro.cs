using System.Numerics;
using Raylib_cs;

namespace MiJuego
{
    internal class Carro : MedioDeTransporte
    {
        private readonly float aceleracion;
        private readonly float velocidadMaxima;

        public Carro(Vector2 posicion, float aceleracion, float velocidadMaxima)
            : base(posicion, 0)
        {
            this.aceleracion = aceleracion;
            this.velocidadMaxima = velocidadMaxima;
        }

        public override void Moverse()
        {
            Velocidad = MathF.Min(Velocidad + aceleracion, velocidadMaxima);
            Posicion = new Vector2(Posicion.X + Velocidad, Posicion.Y);
        }

        public override void Dibujar()
        {
            Raylib.DrawRectangle((int)Posicion.X, (int)Posicion.Y - 25, 70, 25, Color.Red);
            Raylib.DrawRectangle((int)Posicion.X + 15, (int)Posicion.Y - 40, 35, 15, Color.Red);
            Raylib.DrawCircle((int)Posicion.X + 15, (int)Posicion.Y, 8, Color.Black);
            Raylib.DrawCircle((int)Posicion.X + 55, (int)Posicion.Y, 8, Color.Black);
        }
    }
}
