# The field Contextual Keyword - C# 14 New features

C# 14 introduces a small but powerful feature: the field contextual keyword, which makes it much easier to add logic to auto-implemented property accessors without manually declaring backing fields.

## The Problem

Before C# 14, if you wanted to add validation, normalization, or any custom logic in a set or init accessor, you were forced to:
- create a private backing field,
- expose it through a property,
- and manually update both pieces of code.

## C# 13 Validation with Manual Backfields

```csharp
internal class TrainingClass
{
    public required string Title { get; set; }

    private DateTime _startDate; // manual backfield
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

    private DateTime _endDate; // manual backfield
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
```

## C# 14 - New Approach

```csharp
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
            field = value; // field simplifying it, no need for manual backfields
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
```
