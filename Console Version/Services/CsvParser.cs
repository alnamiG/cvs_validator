using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CsvValidator.Models;

namespace CsvValidator.Services
{
    /// <summary>
    /// Handles parsing of CSV files with semicolon separator.
    /// </summary>
    public class CsvParser
    {
        private const char Separator = ';';
        
        /// <summary>
        /// Parses a CSV file and returns a list of CsvRow objects.
        /// </summary>
        /// <param name="filePath">Path to the CSV file</param>
        /// <param name="baseTimezone">Base timezone for date validation (defaults to UTC)</param>
        public List<CsvRow> ParseFile(string filePath, TimeSpan? baseTimezone = null)
        {
            var rows = new List<CsvRow>();
            
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }
            
            var lines = File.ReadAllLines(filePath);
            
            if (lines.Length == 0)
            {
                return rows;
            }
            
            // Skip header row (first line)
            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                
                // Skip empty lines
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }
                
                var row = ParseLine(line, baseTimezone ?? TimeSpan.Zero);
                if (row != null)
                {
                    rows.Add(row);
                }
            }
            
            return rows;
        }
        
        /// <summary>
        /// Parses a single CSV line into a CsvRow object.
        /// Expected format: ID;Date;Time;Type;Level;TypeID;Reception;Modem;Charge;PowerSource;Flow
        /// </summary>
        private CsvRow? ParseLine(string line, TimeSpan baseTimezone)
        {
            var parts = line.Split(Separator);
            
            // We need at least 11 columns (based on the example header)
            // But we only extract: ID (0), Date (1), Time (2), Level (4), Reception (6), Modem (7), Charge (8), Flow (10)
            if (parts.Length < 11)
            {
                return null;
            }
            
            var row = new CsvRow
            {
                Id = parts[0].Trim(),
                OriginalDate = parts[1].Trim(),
                OriginalTime = parts[2].Trim(),
                Level = parts[4].Trim(),
                Modem = parts[7].Trim()
            };
            
            // Parse Reception (column 6)
            if (decimal.TryParse(parts[6].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal reception))
            {
                row.Reception = reception;
            }
            
            // Parse Charge (column 8)
            if (int.TryParse(parts[8].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int charge))
            {
                row.Charge = charge;
            }
            
            // Parse Flow (column 10)
            if (int.TryParse(parts[10].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int flow))
            {
                row.Flow = flow;
            }
            
            // Parse Date and Time
            ParseDateTime(row, baseTimezone);
            
            return row;
        }
        
        /// <summary>
        /// Parses Date and Time columns and combines them into a DateTime.
        /// Date format: DD.MM.YYYY
        /// Time format: HH:mm:ss
        /// Validates: hours must be 0-23 (24-hour cycle), date and time must not be in the future (compared to current time in base timezone)
        /// </summary>
        /// <param name="row">The CSV row to parse</param>
        /// <param name="baseTimezone">Base timezone for date validation</param>
        private void ParseDateTime(CsvRow row, TimeSpan baseTimezone)
        {
            // Initialize both validations to false, will set to true if valid
            row.IsDateValid = false;
            row.IsTimeValid = false;
            
            try
            {
                // Parse date: DD.MM.YYYY
                if (!DateTime.TryParseExact(row.OriginalDate, "dd.MM.yyyy", 
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    // Date parse failed - date invalid, time unknown
                    return;
                }
                
                // Validate date is not in the future
                var todayInBaseTimezone = DateTime.UtcNow.Add(baseTimezone).Date;
                if (date > todayInBaseTimezone)
                {
                    // Date is in the future - date invalid, but we can still validate time
                    row.IsDateValid = false;
                }
                else
                {
                    row.IsDateValid = true;
                }
                
                // Validate time format before parsing (HH:mm:ss, hours 0-23)
                // Parse the time string manually to catch invalid formats like "27:00:00"
                var timeParts = row.OriginalTime.Split(':');
                if (timeParts.Length != 3)
                {
                    // Invalid format - not HH:mm:ss
                    row.IsTimeValid = false;
                    return;
                }
                
                // Parse and validate hours (0-23)
                if (!int.TryParse(timeParts[0].Trim(), out int hours) || hours < 0 || hours >= 24)
                {
                    // Hours invalid or out of range
                    row.IsTimeValid = false;
                    return;
                }
                
                // Parse and validate minutes (0-59)
                if (!int.TryParse(timeParts[1].Trim(), out int minutes) || minutes < 0 || minutes >= 60)
                {
                    // Minutes invalid or out of range
                    row.IsTimeValid = false;
                    return;
                }
                
                // Parse and validate seconds (0-59)
                if (!int.TryParse(timeParts[2].Trim(), out int seconds) || seconds < 0 || seconds >= 60)
                {
                    // Seconds invalid or out of range
                    row.IsTimeValid = false;
                    return;
                }
                
                // Format is valid, create TimeSpan
                var time = new TimeSpan(hours, minutes, seconds);
                
                // If date is valid, check if the combined date+time is in the future
                if (row.IsDateValid)
                {
                    var csvDateTime = date.Add(time);
                    var currentDateTimeInBaseTimezone = DateTime.UtcNow.Add(baseTimezone);
                    
                    if (csvDateTime > currentDateTimeInBaseTimezone)
                    {
                        // Combined date+time is in the future - time is invalid
                        row.IsTimeValid = false;
                    }
                    else
                    {
                        row.IsTimeValid = true;
                        row.DateTime = csvDateTime;
                    }
                }
                else
                {
                    // Date is invalid, but time format is valid
                    row.IsTimeValid = true;
                    // Still set DateTime for display purposes even if date is invalid
                    row.DateTime = date.Add(time);
                }
            }
            catch
            {
                // Both invalid on exception
                row.IsDateValid = false;
                row.IsTimeValid = false;
            }
        }
    }
}
