\# CsvJsonConverter



Production-ready CLI tool to convert CSV files to JSON.



\## Quick start (Windows)



Download the self-contained build from Releases and run:



```bash

CsvJsonConverter --input sample.csv --output out.json



Usage

CsvJsonConverter --input <file.csv> --output <file.json> \[options]



Options

--delimiter CSV delimiter character (default: ,)



--no-header Treat first row as data (default: header is present)



--compact Output compact JSON (no indentation)



--help Show help



--version Show version



Exit codes



0 Success



1 Invalid arguments



10 File not found



20 Processing error



99 Unhandled exception



Notes / limitations



v1.0.0 uses simple delimiter splitting (no quoted CSV parsing). Advanced CSV formats planned for v1.1.x.



Build info



.NET 9



Windows x64 self-contained build



SHA256 (CsvJsonConverter.exe): 8C420860150688BA5EA5136368F6C3A29E60E60A5F493F3D650B63ACDC2489AA



