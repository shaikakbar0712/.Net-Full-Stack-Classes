namespace CourierManagement.Interfaces
{
    public interface ITrackable
    {
        void TrackShipment();

        string GetCurrentLocation();
    }

    public interface IMeasurable
    {
        double CalculateVolume();
    }
}