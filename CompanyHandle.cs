using System;
using System.Text.RegularExpressions;

public partial record struct CompanyHandle(string Value)
{
    public string Value { get; init; } = IsValidHandle(Value) ? Value : throw new ArgumentException("Invalid company handle", nameof(Value));

    public static bool TryParse(string? input, out CompanyHandle handle)
    {
        handle = default; 
        if (!IsValidHandle(input)) return false;
        handle = new CompanyHandle(input!);
        return true;
    }

    public static bool IsValidHandle(string? handle) => !string.IsNullOrWhiteSpace(handle) && ValidateHandleRegex().IsMatch(handle);

    [GeneratedRegex(@"^[a-z0-9]*(\-[a-z0-9]*)*$")]
    private static partial Regex ValidateHandleRegex();
}