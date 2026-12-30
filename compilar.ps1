# Compila com o compilador que já vem no Windows (.NET Framework 4). Não instala nada.
$csc = Join-Path $env:windir 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$src = Join-Path $PSScriptRoot 'src'; $bin = Join-Path $PSScriptRoot 'bin'
[void][IO.Directory]::CreateDirectory($bin)
$comum = @('/nologo', '/optimize+', '/platform:x64', '/codepage:65001', '/utf8output', '/r:System.Drawing.dll')
$fontes = @('/r:System.Windows.Forms.dll', "$src\Gato3D.cs", "$src\Gatinho.cs")
# O gatinho leva uns 2 segundos para fechar. Enquanto ele fecha, o arquivo fica preso: espera até 15 segundos.
$exe = "$bin\gatinho.exe"
for ($i = 0; $i -lt 50 -and (Test-Path $exe); $i++) { try { [IO.File]::Open($exe, 'Open', 'ReadWrite', 'None').Close(); break } catch { Start-Sleep -Milliseconds 300 } }
& $csc @comum '/target:winexe' "/out:$bin\gatinho.exe" @fontes
if ($LASTEXITCODE) { exit 1 }
& $csc @comum '/target:exe' '/main:Testar' "/out:$bin\testar.exe" @fontes "$src\Testar.cs"
if ($LASTEXITCODE) { exit 1 }
Write-Host "Compilado em $bin"
