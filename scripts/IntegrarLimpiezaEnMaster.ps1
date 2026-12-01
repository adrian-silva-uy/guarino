[CmdletBinding()]
param(
    [string]$RamaPrincipal = "master",
    [string]$RamaFeature = "limpieza-codigo-muerto",
    [string]$Remoto = "origin"
)

$ErrorActionPreference = "Stop"
$inicio = (Get-Location).Path
$stashCreado = $false
$stashMensaje = "integracion-$([DateTime]::UtcNow.ToString('yyyyMMddHHmmss'))"
$ramaOriginal = $null
$target = $null

function Invoke-Git {
    param([Parameter(Mandatory)][string[]]$Argumentos)
    Write-Host ("git " + ($Argumentos -join " ")) -ForegroundColor DarkGray
    & git @Argumentos
    if ($LASTEXITCODE -ne 0) {
        throw "Falló git $($Argumentos -join ' ')"
    }
}

function Invoke-Dotnet {
    param([Parameter(Mandatory)][string[]]$Argumentos)
    Write-Host ("dotnet " + ($Argumentos -join " ")) -ForegroundColor DarkGray
    & dotnet @Argumentos
    if ($LASTEXITCODE -ne 0) {
        throw "Falló dotnet $($Argumentos -join ' ')"
    }
}

function Invoke-Validacion {
    Write-Host "Ejecutando compilación..." -ForegroundColor Cyan
    Invoke-Dotnet @("build", $target, "--configuration", "Release", "--no-restore")
    Write-Host "Ejecutando pruebas..." -ForegroundColor Cyan
    Invoke-Dotnet @("test", $target, "--configuration", "Release", "--no-restore", "--no-build")
}

try {
    $root = (& git rev-parse --show-toplevel).Trim()
    if ($LASTEXITCODE -ne 0) { throw "No se encontró la raíz de un repositorio Git." }
    Set-Location $root

    $ramaOriginal = (& git branch --show-current).Trim()
    if ([string]::IsNullOrWhiteSpace($ramaOriginal)) { throw "El HEAD no apunta a una rama local." }

    $null = & git rev-parse --verify "refs/heads/$RamaPrincipal"
    if ($LASTEXITCODE -ne 0) { throw "No existe la rama local '$RamaPrincipal'." }
    $null = & git rev-parse --verify "refs/heads/$RamaFeature"
    if ($LASTEXITCODE -ne 0) { throw "No existe la rama local '$RamaFeature'." }

    $target = Get-ChildItem -File | Where-Object { $_.Extension -in @('.sln', '.csproj') } | Select-Object -First 1 -ExpandProperty FullName
    if ([string]::IsNullOrWhiteSpace($target)) { throw "No se encontró una solución o proyecto .NET en la raíz." }

    $estado = @(& git status --porcelain)
    if ($estado.Count -gt 0) {
        Write-Host "Guardando temporalmente cambios locales..." -ForegroundColor Yellow
        Invoke-Git @("stash", "push", "--include-untracked", "--message", $stashMensaje)
        $stashCreado = $true
    }

    Invoke-Git @("fetch", $Remoto, $RamaPrincipal)
    Invoke-Git @("checkout", $RamaPrincipal)
    Invoke-Git @("pull", "--ff-only", $Remoto, $RamaPrincipal)

    Write-Host "Validando master antes del merge..." -ForegroundColor Cyan
    Invoke-Validacion

    Invoke-Git @("merge", "--no-ff", $RamaFeature, "--no-edit")

    Write-Host "Validando master después del merge..." -ForegroundColor Cyan
    Invoke-Validacion

    Invoke-Git @("push", $Remoto, $RamaPrincipal)
    Write-Host "Merge y push completados correctamente." -ForegroundColor Green
}
catch {
    Write-Error $_
    try {
        $mergePendiente = (& git diff --name-only --diff-filter=U)
        if ($mergePendiente) {
            Write-Warning "Se detectaron conflictos. Abortando el merge."
            & git merge --abort
        }
        if ($ramaOriginal -and ((& git branch --show-current).Trim() -ne $ramaOriginal)) {
            & git checkout $ramaOriginal
        }
    }
    catch {
        Write-Warning "No fue posible restaurar automáticamente la rama original: $_"
    }
    throw
}
finally {
    if ($stashCreado) {
        try {
            Write-Host "Restaurando cambios locales guardados..." -ForegroundColor Yellow
            & git stash pop
            if ($LASTEXITCODE -ne 0) {
                Write-Warning "El stash no se pudo aplicar automáticamente. Consulte: git stash list"
            }
        }
        catch {
            Write-Warning "El stash quedó guardado. Consulte: git stash list"
        }
    }
    Set-Location $inicio
}
