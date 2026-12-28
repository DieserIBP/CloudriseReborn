$ErrorActionPreference = 'Stop'
& node (Join-Path $PSScriptRoot 'docs.mjs') audit
exit $LASTEXITCODE
