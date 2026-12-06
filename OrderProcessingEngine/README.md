# Order Processing Engine

## 1. Project Overview

The Order Processing Engine is a C# console application developed using .NET 10. It reads customer orders from a JSON file, validates the data, calculates order totals using different pricing rules, and generates a sales report.

The application also uses LINQ to analyse sales data, identify top customers, and calculate sales per day.

## 2. Features

- Reads customer orders from a JSON file.
- Validates order information before processing.
- Calculates order subtotals and final totals.
- Applies premium customer and bulk purchase discounts.
- Handles invalid and missing order data.
- Uses LINQ to generate top-customer reports.
- Groups sales by date.
- Saves the generated report in JSON format.
- Includes automated unit tests.

## 3. Technologies Used

- C#
- .NET 10
- Visual Studio
- System.Text.Json
- LINQ
- xUnit

## 4. Project Architecture

The application follows a separation-of-concerns approach.

**Models**

Contains the classes used to represent input orders, processed orders, and sales reports.

**Services**

Contains the application's main processing logic:

- `OrderProcessor.cs` validates orders and calculates totals and discounts.
- `ReportGenerator.cs` generates sales reports using LINQ.
- `JsonFileService.cs` reads JSON input and saves generated reports.

**Program.cs**

Acts as the application's entry point and coordinates the services.

**orders.json**

Contains the sample input orders.

**Reports**

Stores the generated sales report.

**OrderProcessingEngine.Tests**

Contains automated unit tests.

## 5. Pricing Rules and Assumptions

The assignment brief requires different pricing rules but does not specify exact discount percentages. The following assumptions were therefore implemented:

- Premium customers receive a 10% discount.
- Bulk purchases of 10 or more units of an individual product receive a 5% discount on that item's line total.
- The bulk discount is calculated before the premium discount.
- Standard customers do not receive the premium discount.
- Final order totals are rounded to two decimal places.

## 6. Error Handling and Validation

The application validates orders before processing them.

It checks for:

- Missing order IDs.
- Missing customer names or customer types.
- Missing order dates.
- Empty order item lists.
- Missing product names.
- Invalid quantities.
- Negative unit prices.
- Null orders or input lists.

Invalid orders are skipped, and the reasons are recorded in the processing errors section of the report.

The application also handles missing input files, invalid JSON, and file access errors.

## 7. Sales Reporting

LINQ is used to analyse the processed orders.

The generated report includes:

- Total number of orders processed.
- Total sales.
- Top five customers based on total spending.
- Sales grouped by day.
- Processing errors.

The generated report is saved at:

`OrderProcessingEngine/Reports/sales-report.json`

## 8. How to Run the Application

### Requirements

- .NET 10 SDK.
- Visual Studio or a compatible .NET development environment.

### Run

Open a terminal in the solution directory and execute:

```bash
dotnet run --project OrderProcessingEngine/OrderProcessingEngine.csproj
```

The application reads the sample `orders.json` file and generates the sales report in the `Reports` folder.

## 9. Running Automated Tests

Run the following command from the solution directory:

```bash
dotnet test
```

The five automated tests cover:

- Premium and bulk discount calculations.
- Invalid order quantities.
- Null input handling.
- Customer and daily sales report grouping.
- Negative unit price validation.

## 10. Sample Processing Results

The sample input contains four orders from three customers.

The generated report produced:

- Orders processed: 4.
- Total sales: 1309.75.
- Top customer: David Smith.
- Processing errors: 0.

## 11. Git Workflow

Git was used for version control and to manage the project changes.

The repository contains the following branches:

- `main` – the main project branch.
- `feature/order-processing` – used for an additional order validation test.

The feature branch was merged into `main`, and both branches were pushed to GitHub.

## 12. Known Limitations

- The discount percentages are implementation assumptions because exact rates were not provided in the assignment brief.
- The application uses a local JSON file rather than a database.
- The application generates a JSON report and does not currently provide a graphical user interface.
- The application reports the top five customers, or fewer when fewer than five customers have valid orders.

## 13. Conclusion

The Order Processing Engine demonstrates file handling, object-oriented programming, data validation, exception handling, LINQ queries, automated testing, and separation of responsibilities through services and models.