using System;

namespace CsvValidator.Models
{
    /// <summary>
    /// Represents a single row from the CSV file with parsed values and validation results.
    /// </summary>
    public class CsvRow
    {
        public string Id { get; set; } = string.Empty;
        public DateTime? DateTime { get; set; }
        public string? Type { get; set; }
        public string? Level { get; set; }
        public string? TypeID { get; set; }
        public decimal? Reception { get; set; }
        public string Modem { get; set; } = string.Empty;
        public int? Charge { get; set; }
        public string? PowerSource { get; set; }
        public int? Flow { get; set; }
        
        // Validation results
        public bool IsReceptionValid { get; set; } = true;
        public bool IsChargeValid { get; set; } = true;
        public bool IsFlowValid { get; set; } = true;
        public bool IsDateValid { get; set; } = true;
        public bool IsTimeValid { get; set; } = true;
        
        // Original raw values for display
        public string OriginalDate { get; set; } = string.Empty;
        public string OriginalTime { get; set; } = string.Empty;
    }
}
