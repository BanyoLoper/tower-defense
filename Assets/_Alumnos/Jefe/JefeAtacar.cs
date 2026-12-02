

using UnityEngine;
using System.Collections.Generic;

namespace Alumnos.Jefe
{
    public class JefeAtacar : Estado
    {
        Agente agente;
        Agente objetivo;
        JefeController ctrl;

        int golpe;
        float tiempo;
        float tiempoSensor;

        float intervalo = 0.7f;

        readonly List<Agente> hostiles = new List<Agente>();

        public override void Entrar(string anterior)
        {
            agente = Ctx.Obtener<Agente>("agente");
            ctrl = Ctx.Obtener<JefeController>("ctrl");

            golpe = 0;
            tiempo = 0f;
            tiempoSensor = 0f;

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

            tiempoSensor += dt;

            if (tiempoSensor >= 0.2f)
            {
                tiempoSensor = 0f;
                hostiles.Clear();

                Sensor.HostilesEnRadio(
                    agente.Pos,
                    agente.vistaMetros,
                    agente.bando,
                    hostiles
                );

                if (hostiles.Count >= 3)
                    return "JefeOndaChoque";
            }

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

            float intervaloActual =
                ctrl != null && ctrl.FuriaActivada ? 0.35f : 0.7f;

            if (tiempo >= intervaloActual)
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
                    return "JefeOndaChoque";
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

