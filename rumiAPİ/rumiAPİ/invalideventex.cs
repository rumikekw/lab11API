using System;

namespace rumiApi
{
    public class InvalidEventException : Exception
    {
        public InvalidEventException(string message) : base(message)
        {
        }
    }
}