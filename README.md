# Assignment 13 - LINQ

C# console application that solves the LINQ questions of Assignment 02
(Element, Aggregate, Set, Partitioning, Quantifiers and Grouping operators).

* The code is in `Program.cs` (one `#region` per operator group).
* It uses `ListGenerators.cs`, `Customers.xml` and `dictionary_english.txt`.
* Grouping Q3 uses a custom `IEqualityComparer<string>` (`AnagramEqualityComparer`).

## Run
`Customers.xml` and `dictionary_english.txt` must be copied to the output folder
(Properties -> **Copy to Output Directory = Copy if newer**).