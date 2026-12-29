using System.Collections.Generic;

namespace IC.Domain.Constants
{
    /// <summary>
    /// Code-defined permission keys, format <c>resource:action</c>, where resource is
    /// the primary entity name in singular kebab-case. Each feature declares its keys in its own
    /// <c>Permission.{Feature}.cs</c> file as a nested class; this file only aggregates them. The API registers
    /// one authorization policy per key in <see cref="All"/>, and the seed data takes its keys from here.
    /// </summary>
    public static partial class Permission
    {
        /// <summary>
        /// Every declared permission key. Add each new feature's <c>All</c> here, otherwise its keys get no policy.
        /// </summary>
        public static readonly IReadOnlyList<string> All =
        [
            .. User.All
        ];
    }
}
