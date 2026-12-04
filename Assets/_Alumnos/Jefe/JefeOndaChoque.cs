
using System.Collections.Generic;
using UnityEngine;

namespace Alumnos.Jefe
{
    public class JefeOndaChoque : Estado
    {
        Agente agente;
        float tiempo;

        public override void Entrar(string anterior)
        {
            agente = Ctx.Obtener<Agente>("agente");
            tiempo = 0f;

            agente.Animar(Anim.Atacar3, 0.15f, true);

            Efectos.Reproducir(Fx.Explosion, agente.Pos);

            List<Agente> objetivos = new List<Agente>();

            Sensor.HostilesEnRadio(
                agente.Pos,
                5f,
                agente.bando,
                objetivos
            );

            foreach (Agente objetivo in objetivos)
            {
                objetivo.salud.Danar(70f, agente.gameObject);
            }

            Debug.Log("Jefe: onda de choque ejecutada");
        }

        public override string Actualizar(float dt)
        {
            tiempo += dt;

            if (tiempo >= 1.5f)
                return "JefeAvanzar";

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
