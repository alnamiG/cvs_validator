using System.Collections.Generic;
using CsvValidator.Models;

namespace CsvValidator.Services
{
    /// <summary>
    /// Validates CSV row data according to business rules.
    /// </summary>
    public class Validator
    {
        private const decimal ReceptionMin = 50;
        private const decimal ReceptionMax = 450;
        private const int ChargeMin = 0;
        private const int ChargeMax = 100;
        private const int FlowMin = 0;
        private const int FlowMax = 4000;
        
        /// <summary>
        /// Validates a single CSV row and updates the validation flags.
        /// </summary>
        public void ValidateRow(CsvRow row)
        {
            // Validate Reception: must be between 50 and 450
            if (row.Reception.HasValue)
            {
                row.IsReceptionValid = row.Reception.Value >= ReceptionMin && row.Reception.Value <= ReceptionMax;
            }
            else
            {
                // If Reception cannot be parsed, it's invalid
                row.IsReceptionValid = false;
            }
            
            // Validate Charge: must be between 0 and 100
            if (row.Charge.HasValue)
            {
                row.IsChargeValid = row.Charge.Value >= ChargeMin && row.Charge.Value <= ChargeMax;
            }
            else
            {
                // If Charge cannot be parsed, it's invalid
                row.IsChargeValid = false;
            }
            
            // Validate Flow: must be between 0 and 4000
            if (row.Flow.HasValue)
            {
                row.IsFlowValid = row.Flow.Value >= FlowMin && row.Flow.Value <= FlowMax;
            }
            else
            {
                // If Flow cannot be parsed, it's invalid
                row.IsFlowValid = false;
            }
        }
        
        /// <summary>
        /// Validates all rows in a collection.
        /// </summary>
        public void ValidateRows(List<CsvRow> rows)
        {
            foreach (var row in rows)
            {
                ValidateRow(row);
            }
        }
    }
}
