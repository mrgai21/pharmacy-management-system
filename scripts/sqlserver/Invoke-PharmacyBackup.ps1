[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateNotNullOrEmpty()][string]$ServerInstance,
    [Parameter(Mandatory)][ValidateNotNullOrEmpty()][string]$Database,
    [switch]$TrustServerCertificate
)

$ErrorActionPreference = 'Stop'
# sqlcmd and the backup run under the Windows identity of the scheduled task.
$sqlcmd = (Get-Command sqlcmd -CommandType Application -ErrorAction Stop).Source
$sqlFile = Join-Path $PSScriptRoot 'backup.sql'
$arguments = @('-S', $ServerInstance, '-d', $Database, '-E', '-b', '-r', '1', '-i', $sqlFile)
if ($TrustServerCertificate) { $arguments += '-C' }

# Keep results outside the repository. SQL Server writes the .bak on its own host.
$folder = Join-Path $env:LOCALAPPDATA 'PharmacyBackupLogs'
New-Item -Path $folder -ItemType Directory -Force | Out-Null
$log = Join-Path $folder ('backup-{0}-{1}.log' -f [DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss'), [guid]::NewGuid().ToString('N'))
try {
    # Capture native stderr without treating progress messages as terminating PowerShell errors.
    $ErrorActionPreference = 'Continue'
    & $sqlcmd @arguments 2>&1 | Out-File -FilePath $log -Width 4096
    $code = $LASTEXITCODE
} finally {
    $ErrorActionPreference = 'Stop'
}
if ($code -ne 0) {
    [Console]::Error.WriteLine("Backup or verification failed (sqlcmd exit $code). Read $log.")
    exit $code
}
Write-Output "SQL Server backup verified. Log: $log"
exit 0
