# 79-0024-0113 ProfiConfig

## General Information
- Configuration tool for VTHL PROFINET modules.
- HL_EL: `\\euro1\rut\Turbo\VTHL\R&D\010_TECH\030_AUT\010_Product\000_HL\0024\0113`
- Azure: https://dev.azure.com/VoithMain/VTHL_Projects/_git/79-0024-0113
- Tools:
  - Visual Studio 2022
  - .NET 6
  - C#

![missing](main_screen.png)

## Todo
- Futher improve the publish skript(s)
  - Right now, there is no recursive resolution of the used project. That's why `ProfiConfig.Utils` is missing in `ReleaseVersion_3.1.0-dev.md`
- Idea to simplify development by enabling debugging during the entire procedure:
  - Is there a way to run this program on my local machine but still trigger TPS-Configurator and TPS-FWUpdater which are running in the virtual machine (right now: in Oracle VM VirtualBox)?
  - For TPS-FWUpdater, this *is not* a problem (put config files in shared directory, done!)
  - For TPS-Configurator, this *is* a problem:
    - Possible workaround: Run TPS-Configurator locally (this would work) and use the second Ethernet Port of TPS1!
    - After all, this "shared" setup was introduced only because of problems with TPS-FWUpdater running locally (something with the Ports...)

- Check the `Task List` in Visual Studio to find TODOs in the code
- Improve file and directory handling by using classes `FileInfo` and `DirectoryInfo`.
- WPF user interface
- Include an Installer project (would that really be better?)
  - https://docs.microsoft.com/en-us/visualstudio/deployment/installer-projects-net-core?view=vs-2022

## Instructions for creating a new release version
- Checkout new release branch adopting the current version of main-branch
- Update the Version tags in the csproj-files for all projects accordingly
  - Always remove (comment out) the VersionSuffix for a release!
- Run `publish.ps1` (on Windows) in the application-project folder (currently this is ProfiConfig.WinForms)
- Information about semantic versioning: https://semver.org/
  - Given a version number MAJOR.MINOR.PATCH, increment the:
  - MAJOR version when you make incompatible API changes
  - MINOR version when you add functionality in a backwards compatible manner
  - PATCH version when you make backwards compatible bug fixes

## Release V3.2.0
- New Hardware: Version 2
- Add check if TPS-FW-Updater is running at startup
- Improved: Recognition if configuration with TPS Configurator is done

## Release V3.1.0
- Reason: After first use of ProfiConfig at Rossmanith on 2023-02-07, some minor changes were made.
- Removed OrderReport. Not required and not clear for production
- Included manual `79-0024-0113-00-PRA-DEX.docx` in repo
- Updated publish script with automatic conversion of manual from `docx` to `pdf`
- Updated manual

## Release V3.0.0
- This release configures the modules as planned in course of the certification of Profinet (P0235-81)
  - TPS Development Toolkit V.1.7.1.15
  - Vendor-Id and Device-Id are NOT set in this configuration, but always come from the application software!
  - That's why there is no more *Device*-Selection at startup. We replaced *Device* with *Hardware* in case there will be a knid of selectionin in the future (e.g. selection of the used Toolkit version).
- Added tools to publish folder: `TPS_FWUpdater_V1.7.1.15.msi` and `TPS_Configurator_V.1.7.1.15.msi`
- Switch DirectorySeperatorChar from Windows-specific backward slash to universal forward slash in whole application.
- `FsprogExePath` in `ProfiConfigSettings.json` now looks like:

```json
"FsprogExePath": "c:/Program Files (x86)/Phoenix Contact Software/TPS Configurator/FS_PROG/FS_PROG.exe"
```
- Testing with Smart control
  - Use HS4 with Firmware >= P0235-81
  - Start Smart control and assign Profinet-name `hs4-profinet` to the device
  - Load file `testing/IPPNIO_smart_control.xml` and try to connect (Start AR)
  - All "lights" should turn green

## Release V2.0.0
- No functionality added!
- Way cleaner architecture by splitting solution into three projects, with version numbers (in csproj-files) in sync
  - ProfiConfig.WinForms (WinForms UI)
  - ProfiConfig.Common (Business logic)
  - ProfiConfig.Utils (Code that is ProfiConfig-unrelated, hence the name is not really descriptive)
- MVVM architecture (ready for WPF UI)

## Release V1.0.0
- Initial version of ProfiConfig.
- Supported Devices:
  - ID: 0x0010
- Including:
  - The firmware hex file for the HS4-A10
    - `gateway/Hs4A10_Tps1UartGateway.hex`
  - The project file for the testing tool "Profinet Smart Control Express"
    - `testing/IPPNIO_smart_control.xml`
- Run test
  - Open shell in directory `ProfiConfig.Tests/`
  - Run `dotnet test`
- Build
  - Open shell in directory `ProfiConfig/`
  - Run `dotnet publish -o bin/publish/ -c Release --runtime win-x86 --self-contained true`
  - ... to publish to directory `ProfiConfig/bin/publish/`
  - Post-build events copy the files from `ProfiConfig/ToCopy/` to the publish folder
- Template for file `ProfiConfigSettings.json`:

```json
{
  "TimestampCreated": "2022-03-01T13:40:00.00+01:00",
  "TimestampLastModified": "2022-03-01T13:40:00.00+01:00",
  "Manufacturer": "Rossmanith (1EA)",
  "MacAddressMin": "00:0E:CF:0F:70:6F",
  "MacAddressMax": "00:0E:CF:0F:70:8C",
  "SerialNumberMin": "0000000000000105",
  "SerialNumberMax": "0000000000000114",
  "NextFreeMacAddress": "00:0E:CF:0F:70:6F",
  "NextFreeSerialNumber": "0000000000000105",
  "FsprogExePath": "c:\\Program Files (x86)\\Phoenix Contact Software\\TPS Configurator\\FS_PROG\\FS_PROG.exe"
}
```

- Insert valid ranges for MacAddress and SerialNumber
- Insert valid manufacturer:
  - `"Rossmanith (1EA)"`
  - `"Innotech (1UB)"`
- Directory for documentation of given away SerialNumbers / MacAddresses and the configured modules:
  - `\\euro1\rut\Turbo\VTHL\R&D\010_TECH\030_AUT\010_Product\000_HL\0004\0018\00\prod\`
  
  

