---
document type: cmdlet
external help file: AudioConfig.dll-Help.xml
HelpUri: ''
Locale: da-DK
Module Name: AudioConfig
ms.date: 09-07-2025
PlatyPS schema version: 2024-05-01
title: Set-AudioDevice
---

# Set-AudioDevice

## SYNOPSIS

Modifies the provided audio devices with the specified settings.

## SYNTAX

### __AllParameterSets

```
Set-AudioDevice [-Device] <AudioDevice[]> [-VolumeLevel <float>]
 [-ChannelVolumeLevel <Dictionary`2[uint,float]>] [-Role <DeviceRole[]>] [-Muted] [-Disabled]
 [-Name <string>] [<CommonParameters>]
```

## ALIASES

This cmdlet has the following aliases,
  None

## DESCRIPTION

This command can be used to set various audio device settings such as the volume level, and whether or not the device is muted or disabled.

## EXAMPLES

### Example 1
```powershell
PS C:\> Set-AudioDevice '{0.0.0.00000000}.{3dec2c4f-ea08-470d-861e-ac8c17e1c571}' -ChannelVolumeLevel @{2 = 25; 3 = 30}
```

This sets the channel volume levels for channel 2 and 3 (Center and Subwoofer) to 25 and 30 respectively.

### Example 2
```powershell
PS C:\> Get-AudioDevice | where FormFactor -NotIn Speakers,Microphone | Set-AudioDevice -Disabled
```

This disables every device that isn't a plain speaker/microphone.

### Example 3
```powershell
PS C:\> Get-AudioDevice -DeviceType Recording -Role Communications | Set-AudioDevice -VolumeLevel 80
```

This finds the default recording device used for communications and sets the volume/gain to 80%.

## PARAMETERS

### -ChannelVolumeLevel

This parameter lets users adjust the volume level on a per channel basis.
Each key in the dictionary represents a channel ID from 0 to the maximum number of channels on the device.
The value for each key represents the volume level from 0-100 for that channel.

```yaml
Type: System.Collections.Generic.Dictionary`2[System.UInt32,System.Single]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Device

The devices to change settings for.
This parameter has an argument transformer that transforms device ID strings into the required objects so a device can be provided without the use of `Get-AudioDevice`.

```yaml
Type: MartinGC94.AudioConfig.API.AudioDevice[]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: true
  ValueFromPipeline: true
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Disabled

Specifies that the devices should be disabled.
Can also be used to enable devices like so: `-Disabled:$false`.

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Muted

Specifies that the devices should be muted.
Can also be used to unmute devices like so: `-Muted:$false`.

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Name

Specifies a new name to be set on the devices.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Role

Specifies the roles to be set on the device.
Console refers to interactions with the computer such as system notifications or voice commands.
Multimedia refers to media content like music and movies or live music recordings.
Communications refers to communicating with other people in chat/VoIP applications.

Windows currently combines the roles Console and Multimedia so setting a device as a Console device also makes it a Multimedia device and vice versa.
Future versions of Windows may change that however.
More details can be found here: https://learn.microsoft.com/en-us/windows/win32/coreaudio/device-roles

```yaml
Type: MartinGC94.AudioConfig.API.Enums.DeviceRole[]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -VolumeLevel

Specifies the master volume level of the device.

```yaml
Type: System.Single
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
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

### MartinGC94.AudioConfig.API.AudioDevice

None

### MartinGC94.AudioConfig.API.AudioDevice[]

None

## OUTPUTS

### System.Object

None

## NOTES

None

## RELATED LINKS

None

