---
document type: cmdlet
external help file: AudioConfig.dll-Help.xml
HelpUri: ''
Locale: da-DK
Module Name: AudioConfig
ms.date: 09-07-2025
PlatyPS schema version: 2024-05-01
title: Get-AudioSession
---

# Get-AudioSession

## SYNOPSIS

Gets audio sessions from the specified AudioDevices.

## SYNTAX

### __AllParameterSets

```
Get-AudioSession [-Device] <AudioDevice[]> [<CommonParameters>]
```

## ALIASES

This cmdlet has the following aliases,
  None

## DESCRIPTION

Gets audio sessions from the specified AudioDevices.

## EXAMPLES

### Example 1
```powershell
PS C:\> Get-AudioSession -Device '{0.0.0.00000000}.{3dec2c4f-ea08-470d-861e-ac8c17e1c571}'
```

This gets the audio sessions present on the device with the specified ID.

## PARAMETERS

### -Device

The devices to get the audio sessions from.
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

### MartinGC94.AudioConfig.API.AudioSession

None

## NOTES

None

## RELATED LINKS

None

