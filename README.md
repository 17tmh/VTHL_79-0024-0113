# 79-0024-0113 ProfiConfig

## General Information
- Configuration tool for VTHL PROFINET modules.
- HL_EL: `\\euro1\rut\Turbo\VTHL\R&D\010_TECH\030_AUT\010_Product\000_HL\0024\0113`
- Toolchain:
  - Visual Studio 2022
  - C#
  - .NET 6

## Todo

- Maybe include an Installer project
  - https://docs.microsoft.com/en-us/visualstudio/deployment/installer-projects-net-core?view=vs-2022
- Reconsider a (small) state machine for handling errors (and the traffic lights!) in the application in a more concise way.

## Release V1.0.0

- Initial version of ProfiConfig.
- Supported Devices:
  - ID: 0x0010
- Testing
  - Open command line in `.ProfiConfig.Tests`
  - Run all test with: `dotnet test`
- Deployment
  - Open command line in `./ProfiConfig`
  - Publish to `./ProfiConfig/bin/publish` with:
  - `dotnet publish -o bin\publish -c Release --runtime win-x86 --self-contained true`
- Post-build events copy the necessary files to the publish folder.
- These files include:
  - `gateway/Hs4A10_Tps1UartGateway.hex` - The firmware hex-file for the HS4-A10.
  - `testing/IPPNIO_smart_control.xml` - The configuration file for the testing tool "Profinet Smart Control Express".
- Customize the file `ProfiConfigSettings.json` with valid ranges for MacAddress and SerialNumber.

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

- Allowed manufacturers are:
  - `"Rossmanith (1EA)"`
  - `"Innotech (1UB)"`

## Screenshot

![missing](main_screen.png)
