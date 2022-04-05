# 79-0024-0113 ProfiConfig

## General Information
- Configuration tool for VTHL PROFINET modules.
- HL_EL: `\\euro1\rut\Turbo\VTHL\R&D\010_TECH\030_AUT\010_Product\000_HL\0024\0113`
- Visual Studio
- C#
- .NET5

## Release V1.2.0

- This version bundles the config file for the tool "Profinet Smart Control Express" which is used for testing the modules after successful configuration.
- File can be foundin `testing/IPPNIO_smart_control.xml`.

## Release V1.1.0

- ProfiConfig only works in conjunction with a HS4-A10 running a special gateway firmware.
- This version includes the necessary hex-file `gateway/Hs4A10_Tps1UartGateway.hex` of the gateway firmware for HS4-A10.

## Release V1.0.0

- Initial version of ProfiConfig.
- Supported Devices:
  - ID: 0x0010
- Build with publish to folder. Post-build events copy the necessary files to the publish folder.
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
