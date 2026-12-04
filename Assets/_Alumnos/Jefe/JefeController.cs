
using System.Collections.Generic;
using UnityEngine;

namespace Alumnos.Jefe
{
    public class JefeController : MonoBehaviour
    {
        Maquina maq;
        readonly Contexto ctx = new Contexto();
        Agente ag;

        void Awake()
        {
            ag = GetComponent<Agente>();

            ctx.Fijar("agente", ag);
            ctx.Fijar("ctrl", this);

            maq = new Maquina(
                new List<Estado>
                {
                    new JefeAparicion(),
                    new JefeAvanzar(),
                    new JefeMuerto(),
                    new JefeAtacar(),
                    new JefeInvocar(),
                    new JefeOndaChoque()
                },
                ctx
            );
        }

        void OnEnable()
        {
            maq.Iniciar("JefeAparicion");
            ag.salud.AlMorir += AlMorir;
        }

        void OnDisable()
        {
            ag.salud.AlMorir -= AlMorir;
        }

        void AlMorir(GameObject origen)
        {
            maq.CambiarA("JefeMuerto");
        }

        void Update()
        {
            maq.Actualizar(Time.deltaTime);
        }
    }
}
