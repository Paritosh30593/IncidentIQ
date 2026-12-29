using System;
using System.Collections.Generic;
using IC.Domain.Common;

namespace IC.Domain.Entities
{
    /// <summary>
    /// Represents a feature within the system.
    /// </summary>
    public class Feature : BaseEntity<int>, IHasCreatedAt, IHasUpdatedAt
    {
        /// <summary>
        /// The name of the feature.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The description of the feature.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Indicates whether the feature is enabled.
        /// </summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// The timestamp when the feature was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// The timestamp when the feature was last updated.
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// The collection of permissions associated with this feature.
        /// </summary>
        public ICollection<Permission> Permissions { get; set; } = [];
    }
}
