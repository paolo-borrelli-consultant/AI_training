using System;
using System.Collections;
using System.Collections.Generic;
using Xunit;

namespace TestProject1;

public class AppSettingsDevelopmentValidationTests
{
    private static readonly HashSet<string> AllowedLevels = new(StringComparer.OrdinalIgnoreCase)
    {
        "Trace", "Debug", "Information", "Warning", "Error", "Critical", "None"
    };

    [Fact(DisplayName = "success_valid_with_additional_category")]
    public void Success_ValidWithAdditionalCategory_ReturnsValid()
    {
        var input = new Dictionary<string, object?>
        {
            ["Logging"] = new Dictionary<string, object?>
            {
                ["LogLevel"] = new Dictionary<string, object?>
                {
                    ["Default"] = "Information",
                    ["Microsoft.AspNetCore"] = "Warning",
                    ["MyApp.Services"] = "Debug"
                }
            }
        };

        var result = Validate(input);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "success_valid_with_additional_category_zero_value_fails")]
    public void Failure_AdditionalCategoryWithZeroNumber_ReturnsInvalidType()
    {
        var input = new Dictionary<string, object?>
        {
            ["Logging"] = new Dictionary<string, object?>
            {
                ["LogLevel"] = new Dictionary<string, object?>
                {
                    ["Default"] = "Information",
                    ["Microsoft.AspNetCore"] = "Warning",
                    ["MyApp.Services"] = 0
                }
            }
        };

        var result = Validate(input);

        Assert.False(result.IsValid);
        Assert.Contains("Invalid type at Logging.LogLevel.MyApp.Services: expected string", result.Errors);
    }

    [Fact(DisplayName = "success_valid_with_additional_category_negative_value_fails")]
    public void Failure_AdditionalCategoryWithNegativeNumber_ReturnsInvalidType()
    {
        var input = new Dictionary<string, object?>
        {
            ["Logging"] = new Dictionary<string, object?>
            {
                ["LogLevel"] = new Dictionary<string, object?>
                {
                    ["Default"] = "Information",
                    ["Microsoft.AspNetCore"] = "Warning",
                    ["MyApp.Services"] = -1
                }
            }
        };

        var result = Validate(input);

        Assert.False(result.IsValid);
        Assert.Contains("Invalid type at Logging.LogLevel.MyApp.Services: expected string", result.Errors);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    public void Edge_AdditionalCategoryNumericStrings_ReturnInvalidLogLevel(string rawValue)
    {
        var input = new Dictionary<string, object?>
        {
            ["Logging"] = new Dictionary<string, object?>
            {
                ["LogLevel"] = new Dictionary<string, object?>
                {
                    ["Default"] = "Information",
                    ["Microsoft.AspNetCore"] = "Warning",
                    ["MyApp.Services"] = rawValue
                }
            }
        };

        var result = Validate(input);

        Assert.False(result.IsValid);
        Assert.Contains($"Invalid log level at Logging.LogLevel.MyApp.Services: {rawValue}", result.Errors);
    }

    private static ValidationResult Validate(Dictionary<string, object?> input)
    {
        var errors = new List<string>();

        if (!TryGetObject(input, "Logging", out var logging))
        {
            errors.Add("Missing required path: Logging");
            errors.Add("Missing required path: Logging.LogLevel");
            errors.Add("Missing required path: Logging.LogLevel.Default");
            errors.Add("Missing required path: Logging.LogLevel.Microsoft.AspNetCore");
            return new ValidationResult(false, errors);
        }

        if (!TryGetObject(logging, "LogLevel", out var logLevel))
        {
            errors.Add("Missing required path: Logging.LogLevel");
            errors.Add("Missing required path: Logging.LogLevel.Default");
            errors.Add("Missing required path: Logging.LogLevel.Microsoft.AspNetCore");
            return new ValidationResult(false, errors);
        }

        if (!logLevel.ContainsKey("Default"))
        {
            errors.Add("Missing required path: Logging.LogLevel.Default");
        }

        if (!logLevel.ContainsKey("Microsoft.AspNetCore"))
        {
            errors.Add("Missing required path: Logging.LogLevel.Microsoft.AspNetCore");
        }

        foreach (var kv in logLevel)
        {
            var path = $"Logging.LogLevel.{kv.Key}";

            if (kv.Value is not string level)
            {
                errors.Add($"Invalid type at {path}: expected string");
                continue;
            }

            if (string.IsNullOrWhiteSpace(level))
            {
                errors.Add($"Invalid log level at {path}: <whitespace>");
                continue;
            }

            if (!AllowedLevels.Contains(level))
            {
                errors.Add($"Invalid log level at {path}: {level}");
            }
        }

        return new ValidationResult(errors.Count == 0, errors);
    }

    private static bool TryGetObject(IDictionary<string, object?> source, string key, out Dictionary<string, object?> value)
    {
        value = new Dictionary<string, object?>();

        if (!source.TryGetValue(key, out var raw) || raw is null)
        {
            return false;
        }

        if (raw is Dictionary<string, object?> strong)
        {
            value = strong;
            return true;
        }

        if (raw is IDictionary<string, object?> generic)
        {
            value = new Dictionary<string, object?>(generic);
            return true;
        }

        if (raw is IDictionary nonGeneric)
        {
            var converted = new Dictionary<string, object?>();
            foreach (DictionaryEntry entry in nonGeneric)
            {
                if (entry.Key is string k)
                {
                    converted[k] = entry.Value;
                }
            }

            value = converted;
            return true;
        }

        return false;
    }

    private sealed record ValidationResult(bool IsValid, List<string> Errors);
}
// Test that ProcessOrder throws when the order total is negative.  
