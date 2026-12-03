using System.Collections.Generic;
using UnityEngine;

namespace Alumnos.Minero
{
    public class MineroController : MonoBehaviour
    {
        Maquina maq;
        readonly Contexto ctx = new Contexto();
        Agente ag;

        void Awake()
        {
            ag = GetComponent<Agente>();
            ctx.Fijar("agente", ag);
            ctx.Fijar("ctrl", this);

            maq = new Maquina(new List<Estado>
    {
    new MineroIrAMina(),
    new MineroMinar(),
    new MineroIrAlGranero(),
    new MineroDepositar(),
    new MineroHuir(),
    new MineroEsconderse(),
    new MineroFestejo(),
    new MineroMuerto()
}, ctx);

        }

        void OnEnable()
        {
            ctx.Fijar("carga",0);
            maq.Iniciar("MineroIrAMina");
            ag.salud.AlMorir += AlMorir;

            if (Juego.I != null)
            {
                Juego.I.AlCambiarFase += AlCambiarFaseDelJuego;
            }
        }

        void OnDisable()
        {
            if (ag != null && ag.salud != null)
            {
                ag.salud.AlMorir -= AlMorir;
            }

            if (Juego.I != null)
            {
                Juego.I.AlCambiarFase -= AlCambiarFaseDelJuego;
            }
        }

        void AlCambiarFaseDelJuego(FaseJuego fase)
        {
            if (fase != FaseJuego.Victoria) return;

            if (ag == null || !ag.Vivo) return;

            if (maq.Actual != null &&
                maq.Actual.Nombre == "MineroFestejo")
            {
                return;
            }

            maq.CambiarA("MineroFestejo");
        }

        void AlMorir(GameObject origen)
        {
            maq.CambiarA("MineroMuerto");
        }

        void Update()
        {
            maq.Actualizar(Time.deltaTime);
        }
    }
}