namespace Alumnos.Minero
{
    public class MineroFestejo : Estado
    {
        Agente ag;

        public override void Entrar(string anterior)
        {
            ag = Ctx.Obtener<Agente>("agente");

            if (ag == null) return;

            ag.cuerpo.Detener();
            ag.Animar(Anim.Celebrar1);
        }

        public override string Actualizar(float dt)
        {
            return null;
        }
    }
}