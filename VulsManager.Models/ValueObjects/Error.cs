namespace VulsManager.Models.ValueObjects;

public readonly union Error<T>(T, string);
