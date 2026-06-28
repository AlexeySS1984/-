# Recreate all databases with correct Russian (Unicode) text.
# Prefer SeedData.ps1 (.NET) over sqlcmd — sqlcmd may corrupt Cyrillic without UTF-8 BOM.
$ErrorActionPreference = "Stop"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
& "$scriptDir\SeedData.ps1"
