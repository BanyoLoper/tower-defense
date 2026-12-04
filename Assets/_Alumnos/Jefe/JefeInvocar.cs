
using UnityEngine;

namespace Alumnos.Jefe
{
    public class JefeInvocar : Estado
    {
        Agente agente;
        float tiempo;

        public override void Entrar(string anterior)
        {
            agente = Ctx.Obtener<Agente>("agente");
            tiempo = 0f;

            agente.Animar(Anim.Enojado);
            Efectos.Reproducir(Fx.Aura, agente.Pos);

            int soldadosVivos = 0;

            for (int i = 0; i < Agente.Todos.Count; i++)
            {
                Agente a = Agente.Todos[i];

                if (a != null && a.Vivo && a.rol == Rol.Soldado)
                    soldadosVivos++;
            }

            int cantidad = Mathf.Min(3, 6 - soldadosVivos);

            for (int i = 0; i < cantidad; i++)
            {
                Vector2 desplazamiento = Random.insideUnitCircle * 2f;

                Vector3 posicion = agente.Pos +
                    new Vector3(desplazamiento.x, 0f, desplazamiento.y);

                Juego.I.Aparecer(
                    Rol.Soldado,
                    posicion,
                    Quaternion.identity
                );
            }

            Debug.Log("Jefe: invocando soldados (" + cantidad + ")");
        }

        public override string Actualizar(float dt)
        {
            tiempo += dt;

            if (tiempo >= 2.5f)
                return "JefeAvanzar";

            return null;
        }
    }
}
