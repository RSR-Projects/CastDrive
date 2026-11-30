param([string]$SdkRoot='C:\CastDriveBuild\sdk', [string]$JavaHome='C:\CastDriveBuild\jdk\jdk-21.0.13.1+2')
$ErrorActionPreference='Stop'
$env:JAVA_HOME=$JavaHome
$env:ANDROID_HOME=$SdkRoot
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
 python scripts\Verify-Localization.py
 if ($LASTEXITCODE -ne 0) { throw '资源或源码差异检查失败。' }
 python scripts\Verify-Browser-Diff.py
 if ($LASTEXITCODE -ne 0) { throw '浏览器核心代码检查失败。' }
 node scripts\Verify-Browser.cjs
 if ($LASTEXITCODE -ne 0) { throw '浏览器交互检查失败。' }
 $testLog = Join-Path (Get-Location) 'audits\gradle-test-launch.txt'
 & .\gradlew.bat :app:testDebugUnitTest '-Pandroid.overridePathCheck=true' --tests com.example.LocalizationTest --tests com.example.ExampleUnitTest --tests com.example.ExampleRobolectricTest --tests com.example.ChineseUiScreenshotTest --console=plain --stacktrace 2>&1 | Tee-Object -FilePath $testLog
 $testExit=$LASTEXITCODE
 if ($testExit -ne 0 -and (Select-String -LiteralPath $testLog -Pattern 'ClassNotFoundException: com.example.' -Quiet)) {
   python scripts\Run-JUnit.py $JavaHome
   $testExit=$LASTEXITCODE
 }
 if ($testExit -ne 0) { throw 'Android 本地测试失败。' }
} finally { Pop-Location }
