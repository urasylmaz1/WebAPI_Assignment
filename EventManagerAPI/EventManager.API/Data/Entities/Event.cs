using System;
using EventManager.API.ValidationAttributes;

namespace EventManager.API.Data.Entities;

public class Event
{
    public int Id { get; set; }
    
    [MustStartWithUppercase]
    public string Name { get; set; } = string.Empty;
    
    [DescriptionMustNotContainName]
    public string Description { get; set; } = string.Empty;
    
    [NoPastDate]
    public DateTime EventDate { get; set; } = DateTime.UtcNow;
}

