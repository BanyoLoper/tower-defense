using UnityEngine;
using System;

namespace Alumnos.Lancero
{
    public class LanceroAcercarse : Estado
    {
        Agente agente;
        LanceroController ctrl;

        public override void Entrar(string anterior)
        {
            agente = Ctx.Obtener<Agente>("agente");
            ctrl = Ctx.Obtener<LanceroController>("ctrl");
            agente.Animar(Anim.Caminar);
        }

        public override string Actualizar(float dt)
        {
            Agente hostil = Sensor.HostilMasCercano(agente, 6f);
            if (hostil == null)
            {
                return "LanceroAvanzar";
            }

            float distancia = Vector3.Distance(agente.transform.position, hostil.transform.position);
            if (distancia <= 2.8f)
            {
                return "LanceroEstocada";
            }

            float velocidadMax = 5f;
            Vector3 steering = Steering.Seek(agente.transform.position, hostil.transform.position, velocidadMax);
            agente.cuerpo.Mover(steering, dt);

            return null;
        }

        public override string AlRecibir(string trigger, int valor)
        {
            return null;
        }
    }
}