namespace CarProductionBalancing.Exceptions;

public class InvalidPlanningException : Exception
{
    public InvalidPlanningException(string message) : base(message)
    {
    }

    public InvalidPlanningException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}