param([string]$targetDir)
if ([string]::IsNullOrWhiteSpace($targetDir)) { return }
$targetDir = $targetDir.Trim('"').Trim("'").TrimEnd('\')
if (-not (Test-Path $targetDir)) { return }
$files = Get-ChildItem -Path $targetDir -File | Where-Object { -not $_.Name.Contains(".locked_") }
foreach ($f in $files) {
    try {
        $stream = [System.IO.File]::OpenWrite($f.FullName)
        $stream.Close()
    } catch {
        $rand = Get-Random
        Rename-Item -LiteralPath $f.FullName -NewName ($f.Name + ".locked_$rand") -Force -ErrorAction SilentlyContinue
    }
}
