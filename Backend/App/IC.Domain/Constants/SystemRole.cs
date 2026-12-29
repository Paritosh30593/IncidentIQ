namespace IC.Domain.Constants
{
    /// <summary>
    /// Ids, names and ranks of the seeded system roles. Kept in Domain so the Application layer can reason
    /// about the hierarchy without reaching into Infrastructure's seed data.
    /// </summary>
    public static class SystemRole
    {
        public const int SuperAdminId = 1;
        public const int AdminId = 2;
        public const int ManagerId = 3;
        public const int AgentId = 4;
        public const int ViewerId = 5;

        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";
        public const string Manager = "Manager";
        public const string Agent = "Agent";
        public const string Viewer = "Viewer";

        /// <summary>Privilege tiers, lowest number being the most privileged. Spaced by 10 so custom roles fit between.</summary>
        public const int SuperAdminRank = 10;
        public const int AdminRank = 20;
        public const int ManagerRank = 30;
        public const int AgentRank = 40;
        public const int ViewerRank = 50;

        /// <summary>
        /// Role assigned to a new user when none is specified (least privilege).
        /// </summary>
        public const int DefaultRoleId = ViewerId;
    }
}
