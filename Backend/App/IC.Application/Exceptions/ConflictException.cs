using System;

namespace IC.Application.Exceptions
{
    /// <summary>
    /// The request conflicts with existing data, e.g. a duplicate email or external id. Maps to 409.
    /// </summary>
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) { }

        public ConflictException(string message, Exception innerException) : base(message, innerException) { }
    }
}
