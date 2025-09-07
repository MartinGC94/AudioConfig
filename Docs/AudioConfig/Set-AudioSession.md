---
document type: cmdlet
external help file: AudioConfig.dll-Help.xml
HelpUri: ''
Locale: da-DK
Module Name: AudioConfig
ms.date: 09-07-2025
PlatyPS schema version: 2024-05-01
title: Set-AudioSession
---

# Set-AudioSession

## SYNOPSIS

Modifies the provided audio sessions with the specified settings.

## SYNTAX

### __AllParameterSets

```
Set-AudioSession [-Session] <AudioSession[]> [-DisplayName <string>] [-VolumeLevel <float>] [-Muted]
 [-InputDeviceId <string>] [-OutputDeviceId <string>] [<CommonParameters>]
```

## ALIASES

This cmdlet has the following aliases,
  None

## DESCRIPTION

This command can be used to set various audio session settings such as the volume level and the input/output device that should be used.

## EXAMPLES

### Example 1
```powershell
PS C:\> Get-AudioSession '{0.0.0.00000000}.{3dec2c4f-ea08-470d-861e-ac8c17e1c571}' | where DisplayName -Like *Firefox | Set-AudioSession -VolumeLevel 50
```

This finds the Firefox session on a specified device and sets the volume to 50%.

### Example 2
```powershell
PS C:\> Get-AudioSession '{0.0.0.00000000}.{3dec2c4f-ea08-470d-861e-ac8c17e1c571}' |
  where DisplayName -Like *Firefox |
  Set-AudioSession -OutputDeviceId '{0.0.0.00000000}.{afb59535-2478-41c0-9e27-6a66d0fbd49a}'
```

This finds the Firefox session on a specified device and changes the output device.

## PARAMETERS

### -DisplayName

Specifies a new displayname for the audio session.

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

### -InputDeviceId

Specifies the device ID where the session should get input from.
To reset the value, provide the value "Default".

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

### -Muted

Specifies that the session should be muted.
Can also be used to unmute sessions like so: `-Muted:$false`.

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

### -OutputDeviceId

Specifies the device ID where the session should send its output.
To reset the value, provide the value "Default".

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

### -Session

The session that should be modified.

```yaml
Type: MartinGC94.AudioConfig.API.AudioSession[]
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

### -VolumeLevel

Specifies the volume level for the session.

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

### MartinGC94.AudioConfig.API.AudioSession

None

### MartinGC94.AudioConfig.API.AudioSession[]

None

## OUTPUTS

### System.Object

None

## NOTES

None

## RELATED LINKS

None

