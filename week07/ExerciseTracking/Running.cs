namespace ExerciseTracking;

public class Running : Activity
{
    private double _distanceKm;

    public Running(string date, int lengthInMinutes, double distanceKm)
        : base(date, lengthInMinutes)
    {
        _distanceKm = distanceKm;
    }

    public override double GetDistance()
    {
        return _distanceKm;
    }

    public override double GetSpeed()
    {
        return (_distanceKm / LengthInMinutes) * 60.0;
    }

    public override double GetPace()
    {
        return LengthInMinutes / _distanceKm;
    }
}