
using UnityEngine;

namespace Alumnos.Jefe
{
    public class JefeFuria : Estado
    {
        Agente agente;
        Cuerpo cuerpo;
        float tiempo;

        public override void Entrar(string anterior)
        {
            agente = Ctx.Obtener<Agente>("agente");
            cuerpo = agente.cuerpo;

            tiempo = 0f;

            // Aumentar la velocidad un 50%
            cuerpo.velocidadMax *= 1.5f;

            // Animacion de furia
            agente.Animar(Anim.Enojado, 0.15f, true);

            Debug.Log("Jefe: ¡ENTRO EN FURIA!");
        }

        public override string Actualizar(float dt)
        {
            tiempo += dt;

            if (tiempo >= 1.5f)
                return "JefeAtacar";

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
