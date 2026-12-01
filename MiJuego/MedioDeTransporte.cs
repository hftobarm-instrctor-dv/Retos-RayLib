using System.Numerics;
using Raylib_cs;

namespace MiJuego
{
    internal abstract class MedioDeTransporte
    {
        public Vector2 Posicion { get; protected set; }
        public float Velocidad { get; protected set; }

        protected MedioDeTransporte(Vector2 posicion, float velocidad)
        {
            Posicion = posicion;
            Velocidad = velocidad;
        }

        public virtual void Moverse()
        {
            Posicion = new Vector2(Posicion.X + Velocidad, Posicion.Y);
        }

        public abstract void Dibujar();
    }
}
