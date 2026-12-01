[CmdletBinding()]
param(
    [string]$RamaPrincipal = "master"
)

$ErrorActionPreference = "Stop"

function Invoke-Git {
    param([Parameter(Mandatory)][string[]]$Argumentos)

    $salida = & git @Argumentos 2>&1
    if ($LASTEXITCODE -ne 0) {
        throw "git $($Argumentos -join ' ') falló:`n$($salida -join "`n")"
    }

    return @($salida)
}

$raiz = (Invoke-Git @("rev-parse", "--show-toplevel") | Select-Object -First 1).Trim()
Set-Location $raiz

$ramaActual = (Invoke-Git @("branch", "--show-current") | Select-Object -First 1).Trim()
$ramas = @(Invoke-Git @("for-each-ref", "--format=%(refname:short)", "refs/heads") |
    ForEach-Object { $_.Trim() } |
    Where-Object { $_ -and $_ -ne $RamaPrincipal })

$hashRamaPrincipal = @(Invoke-Git @("rev-parse", "--verify", "refs/heads/$RamaPrincipal")) |
    Select-Object -First 1
if ([string]::IsNullOrWhiteSpace(($hashRamaPrincipal -join "").Trim())) {
    throw "La rama principal '$RamaPrincipal' no existe localmente."
}

Write-Host "Repositorio: $raiz" -ForegroundColor Cyan
Write-Host "Rama principal: $RamaPrincipal" -ForegroundColor Cyan
Write-Host "Rama actual: $ramaActual" -ForegroundColor Cyan
Write-Host ""

$estado = @(Invoke-Git @("status", "--porcelain"))
if ($estado.Count -gt 0) {
    Write-Warning "Hay cambios locales sin confirmar. La validación no modifica estos cambios."
    $estado | ForEach-Object { Write-Host "  $_" }
    Write-Host ""
}

foreach ($rama in $ramas) {
    Write-Host "=== $rama frente a $RamaPrincipal ===" -ForegroundColor Yellow

    $hashPrincipal = (Invoke-Git @("rev-parse", $RamaPrincipal) | Select-Object -First 1).Trim()
    $hashRama = (Invoke-Git @("rev-parse", $rama) | Select-Object -First 1).Trim()

    if ($hashPrincipal -eq $hashRama) {
        Write-Host "OK: ambas ramas apuntan al mismo commit ($hashPrincipal)." -ForegroundColor Green
        continue
    }

    $diferenciasContenido = @(git diff --stat "$RamaPrincipal`:$((git rev-parse --show-prefix).Trim())" "$rama`:$((git rev-parse --show-prefix).Trim())" 2>&1)
    if ($LASTEXITCODE -ne 0) {
        # Comparación normal de árboles cuando el repositorio está en su raíz.
        $diferenciasContenido = @(git diff --stat $RamaPrincipal $rama 2>&1)
    }

    if ($diferenciasContenido.Count -eq 0) {
        Write-Host "OK: el contenido de ambas ramas es idéntico." -ForegroundColor Green
    }
    else {
        Write-Host "DIFERENCIAS DE CONTENIDO:" -ForegroundColor Red
        $diferenciasContenido | ForEach-Object { Write-Host "  $_" }
    }

    $commitsExclusivos = @(Invoke-Git @("log", "--oneline", "$RamaPrincipal..$rama"))
    if ($commitsExclusivos.Count -eq 0) {
        Write-Host "OK: no hay commits exclusivos de $rama." -ForegroundColor Green
    }
    else {
        Write-Host "COMMITS PRESENTES EN ${rama} Y NO EN ${RamaPrincipal}:" -ForegroundColor Red
        $commitsExclusivos | ForEach-Object { Write-Host "  $_" }
    }

    $commitsFaltantes = @(Invoke-Git @("log", "--oneline", "$rama..$RamaPrincipal"))
    if ($commitsFaltantes.Count -gt 0) {
        Write-Host "La rama principal tambien contiene commits que no estan en ${rama}:" -ForegroundColor DarkYellow
        $commitsFaltantes | ForEach-Object { Write-Host "  $_" }
    }

    Write-Host ""
}

Write-Host "Validación terminada. No se realizaron merges, commits ni push." -ForegroundColor Cyan
