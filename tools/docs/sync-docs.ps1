param([string]$Review)
$ErrorActionPreference = 'Stop'
& node (Join-Path $PSScriptRoot 'docs.mjs') sync $Review
exit $LASTEXITCODE
