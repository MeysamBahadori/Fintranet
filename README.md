# Congestion Tax Calculator - Candidate Solution

## Overview
Clean Architecture solution to calculate congestion tax (Gothenburg rules - 2013).
Implemented using .NET 8, EF Core (In memory), and xUnit for tests.

## Notes
- Toll rules, exemptions and holidays stored in memory (infrastructure seed). 
- Single-charge window (60 minutes) implemented and unit-tested.
- Extensible: add new city records in DB to support other cities.
