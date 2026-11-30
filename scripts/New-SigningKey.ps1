param([string]$JavaHome='C:\CastDriveBuild\jdk\jdk-21.0.13.1+2', [string]$KeyStore='C:\CastDriveBuild\signing\castdrive-cn.jks')
$ErrorActionPreference='Stop'
if (Test-Path -LiteralPath $KeyStore) { throw '密钥已存在，不会覆盖。' }
if (!$env:STORE_PASSWORD -or !$env:KEY_PASSWORD) { throw '请设置 STORE_PASSWORD 与 KEY_PASSWORD 环境变量，至少 6 位。' }
New-Item -ItemType Directory -Force (Split-Path $KeyStore -Parent) | Out-Null
& "$JavaHome\bin\keytool.exe" -genkeypair -keystore $KeyStore -storepass:env STORE_PASSWORD -keypass:env KEY_PASSWORD -storetype JKS -alias upload -keyalg RSA -keysize 3072 -validity 10000 -dname 'CN=CastDrive Chinese Local Build'
if ($LASTEXITCODE -ne 0) { throw '密钥创建失败。' }
