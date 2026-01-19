using System;
using System.Text.RegularExpressions;

namespace CsvValidator.Services
{
    /// <summary>
    /// Parses timezone offset input from the user.
    /// Accepts formats like: UTC+2, UTC-5, +2, -5, etc.
    /// </summary>
    public class TimezoneParser
    {
        /// <summary>
        /// Parses a timezone offset string and returns a TimeSpan.
        /// Examples: "UTC+2" -> +02:00:00, "UTC-5" -> -05:00:00 
        /// </summary>
        public static bool TryParseTimezone(string input, out TimeSpan offset)
        {
            offset = TimeSpan.Zero;
            
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }
            
            // Remove "UTC" prefix if present and trim
            input = input.Trim().ToUpper();
            input = input.Replace("UTC", "").Trim();
            
            // Try to match patterns like: +2, -5, +02, -05, etc.
            var match = Regex.Match(input, @"^([+-]?)(\d{1,2})$");
            
            if (match.Success)
            {
                var sign = match.Groups[1].Value;
                
                // Try to parse the hours value
                if (!int.TryParse(match.Groups[2].Value, out int hours))
                {
                    return false;
                }
                
                // Limit to reasonable range: -12 to +14
                if (hours < 0 || hours > 14)
                {
                    return false;
                }
                
                // Apply sign: negative if sign is "-", positive otherwise
                if (sign == "-")
                {
                    // For negative offsets, check range
                    if (hours > 12)
                    {
                        return false;
                    }
                    offset = TimeSpan.FromHours(-hours);
                }
                else
                {
                    offset = TimeSpan.FromHours(hours);
                }
                
                return true;
            }
            
            return false;
        }
        
        /// <summary>
        /// Prompts the user for timezone offset and returns the TimeSpan.
        /// </summary>
        public static TimeSpan PromptForTimezone()
        {
            while (true)
            {
                Console.Write("Enter timezone offset (e.g., UTC+2, UTC-5, +3, -4): ");
                var input = Console.ReadLine()?.Trim();
                
                // Check for empty input
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Input cannot be empty. Please enter a timezone offset (e.g., UTC+2, UTC-5, +3, -4).");
                    continue;
                }
                
                if (TryParseTimezone(input, out TimeSpan offset))
                {
                    return offset;
                }
                
                // Provide more specific error message
                Console.WriteLine("Invalid format. Please enter a timezone offset from UTC-12 to UTC+14.");
                Console.WriteLine("Valid formats: UTC+2, UTC-5, +3, -4, etc.");
            }
        }
    }
}
