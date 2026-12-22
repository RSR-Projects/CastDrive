# CastDrive application icon

Source: official RSR-Projects/CastDrive Android adaptive launcher icon:
- app/src/main/res/mipmap-anydpi-v26/ic_launcher.xml
- app/src/main/res/drawable/ic_launcher_background.xml
- app/src/main/res/drawable/ic_launcher_foreground.xml

The source XML files are unchanged from the checked-out upstream commit.
Render: powershell -NoProfile -STA -ExecutionPolicy Bypass -File scripts/export-desktop-icon.ps1
Convert the rendered PNG with Pillow to ICO sizes 16,24,32,48,64,128,256.
The ICO is embedded in both the native EXE resources and WPF window resources.
Original artwork is covered by the repository MIT license.
