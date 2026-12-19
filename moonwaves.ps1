Add-Type -Path (Join-Path $PSScriptRoot 'Moonwaves.cs')
exit [Moonwaves]::Main([string[]]$args)
