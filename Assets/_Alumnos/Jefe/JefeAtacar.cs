
using UnityEngine;

namespace Alumnos.Jefe
{
    public class JefeAtacar : Estado
    {
        Agente agente;
        Agente objetivo;

        int golpe;
        float tiempo;
        float intervalo = 0.7f;

        public override void Entrar(string anterior)
        {
            agente = Ctx.Obtener<Agente>("agente");
            golpe = 0;
            tiempo = 0f;

            objetivo = Sensor.HostilMasCercano(
                agente,
                agente.vistaMetros
            );

            Debug.Log("Jefe: entre a Atacar");
        }

        public override string Actualizar(float dt)
        {
            if (agente == null || !agente.Vivo)
                return null;

            if (objetivo == null || !objetivo.Vivo)
            {
                objetivo = Sensor.HostilMasCercano(
                    agente,
                    agente.vistaMetros
                );

                if (objetivo == null)
                    return "JefeAvanzar";
            }

            tiempo += dt;

            if (tiempo >= intervalo)
            {
                tiempo = 0f;

                string animacion;

                if (golpe == 0)
                    animacion = Anim.Atacar1;
                else if (golpe == 1)
                    animacion = Anim.Atacar2;
                else
                    animacion = Anim.Atacar3;

                agente.Animar(animacion, 0.15f, true);

                objetivo.salud.Danar(70f, agente.gameObject);

                golpe++;

                if (golpe >= 3)
                    return "JefeAvanzar";
            }

            return null;
        }

        public override string AlRecibir(string trigger, int valor)
        {
            if (trigger == "muerte")
                return "JefeMuerto";

            return null;
        }
    }
}
