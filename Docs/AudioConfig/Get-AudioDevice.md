---
document type: cmdlet
external help file: AudioConfig.dll-Help.xml
HelpUri: ''
Locale: da-DK
Module Name: AudioConfig
ms.date: 09-07-2025
PlatyPS schema version: 2024-05-01
title: Get-AudioDevice
---

# Get-AudioDevice

## SYNOPSIS

Gets audio devices.

## SYNTAX

### GetAll (Default)

```
Get-AudioDevice [-DeviceType <DeviceKind>] [-State <DeviceState>] [<CommonParameters>]
```

### GetByID

```
Get-AudioDevice [-ID] <string[]> [<CommonParameters>]
```

### GetByRole

```
Get-AudioDevice -Role <DeviceRole> [-DeviceType <DeviceKind>] [<CommonParameters>]
```

## ALIASES

This cmdlet has the following aliases,
  None

## DESCRIPTION

Gets audio devices. By default every active, disabled and unplugged devices will be returned.
The command can also return devices that are not present if manually specified by ID, or if the State parameter is set to Any or NotPresent.
The available information and actions are limited if the device is not present.

## EXAMPLES

### Example 1
```powershell
PS C:\> Get-AudioDevice -Role Communications -DeviceType Recording
```

This gets the default recording device used for chat applications.

## PARAMETERS

### -DeviceType

Specifies the kind of device that should be returned (Any, Playback, or Recording).
By default any device type is returned.

```yaml
Type: MartinGC94.AudioConfig.API.Enums.DeviceKind
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: GetAll
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
- Name: GetByRole
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -ID

Specifies the exact device ID(s) to be returned.

```yaml
Type: System.String[]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: GetByID
  Position: 0
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Role

Specifies the role of the device to be returned.
Console refers to interactions with the computer such as system notifications or voice commands.
Multimedia refers to media content like music and movies or live music recordings.
Communications refers to communicating with other people in chat/VoIP applications.

Windows currently combines the roles Console and Multimedia so setting a device as a Console device also makes it a Multimedia device and vice versa.
Future versions of Windows may change that however.
More details can be found here: https://learn.microsoft.com/en-us/windows/win32/coreaudio/device-roles

```yaml
Type: MartinGC94.AudioConfig.API.Enums.DeviceRole
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: GetByRole
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -State

Specifies the state of the devices that should be returned.
By default devices in the following states are returned: Active, Disabled, Unplugged.

```yaml
Type: MartinGC94.AudioConfig.API.Enums.DeviceState
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: GetAll
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

## OUTPUTS

### MartinGC94.AudioConfig.API.AudioDevice

None

## NOTES

None

## RELATED LINKS

None

