param([string]$SdkRoot='C:\CastDriveBuild\sdk', [string]$JavaHome='C:\CastDriveBuild\jdk\jdk-21.0.13.1+2', [string]$KeyStore='C:\CastDriveBuild\signing\castdrive-cn.jks')
$ErrorActionPreference='Stop'
$repo=Split-Path $PSScriptRoot -Parent
$env:JAVA_HOME=$JavaHome
$env:ANDROID_HOME=$SdkRoot
$env:PATH="$JavaHome\bin;$env:PATH"
if (!(Test-Path -LiteralPath $KeyStore)) { throw '请先运行 New-SigningKey.ps1 创建专用签名密钥。' }
if (!$env:STORE_PASSWORD -or !$env:KEY_PASSWORD) { throw '请设置 STORE_PASSWORD 与 KEY_PASSWORD 环境变量。' }
$env:KEYSTORE_PATH=$KeyStore
Push-Location $repo
try {
 & .\gradlew.bat :app:assembleRelease :app:lintRelease '-Pandroid.overridePathCheck=true' --console=plain
 if ($LASTEXITCODE -ne 0) { throw 'Gradle 构建失败。' }
 $out=Join-Path $repo 'dist'
 New-Item -ItemType Directory -Force $out | Out-Null
 $apk=Join-Path $out 'CastDrive-2.0.0-CN.2-Standalone.apk'
 Copy-Item -LiteralPath 'app\build\outputs\apk\release\app-release.apk' -Destination $apk
 & "$SdkRoot\build-tools\36.0.0\apksigner.bat" verify --verbose --print-certs $apk
 if ($LASTEXITCODE -ne 0) { throw 'APK 签名验证失败。' }
 (Get-FileHash -Algorithm SHA256 -LiteralPath $apk).Hash.ToLower()+'  '+(Split-Path $apk -Leaf) | Set-Content -Encoding ascii (Join-Path $out 'SHA256SUMS-CN.2.txt')
} finally { Pop-Location }


