
using UnityEngine;

namespace Alumnos.Lancero
{
    public class LanceroAvanzar : Estado
    {
        public override void Entrar(string anterior)
        {
            Debug.Log("Lancero: entre a Avanzar");
        }

        public override string Actualizar(float dt)
        {
            return null;
        }

        public override string AlRecibir(string trigger, int valor)
        {
            return null;
        }
    }
}