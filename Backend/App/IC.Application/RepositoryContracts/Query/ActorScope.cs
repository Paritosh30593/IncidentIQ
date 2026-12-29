namespace IC.Application.RepositoryContracts.Query
{
    /// <summary>
    /// The privilege boundary of the user making the current request: their highest-ranked role and whether
    /// that role is a system role. Both halves must come from the same role row — the system flag is what
    /// permits acting on a peer (Admin on Admin) while forbidding it elsewhere (Manager on Manager).
    /// </summary>
    public class ActorScope
    {
        /// <summary>
        /// Lowest <c>Role.Rank</c> across the actor's roles, or <c>null</c> when they hold none.
        /// </summary>
        public int? Rank { get; set; }

        /// <summary>
        /// Whether the role that produced <see cref="Rank"/> is flagged <c>IsSystem</c>.
        /// </summary>
        public bool IsSystemRole { get; set; }
    }
}
