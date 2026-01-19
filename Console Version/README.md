# CSV Validator

A simple, robust C# .NET Console Application for reviewing CSV data files and detecting invalid values.

## Overview

This application allows a communal worker to quickly review CSV data files and identify invalid values according to predefined validation rules. All rows are displayed, and invalid values are clearly marked.

## Requirements

- .NET 6.0 or 10.0 
- Windows, Linux, or macOS

## How to Run

### Build the Application

```bash
dotnet build
```

### Run the Application

```bash
dotnet run
```

Alternatively, you can build and run in one step:

```bash
dotnet run
```

### Usage

1. When prompted, enter either:
   - A path to a single CSV file (e.g., `C:\Data\station1.csv`)
   - A path to a folder containing multiple CSV files (e.g., `C:\Data\`)

2. The application will process all CSV files found.

3. For each file, you will be prompted to enter a timezone offset:
   - Examples: `UTC+2`, `UTC-5`, `+3`, `-4`
   - The offset will be applied to all DateTime values in the data

4. The application will display:
   - All rows in a table format
   - Invalid values marked with `[INVALID]`
   - A validation summary

5. After viewing the results, you can:
   - Change the timezone offset to re-display the data with adjusted times
   - Or proceed to the next file

## CSV Format

### Expected Format

- **Separator**: Semicolon (`;`)
- **Header Row**: First row contains column names
- **Date Format**: `DD.MM.YYYY` (e.g., `15.06.2021`)
- **Time Format**: `HH:mm:ss` (e.g., `23:00:00`)

### Expected Header

```
ID;Date;Time;Type;Level;TypeID;Reception;Modem;Charge;PowerSource;Flow
```

### Relevant Columns

The application processes the following columns:
- **ID**: Station/device identifier
- **Date**: Date in DD.MM.YYYY format
- **Time**: Time in HH:mm:ss format
- **Level**: Water level or similar measurement
- **Reception**: Signal reception value
- **Modem**: Modem type identifier
- **Charge**: Battery charge percentage
- **Flow**: Flow rate measurement

Other columns (Type, TypeID, PowerSource) are read but not validated.

## Validation Rules

The application validates the following fields:

1. **Reception**: Must be between **50** and **450** (inclusive)
2. **Charge**: Must be between **0** and **100** (inclusive)
3. **Flow**: Must be between **0** and **4000** (inclusive)

### Invalid Value Handling

- If a numeric value cannot be parsed, it is marked as `[INVALID]`
- If a value is outside the valid range, it is marked as `[INVALID]`
- **All rows are displayed**, even if they contain invalid values
- Invalid values are clearly marked in the output

## Timezone Handling

### Approach

1. The application combines the `Date` and `Time` columns into a single `DateTime` object
2. The user provides a timezone offset (e.g., `UTC+2`, `UTC-5`)
3. The offset is applied to all DateTime values using `TimeSpan`
4. The adjusted DateTime is displayed in the output

### Date Rollover

The application correctly handles date rollover when time crosses midnight:
- If the original time is `23:50:00` and the date is `15.06.2021`, adding 30 minutes results in `16.06.2021 00:20:00`
- The DateTime parsing and arithmetic handle this automatically

### Re-displaying with Different Timezones

After viewing the results, you can change the timezone offset to see the data with adjusted times. This is useful for:
- Converting between timezones
- Verifying data consistency across different timezone views

## Code Structure

The application follows a clean separation of concerns:

### Models

- **`CsvRow`**: Represents a single row with parsed values and validation flags

### Services

- **`CsvParser`**: Handles CSV file parsing with semicolon separator
- **`Validator`**: Implements validation logic for Reception, Charge, and Flow
- **`DisplayService`**: Formats and displays data in a readable table format
- **`TimezoneParser`**: Parses user input for timezone offsets

### Main Program

- **`Program.cs`**: Entry point that orchestrates file processing, validation, and display

## Assumptions

1. **CSV Format Consistency**: All CSV files follow the same format with semicolon separator
2. **Date/Time Parsability**: Date and Time columns are in the expected format (DD.MM.YYYY and HH:mm:ss)
3. **Extra Columns**: Additional columns beyond the expected ones are ignored
4. **Invalid Values**: Invalid numeric values do not crash the application; they are marked and displayed
5. **File Encoding**: CSV files are in UTF-8 or compatible encoding
6. **Timezone Range**: Timezone offsets are limited to -12 to +14 hours (reasonable range)

## Example Output

```
=== CSV Validator ===

Enter path to CSV file or folder containing CSV files: C:\Data\station1.csv
Found 1 CSV file(s) to process.

Processing: C:\Data\station1.csv

Enter timezone offset (e.g., UTC+2, UTC-5, +3, -4): UTC+2

========================================================================================================================
ID          | DateTime (Adjusted)   | Level        | Reception      | Modem    | Charge     | Flow       
------------------------------------------------------------------------------------------------------------------------
15037       | 15.06.2021 23:00:00  | 117292.12    | 239.502        | GSMQ     | 33         | 3399       
15037       | 15.06.2021 23:10:00  | 117292.65    | 315.000        | GSMQ     | 32         | 3355       
15037       | 16.06.2021 00:00:00  | 117293.02    | 220.500        | GSMQ     | 31         | 3416       
15037       | 15.06.2021 23:20:00  | 117292.88    | 0 [INVALID]    | GSMQ     | 120 [INVALID] | 3392       
========================================================================================================================

=== Validation Summary ===
Total rows: 4
Rows with errors: 2
Invalid Reception values: 1
Invalid Charge values: 1
Invalid Flow values: 0
Invalid DateTime values: 0

Change timezone offset? (y/n): n
```

## Error Handling

- File not found: Displays error message and continues to next file
- Invalid CSV format: Skips problematic rows and continues processing
- Parse errors: Marks values as invalid but continues processing
- Invalid timezone input: Prompts user again until valid input is provided

## Notes

- The application processes all rows, even those with invalid values
- Invalid values are clearly marked with `[INVALID]` label
- The table format is designed to be readable in the console
- All validation is performed according to the specified rules
