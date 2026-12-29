namespace IC.Application.RepositoryContracts.Query
{
    /// <summary>
    /// A role's id paired with its privilege tier, so role existence and rank can be checked in one round trip.
    /// </summary>
    public class RoleRank
    {
        public int RoleId { get; set; }

        public int Rank { get; set; }
    }
}
