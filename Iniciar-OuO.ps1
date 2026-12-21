& {
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

$url = 'https://github.com/CarvalhoRonan/OuO/releases/download/v1.1.1-preview8/OuO-1.1.1-previa8.zip'
$expectedHash = 'D9613A307356315C1F8B99E2EF1B1123EA00D49E5BAC010498D6FFC5B2903BB8'
$tempParent = (Get-Item -LiteralPath ([System.IO.Path]::GetTempPath())).FullName.TrimEnd('\')
if (-not [IO.Path]::IsPathRooted($tempParent) -or $tempParent.Length -lt 4) { throw 'Pasta temporaria invalida.' }
$sessionName = 'OuO-' + [guid]::NewGuid().ToString('N')
$tempRoot = Join-Path $tempParent $sessionName
$created = $false
$canClean = $true
$admin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
Write-Host '[OuO UAC-2] Baixando e verificando o pacote...'

try {
    New-Item -ItemType Directory -Path $tempRoot | Out-Null
    $created = $true
    $archive = Join-Path $tempRoot 'OuO.zip'
    Invoke-RestMethod -Uri $url -OutFile $archive

    $actualHash = (Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash
    if ($actualHash -ne $expectedHash) {
        throw 'O arquivo baixado difere do pacote publicado. Abertura cancelada.'
    }

    Expand-Archive -LiteralPath $archive -DestinationPath $tempRoot
    $executable = Join-Path $tempRoot 'OuO-1.1.1-previa8\OuO.exe'
    if (-not (Test-Path -LiteralPath $executable -PathType Leaf)) {
        throw 'OuO.exe ausente no pacote.'
    }
    if ((Get-FileHash -LiteralPath $executable -Algorithm SHA256).Hash -ne '5AC82D43B3DE0D00F2951EF26E8BF6543EDA933C6AAC2CE44C2F684908C931B3') {
        throw 'OuO.exe difere do executavel publicado. Abertura cancelada.'
    }

    # Solicite a elevacao somente para o executavel verificado.
    $launch = New-Object System.Diagnostics.ProcessStartInfo
    $launch.FileName = $executable
    $launch.WorkingDirectory = Split-Path -Parent $executable
    $launch.UseShellExecute = $true
    $launch.Verb = 'runas'
    if ($admin) {
        Write-Host 'O PowerShell ja esta como administrador. O Windows pode abrir o OuO sem outro aviso.'
    } else {
        Write-Host 'Solicitando ao Windows permissao de administrador para OuO.exe...'
    }
    try {
        $app = [Diagnostics.Process]::Start($launch)
    } catch {
        $cause = $_.Exception.GetBaseException()
        if ($cause -is [ComponentModel.Win32Exception] -and $cause.NativeErrorCode -eq 1223) {
            Write-Warning 'Permissao cancelada. O OuO nao foi iniciado.'
            return
        }
        throw
    }
    $canClean = $false
    if ($null -eq $app) { throw "Nao foi possivel acompanhar o OuO. Verifique a pasta $tempRoot ao sair." }
    try {
        Write-Host "OuO iniciado (PID $($app.Id)). Confira 'Administrador' no rodape e mantenha este terminal aberto."
        $app.WaitForExit()
        $canClean = $true
    } finally {
        $app.Dispose()
    }
}
finally {
    if ($created -and $canClean -and (Test-Path -LiteralPath $tempRoot)) {
        try {
            $folder = Get-Item -LiteralPath $tempRoot -Force
            if ($folder.Parent.FullName -ne $tempParent -or $folder.Name -ne $sessionName -or
                $folder.FullName -ne $tempRoot -or ($folder.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
                throw 'Pasta temporaria inesperada.'
            }
            Remove-Item -LiteralPath $folder.FullName -Recurse -Force -ErrorAction Stop
        }
        catch {
            Write-Warning "Falha ao limpar $tempRoot. Confira a pasta depois de fechar o OuO."
        }
    }
}
}
