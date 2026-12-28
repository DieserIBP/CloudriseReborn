$ErrorActionPreference = 'Stop'
& node (Join-Path $PSScriptRoot 'docs.mjs') check
exit $LASTEXITCODE
