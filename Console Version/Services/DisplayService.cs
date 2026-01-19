using System;
using System.Collections.Generic;
using System.Linq;
using CsvValidator.Models;

namespace CsvValidator.Services
{
    /// <summary>
    /// Handles console output formatting for CSV data.
    /// </summary>
    public class DisplayService
    {
        private const string InvalidMarker = "[INVALID]";
        
        /// <summary>
        /// Displays all CSV rows in a table format with validation markers.
        /// </summary>
        /// <param name="rows">The rows to display</param>
        /// <param name="timezoneAdjustment">Adjustment to apply (difference from base timezone)</param>
        /// <param name="baseTimezone">The base timezone of the CSV data</param>
        public void DisplayRows(List<CsvRow> rows, TimeSpan timezoneAdjustment, TimeSpan baseTimezone)
        {
            if (rows.Count == 0)
            {
                Console.WriteLine("No data to display.");
                return;
            }
            
            // Calculate column widths accounting for [INVALID] marker (10 chars + 1 space = 11 chars)
            var invalidMarkerLength = InvalidMarker.Length + 1; // +1 for the space before it
            
            // Calculate actual display strings to determine max widths
            var idWidth = Math.Max(10, rows.Max(r => r.Id.Length));
            
            // Date width: format is "dd.MM.yyyy" (10 chars) + potential [INVALID]
            var dateWidth = Math.Max(21, 10 + invalidMarkerLength);
            
            // Time width: format is "HH:mm:ss" (8 chars) + potential [INVALID]
            var timeWidth = Math.Max(19, 8 + invalidMarkerLength);
            
            // Level width: max level length
            var levelWidth = Math.Max(12, rows.Max(r => r.Level?.Length ?? 0));
            
            // Reception width: max reception value (e.g., "450.000") + potential [INVALID]
            var maxReceptionLength = rows
                .Where(r => r.Reception.HasValue)
                .Select(r => r.Reception!.Value.ToString("F3").Length)
                .DefaultIfEmpty(0)
                .Max();
            var receptionWidth = Math.Max(15, Math.Max(maxReceptionLength, "N/A".Length) + invalidMarkerLength);
            
            // Modem width: max modem length
            var modemWidth = Math.Max(8, rows.Max(r => r.Modem.Length));
            
            // Charge width: max charge value (e.g., "100") + potential [INVALID]
            var maxChargeLength = rows
                .Where(r => r.Charge.HasValue)
                .Select(r => r.Charge!.Value.ToString().Length)
                .DefaultIfEmpty(0)
                .Max();
            var chargeWidth = Math.Max(10, Math.Max(Math.Max(maxChargeLength, "N/A".Length), 3) + invalidMarkerLength);
            
            // Flow width: max flow value (e.g., "4000") + potential [INVALID]
            var maxFlowLength = rows
                .Where(r => r.Flow.HasValue)
                .Select(r => r.Flow!.Value.ToString().Length)
                .DefaultIfEmpty(0)
                .Max();
            var flowWidth = Math.Max(10, Math.Max(Math.Max(maxFlowLength, "N/A".Length), 4) + invalidMarkerLength);
            
            // Calculate total width: sum of all column widths + separators (8 separators = 8 * 3 = 24 chars: " | ")
            var totalWidth = idWidth + dateWidth + timeWidth + levelWidth + receptionWidth + modemWidth + chargeWidth + flowWidth + 24;
            
            // Print header with clock
            Console.WriteLine();
            var currentTimezone = baseTimezone.Add(timezoneAdjustment);
            var currentTime = DateTime.UtcNow.Add(currentTimezone);
            var clockStr = $"Current Date & Time: {currentTime:dd.MM.yyyy HH:mm:ss}";
            Console.WriteLine($"{new string('=', Math.Max(0, totalWidth - clockStr.Length - 1))} {clockStr}");
            Console.WriteLine(new string('=', totalWidth));
            var headerFormat = $"{{0,-{idWidth}}} | {{1,-{dateWidth}}} | {{2,-{timeWidth}}} | {{3,-{levelWidth}}} | {{4,-{receptionWidth}}} | {{5,-{modemWidth}}} | {{6,-{chargeWidth}}} | {{7,-{flowWidth}}}";
            Console.WriteLine(string.Format(headerFormat, "ID", "Date (Adjusted)", "Time (Adjusted)", "Level", "Reception", "Modem", "Charge", "Flow"));
            Console.WriteLine(new string('-', totalWidth));
            
            // Print rows
            foreach (var row in rows)
            {
                // Apply timezone adjustment to DateTime and split into Date and Time
                // The row.DateTime is already in base timezone, so we add the adjustment
                string dateStr;
                string timeStr;
                
                if (row.DateTime.HasValue)
                {
                    // Apply adjustment from base timezone
                    var adjustedDateTime = row.DateTime.Value.Add(timezoneAdjustment);
                    dateStr = adjustedDateTime.ToString("dd.MM.yyyy");
                    timeStr = adjustedDateTime.ToString("HH:mm:ss");
                }
                else
                {
                    dateStr = row.OriginalDate;
                    timeStr = row.OriginalTime;
                }
                
                // Mark date and time separately if invalid
                if (!row.IsDateValid)
                {
                    dateStr += $" {InvalidMarker}";
                }
                if (!row.IsTimeValid)
                {
                    timeStr += $" {InvalidMarker}";
                }
                
                // Format Reception
                var receptionStr = row.Reception.HasValue 
                    ? row.Reception.Value.ToString("F3") 
                    : "N/A";
                if (!row.IsReceptionValid)
                {
                    receptionStr += $" {InvalidMarker}";
                }
                
                // Format Charge
                var chargeStr = row.Charge.HasValue 
                    ? row.Charge.Value.ToString() 
                    : "N/A";
                if (!row.IsChargeValid)
                {
                    chargeStr += $" {InvalidMarker}";
                }
                
                // Format Flow
                var flowStr = row.Flow.HasValue 
                    ? row.Flow.Value.ToString() 
                    : "N/A";
                if (!row.IsFlowValid)
                {
                    flowStr += $" {InvalidMarker}";
                }
                
                // Format Level
                var levelStr = row.Level ?? "N/A";
                
                // Print row
                var rowFormat = $"{{0,-{idWidth}}} | {{1,-{dateWidth}}} | {{2,-{timeWidth}}} | {{3,-{levelWidth}}} | {{4,-{receptionWidth}}} | {{5,-{modemWidth}}} | {{6,-{chargeWidth}}} | {{7,-{flowWidth}}}";
                Console.WriteLine(string.Format(rowFormat, row.Id, dateStr, timeStr, levelStr, receptionStr, row.Modem, chargeStr, flowStr));
            }
            
            Console.WriteLine(new string('=', totalWidth));
            Console.WriteLine();
        }
        
        /// <summary>
        /// Displays summary statistics about validation results.
        /// </summary>
        public void DisplaySummary(List<CsvRow> rows)
        {
            var totalRows = rows.Count;
            var invalidReception = rows.Count(r => !r.IsReceptionValid);
            var invalidCharge = rows.Count(r => !r.IsChargeValid);
            var invalidFlow = rows.Count(r => !r.IsFlowValid);
            var invalidDate = rows.Count(r => !r.IsDateValid);
            var invalidTime = rows.Count(r => !r.IsTimeValid);
            var rowsWithErrors = rows.Count(r => !r.IsReceptionValid || !r.IsChargeValid || !r.IsFlowValid || !r.IsDateValid || !r.IsTimeValid);
            
            Console.WriteLine("=== Validation Summary ===");
            Console.WriteLine($"Total rows: {totalRows}");
            Console.WriteLine($"Rows with errors: {rowsWithErrors}");
            Console.WriteLine($"Invalid Reception values: {invalidReception}");
            Console.WriteLine($"Invalid Charge values: {invalidCharge}");
            Console.WriteLine($"Invalid Flow values: {invalidFlow}");
            Console.WriteLine($"Invalid Date values: {invalidDate}");
            Console.WriteLine($"Invalid Time values: {invalidTime}");
            Console.WriteLine();
        }
    }
}
