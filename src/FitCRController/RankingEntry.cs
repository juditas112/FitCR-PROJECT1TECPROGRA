using FitCRModels;

namespace FitCRController
{
    /// <summary>Una fila de un ranking, se usa en las listas de los diez primeros.</summary>
    public class RankingEntry
    {
        /// <summary>Crea una fila del ranking.</summary>
        /// <param name="user">Usuario de la fila.</param>
        /// <param name="visits">Cantidad de visitas del usuario.</param>
        public RankingEntry(BasicUser user, int visits)
        {
            this.User = user;
            this.Visits = visits;
        }

        /// <summary>Usuario de la fila.</summary>
        public BasicUser User { get; }

        /// <summary>Cantidad de visitas del usuario.</summary>
        public int Visits { get; }
    }
}
