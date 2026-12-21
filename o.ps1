$ErrorActionPreference = 'Stop'

$url = 'https://github.com/CarvalhoRonan/OuO/releases/download/v1.1.1-preview8/OuO-1.1.1-previa8.zip'
$expectedHash = 'D9613A307356315C1F8B99E2EF1B1123EA00D49E5BAC010498D6FFC5B2903BB8'
$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ('OuO-' + [guid]::NewGuid().ToString('N'))

try {
    New-Item -ItemType Directory -Path $tempRoot | Out-Null
    $archive = Join-Path $tempRoot 'OuO.zip'
    Invoke-RestMethod -Uri $url -OutFile $archive

    $actualHash = (Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash
    if ($actualHash -ne $expectedHash) {
        throw 'O arquivo baixado não corresponde à versão publicada. O OuO não será aberto.'
    }

    Expand-Archive -LiteralPath $archive -DestinationPath $tempRoot
    $executable = Join-Path $tempRoot 'OuO-1.1.1-previa8\OuO.exe'
    if (-not (Test-Path -LiteralPath $executable -PathType Leaf)) {
        throw 'OuO.exe não encontrado no pacote.'
    }

    # O Windows mostra o UAC; cancelar a solicitação impede a execução.
    Start-Process -FilePath $executable -WorkingDirectory (Split-Path -Parent $executable) -Verb RunAs -Wait
}
finally {
    if (Test-Path -LiteralPath $tempRoot) {
        try {
            Remove-Item -LiteralPath $tempRoot -Recurse -Force -ErrorAction Stop
        }
        catch {
            Write-Warning "Não foi possível apagar a cópia temporária em $tempRoot. Feche qualquer processo do OuO que ainda esteja aberto e remova essa pasta."
        }
    }
}
