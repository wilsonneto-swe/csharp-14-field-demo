Console.WriteLine("Field Example");

// C# 14
internal class TrainingClass
{
    public required string Title { get; set; }

    public DateTime StartTime
    {
        get;
        set
        {
            if (EndTime != default && value > EndTime)
                throw new ArgumentOutOfRangeException(nameof(value), "Start time should be before the end date");
            field = value;
        }
    }

    public DateTime EndTime
    {
        get;
        set
        {
            if (value < StartTime)
                throw new ArgumentOutOfRangeException(nameof(value), "End should be after the start time");
            field = value;
        }
    }
}

/* C# 13:
internal class TrainingClass
{
    public required string Title { get; set; }

    private DateTime _startDate;
    public DateTime StartTime
    {
        get => _startDate;
        set
        {
            if (_endDate != default && value > _endDate)
                throw new ArgumentOutOfRangeException(nameof(value), "Start time should be before the end date");
            _startDate = value;
        }
    }

    private DateTime _endDate;
    public DateTime EndTime
    {
        get => _endDate;
        set
        {
            if (value < _startDate)
                throw new ArgumentOutOfRangeException(nameof(value), "End should be after the start time");
            _endDate = value;
        }
    }
}
*/