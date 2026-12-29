using System;

namespace IC.Application.Exceptions
{
    /// <summary>
    /// The caller is authenticated and holds the required permission key, but the request falls outside the
    /// scope that key grants them (see the RBAC spec, "Role hierarchy and assignment scope"). Maps to 403.
    /// </summary>
    public class ForbiddenException : Exception
    {
        public ForbiddenException(string message) : base(message) { }

        public ForbiddenException(string message, Exception innerException) : base(message, innerException) { }
    }
}
