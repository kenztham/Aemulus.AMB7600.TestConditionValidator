using System;
using System.Collections.Generic;
using System.Text;

namespace Aemulus.AMB7600.TestConditionValidator
{
	public static class MethodNameRegistry
	{
		// DC Methods
		public static readonly List<string> DCCaseControlMethods = new List<string>
		{
			"DCCase_DriveVoltage",
			"DCCase_DriveCurrent",
			"DCCase_ClampVoltage",
			"DCCase_ClampCurrent",
			"DCCase_SetNPLC",
			"DCCase_SetPinOnOff",
			"DCCase_AMConfigureTriggerEdgeLevel",
			"DCCase_ConfigureTriggerEdgeLevelExtra",
			"DCCase_ConfigureTriggerEdgeLevel",
			"DCCase_DriveSoftwareTrigger",
			"DCCase_WaitSecond",
			"DCCase_AMConfigureInputTriggerSelect",
			"DCCase_AMConfigureSMUOutputTriggerPulseWidth",
			"DCCase_AMConfigureSMUOutputTriggerDuringSource",
			"DCCase_AMConfigureSMUOutputTriggerMode",
			"DCCase_AMConfigureOutputTriggerSelect"
		};

		public static readonly List<string> DCCaseTestMethods = new List<string>
		{
			"DCCase_OS",
			"DCCase_MeasureCurrent",
			"DCTest_MeasureVoltage",
			"DCCase_AMMeasureBurstCurrent",
			"DCCase_AMMeasureBurstVoltage",
			"DCCase_DifferentialResult"
		};

		// DM Methods
		public static readonly List<string> DMCaseControlMethods = new List<string>
		{
			"DMCase_DMConfigurePinToVector",
			"DMCase_DMConfigurePinToPMU",
			"DMCase_DMConfigurePinToDIO",
			"DMCase_DMLoadVectorFile",
			"DMCase_WriteVector",
			"DMCase_DMDioModeDrivePin",
			"DMCase_DMDriveSoftwareTrigger",
			"DMCase_DMMapTriggerIntToTriggerOut",
			"DMCase_DMConfigureTriggerEdgeLevel",
			"DMCase_DMConfigureInputTriggerSelect",
			"DMCase_DMConfigureOutputTriggerSelect",
			"DMCase_DMConfigureReadPin_TriggerOutput",
			"DMCase_DMCastDPinLevel",
			"DMCase_DMCastTimingSetPeriod",
			"DMCase_DMCastPEAttribute"
		};

		public static readonly List<string> DMCaseTestMethods = new List<string>
		{
			"DMCase_MIPIReadVector"
		};

		// IOM Methods
		public static readonly List<string> IOMCaseControlMethods = new List<string>
		{
			"IOMCase_DIODrivePin",
			"IOMCase_DIODrivePort",
			"IOMCase_DIOSetModuleVIO",
			"IOMCase_DIOSetPortDirection"
		};

		// CM Methods
		public static readonly List<string> CMCaseControlMethods = new List<string>
		{
			"CMCase_CMDrivePin",
			"CMCase_CMDrivePort",
			"CMCase_CMConfigurePXES2780_TriggerBus",
			"CMCase_CMSetPortDirection"
		};

		// RF Methods
		public static readonly List<string> RFCaseControlMethods = new List<string>
		{
			"RFCase_SourcePower",
			"RFCase_SourcePowerFast",
			"RFCase_SourcePowerLow",
			"RFCase_IsolateChannel",
			"RFCase_StartModulation",
			"RFCase_StopModulation",
			"RFCase_SetSourceTriggerRouting",
			"RFCase_SetSourceTriggerIn",
			"RFCase_SetSourceTriggerOut",
			"RFCase_SetMeasureTriggerRouting",
			"RFCase_SetMeasureTriggerIn",
			"RFCase_RunSourceAlignment", "RFCase_LoadModulation",
			"RFCase_WlanInit",
			"RFCase_EvmMeasurementSetup",
			"RFCase_SemMeasurementSetup",
			"RFCase_MeasureSetup",
			"RFCase_MeasureSetupIQ",
			"RFCase_TriggerSigenStartModulation",
			"RFCase_WolferInit",
			"RFCase_WolferSelectPath",
			"RFCase_WolferSourcePower"
		};

		public static readonly List<string> RFCaseTestMethods = new List<string>
		{
			"RFCase_MeasureChannel",
			"RFCase_MeasureChannelFast",
			"RFCase_MeasureChannelIQ",
			"RFCase_MeasureIIP3",
			"RFCase_MeasureBurstPower",
			"RFCase_MeasureSwitchingTime",
			"RFCase_MeasureSParam",
			"RFCase_MeasureSParamIQ",
			"RFCase_P1dB_DirectSearch",
			"RFCase_P1dB_BinarySearch",
			"RFCase_PowerServo",
			"RFCase_PowerServo_BinarySearch",
			"RFCase_PowerServo_LinearSearch",
			"RFCase_ReadEvm",
			"RFCase_ReadEvmAsync",
			"RFCase_ReadSem",
			"RFCase_ReadSemAsyn",
			"RFCase_WlanPowerServo",
			"RFCase_WlanResidualEVM",
			"RFCase_WoferMeasureChannel"
		};

		/// <summary>
		/// Returns a combined list of all valid method names across all modules.
		/// </summary>
		public static List<string> GetAllValidMethods()
		{
			List<string> allMethods = new List<string>();
			allMethods.AddRange(DCCaseControlMethods);
			allMethods.AddRange(DCCaseTestMethods);
			allMethods.AddRange(DMCaseControlMethods);
			allMethods.AddRange(DMCaseTestMethods);
			allMethods.AddRange(IOMCaseControlMethods);
			allMethods.AddRange(CMCaseControlMethods);
			allMethods.AddRange(RFCaseControlMethods);
			allMethods.AddRange(RFCaseTestMethods);
			return allMethods;
		}
	}
}

/*
 * [2026-08-25][Zhi Kean, v1.0.0.0]
 * Initial release for RF test library REV2P0, mirrored from 5600 Validator v1.0.3.1
 * 
 */
