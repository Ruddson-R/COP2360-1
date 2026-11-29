# COP2360 - Contractor / Subcontractor Project

C# console app that uses a `Contractor` base class and a `Subcontractor` class that inherits from it.
The user can enter as many subcontractors as they want, and the program calculates pay.
Night shift (shift 2) gets a 3% shift differential.

## Files
- `Contractor.cs` - base class (name, number, start date)
- `Subcontractor.cs` - derived class (shift, hourly pay rate, ComputePay method)
- `Program.cs` - main program that takes user input

## How to run
```
cd ContractorProject
dotnet run
```
