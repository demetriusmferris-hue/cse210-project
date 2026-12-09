using System;
using System.Globalization;

abstract class Activity
{
    private DateTime _date;
    private int _minutes;

    protected Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    protected int Minutes
    {
        get { return _minutes; }
    }

    protected abstract string ActivityName { get; }

    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    public virtual string GetSummary()
    {
        string date = _date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
        return $"{date} {ActivityName} ({_minutes} min) - " +
            $"Distance {GetDistance():0.0} miles, Speed {GetSpeed():0.0} mph, " +
            $"Pace: {GetPace():0.0} min per mile";
    }
}
