namespace Maza.Application.Common;

public interface IEventTracker
{
    void Track(Guid venueId, string type);
}
