Add-Type -Path (Join-Path $PSScriptRoot 'Tide.cs')
exit [Tide]::Main([string[]]$args)
