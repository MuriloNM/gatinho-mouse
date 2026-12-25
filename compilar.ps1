# Compila com o compilador que já vem no Windows (.NET Framework 4). Não instala nada.
$csc = Join-Path $env:windir 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$src = Join-Path $PSScriptRoot 'src'; $bin = Join-Path $PSScriptRoot 'bin'
[void][IO.Directory]::CreateDirectory($bin)
$comum = @('/nologo', '/optimize+', '/platform:x64', '/codepage:65001', '/utf8output', '/r:System.Drawing.dll')
$fontes = @('/r:System.Windows.Forms.dll', "$src\Gato3D.cs", "$src\Gatinho.cs")
& $csc @comum '/target:winexe' "/out:$bin\gatinho.exe" @fontes
if ($LASTEXITCODE) { exit 1 }
& $csc @comum '/target:exe' '/main:Testar' "/out:$bin\testar.exe" @fontes "$src\Testar.cs"
if ($LASTEXITCODE) { exit 1 }
Write-Host "Compilado em $bin"
