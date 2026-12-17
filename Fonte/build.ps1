param([string]$Sdk="$PSScriptRoot\sdk",[string]$Out="$PSScriptRoot\..\App")
$ErrorActionPreference='Stop'
if(!(Test-Path "$Sdk\lib\net462\Microsoft.Web.WebView2.Core.dll")){
    $zip="$Sdk.zip"
    Invoke-WebRequest 'https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/1.0.2903.40/microsoft.web.webview2.1.0.2903.40.nupkg' -OutFile $zip
    if((Get-FileHash $zip).Hash -ne 'EF128016DD1E51C59178C827ED5B8AA3322C57AFA8675D930F8109505542AD74'){throw 'SDK hash mismatch'}
    Expand-Archive $zip $Sdk
}
New-Item -ItemType Directory -Path $Out -Force | Out-Null
Copy-Item "$Sdk\lib\net462\Microsoft.Web.WebView2.Core.dll","$Sdk\lib\net462\Microsoft.Web.WebView2.WinForms.dll","$Sdk\runtimes\win-x64\native\WebView2Loader.dll" $Out -Force
Copy-Item "$Sdk\LICENSE.txt" "$Out\WebView2-LICENSE.txt" -Force
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /out:"$Out\Kursor.exe" /win32icon:"$PSScriptRoot\Kursor.ico" "/resource:$PSScriptRoot\index.html,ui" /r:"$Out\Microsoft.Web.WebView2.Core.dll" /r:"$Out\Microsoft.Web.WebView2.WinForms.dll" /r:System.Web.Extensions.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll "$PSScriptRoot\Kursor.cs"
if($LASTEXITCODE){throw 'Build failed'}

