# TestDataToolkit

A lightweight C# toolkit for generating structured, realistic test data for QA automation and API testing.

Supports:
- Random user profiles
- Random emails
- Random levels
- Premium flags
- Regions
- GUID session IDs
- Timestamps
- Configurable generation options

## Example

```csharp
var data = TestDataGenerator.Generate(options);
Console.WriteLine(TestDataFormatter.Format(data));
