using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CsvValidator.Models;
using CsvValidator.Services;

namespace CsvValidator
{
    /// <summary>
    /// Main entry point for the CSV Validator console application.
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CSV Validator ===");
            Console.WriteLine();
            
            // Initialize services
            var parser = new CsvParser();
            var validator = new Validator();
            var displayService = new DisplayService();
            
            // Clock will be displayed in the table header
            
            // Main loop: allows processing multiple CSV files/folders
            while (true)
            {
                // Get base timezone from user (timezone of the CSV data)
                // Ask for each new file/folder so user can set different timezones for different files
                Console.WriteLine("Please set the timezone for your CSV data files.");
                Console.WriteLine("This should be the timezone where the data was recorded.");
                var baseTimezone = TimezoneParser.PromptForTimezone();
                Console.WriteLine($"Base timezone set to: UTC{(baseTimezone.TotalHours >= 0 ? "+" : "")}{(int)baseTimezone.TotalHours}");
                Console.WriteLine();
                
                // Get input path (file or folder)
                var inputPath = GetInputPath();
                
                // Get all CSV files to process
                var csvFiles = GetCsvFiles(inputPath);
                
                if (csvFiles.Count == 0)
                {
                    Console.WriteLine("No CSV files found.");
                    Console.WriteLine();
                    
                    // Ask if user wants to try another path
                    if (!AskToContinue("Try another CSV file or folder?"))
                    {
                        break;
                    }
                    continue;
                }
                
                Console.WriteLine($"Found {csvFiles.Count} CSV file(s) to process.");
                Console.WriteLine();
                
                // Process each CSV file
                foreach (var csvFile in csvFiles)
                {
                    Console.WriteLine($"Processing: {csvFile}");
                    Console.WriteLine();
                    
                    try
                    {
                        // Parse CSV file with base timezone for proper date validation
                        var rows = parser.ParseFile(csvFile, baseTimezone);
                        
                        if (rows.Count == 0)
                        {
                            Console.WriteLine("No data rows found in file.");
                            Console.WriteLine();
                            continue;
                        }
                        
                        // Validate rows
                        validator.ValidateRows(rows);
                        
                        // Current timezone offset (starts as base, user can change it)
                        var currentTimezoneOffset = baseTimezone;
                        
                        // Display results with base timezone (no adjustment needed initially)
                        displayService.DisplayRows(rows, TimeSpan.Zero, baseTimezone);
                        displayService.DisplaySummary(rows);
                        
                        // Allow user to change timezone and re-display
                        while (true)
                        {
                            Console.Write("Change timezone offset? (y/n): ");
                            var response = Console.ReadLine()?.Trim().ToLower();
                            
                            if (response == "y" || response == "yes")
                            {
                                var newTimezone = TimezoneParser.PromptForTimezone();
                                // Calculate adjustment: difference between new timezone and base
                                var adjustment = newTimezone - baseTimezone;
                                currentTimezoneOffset = newTimezone;
                                Console.WriteLine();
                                displayService.DisplayRows(rows, adjustment, baseTimezone);
                                displayService.DisplaySummary(rows);
                            }
                            else if (response == "n" || response == "no")
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Please enter 'y' for yes or 'n' for no.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error processing file {csvFile}: {ex.Message}");
                        Console.WriteLine();
                    }
                }
                
                // Ask if user wants to process another CSV file/folder
                Console.WriteLine();
                if (!AskToContinue("Process another CSV file or folder?"))
                {
                    break;
                }
                
                Console.WriteLine();
            }
            
            Console.WriteLine("Processing complete. Press any key to exit...");
            Console.ReadKey();
        }
        
        /// <summary>
        /// Displays a live clock showing current time in the current timezone.
        /// Updates the status line periodically.
        /// </summary>
        static void DisplayClock(TimeSpan currentTimezone, System.Threading.CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var currentTime = DateTime.UtcNow.Add(currentTimezone);
                    var timeStr = currentTime.ToString("HH:mm:ss");
                    
                    // Display clock in a way that doesn't interfere with main output
                    // We'll update it when displaying rows
                    System.Threading.Thread.Sleep(1000);
                }
                catch
                {
                    // Ignore errors
                    break;
                }
            }
        }
        
        /// <summary>
        /// Prompts the user for a file or folder path.
        /// </summary>
        static string GetInputPath()
        {
            while (true)
            {
                Console.Write("Enter path to CSV file or folder containing CSV files: ");
                var path = Console.ReadLine()?.Trim();
                
                if (string.IsNullOrWhiteSpace(path))
                {
                    Console.WriteLine("Path cannot be empty.");
                    continue;
                }
                
                // Remove quotes if present
                path = path.Trim('"', '\'');
                
                if (File.Exists(path))
                {
                    return path;
                }
                
                if (Directory.Exists(path))
                {
                    return path;
                }
                
                Console.WriteLine("Path does not exist. Please try again.");
            }
        }
        
        /// <summary>
        /// Asks the user if they want to continue with another operation.
        /// Returns true if user wants to continue, false otherwise.
        /// </summary>
        static bool AskToContinue(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt} (y/n): ");
                var response = Console.ReadLine()?.Trim().ToLower();
                
                if (response == "y" || response == "yes")
                {
                    return true;
                }
                else if (response == "n" || response == "no")
                {
                    return false;
                }
                else
                {
                    Console.WriteLine("Please enter 'y' for yes or 'n' for no.");
                }
            }
        }
        
        /// <summary>
        /// Returns a list of CSV file paths based on the input path.
        /// If input is a file, returns a list with that file.
        /// If input is a folder, returns all .csv files in that folder.
        /// </summary>
        static List<string> GetCsvFiles(string inputPath)
        {
            var files = new List<string>();
            
            if (File.Exists(inputPath))
            {
                // Single file
                if (inputPath.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                {
                    files.Add(inputPath);
                }
            }
            else if (Directory.Exists(inputPath))
            {
                // Folder - get all CSV files
                files.AddRange(Directory.GetFiles(inputPath, "*.csv", SearchOption.TopDirectoryOnly));
            }
            
            return files;
        }
    }
}
