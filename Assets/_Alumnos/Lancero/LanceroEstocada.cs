using UnityEngine;

namespace Alumnos.Lancero
{
    public class LanceroEstocada : Estado
    {
        Agente agente;
        LanceroController ctrl;

        public override void Entrar(string anterior)
        {
            agente = Ctx.Obtener<Agente>("agente");
            ctrl = Ctx.Obtener<LanceroController>("ctrl");
            agente.cuerpo.Detener();
            agente.Animar(Anim.Atacar1);
        }

        public override string Actualizar(float dt)
        {
            Agente hostil = Sensor.HostilMasCercano(agente, 6f);
            if (hostil == null)
            {
                return "LanceroAvanzar";
            }

            float distancia = Vector3.Distance(agente.transform.position, hostil.transform.position);
            if (distancia > 3.2f)
            {
                return "LanceroAcercarse";
            }

            return null;
        }

        public override string AlRecibir(string trigger, int valor)
        {
            return null;
        }
    }
}