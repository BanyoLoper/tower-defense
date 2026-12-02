

using UnityEngine;

namespace Alumnos.Jefe
{
    public class JefeMuerto : Estado
    {
        Agente agente;

        public override void Entrar(string anterior)
        {
            agente = Ctx.Obtener<Agente>("agente");

            Debug.Log("Jefe: entre a Muerto");

            if (agente != null)
            {
                agente.Animar("Muerte1");

                Efectos.Reproducir(
                    Fx.Explosion,
                    agente.Pos
                );
            }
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
