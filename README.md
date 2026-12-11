![state badge](https://badgen.net/badge/state/BETA/orange?icon=github&scale=2)

# epi-dynfusion
DynFusion provides the ability to dynamically create and interact with a Fusion symbol using PepperDash Essentials. 

# Essentials Simple Device Configuration
```           
{
    "key": "DynFusion01",
    "uid": 1,
    "name": "DynFusion",
    "type": "DynFusion",
    "group": "Fusion",
    "properties": 
    {
        "control": 
        {
            "ipid": "AA",
            "method": "ipidTcp",
            "tcpSshProperties": 
            {
                "address": "127.0.0.2",
                "port": 0
            }
        },
        "CustomAttributes":
        {
            "DigitalAttributes" :
            [
                {
                    "name": "PowerOn", 
                    "RwType": "RW", 
                    "JoinNumber": 51
                }
            ],
            "AnalogAttributes" :
            [
                {
                    "name": "testAttributeUShort", 
                    "joinNumber": 51, 
                    "RwType": "RW"
                }
            ],
            "SerialAttributes" :
            [
                {
                    "name": "testAttributeString", 
                    "joinNumber": 51, 
                    "RwType": "RW"
                }
            ]

        },
        "CustomProperties":
        {
            "DigitalProperties" :
            [
                {
                    "ID": "AdHocEnable", 
                    "joinNumber": 55
                }
            ],
            "AnalogProperties" :
            [
                {
                    "ID": "ForceOrgCheckInDuringRes", 
                    "joinNumber": 55
                }
            ],
            "SerialProperties" :
            [
                {
                    "ID": "BackgroundReserved", 
                    "joinNumber": 55
                }
            ]
        },
    },
```

# Essentials Device Bridge Configuration
```
{
    "key": "DynFusionBridge",
    "group": "api",
    "name": "eisc-Bridge",
    "properties": 
    {
        "control": 
        {
            "ipid": "AB",
            "method": "ipidTcp",
            "tcpSshProperties": 
            {
                "address": "127.0.0.2",
                "port": 0
            }
        },
        "devices": 
        [
            {
                "deviceKey": "DynFusion01",
                "joinStart": 1
            },
        ]
    },
    "type": "eiscApiAdvanced",
    "uid": 4
    },
}
``` 
### Digitals

| Input               | I/O     | Output                |
|---------------------|---------|-----------------------|
|                     | 1       | SymbolOnlineFB        |
|                     | 2       |                       |
| SystemPowerOn       | 3       | SystemPowerIsOn       |
| SystemPowerOff      | 4       | Input 1 Fb [HDMI 1]   |
| DisplayPowerOn      | 5       | DisplayPowerIsOn      |
| DispalyPowerOff     | 6       |                       |
| RESERVED            | 7-21    | RESERVED              |
| MsgBraodcastEnabled | 22      |                       |
| RESERVED            | 23-29   | RESERVED              |
|                     | 30      | AuthenticateSucceeded |
|                     | 31      | AuthenticateFailed    |
| RESERVED            | 32 - 49 | RESERVED              |

### Analogs 
| Input        | I/O | Output           |
|--------------|-----|------------------|
| DispalyUsage | 2   |                  |
|              | 22  | BraodcastMsgType |

### Serials


<!-- START Minimum Essentials Framework Versions -->
### Minimum Essentials Framework Versions

- 3.0.0
- 3.0.0
<!-- END Minimum Essentials Framework Versions -->
<!-- START Config Example -->
### Config Example

```json
{
    "key": "GeneratedKey",
    "uid": 1,
    "name": "GeneratedName",
    "type": "DynFusionSchedule",
    "group": "Group",
    "properties": {
        "formatData": true,
        "systemUptime": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "firmwareVersion": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "firmwareDate": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "hostname": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "serialNumber": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "model": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "ipAddressMain": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "ipAddressControlSubnet": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "defaultRouter": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "domain": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "dnsServers": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "macAddressMain": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "macAddressControlSubnet": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "subnetMaskMain": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "subnetMaskControlSubnet": {
            "name": "SampleString",
            "joinNumber": "SampleValue"
        },
        "programInfo": {
            "SampleString": {
                "name": {
                    "name": "SampleString",
                    "joinNumber": "SampleValue"
                },
                "crestronDb": {
                    "name": "SampleString",
                    "joinNumber": "SampleValue"
                },
                "environment": {
                    "name": "SampleString",
                    "joinNumber": "SampleValue"
                },
                "compileDate": {
                    "name": "SampleString",
                    "joinNumber": "SampleValue"
                },
                "programmer": {
                    "name": "SampleString",
                    "joinNumber": "SampleValue"
                },
                "uptime": {
                    "name": "SampleString",
                    "joinNumber": "SampleValue"
                }
            }
        }
    }
}
```
<!-- END Config Example -->
<!-- START Supported Types -->
### Supported Types

- DynFusionSchedule
- DynFusion
<!-- END Supported Types -->
<!-- START Join Maps -->
### Join Maps

#### Digitals

| Join | Type (RW) | Description |
| --- | --- | --- |
| 1 | R | Fusion static asset power on |
| 2 | R | Fusion static asset power off |
| 3 | R | Fusion static asset connected |
| 3 | R | GetSchedule |
| 1 | R | EndCurrentMeeting |
| 2 | R | CheckMeetings |
| 3 | R | ScheduleBusy |
| 4 | R | GetRoomInfo |
| 5 | R | GetRoomList |
| 2 | R | PushNotificationRegistered |
| 1 | R | MeetingInProgress |
| 11 | R | ExtendMeeting15Minutes |
| 12 | R | ExtendMeeting30Minutes |
| 13 | R | ExtendMeeting45Minutes |
| 14 | R | ExtendMeeting60Minutes |
| 15 | R | ExtendMeeting90Minutes |
| 21 | R | ReserveMeeting15Minutes |
| 22 | R | ReserveMeeting30Minutes |
| 23 | R | ReserveMeeting45Minutes |
| 24 | R | ReserveMeeting60Minutes |
| 25 | R | ReserveMeeting90Minutes |
| 35 | R | NextMeetingIsToday |
| 1 | R | Fusion Online |
| 3 | R | SystemPowerOn |
| 4 | R | SystemPowerOff |
| 5 | R | DisplayPowerOn |
| 6 | R | DisplayPowerOoff |
| 21 | R | MsgBroadcastEnabled |
| 30 | R | AuthenticationSucceeded |
| 31 | R | AuthenticationFailed |

#### Analogs

| Join | Type (RW) | Description |
| --- | --- | --- |
| 2 | R | DisplayUsage |
| 22 | R | BoradcasetMsgType |

#### Serials

| Join | Type (RW) | Description |
| --- | --- | --- |
| 1 | R | Fusion static asset usage |
| 2 | R | Fusion static asset error |
| 2 | R | RoomID |
| 3 | R | RoomLocation |
| 21 | R | CurrentMeetingOrganizer |
| 22 | R | CurrentMeetingSubject |
| 23 | R | CurrentMeetingMeetingID |
| 24 | R | CurrentMeetingStartTime |
| 25 | R | CurrentMeetingStartDate |
| 26 | R | CurrentMeetingEndTime |
| 27 | R | CurrentMeetingEndDate |
| 28 | R | CurrentMeetingDuration |
| 29 | R | CurrentMeetingRemainingTime |
| 31 | R | NextMeetingOrganizer |
| 32 | R | NextMeetingSubject |
| 33 | R | NextMeetingMeetingID |
| 34 | R | NextMeetingStartTime |
| 35 | R | NextMeetingStartDate |
| 36 | R | NextMeetingEndTime |
| 37 | R | NextMeetingEndDate |
| 38 | R | NextMeetingDuration |
| 39 | R | NextMeetingRemainingTime |
| 41 | R | ThirdMeetingOrganizer |
| 42 | R | ThirdMeetingSubject |
| 43 | R | ThirdMeetingMeetingID |
| 44 | R | ThirdMeetingStartTime |
| 45 | R | ThirdMeetingStartDate |
| 46 | R | ThirdMeetingEndTime |
| 47 | R | ThirdMeetingEndDate |
| 48 | R | ThirdMeetingDuration |
| 49 | R | ThirdMeetingRemainingTime |
| 51 | R | FourthMeetingOrganizer |
| 52 | R | FourthMeetingSubject |
| 53 | R | FourthMeetingMeetingID |
| 54 | R | FourthMeetingStartTime |
| 55 | R | FourthMeetingStartDate |
| 56 | R | FourthMeetingEndTime |
| 57 | R | FourthMeetingEndDate |
| 58 | R | FourthMeetingDuration |
| 59 | R | FourthMeetingRemainingTime |
| 61 | R | FifthMeetingOrganizer |
| 62 | R | FifthMeetingSubject |
| 63 | R | FifthMeetingMeetingID |
| 64 | R | FifthMeetingStartTime |
| 65 | R | FifthMeetingStartDate |
| 66 | R | FifthMeetingEndTime |
| 67 | R | FifthMeetingEndDate |
| 68 | R | FifthMeetingDuration |
| 69 | R | FifthMeetingRemainingTime |
| 71 | R | SixthMeetingOrganizer |
| 72 | R | SixthMeetingSubject |
| 73 | R | SixthMeetingMeetingID |
| 74 | R | SixthMeetingStartTime |
| 75 | R | SixthMeetingStartDate |
| 76 | R | SixthMeetingEndTime |
| 77 | R | SixthMeetingEndDate |
| 78 | R | SixthMeetingDuration |
| 79 | R | SixthMeetingRemainingTime |
| 1 | R | Device Name |
| 1 | R | HelpMsg |
| 2 | R | ErrorMsg |
| 3 | R | LogText |
| 5 | R | DeviceUsage |
| 6 | R | TextMessage |
| 22 | R | BroadcastMsg |
| 23 | R | FreeBusyStatus |
| 31 | R | GroupMembership |
| 32 | R | SchedulingQuery |
| 33 | R | SchedulingCreate |
| 34 | R | SchedulingRemove |
| 21 | R | TimeClockQuery |
| 35 | R | ActionQuery |
| 14 | R | RoomConfigJoin |
<!-- END Join Maps -->
<!-- START Interfaces Implemented -->
### Interfaces Implemented

- IKeyed
- IDisposable
<!-- END Interfaces Implemented -->
<!-- START Base Classes -->
### Base Classes

- EssentialsDevice
- DynFusionAttributeBase
- JoinMapBaseAdvanced
- EssentialsBridgeableDevice
- EventArgs
<!-- END Base Classes -->
<!-- START Public Methods -->
### Public Methods

- public void Config_Property_Has_JsonPropertyAttribute(string className, string jsonName)
- public void Config_Has_Parameterless_Constructor(string className)
- public void Device_Exposes_The_New_Features()
- public void Timeout_Precedence_Matches_DynFusion(int device, int section, int expected)
- public void Input_Join_Is_InputJoin_Else_JoinNumber(uint inputJoin, uint joinNumber, uint expected)
- public void Output_Join_Defaults_To_Input_Join(uint outputJoin, uint inputJoin, uint expected)
- public void First_Expiry_Warns_Second_Errors(DeviceMonitorStatus current, DeviceMonitorStatus expected)
- public void Status_Values_Match_DynFusion_For_SIMPL()
- public void Room_Ok_When_No_Room_Health_Device_Is_In_Error()
- public void Room_Error_Lists_Room_Health_Devices_In_Error_In_Order()
- public void Room_Ok_With_No_Devices()
- public void Existing_Config_Key_Is_Unchanged(string className, string jsonName)
- public void Fixed_Join_Is_Unchanged(string name, int join, string type, string capability)
- public void New_Config_Sections_Are_Optional()
- public void Assembly_Loads_Successfully()
- public void Assembly_Name_Matches_Expected()
- public void Factory_Count_Matches_Expected()
- public void Factory_Exists_ByName(string factoryName)
- public void All_Factories_Have_Parameterless_Constructor()
- public void All_Factory_Sources_Set_MinimumEssentialsFrameworkVersion()
- public void Factory_Source_Contains_TypeName(string factoryName, string typeName)
- public void No_Duplicate_TypeNames_Across_Factory_Sources()
- public void Digital_Default_Parses(string value, bool expected)
- public void Digital_Default_Absent_Or_Invalid_Sends_Nothing(string? value)
- public void Analog_Default_Parses(string value, uint expected)
- public void Analog_Default_Absent_Or_Invalid_Sends_Nothing(string? value)
- public void Parses_Simpl_Program()
- public void Parses_SimplSharp_Program_Like_DynFusion()
- public void Empty_Slot_Returns_Null(string progComments)
- public void Missing_Fields_Become_Empty_Not_Exceptions()
- public void ParseBetween_Matches_DynFusion_And_Never_Throws(string data, string start, string end, string expected)
- public void ProgramKey_Format(int slot, string field, string expected)
- public void Processor_Fields_Are_Not_Program_Keys(string? key)
- public void SendFreeBusyStatusAvailableUntil(DateTime AvailableUntilTime)
- public void SendFreeBusyStatusAvailable()
- public void SendFreeBusyStatusNotAvailable()
- public void GetRoomList()
- public void GetAvailableRooms()
- public void StartDevice()
- public void StopDevice()
- public void CallAction(bool value)
- public void CallAction(uint value)
- public void CallAction(string value)
- public void CreateDevice(uint deviceNumber, string type, string name)
- public void CreateDisplay(uint deviceNumber, string name)
- public void CreateSource(uint sourceNumber, string name, string type)
- public void StartStopDevice(ushort device, bool action)
- public void changeSource(ushort disp, ushort source)
- public void StartDevice(string key)
- public void StopDevice(string key)
- public void NameDevice(ushort deviceNumber, string name)
- public void sendChange(string message)
- public void GetRoomConfig()
- public void Start()
- public void DeviceOnline(uint inputJoin, bool online)
- public void DeviceHeartbeat(uint inputJoin)
- public void ReportOffline()
- public void ReportOnline()
- public void Start()
- public void Dispose()
- public void SetValue(string value)
- public void SetupAsset(FusionStaticAssetConfig config)
- public void StartSchedPushTimer()
- public void ResetSchedulePushTimer()
- public void StopSchedPushTimer()
- public void GetRoomSchedule()
- public void GetRoomScheduleTimeOut(object unused)
<!-- END Public Methods -->
<!-- START Bool Feedbacks -->
### Bool Feedbacks

- BoolValueFeedback
- FusionOnlineFeedback
- OkFeedback
<!-- END Bool Feedbacks -->
<!-- START Int Feedbacks -->
### Int Feedbacks

- UShortValueFeedback
- StatusFeedback
<!-- END Int Feedbacks -->
<!-- START String Feedbacks -->
### String Feedbacks

- StringValueFeedback
- NameFeedback
- FusionFeedback
- SimplFeedback
<!-- END String Feedbacks -->
