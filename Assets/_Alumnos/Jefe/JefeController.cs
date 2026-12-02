

using System.Collections.Generic;
using UnityEngine;

namespace Alumnos.Jefe
{
    public class JefeController : MonoBehaviour
    {
        Maquina maq;
        readonly Contexto ctx = new Contexto();
        Agente ag;

        public bool FuriaActivada { get; private set; }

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
                    new JefeOndaChoque(),
                    new JefeFuria()
                },
                ctx
            );
        }

        void OnEnable()
        {
            maq.Iniciar("JefeAparicion");

            ag.salud.AlMorir += AlMorir;
            ag.salud.AlDanar += AlDanar;
        }

        void OnDisable()
        {
            ag.salud.AlMorir -= AlMorir;
            ag.salud.AlDanar -= AlDanar;
        }

        void AlMorir(GameObject origen)
        {
            maq.CambiarA("JefeMuerto");
        }

        void AlDanar(float cantidad, GameObject origen)
        {
            if (!FuriaActivada && ag.salud.Porcentaje < 0.5f)
            {
                FuriaActivada = true;
                maq.CambiarA("JefeFuria");

                Debug.Log("Jefe: ¡ENTRÓ EN FURIA!");
            }
        }

        void Update()
        {
            maq.Actualizar(Time.deltaTime);
        }
    }
}
