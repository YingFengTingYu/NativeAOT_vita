# Dot-source in the shell used to develop Vita applications.
$env:VitaPortRoot = $PSScriptRoot
$env:VitaPwsh = Join-Path $PSHOME pwsh.exe
$env:DOTNET_ROOT = "$PSScriptRoot\.tools\dotnet"
$env:DOTNET_ROOT_X64 = $env:DOTNET_ROOT
$env:DOTNET_CLI_HOME = "$env:DOTNET_ROOT\.home"
$env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
$env:DOTNET_NOLOGO = 'true'
$env:PATH = "$env:DOTNET_ROOT;$env:PATH"
