using System.Text;

namespace ContosoPizza.Services;

public static class SalesReportService
{
    /// <summary>
    /// Generates a sales summary report from sales data files in the specified directory.
    /// Creates a report file with total sales and detailed breakdown by file.
    /// </summary>
    /// <param name="salesDirectory">Directory containing sales data files</param>
    /// <param name="outputFilePath">Path where the summary report will be saved</param>
    public static void GenerateSalesSummaryReport(string salesDirectory, string outputFilePath)
    {
        try
        {
            // Check if directory exists
            if (!Directory.Exists(salesDirectory))
            {
                Console.WriteLine($"Sales directory not found: {salesDirectory}");
                return;
            }

            // Get all text files from the sales directory
            var salesFiles = Directory.GetFiles(salesDirectory, "*.txt");

            // Calculate total sales and collect file details
            decimal totalSales = 0;
            var fileDetails = new List<(string FileName, decimal Sales)>();

            foreach (var file in salesFiles)
            {
                try
                {
                    // Read the file and parse sales amount
                    string content = File.ReadAllText(file);
                    if (decimal.TryParse(content.Trim(), out decimal sales))
                    {
                        totalSales += sales;
                        fileDetails.Add((Path.GetFileName(file), sales));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error reading file {file}: {ex.Message}");
                }
            }

            // Build the report using StringBuilder
            var report = new StringBuilder();
            report.AppendLine("Sales Summary");
            report.AppendLine(new string('-', 28));
            report.AppendLine($" Total Sales: {totalSales:C}");
            report.AppendLine();
            report.AppendLine(" Details:");

            // Add details for each file
            foreach (var (fileName, sales) in fileDetails)
            {
                report.AppendLine($"  {fileName}: {sales:C}");
            }

            // Write the report to file
            File.WriteAllText(outputFilePath, report.ToString());
            Console.WriteLine($"Sales report generated successfully: {outputFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating sales report: {ex.Message}");
        }
    }
}
