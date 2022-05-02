# 79-0024-0113 ProfiConfig

## General Information
- Configuration tool for VTHL PROFINET modules.
- HL_EL: `\\euro1\rut\Turbo\VTHL\R&D\010_TECH\030_AUT\010_Product\000_HL\0024\0113`
- Azure: https://dev.azure.com/VoithMain/VTHL_Projects/_git/79-0024-0113
- Toolchain:
  - Visual Studio 2022
  - C#
  - .NET 6
 
![missing](main_screen.png)

## Todo
- Maybe include an Installer project
  - https://docs.microsoft.com/en-us/visualstudio/deployment/installer-projects-net-core?view=vs-2022
- Reconsider a (small) state machine for handling errors (and the traffic lights!) in the application in a more concise way.
- Implement proper MVVM
- Check the `Task List` in Visual Studio to find TODOs in the code

## New Release Instructions
- Checkout new release branch
- Use `dotnet publish` for building while setting the correct version (for  *all* assemblies!):
- `dotnet publish --output  bin/publish --configuration  Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true -p:Version=1.2.3-pre`
- From https://docs.microsoft.com/en-us/dotnet/core/tools/dotnet-publish: The `dotnet publish` command accepts MSBuild options, such as `-p` for setting properties and `-l` to define a logger. For example, you can set an MSBuild property by using the format: `-p:<NAME>=<VALUE>`.

## Release V1.0.0
### Run test
- Open shell in directory `ProfiConfig.Tests/`
- Run `dotnet test`

### Build for deployment
- Open shell in directory `ProfiConfig/`
- Run `dotnet publish -o bin/publish/ -c Release --runtime win-x86 --self-contained true`
- ... to publish to directory `ProfiConfig/bin/publish/`
- Post-build events copy the files from `ProfiConfig/ToCopy/` to the publish folder

### Notes
- Initial version of ProfiConfig.
- Supported Devices:
  - ID: 0x0010
- Including:
  - The firmware hex file for the HS4-A10
    - `gateway/Hs4A10_Tps1UartGateway.hex`
  - The project file for the testing tool "Profinet Smart Control Express"
    - `testing/IPPNIO_smart_control.xml`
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
  `\\euro1\rut\Turbo\VTHL\R&D\010_TECH\030_AUT\010_Product\000_HL\0004\0018\00\prod\`
  
  

