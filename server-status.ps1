# Nur der laufende Server kennt seinen Modus. Ohne laufenden Server gibt es keine Antwort.
param([string]$Data = (Join-Path $PSScriptRoot 'data'))
$exe = Join-Path $PSScriptRoot 'server\bin\Release\net10.0\CloudriseReborn.exe'
if (-not (Test-Path -LiteralPath $exe -PathType Leaf)) { return }
# --check-config verhindert bei einer alten EXE, dass eine Statusabfrage den Server startet.
$answer = & $exe --status --check-config --data $Data
if ($LASTEXITCODE -eq 3) { return }
if ($LASTEXITCODE -ne 0) { throw 'The running server could not be queried.' }
if ($answer) {
    $status = $answer | ConvertFrom-Json
    $built = (Get-Item -LiteralPath (Join-Path (Split-Path $exe) 'CloudriseReborn.dll')).LastWriteTimeUtc
    $sources = Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'server') -File |
        Where-Object { $_.Extension -in '.cs','.csproj' -and $_.LastWriteTimeUtc -gt $built }
    $status | Add-Member -NotePropertyName NewerSources -NotePropertyValue ([bool]$sources) -PassThru
}
