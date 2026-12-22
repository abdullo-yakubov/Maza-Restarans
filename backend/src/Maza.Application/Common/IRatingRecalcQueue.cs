namespace Maza.Application.Common;

public interface IRatingRecalcQueue
{
    void Enqueue(Guid venueId);
}
