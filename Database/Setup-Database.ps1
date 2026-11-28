[CmdletBinding()]
param(
    [ValidateNotNullOrEmpty()]
    [string] $SqlInstance,

    [switch] $UseProjectDatabase
)

$ErrorActionPreference = 'Stop'

$configPath = Join-Path (Split-Path -Parent $PSScriptRoot) 'ChamSocThuCung\Web.config'
$schemaPath = Join-Path $PSScriptRoot 'Init_ChamSocThuCungMvc5Db.sql'
$databaseName = 'ChamSocThuCungMvc'
$schema = Get-Content -LiteralPath $schemaPath -Raw -Encoding UTF8
if ($schema -notmatch "(?im)^\s*USE\s+$databaseName\s*;" -or
    $schema -notmatch '(?im)^\s*CREATE\s+TABLE\s+dbo\.TK_NguoiDung\s*\(') {
    throw "Invalid SQL file: '$schemaPath'. Replace it with the original .sql file from the project."
}

$config = New-Object System.Xml.XmlDocument
$config.PreserveWhitespace = $true
$config.Load($configPath)
$setting = $config.SelectSingleNode('/configuration/connectionStrings/add[@name="ChamSocThuCungDb"]')
if (!$setting) {
    throw 'ChamSocThuCungDb is missing from Web.config.'
}

$appConnection = [System.Data.SqlClient.SqlConnectionStringBuilder]::new($setting.GetAttribute('connectionString'))
$originalConnectionString = $appConnection.ConnectionString
if ($UseProjectDatabase -or $appConnection.InitialCatalog -eq 'ChamSocThuCungDb') {
    $appConnection['Initial Catalog'] = $databaseName
} elseif ($appConnection.InitialCatalog -ne $databaseName) {
    throw "Web.config has Initial Catalog='$($appConnection.InitialCatalog)'. Run this script with -UseProjectDatabase to set up '$databaseName' on the configured SQL Server instance."
}

if ($appConnection.AttachDBFilename) {
    if (!$UseProjectDatabase) {
        throw "Web.config uses AttachDBFilename. Run this script with -UseProjectDatabase to select '$databaseName' instead of attaching a database file."
    }
    [void] $appConnection.Remove('AttachDBFilename')
}

if ($PSBoundParameters.ContainsKey('SqlInstance') -and $SqlInstance -ne $appConnection.DataSource) {
    $appConnection['Data Source'] = $SqlInstance
}

$setupConnection = [System.Data.SqlClient.SqlConnectionStringBuilder]::new($appConnection.ConnectionString)
$setupConnection['Initial Catalog'] = 'master'
$connection = [System.Data.SqlClient.SqlConnection]::new($setupConnection.ConnectionString)

try {
    $connection.Open()
    $command = $connection.CreateCommand()
    try {
        foreach ($batch in ($schema -split '(?im)^[ \t]*GO[ \t]*\r?$')) {
            if (![string]::IsNullOrWhiteSpace($batch)) {
                $command.CommandText = $batch
                [void] $command.ExecuteNonQuery()
            }
        }
    } finally {
        $command.Dispose()
    }
} catch {
    throw "Database setup failed on '$($appConnection.DataSource)'. $($_.Exception.GetBaseException().Message)"
} finally {
    $connection.Dispose()
}

if ($appConnection.ConnectionString -cne $originalConnectionString) {
    $setting.SetAttribute('connectionString', $appConnection.ConnectionString)
    $config.Save($configPath)
    Write-Host "Updated the database connection in Web.config."
}

Write-Host "$databaseName is ready on '$($appConnection.DataSource)'."
