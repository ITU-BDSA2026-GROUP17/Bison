namespace Bison.Database.Exceptions;

/// <summary>
/// Represents that there is no Observation with the given id.
/// </summary>
/// <param name="observationId">The id which does not belong to an Observation.</param>
public class ObservationDoesNotExistException(int observationId) : Exception($"Observation with ID {observationId} does not exist")
{
    /// <exclude />
    public readonly int ObservationId = observationId;
}

