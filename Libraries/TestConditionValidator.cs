using Aemulus.Hardware;
using Aemulus.Tech.Flow;
using Aemulus.Tech.Flow.FlowValidator;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Xml;

namespace Aemulus.AMB7600.TestConditionValidator
{
	public class TestConditionValidator : IFlowValidator, IBinSorterRulesValidator
	{
		private static string __laststateflowname = string.Empty;

		public TestConditionValidator()
		{
			// Constructor: You can initialize any global paths or cleanups here if needed.
		}

		public bool Enabled
		{
			get { return true; }
		}

		public bool IsEnabled
		{
			get { return true; }
		}

		public bool Validate(FVCondition conditionObj)
		{
			try
			{
				// Basic DisplayName vs DisplayID checks
				if (conditionObj.CurrentFlowItem != null)
				{
					AFlowItem _currentFlowItem = conditionObj.CurrentFlowItem;

					if (__laststateflowname != _currentFlowItem.Name)
					{
						if (_currentFlowItem is ControlItem)
						{
							if (_currentFlowItem.DisplayName != _currentFlowItem.DisplayID || _currentFlowItem.DisplayName != _currentFlowItem.Name)
							{
								MessageBox.Show(string.Format("Alert:\n\nThe Control Item display name assigned {0} is invalid.", _currentFlowItem.DisplayName), "Display Id Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
							}
						}
						else if (_currentFlowItem is TestItem)
						{
							if (_currentFlowItem.DisplayName != _currentFlowItem.DisplayID || _currentFlowItem.DisplayName != _currentFlowItem.Name)
							{
								MessageBox.Show(string.Format("Alert:\n\nThe Test Item display name assigned {0} is invalid.", _currentFlowItem.DisplayName), "Display Id Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
							}
						}
					}
					__laststateflowname = _currentFlowItem.Name;
				}

				if (string.IsNullOrEmpty(conditionObj.FlowName))
				{
					throw new FileNotFoundException("FlowName cannot be null or empty.");
				}

				// Core Validation Logic
				string methodName = null;
				string warningMsg = null;

				string flowItemName = conditionObj.CurrentFlowItem.Name;
				string parentName = conditionObj.ParentName;
				List<string> presentConditions = new List<string>();

				// Dynamically fetch the MethodName and conition list based on the exact techFlow Hierarchy
				if (conditionObj.ParentType == typeof(ControlItem))
				{
					if (FT_TestConditionManager.ControlItemConditionExists(flowItemName, "MethodName"))
					{
						methodName = FT_TestConditionManager.ControlItemConditionCast(flowItemName, "MethodName");
						presentConditions = FT_TestConditionManager.ControlItemConditionList(flowItemName);
					}
				}
				else if (conditionObj.ParentType == typeof(TestParameter))
				{
					if (FT_TestConditionManager.TestParameterConditionExists(flowItemName, parentName, "MethodName"))
					{
						methodName = FT_TestConditionManager.TestParameterConditionCast(flowItemName, parentName, "MethodName");
						presentConditions = FT_TestConditionManager.TestParameterConditionList(flowItemName, parentName);
					}
				}
				else if (conditionObj.ParentType == typeof(ControlStep) || conditionObj.ParentType == typeof(TestStep))
				{
					if (FT_TestConditionManager.FlowStepConditionExists(flowItemName, parentName, "MethodName"))
					{
						methodName = FT_TestConditionManager.FlowStepConditionCast(flowItemName, parentName, "MethodName");
						presentConditions = FT_TestConditionManager.FlowStepConditionList(flowItemName, parentName);
					}
				}

				if (conditionObj.ParentType == typeof(TestItem) || conditionObj.ParentType == typeof(TestParameter) || conditionObj.ParentType == typeof(ControlItem) ||
					conditionObj.ParentType == typeof(TestStep) || conditionObj.ParentType == typeof(ControlStep))
				{
					string condName = conditionObj.Name;

					#region MethodName
					if (condName.StartsWith("MethodName"))
					{
						string val = conditionObj.Value.ToString();

						bool isValidMethod = MethodNameRegistry.GetAllValidMethods().Contains(val);

						if (!isValidMethod)
						{
							warningMsg = string.Format("\n[INVALID_METHOD]\nThe specified MethodName '{0}' is not recognized in the AMB7600 library.\n", val);

							conditionObj.ValidationResult.IsValidatedSuccess = false;
							conditionObj.ValidationResult.ResultsMessage = warningMsg;
							return false;
						}

						// --- COMPULSORY & EXTRA CONDITION VALIDATION ---
						// 2. Define expected conditions for methods (Base names without suffixes like _1 or _a)
						List<string> requiredBase = new List<string>();
						List<string> optionalBase = new List<string> { "MethodName" }; // MethodName is naturally always allowed
						
						// Map requirements based on the selected method
						switch (val)
						{
							#region DCCase Methods
							#region Control Method
							case "DCCase_DriveVoltage":
								requiredBase.AddRange(new string[] { "PinAlias", "Force" });
								break;

							case "DCCase_DriveCurrent":
								requiredBase.AddRange(new string[] { "PinAlias", "Force" });
								break;

							case "DCCase_ClampVoltage":
								requiredBase.AddRange(new string[] { "PinAlias", "Clamp" });
								break;

							case "DCCase_ClampCurrent":
								requiredBase.AddRange(new string[] { "PinAlias", "Clamp" });
								break;

							case "DCCase_SetNPLC":
								requiredBase.AddRange(new string[] { "PinAlias", "NPLC" });
								break;

							case "DCCase_SetPinOnOff":
								requiredBase.AddRange(new string[] { "PinAlias", "PinOn" });
								break;

							case "DCCase_AMConfigureTriggerEdgeLevel":
								requiredBase.AddRange(new string[] { "ModuleAlias", "TrigSource", "TrigMode" });
								break;

							case "DCCase_ConfigureTriggerEdgeLevelExtra":
								requiredBase.AddRange(new string[] { "ModuleAlias", "TrigSource", "TrigMode", "IgnoreTrigCount" });
								break;

							case "DCCase_ConfigureTriggerEdgeLevel":
								requiredBase.AddRange(new string[] { "ModuleAlias", "InputTerminal", "OutputTerminal" });
								break;

							case "DCCase_DriveSoftwareTrigger":
								requiredBase.AddRange(new string[] { "ModuleAlias", "Select", "PulseWidth" });
								break;

							case "DCCase_WaitSecond":
								requiredBase.AddRange(new string[] { "Delay" });
								break;

							case "DCCase_AMConfigureInputTriggerSelect":
								requiredBase.AddRange(new string[] { "PinAlias", "TrigSource", "MeasureDelayAfterTrig" });
								break;

							case "DCCase_AMConfigureSMUOutputTriggerPulseWidth":
								requiredBase.AddRange(new string[] { "PinAlias", "PulseWidth" });
								break;

							case "DCCase_AMConfigureSMUOutputTriggerDuringSource":
								requiredBase.AddRange(new string[] { "PinAlias", "Level", "Range", "Mode", "EdgeSetting" });
								break;

							case "DCCase_AMConfigureSMUOutputTriggerMode":
								requiredBase.AddRange(new string[] { "PinAlias", "TriggerMode" });
								break;

							case "DCCase_AMConfigureOutputTriggerSelect":
								requiredBase.AddRange(new string[] { "PinAlias", "TriggerOutput", "TriggerDelay" });
								break;
						#endregion

							#region TestMethod
							case "DCCase_OS":
								requiredBase.AddRange(new string[] { "PinMeasure", "DriveCurrent", "ClampVoltage", "Delay" });
								break;

							case "DCCase_MeasureCurrent":
								requiredBase.AddRange(new string[] { "PinMeasure", "WaitSecond" });
								break;

							case "DCTest_MeasureVoltage":
								requiredBase.AddRange(new string[] { "PinMeasure", "WaitSecond" });
								break;

							case "DCCase_AMMeasureBurstCurrent":
								requiredBase.AddRange(new string[] { "PinMeasure", "Duration", "PeakPercentage" });
								break;

							case "DCCase_AMMeasureBurstVoltage":
								requiredBase.AddRange(new string[] { "PinAlias", "Duration", "PeakPercentage" });
								break;

							case "DCCase_DifferentialResult":
								requiredBase.AddRange(new string[] { "ResultKey", "Expression" });
								break;
							#endregion
							#endregion

							#region DMCase Methods
							case "DMCase_DMConfigurePinToVector":
								requiredBase.AddRange(new string[] { "PinAlias", "DPinLevelSet", "PEAttSet" });
								break;

							case "DMCase_DMConfigurePinToPMU":
								requiredBase.AddRange(new string[] { "PinAlias", "MeasureMode", "SenseMode", "Compliance", "DriveValue", "Nplc" });
								break;

							case "DMCase_DMConfigurePinToDIO":
								requiredBase.AddRange(new string[] { "PinAlias", "DPinLevelSet", "PinDirection" });
								break;

							case "DMCase_DMLoadVectorFile":
								requiredBase.AddRange(new string[] { "ModuleAlias" });
								break;

							case "DMCase_WriteVector":
								requiredBase.AddRange(new string[] { "ModuleAlias", "VectorFileName" });
								break;

							case "DMCase_DMDioModeDrivePin":
								requiredBase.AddRange(new string[] { "PinAlias", "Logic" });
								break;

							case "DMCase_DMDriveSoftwareTrigger":
								requiredBase.AddRange(new string[] { "ModuleAlias", "Select", "PulseWidth" });
								break;

							case "DMCase_DMMapTriggerIntToTriggerOut":
								requiredBase.AddRange(new string[] { "ModuleAlias", "InputTerminal", "OutputTerminal" });
								break;

							case "DMCase_DMConfigureTriggerEdgeLevel":
								requiredBase.AddRange(new string[] { "ModuleAlias", "TriggerEnum", "Option", "IgnoreTriggerCount" });
								break;

							case "DMCase_DMConfigureInputTriggerSelect":
								requiredBase.AddRange(new string[] { "ModuleAlias", "TriggerInput", "TriggerDelay" });
								break;

							case "DMCase_DMConfigureOutputTriggerSelect":
								requiredBase.AddRange(new string[] { "ModuleAlias", "TriggerOutput0", "TriggerOutput1" });
								break;

							case "DMCase_DMConfigureReadPin_TriggerOutput":
								requiredBase.AddRange(new string[] { "PinAlias", "PinStatusSelect" });
								break;

							case "DMCase_DMCastDPinLevel":
								requiredBase.AddRange(new string[] { "PinAlias", "VIH", "VIL", "VOH", "VOL", "IOH", "IOL", "VCH", "VCL", "VTERM" });
								break;

							case "DMCase_DMCastTimingSetPeriod":
								requiredBase.AddRange(new string[] { "TimingSetPeriod" });
								break;

							case "DMCase_DMCastPEAttribute":
								requiredBase.AddRange(new string[] { "InputTermEnable", "HVEnable", "ActiveLoadEnable", "DifferentialComparatorEnable" });
								break;

							case "DMCase_MIPIReadVector":
								requiredBase.AddRange(new string[] { "ModuleAlias", "VectorFileName", "DataPinAlias", "ChannelInputDelay" });
								optionalBase.AddRange(new string[] { "SweepOperation", "StartChannelInputDelay", "StopChannelInputDelay", "IncrementChannelInputDelay" });
								break;
							#endregion

							#region IOMCase Methods
							case "IOMCase_DIODrivePin":
								requiredBase.AddRange(new string[] { "PinAlias", "PinLogic" });
								break;

							case "IOMCase_DIODrivePort":
								requiredBase.AddRange(new string[] { "PortAlias", "PortLogic" });
								break;

							case "IOMCase_DIOSetModuleVIO":
								requiredBase.AddRange(new string[] { "ModuleAlias", "ModuleVioMode" });
								break;

							case "IOMCase_DIOSetPortDirection":
								requiredBase.AddRange(new string[] { "PortAlias", "PortDirection" });
								break;
							#endregion

							#region CMCase Methods
							case "CMCase_CMDrivePin":
								requiredBase.AddRange(new string[] { "ModuleAlias", "Pin", "PinLogic" });
								break;

							case "CMCase_CMDrivePort":
								requiredBase.AddRange(new string[] { "ModuleAlias", "PortLogic" });
								break;

							case "CMCase_CMConfigurePXES2780_TriggerBus":
								requiredBase.AddRange(new string[] { "ModuleAlias", "TriggerBus", "TriggerEnable", "TriggerDirection" });
								break;

							case "CMCase_CMSetPortDirection":
								requiredBase.AddRange(new string[] { "ModuleAlias", "PortLogic" });
								break;
							#endregion

							#region RFCase Methods
							case "RFCase_SourcePower":
							case "RFCase_SourcePowerFast":
								requiredBase.AddRange(new string[] { "SourceChannel", "SourceFreq", "SourcePin" });
								optionalBase.AddRange(new string[] { "SourceAttenuation", "InputBoardLossItem", "InputExtAtt" });
								break;

							case "RFCase_SetSourceTriggerOut":
								requiredBase.AddRange(new string[] { "ModuleAlias", "Enable", "TrigDestination", "TrigOption" });
								break;

							case "RFCase_SetMeasureTriggerIn":
								requiredBase.AddRange(new string[] { "ModuleAlias", "Enable", "TrigSource", "TrigPolarity", "TrigDelay" });
								break;

							case "RFCase_RunSourceAlignment":
								requiredBase.AddRange(new string[] { "ModuleAlias" });
								break;

							case "RFCase_LoadModulation":
								requiredBase.AddRange(new string[] { "ModuleAlias", "ModulationFile" });
								break;

							case "RFCase_WlanInit":
								requiredBase.AddRange(new string[] { "ModuleAliasVSG", "ModuleAliasVSA", "measureOption" });
								break;

							case "RFCase_EvmMeasurementSetup":
								requiredBase.AddRange(new string[] { "WlanModulationStandard" });
								optionalBase.AddRange(new string[] { "Setting" }); // Covers all Setting_0 to Setting_4
								break;

							case "RFCase_WolferSelectPath":
								requiredBase.AddRange(new string[] { "SourceFreq", "MeasureFreq", "SelectTxPath", "SelectRxPath" });
								optionalBase.AddRange(new string[] { "TxBypassOn", "TxInternalPath", "RxInternalPath" });
								break;

							case "RFCase_WolferSourcePower":
								requiredBase.AddRange(new string[] { "SourceChannel", "SourceFreq", "SourcePin" });
								optionalBase.AddRange(new string[] { "SourceAttenuation", "Coupler" });
								break;

							case "RFCase_MeasureChannel":
							case "RFCase_MeasureChannelFast":
								requiredBase.AddRange(new string[] { "MeasureChannel", "MeasurePower", "MeasureFreq", "MeasureDelay", "ResultDisplay" });
								optionalBase.AddRange(new string[] { "FilterOption", "OutputBoardLossItem", "OutputExtAtt" });
								break;

							case "RFCase_MeasureIIP3":
								requiredBase.AddRange(new string[] { "MeasureChannel", "MeasurePower", "MeasureFreq", "TwoToneFrequencySpacing", "SampleRate", "SampleSize", "MeasureDelay", "ResultDisplay" });
								optionalBase.AddRange(new string[] { "FilterOption", "OutputBoardLossItem", "SweepOperation", "StartSweepFreq", "StopSweepFreq", "IncrementFreq" });
								break;

							case "RFCase_MeasureSwitchingTime":
								requiredBase.AddRange(new string[] { "MeasureChannel", "TriggerVectorFileName", "InitVectorFileName", "DmModuleAlias", "MeasureMode", "MeasurePower", "MeasureFreq", "SampleRate", "SampleSize" });
								optionalBase.AddRange(new string[] { "DelayAfterInitVector", "ThresholdUncertainty", "DigitizerTriggerDelay", "NumberAveragingInit", "NumberAveragingFinal", "OutputBoardLossItem" });
								break;

							case "RFCase_MeasureSParam":
								requiredBase.AddRange(new string[] { "Channel", "SourcePower", "MeasurePower", "MeasureFreq", "ResultDisplay" });
								optionalBase.AddRange(new string[] { "MeasureDelay", "BoardLossItem", "ExtAtt" });
								break;

							case "RFCase_MeasureSParamIQ":
								requiredBase.AddRange(new string[] { "Channel", "SourcePower", "MeasurePower", "MeasureFreq", "SampleRate", "SampleSize", "ResultDisplay" });
								optionalBase.AddRange(new string[] { "PreAmpOn", "MeasureDelay", "BoardLossItem", "ExtAtt" });
								break;

							case "RFCase_P1dB_DirectSearch":
								requiredBase.AddRange(new string[] { "SourceChannel", "MeasureChannel", "MeasureFreq", "ReferenceGainItem", "TargetPoutP1dbMin", "ResultDisplay" });
								optionalBase.AddRange(new string[] { "FilterOption", "SourceAttenuation", "MeasureDelay", "OutputBoardLossItem", "OutputExtAtt", "InputExtAtt" });
								break;

							case "RFCase_P1dB_BinarySearch":
								requiredBase.AddRange(new string[] { "SourceChannel", "MeasureChannel", "MeasureFreq", "Gain", "StartSourceLevel", "StopSourceLevel", "ResultDisplay" });
								optionalBase.AddRange(new string[] { "FilterOption", "MaxServoCount", "SourceAttenuation", "MeasureDelay", "ServoTolerance", "OutputBoardLossItem", "InputBoardLossItem", "ReferenceGainItem", "OutputExtAtt", "InputExtAtt" });
								break;

							case "RFCase_PowerServo":
								requiredBase.AddRange(new string[] { "SourceChannel", "MeasureChannel", "MeasureFreq", "Gain", "TargetPout", "ResultDisplay" });
								optionalBase.AddRange(new string[] { "FilterOption", "MaxServoCount", "SourceAttenuation", "MeasureDelay", "ServoTolerance", "OutputBoardLossItem", "InputBoardLossItem", "OutputExtAtt", "InputExtAtt" });
								break;

							case "RFCase_PowerServo_BinarySearch":
								requiredBase.AddRange(new string[] { "SourceChannel", "MeasureChannel", "MeasureFreq", "TargetPout", "StartSourceLevel", "StopSourceLevel", "ResultDisplay" });
								optionalBase.AddRange(new string[] { "FilterOption", "MaxServoCount", "SourceAttenuation", "MeasureDelay", "ServoTolerance", "OutputBoardLossItem", "InputBoardLossItem", "OutputExtAtt", "InputExtAtt" });
								break;

							case "RFCase_PowerServo_LinearSearch":
								requiredBase.AddRange(new string[] { "SourceChannel", "MeasureChannel", "MeasureFreq", "TargetPout", "StartSourceLevel", "StopSourceLevel", "SourceIncrement", "ResultDisplay" });
								optionalBase.AddRange(new string[] { "FilterOption", "MaxServoCount", "SourceAttenuation", "MeasureDelay", "ServoTolerance", "OutputBoardLossItem", "InputBoardLossItem", "SweepOperation", "TypGainSweepOperation", "OutputExtAtt", "InputExtAtt" });
								break;

							case "RFCase_ReadEvm":
							case "RFCase_ReadEvmAsync":
								break;

							case "RFCase_ReadSem":
							case "RFCase_ReadSemAsyn":
								requiredBase.AddRange(new string[] { "ResultDisplay" });
								break;

							case "RFCase_WlanPowerServo":
								requiredBase.AddRange(new string[] { "SourceChannel", "MeasureChannel", "Freq", "SourcePin", "MeasurePower", "TargetPower", "ServoEnable", "WlanModulationStandard", "ResultDisplay" });
								optionalBase.AddRange(new string[] { "OutputBoardLossItem", "InputBoardLossItem", "OutputExtAtt", "InputExtAtt", "SourceAttenuation", "ServoTolerance", "MeasureDelay" });
								break;

							case "RFCase_WlanResidualEVM":
								requiredBase.AddRange(new string[] { "SourceChannel", "MeasureChannel", "StartFreq", "StopFreq", "IncrementFreq", "StartTargetPower", "StopTargetPower", "IncrementTargetPower", "StartMeasureLevel", "StopMeasureLevel", "IncrementMeasureLevel", "StartSourceAtt", "StopSourceAtt", "IncrementSourceAtt", "WlanModulationStandard" });
								optionalBase.AddRange(new string[] { "OutputBoardLossItem", "InputBoardLossItem", "OutputExtAtt", "InputExtAtt", "ServoTolerance", "Setting" });
								break;

							case "RFCase_WoferMeasureChannel":
								requiredBase.AddRange(new string[] { "MeasureChannel", "MeasurePower", "MeasureFreq", "SampleRate", "SampleSize", "ResultDisplay" });
								optionalBase.AddRange(new string[] { "MeasureMode", "MeasureDelay", "FilterOption", "OutputBoardLossItem", "OutputExtAtt", "MeasureIQ" });
								break;
								#endregion
						}

						// 3. Validate against the mapped rules (if rules exist for this method)
						if (requiredBase.Count > 0)
						{
							List<string> missingConditions = new List<string>();
							List<string> extraConditions = new List<string>();
							List<string> presentBaseConditions = new List<string>();

							// Strip numerical or alphabetical suffixes from present conditions for matching
							foreach (string c in presentConditions)
							{
								string baseName = c;

								// Ordered longest to shortest to prevent prefix shadowing (e.g., ClampVoltage vs Clamp)
								// --- DCCase Specific Conditions ---
								if (val.StartsWith("DCCase"))
								{
									if (c.StartsWith("MeasureDelayAfterTrig")) baseName = "MeasureDelayAfterTrig";
									else if (c.StartsWith("IgnoreTrigCount")) baseName = "IgnoreTrigCount";
									else if (c.StartsWith("OutputTerminal")) baseName = "OutputTerminal";
									else if (c.StartsWith("InputTerminal")) baseName = "InputTerminal";
									else if (c.StartsWith("PeakPercentage")) baseName = "PeakPercentage";
									else if (c.StartsWith("TriggerOutput")) baseName = "TriggerOutput";
									else if (c.StartsWith("ClampVoltage")) baseName = "ClampVoltage";
									else if (c.StartsWith("ClampCurrent")) baseName = "ClampCurrent";
									else if (c.StartsWith("DriveVoltage")) baseName = "DriveVoltage";
									else if (c.StartsWith("DriveCurrent")) baseName = "DriveCurrent";
									else if (c.StartsWith("TriggerDelay")) baseName = "TriggerDelay";
									else if (c.StartsWith("TriggerMode")) baseName = "TriggerMode";
									else if (c.StartsWith("ModuleAlias")) baseName = "ModuleAlias";
									else if (c.StartsWith("EdgeSetting")) baseName = "EdgeSetting";
									else if (c.StartsWith("PinMeasure")) baseName = "PinMeasure";
									else if (c.StartsWith("Expression")) baseName = "Expression";
									else if (c.StartsWith("TrigSource")) baseName = "TrigSource";
									else if (c.StartsWith("PulseWidth")) baseName = "PulseWidth";
									else if (c.StartsWith("ResultKey")) baseName = "ResultKey";
									else if (c.StartsWith("PinAlias")) baseName = "PinAlias";
									else if (c.StartsWith("TrigMode")) baseName = "TrigMode";
									else if (c.StartsWith("Duration")) baseName = "Duration";
									else if (c.StartsWith("Select")) baseName = "Select";
									else if (c.StartsWith("PinOn")) baseName = "PinOn";
									else if (c.StartsWith("Force")) baseName = "Force";
									else if (c.StartsWith("Clamp")) baseName = "Clamp";
									else if (c.StartsWith("Level")) baseName = "Level";
									else if (c.StartsWith("Range")) baseName = "Range";
									else if (c.StartsWith("Delay")) baseName = "Delay";
									else if (c.StartsWith("Mode")) baseName = "Mode";
									else if (c.StartsWith("NPLC")) baseName = "NPLC";
								}
								else if (val.StartsWith("DMCase"))
								{ 
								// --- DMCase Specific Conditions ---
									if (c.StartsWith("DifferentialComparatorEnable")) baseName = "DifferentialComparatorEnable";
									else if (c.StartsWith("IncrementChannelInputDelay")) baseName = "IncrementChannelInputDelay";
									else if (c.StartsWith("StartChannelInputDelay")) baseName = "StartChannelInputDelay";
									else if (c.StartsWith("StopChannelInputDelay")) baseName = "StopChannelInputDelay";
									else if (c.StartsWith("IgnoreTriggerCount")) baseName = "IgnoreTriggerCount";
									else if (c.StartsWith("ChannelInputDelay")) baseName = "ChannelInputDelay";
									else if (c.StartsWith("ActiveLoadEnable")) baseName = "ActiveLoadEnable";
									else if (c.StartsWith("TimingSetPeriod")) baseName = "TimingSetPeriod";
									else if (c.StartsWith("InputTermEnable")) baseName = "InputTermEnable";
									else if (c.StartsWith("PinStatusSelect")) baseName = "PinStatusSelect";
									else if (c.StartsWith("TriggerOutput1")) baseName = "TriggerOutput1";
									else if (c.StartsWith("TriggerOutput0")) baseName = "TriggerOutput0";
									else if (c.StartsWith("SweepOperation")) baseName = "SweepOperation";
									else if (c.StartsWith("VectorFileName")) baseName = "VectorFileName";
									else if (c.StartsWith("TriggerDelay")) baseName = "TriggerDelay";
									else if (c.StartsWith("TriggerInput")) baseName = "TriggerInput";
									else if (c.StartsWith("DPinLevelSet")) baseName = "DPinLevelSet";
									else if (c.StartsWith("DataPinAlias")) baseName = "DataPinAlias";
									else if (c.StartsWith("PinDirection")) baseName = "PinDirection";
									else if (c.StartsWith("MeasureMode")) baseName = "MeasureMode";
									else if (c.StartsWith("TriggerEnum")) baseName = "TriggerEnum";
									else if (c.StartsWith("Compliance")) baseName = "Compliance";
									else if (c.StartsWith("DriveValue")) baseName = "DriveValue";
									else if (c.StartsWith("SenseMode")) baseName = "SenseMode";
									else if (c.StartsWith("PEAttSet")) baseName = "PEAttSet";
									else if (c.StartsWith("HVEnable")) baseName = "HVEnable";
									else if (c.StartsWith("Option")) baseName = "Option";
									else if (c.StartsWith("VTERM")) baseName = "VTERM";
									else if (c.StartsWith("Logic")) baseName = "Logic";
									else if (c.StartsWith("Nplc")) baseName = "Nplc"; // Note: lowercase 'plc' as per your DMCase sheet
									else if (c.StartsWith("VIH")) baseName = "VIH";
									else if (c.StartsWith("VIL")) baseName = "VIL";
									else if (c.StartsWith("VOH")) baseName = "VOH";
									else if (c.StartsWith("VOL")) baseName = "VOL";
									else if (c.StartsWith("IOH")) baseName = "IOH";
									else if (c.StartsWith("IOL")) baseName = "IOL";
									else if (c.StartsWith("VCH")) baseName = "VCH";
									else if (c.StartsWith("VCL")) baseName = "VCL";
								}
								else if (val.StartsWith("IOMCase") || val.StartsWith("CMCase"))
								{
								// --- IOMCase & CMCase Specific Conditions ---
									if (c.StartsWith("TriggerDirection")) baseName = "TriggerDirection";
									else if (c.StartsWith("TriggerEnable")) baseName = "TriggerEnable";
									else if (c.StartsWith("ModuleVioMode")) baseName = "ModuleVioMode";
									else if (c.StartsWith("PortDirection")) baseName = "PortDirection";
									else if (c.StartsWith("TriggerBus")) baseName = "TriggerBus";
									else if (c.StartsWith("PortLogic")) baseName = "PortLogic";
									else if (c.StartsWith("PortAlias")) baseName = "PortAlias";
									else if (c.StartsWith("PinLogic")) baseName = "PinLogic";
									// Keep "Pin" at the very bottom of your list so it doesn't shadow PinAlias, PinLogic, etc.
									else if (c.StartsWith("Pin")) baseName = "Pin";
								}
								else if (val.StartsWith("RFCase"))
								{ 
								// --- RFCase Specific Conditions (Ordered Longest to Shortest) ---
									if (c.StartsWith("TwoToneFrequencySpacing")) baseName = "TwoToneFrequencySpacing";
									else if (c.StartsWith("WlanModulationStandard")) baseName = "WlanModulationStandard";
									else if (c.StartsWith("DigitizerTriggerDelay")) baseName = "DigitizerTriggerDelay";
									else if (c.StartsWith("TypGainSweepOperation")) baseName = "TypGainSweepOperation";
									else if (c.StartsWith("TriggerVectorFileName")) baseName = "TriggerVectorFileName";
									else if (c.StartsWith("DelayAfterInitVector")) baseName = "DelayAfterInitVector";
									else if (c.StartsWith("IncrementMeasureLevel")) baseName = "IncrementMeasureLevel";
									else if (c.StartsWith("IncrementTargetPower")) baseName = "IncrementTargetPower";
									else if (c.StartsWith("ThresholdUncertainty")) baseName = "ThresholdUncertainty";
									else if (c.StartsWith("NumberAveragingFinal")) baseName = "NumberAveragingFinal";
									else if (c.StartsWith("OutputBoardLossItem")) baseName = "OutputBoardLossItem";
									else if (c.StartsWith("NumberAveragingInit")) baseName = "NumberAveragingInit";
									else if (c.StartsWith("InputBoardLossItem")) baseName = "InputBoardLossItem";
									else if (c.StartsWith("InitVectorFileName")) baseName = "InitVectorFileName";
									else if (c.StartsWith("IncrementSourceAtt")) baseName = "IncrementSourceAtt";
									else if (c.StartsWith("TargetPoutP1dbMin")) baseName = "TargetPoutP1dbMin";
									else if (c.StartsWith("StartMeasureLevel")) baseName = "StartMeasureLevel";
									else if (c.StartsWith("SourceAttenuation")) baseName = "SourceAttenuation";
									else if (c.StartsWith("StartTargetPower")) baseName = "StartTargetPower";
									else if (c.StartsWith("StopMeasureLevel")) baseName = "StopMeasureLevel";
									else if (c.StartsWith("StopTargetPower")) baseName = "StopTargetPower";
									else if (c.StartsWith("StartSourceLevel")) baseName = "StartSourceLevel";
									else if (c.StartsWith("StopSourceLevel")) baseName = "StopSourceLevel";
									else if (c.StartsWith("ReferenceGainItem")) baseName = "ReferenceGainItem";
									else if (c.StartsWith("StartSourceAtt")) baseName = "StartSourceAtt";
									else if (c.StartsWith("StopSourceAtt")) baseName = "StopSourceAtt";
									else if (c.StartsWith("ModuleAliasVSG")) baseName = "ModuleAliasVSG";
									else if (c.StartsWith("ModuleAliasVSA")) baseName = "ModuleAliasVSA";
									else if (c.StartsWith("MeasureChannel")) baseName = "MeasureChannel";
									else if (c.StartsWith("ServoTolerance")) baseName = "ServoTolerance";
									else if (c.StartsWith("StartSweepFreq")) baseName = "StartSweepFreq";
									else if (c.StartsWith("StopSweepFreq")) baseName = "StopSweepFreq";
									else if (c.StartsWith("SourceChannel")) baseName = "SourceChannel";
									else if (c.StartsWith("TrigDestination")) baseName = "TrigDestination";
									else if (c.StartsWith("SourceIncrement")) baseName = "SourceIncrement";
									else if (c.StartsWith("SelectTxPath")) baseName = "SelectTxPath";
									else if (c.StartsWith("SelectRxPath")) baseName = "SelectRxPath";
									else if (c.StartsWith("MeasurePower")) baseName = "MeasurePower";
									else if (c.StartsWith("MeasureFreq")) baseName = "MeasureFreq";
									else if (c.StartsWith("ResultDisplay")) baseName = "ResultDisplay";
									else if (c.StartsWith("FilterOption")) baseName = "FilterOption";
									else if (c.StartsWith("MaxServoCount")) baseName = "MaxServoCount";
									else if (c.StartsWith("OutputExtAtt")) baseName = "OutputExtAtt";
									else if (c.StartsWith("InputExtAtt")) baseName = "InputExtAtt";
									else if (c.StartsWith("TargetPower")) baseName = "TargetPower";
									else if (c.StartsWith("measureOption")) baseName = "measureOption";
									else if (c.StartsWith("TrigPolarity")) baseName = "TrigPolarity";
									else if (c.StartsWith("SourceFreq")) baseName = "SourceFreq";
									else if (c.StartsWith("TargetPout")) baseName = "TargetPout";
									else if (c.StartsWith("ServoEnable")) baseName = "ServoEnable";
									else if (c.StartsWith("TrigOption")) baseName = "TrigOption";
									else if (c.StartsWith("MeasureIQ")) baseName = "MeasureIQ";
									else if (c.StartsWith("SourcePin")) baseName = "SourcePin";
									else if (c.StartsWith("TxBypassOn")) baseName = "TxBypassOn";
									else if (c.StartsWith("SampleRate")) baseName = "SampleRate";
									else if (c.StartsWith("SampleSize")) baseName = "SampleSize";
									else if (c.StartsWith("PreAmpOn")) baseName = "PreAmpOn";
									else if (c.StartsWith("ExtAtt")) baseName = "ExtAtt";
									else if (c.StartsWith("Coupler")) baseName = "Coupler";
									else if (c.StartsWith("Setting")) baseName = "Setting";
									else if (c.StartsWith("Channel")) baseName = "Channel";
									else if (c.StartsWith("Enable")) baseName = "Enable";
									else if (c.StartsWith("Gain")) baseName = "Gain";
									else if (c.StartsWith("Freq")) baseName = "Freq";
								}

								presentBaseConditions.Add(baseName);

								// Check for extra conditions
								if (!requiredBase.Contains(baseName) && !optionalBase.Contains(baseName))
								{
									extraConditions.Add(c); // Add the actual name (e.g., "InvalidCondition_1")
								}
							}

							// Check for missing compulsory conditions
							foreach (string req in requiredBase)
							{
								if (!presentBaseConditions.Contains(req))
								{
									missingConditions.Add(req);
								}
							}

							// 4. Output structural errors
							if (missingConditions.Count > 0 || extraConditions.Count > 0)
							{
								warningMsg = string.Format("\n[CONDITION_MISMATCH]\nThe method '{0}' has an invalid structure.\n", val);

								if (missingConditions.Count > 0)
									warningMsg += string.Format("\nMissing Compulsory Conditions: {0}", string.Join(", ", missingConditions.ToArray()));

								if (extraConditions.Count > 0)
									warningMsg += string.Format("\nUnexpected Extra Conditions: {0}", string.Join(", ", extraConditions.ToArray()));

								warningMsg += "\n\nPlease adjust the step conditions to match the required format.";

								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}
						}
					}
					#endregion

					#region PinAlias
					else if (condName.StartsWith("PinAlias"))
					{
						string pinAliasValue = conditionObj.Value != null ? conditionObj.Value.ToString() : string.Empty;

						if (!string.IsNullOrEmpty(pinAliasValue))
						{
							string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;

							// Only validate if an AMAP is actually loaded and the file exists
							if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
							{
								bool resourceFound = false;
								bool isCorrectModule = true; // Assume true unless proven otherwise
								string mappedModule = string.Empty;

								try
								{
									Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);

									// Iterate through the AMAP MapNames to verify existence
									foreach (string rsrc in RsrcManager.MapNames)
									{
										if (rsrc.Equals(pinAliasValue, StringComparison.OrdinalIgnoreCase))
										{
											resourceFound = true;

											// Resolve the resource to check its hierarchy (module type)
											Aemulus.Hardware.Resource HardwareRsrc = RsrcManager.ResolveResource(rsrc)[0];

											if (HardwareRsrc.Hierarchy.Length > 0)
											{
												mappedModule = HardwareRsrc.Hierarchy[0];

												// Cross-check the mapped module against the selected method
												if (methodName != null)
												{
													if (methodName.Contains("DCCase"))
													{
														isCorrectModule = mappedModule.StartsWith("AM4") || mappedModule.StartsWith("DM4");
													}
													else if (methodName.Contains("DMCase"))
													{
														isCorrectModule = mappedModule.StartsWith("DM4");
													}
													else if (methodName.Contains("IOMCase"))
													{
														isCorrectModule = mappedModule.StartsWith("IOM4");
													}
												}
											}
											break;
										}
									}
								}
								catch (Exception ex)
								{
									Console.WriteLine("Warning: Could not parse AMAP for PinAlias validation. " + ex.Message);
									// If parsing fails for an unexpected reason, we bypass to avoid locking the user out
									resourceFound = true;
								}

								// 1. Throw the validation error if the pin is genuinely missing
								if (!resourceFound)
								{
									warningMsg = string.Format("\n[INVALID_RESOURCE]\nThe specified PinAlias '{0}' does not exist in the mapped AMAP file.\nPlease update the AMAP or choose a valid resource.\n", pinAliasValue);

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}

								// 2. Throw the validation error if the pin belongs to the wrong module type
								if (!isCorrectModule)
								{
									warningMsg = string.Format("\n[INVALID_MODULE]\nThe specified PinAlias '{0}' is mapped to module '{1}'.\nThis module type is not supported for the selected method.\n", pinAliasValue, mappedModule);

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}
							}
						}
					}
					#endregion

					#region ModuleAlias
					else if (condName.StartsWith("ModuleAlias"))
					{
						string moduleAliasValue = conditionObj.Value != null ? conditionObj.Value.ToString() : string.Empty;

						if (!string.IsNullOrEmpty(moduleAliasValue))
						{
							string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;

							// Only validate if an AMAP is actually loaded and the file exists
							if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
							{
								bool resourceFound = false;
								bool isCorrectModule = true; // Assume true unless proven otherwise
								string mappedModule = string.Empty;

								try
								{
									Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);

									// Iterate through the AMAP MapNames to verify existence
									foreach (string rsrc in RsrcManager.MapNames)
									{
										if (rsrc.Equals(moduleAliasValue, StringComparison.OrdinalIgnoreCase))
										{
											resourceFound = true;

											// Resolve the resource to check its hierarchy (module type)
											Aemulus.Hardware.Resource HardwareRsrc = RsrcManager.ResolveResource(rsrc)[0];

											if (HardwareRsrc.Hierarchy.Length > 0)
											{
												mappedModule = HardwareRsrc.Hierarchy[0];

												// Cross-check the mapped module against the selected method
												if (methodName != null)
												{
													if (methodName.Contains("DCCase"))
													{
														isCorrectModule = mappedModule.StartsWith("AM4");
													}
													else if (methodName.Contains("DMCase"))
													{
														isCorrectModule = mappedModule.StartsWith("DM4");
													}
													else if (methodName.Contains("IOMCase"))
													{
														isCorrectModule = mappedModule.StartsWith("IOM4");
													}
													else if (methodName.Contains("CMCase"))
													{
														isCorrectModule = mappedModule.StartsWith("CM4");
													}
													else if (methodName.Contains("RFCase"))
													{
														// Ensures RF aliases like VSG1/VSA1 map to AMB7 modules (e.g. AMB7600T8P1)
														isCorrectModule = mappedModule.StartsWith("AMB7");
													}
												}
											}
											break;
										}
									}
								}
								catch (Exception ex)
								{
									Console.WriteLine("Warning: Could not parse AMAP for ModuleAlias validation. " + ex.Message);
									// If parsing fails for an unexpected reason, we bypass to avoid locking the user out
									resourceFound = true;
								}

								// 1. Throw the validation error if the alias is genuinely missing
								if (!resourceFound)
								{
									warningMsg = string.Format("\n[INVALID_RESOURCE]\nThe specified ModuleAlias '{0}' does not exist in the mapped AMAP file.\nPlease update the AMAP or choose a valid resource.\n", moduleAliasValue);

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}

								// 2. Throw the validation error if the alias belongs to the wrong module type
								if (!isCorrectModule)
								{
									warningMsg = string.Format("\n[INVALID_MODULE]\nThe specified ModuleAlias '{0}' is mapped to hardware module '{1}'.\nThis module type is not supported for the selected {2} method.\n", moduleAliasValue, mappedModule, methodName);

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}
							}
						}
					}
					#endregion

					#region PeakPercentage
					else if (condName.StartsWith("PeakPercentage"))
					{
						double val = Convert.ToDouble(conditionObj.Value);
						if (val < 0 || val > 100)
						{
							conditionObj.ValidationResult.IsValidatedSuccess = false;
							conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_PERCENTAGE]\nPeakPercentage must be between 0 and 100%.\n";
							return false;
						}
					}
					#endregion
					
					#region DCCase Validations
					else if (methodName.Contains("DCCase"))
					{
						#region Force
						if (condName.StartsWith("Force"))
						{
							// 1. Identify the index suffix (e.g., "", "_1", "_2")
							string suffix = condName.Substring("Force".Length);
							string pinAliasName = "PinAlias" + suffix;

							// Check if the respective PinAlias exists
							if (!FT_TestConditionManager.FlowStepConditionExists(conditionObj.CurrentFlowItem.Name, conditionObj.ParentName, pinAliasName))
							{
								warningMsg = string.Format("The condition '{0}' is required to evaluate '{1}'.\nPlease add '{0}' to the step first.", pinAliasName, condName);
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}

							// Retrieve the mapped PinAlias string
							string pinAliasValue = FT_TestConditionManager.FlowStepConditionCast(conditionObj.CurrentFlowItem.Name, conditionObj.ParentName, pinAliasName);

							if (string.IsNullOrEmpty(pinAliasValue))
							{
								warningMsg = string.Format("The value for '{0}' cannot be empty.\nPlease configure it first before setting '{1}'.", pinAliasName, condName);
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}

							// 2. Resolve the module resource using the AMAP file
							string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;
							string moduleName = string.Empty;

							if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
							{
								try
								{
									Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);
									Aemulus.Hardware.Resource HardwareRsrc = RsrcManager.ResolveResource(pinAliasValue)[0];

									if (HardwareRsrc.Hierarchy.Length > 0)
									{
										moduleName = HardwareRsrc.Hierarchy[0]; // e.g., "AM430e_1"
									}
								}
								catch (Exception ex)
								{
									Console.WriteLine("Warning: Could not parse AMAP for Force validation. " + ex.Message);
								}
							}

							// 3 & 4. Validate the provided double value against the module specs
							if (!string.IsNullOrEmpty(moduleName))
							{
								double forceVal = Convert.ToDouble(conditionObj.Value);

								// Determine if we are forcing Voltage or Current based on the parent method name
								bool isVoltage = methodName != null && methodName.Contains("DriveVoltage");
								bool isCurrent = methodName != null && methodName.Contains("DriveCurrent");

								double minLimit = 0;
								double maxLimit = 0;
								string unit = isVoltage ? "V" : "A";
								bool hasLimits = false;

								// Apply physical limits based on module type and force mode
								if (isVoltage)
								{
									if (moduleName.StartsWith("AM471")) { minLimit = -10; maxLimit = 10; hasLimits = true; }
									else if (moduleName.StartsWith("AM430")) { minLimit = -10; maxLimit = 10; hasLimits = true; }
									else if (moduleName.StartsWith("AM450")) { minLimit = -50; maxLimit = 50; hasLimits = true; }
									else if (moduleName.StartsWith("AM451")) { minLimit = -48; maxLimit = 48; hasLimits = true; }
									else if (moduleName.StartsWith("DM483")) { minLimit = -2; maxLimit = 6; hasLimits = true; }
									else if (moduleName.StartsWith("DM481")) { minLimit = -2.5; maxLimit = 10.5; hasLimits = true; }
									else if (moduleName.StartsWith("DM482")) { minLimit = -2; maxLimit = 6; hasLimits = true; }
								}
								else if (isCurrent)
								{
									if (moduleName.StartsWith("AM471")) { minLimit = -3; maxLimit = 3; hasLimits = true; }
									else if (moduleName.StartsWith("AM430")) { minLimit = -0.1; maxLimit = 0.1; hasLimits = true; }
									else if (moduleName.StartsWith("AM450")) { minLimit = -1; maxLimit = 1; hasLimits = true; }
									else if (moduleName.StartsWith("AM451")) { minLimit = -3; maxLimit = 3; hasLimits = true; }
									else if (moduleName.StartsWith("DM483")) { minLimit = -0.025; maxLimit = 0.025; hasLimits = true; }
									else if (moduleName.StartsWith("DM481")) { minLimit = -0.032; maxLimit = 0.032; hasLimits = true; }
									else if (moduleName.StartsWith("DM482")) { minLimit = -0.025; maxLimit = 0.025; hasLimits = true; }
								}

								// 5. Append error and flag validation failure if out of bounds
								if (hasLimits && (forceVal < minLimit || forceVal > maxLimit))
								{
									warningMsg = string.Format("\n[OUT_OF_RANGE]\nThe Force value {0}{1} exceeds the capabilities of the mapped module {2}.\nValid range: {3}{1} to {4}{1}.\nPlease adjust your condition value to match the hardware specs.\n", forceVal, unit, moduleName, minLimit, maxLimit);

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}
							}
						}
						#endregion

						#region Clamp
						else if (condName.StartsWith("Clamp"))
						{
							// 1. Identify the index suffix (e.g., "", "_1", "_2")
							string suffix = condName.Substring("Clamp".Length);
							string pinAliasName = "PinAlias" + suffix;

							// 2. Fetch the PinAlias dynamically using the router
							string pinAliasValue = null;
							bool hasPinAlias = false;

							if (conditionObj.ParentType == typeof(ControlItem))
							{
								hasPinAlias = FT_TestConditionManager.ControlItemConditionExists(flowItemName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.ControlItemConditionCast(flowItemName, pinAliasName);
							}
							else if (conditionObj.ParentType == typeof(TestParameter))
							{
								hasPinAlias = FT_TestConditionManager.TestParameterConditionExists(flowItemName, parentName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.TestParameterConditionCast(flowItemName, parentName, pinAliasName);
							}
							else if (conditionObj.ParentType == typeof(ControlStep) || conditionObj.ParentType == typeof(TestStep))
							{
								hasPinAlias = FT_TestConditionManager.FlowStepConditionExists(flowItemName, parentName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.FlowStepConditionCast(flowItemName, parentName, pinAliasName);
							}

							if (!hasPinAlias)
							{
								warningMsg = string.Format("The condition '{0}' is required to evaluate '{1}'.\nPlease add '{0}' to the step first.", pinAliasName, condName);
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}

							if (string.IsNullOrEmpty(pinAliasValue))
							{
								warningMsg = string.Format("The value for '{0}' cannot be empty.\nPlease configure it first before setting '{1}'.", pinAliasName, condName);
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}

							// 3. Resolve the module resource using the AMAP file
							string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;
							string moduleName = string.Empty;

							if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
							{
								try
								{
									Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);
									Aemulus.Hardware.Resource HardwareRsrc = RsrcManager.ResolveResource(pinAliasValue)[0];

									if (HardwareRsrc.Hierarchy.Length > 0)
									{
										moduleName = HardwareRsrc.Hierarchy[0]; // e.g., "AM430e_1"
									}
								}
								catch (Exception ex)
								{
									Console.WriteLine("Warning: Could not parse AMAP for Clamp validation. " + ex.Message);
								}
							}

							// 4 & 5. Validate the provided double value against the module specs
							if (!string.IsNullOrEmpty(moduleName))
							{
								double clampVal = Convert.ToDouble(conditionObj.Value);

								// Determine if we are clamping Voltage or Current based on the parent method name
								bool isVoltage = methodName != null && methodName.Contains("ClampVoltage");
								bool isCurrent = methodName != null && methodName.Contains("ClampCurrent");

								double minLimit = 0;
								double maxLimit = 0;
								string unit = isVoltage ? "V" : "A";
								bool hasLimits = false;

								// Apply physical limits based on module type and clamp mode
								if (isVoltage)
								{
									if (moduleName.StartsWith("AM471")) { minLimit = -10; maxLimit = 10; hasLimits = true; }
									else if (moduleName.StartsWith("AM430")) { minLimit = -10; maxLimit = 10; hasLimits = true; }
									else if (moduleName.StartsWith("AM450")) { minLimit = -50; maxLimit = 50; hasLimits = true; }
									else if (moduleName.StartsWith("AM451")) { minLimit = -48; maxLimit = 48; hasLimits = true; }
									else if (moduleName.StartsWith("DM483")) { minLimit = -2; maxLimit = 6; hasLimits = true; }
									else if (moduleName.StartsWith("DM481")) { minLimit = -2.5; maxLimit = 10.5; hasLimits = true; }
									else if (moduleName.StartsWith("DM482")) { minLimit = -2; maxLimit = 6; hasLimits = true; }
								}
								else if (isCurrent)
								{
									if (moduleName.StartsWith("AM471")) { minLimit = -3; maxLimit = 3; hasLimits = true; }
									else if (moduleName.StartsWith("AM430")) { minLimit = -0.1; maxLimit = 0.1; hasLimits = true; }
									else if (moduleName.StartsWith("AM450")) { minLimit = -1; maxLimit = 1; hasLimits = true; }
									else if (moduleName.StartsWith("AM451")) { minLimit = -3; maxLimit = 3; hasLimits = true; }
									else if (moduleName.StartsWith("DM483")) { minLimit = -0.025; maxLimit = 0.025; hasLimits = true; }
									else if (moduleName.StartsWith("DM481")) { minLimit = -0.032; maxLimit = 0.032; hasLimits = true; }
									else if (moduleName.StartsWith("DM482")) { minLimit = -0.025; maxLimit = 0.025; hasLimits = true; }
								}

								// 6. Append error and flag validation failure if out of bounds
								if (hasLimits && (clampVal < minLimit || clampVal > maxLimit))
								{
									warningMsg = string.Format("\n[OUT_OF_RANGE]\nThe Clamp value {0}{1} exceeds the capabilities of the mapped module {2}.\nValid range: {3}{1} to {4}{1}.\nPlease adjust your condition value to match the hardware specs.\n", clampVal, unit, moduleName, minLimit, maxLimit);

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}
							}
						}
						#endregion

						#region PinOn
						else if (condName.StartsWith("PinOn"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 1)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_STATE]\nPinOn must be 0 (Off) or 1 (On).\n";
								return false;
							}
						}
						#endregion

						#region NPLC
						else if (condName.StartsWith("NPLC"))
						{
							double val = Convert.ToDouble(conditionObj.Value);
							if (val <= 0)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_NPLC]\nNPLC must be greater than 0.\n";
								return false;
							}
						}
						#endregion

						#region TrigSource
						else if (condName.StartsWith("TrigSource") || condName.StartsWith("InputTerminal") || condName.StartsWith("OutputTerminal"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 23)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_TRIGGER]\n" + condName + " must be between 0 and 23.\n";
								return false;
							}
						}
						#endregion

						#region TrigMode,EdgeSetting,TriggerMode
						else if (condName.StartsWith("TrigMode") || condName.StartsWith("EdgeSetting") || condName.StartsWith("TriggerMode") || condName.Equals("Select"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 3)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_MODE]\n" + condName + " constants must be between 0 and 3.\n";
								return false;
							}
						}
						#endregion

						#region TrigMode,EdgeSetting,TriggerMode
						else if (condName.StartsWith("TriggerMode"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 5)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_MODE]\nTrigger Mode constants must be between 0 and 3.\n";
								return false;
							}
						}
						#endregion

						#region PulseWidth
						else if (condName.StartsWith("PulseWidth"))
						{
							double val = Convert.ToDouble(conditionObj.Value);
							if (val < 0.000001 || val > 0.01)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_PulseWidth]\nPulseWidth must be between 1us and 10ms.\n";
								return false;
							}
						}
						#endregion

						#region MeasureDelayAfterTrig
						else if (condName.StartsWith("MeasureDelayAfterTrig"))
						{
							double val = Convert.ToDouble(conditionObj.Value);
							if (val < 0 || val > 0.05)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_MeasureDelayAfterTrig]\nMeasureDelayAfterTrig must be between 0 and 50ms.\n";
								return false;
							}
						}
						#endregion

						#region Mode
						else if (condName.StartsWith("Mode")) // 0: Compare V, 1: Compare I
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 1)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_MODE]\nMode must be 0 (Compare V) or 1 (Compare I).\n";
								return false;
							}
						}
						#endregion

						#region Level
						else if (condName.StartsWith("Level"))
						{
							// 1. Identify the index suffix, bypassing it for the trigger source method
							string pinAliasName = "PinAlias";
							if (methodName != "DCCase_AMConfigureSMUOutputTriggerDuringSource")
							{
								string suffix = condName.Substring("Level".Length);
								pinAliasName += suffix;
							}

							// 2. Fetch the PinAlias dynamically using the router
							string pinAliasValue = null;
							bool hasPinAlias = false;
							string modeValue = null; // To check if Level is for Voltage or Current

							if (conditionObj.ParentType == typeof(ControlItem))
							{
								hasPinAlias = FT_TestConditionManager.ControlItemConditionExists(flowItemName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.ControlItemConditionCast(flowItemName, pinAliasName);
								if (FT_TestConditionManager.ControlItemConditionExists(flowItemName, "Mode")) modeValue = FT_TestConditionManager.ControlItemConditionCast(flowItemName, "Mode");
							}
							else if (conditionObj.ParentType == typeof(TestParameter))
							{
								hasPinAlias = FT_TestConditionManager.TestParameterConditionExists(flowItemName, parentName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.TestParameterConditionCast(flowItemName, parentName, pinAliasName);
								if (FT_TestConditionManager.TestParameterConditionExists(flowItemName, parentName, "Mode")) modeValue = FT_TestConditionManager.TestParameterConditionCast(flowItemName, parentName, "Mode");
							}
							else if (conditionObj.ParentType == typeof(ControlStep) || conditionObj.ParentType == typeof(TestStep))
							{
								hasPinAlias = FT_TestConditionManager.FlowStepConditionExists(flowItemName, parentName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.FlowStepConditionCast(flowItemName, parentName, pinAliasName);
								if (FT_TestConditionManager.FlowStepConditionExists(flowItemName, parentName, "Mode")) modeValue = FT_TestConditionManager.FlowStepConditionCast(flowItemName, parentName, "Mode");
							}

							if (!hasPinAlias)
							{
								warningMsg = string.Format("The condition '{0}' is required to evaluate '{1}'.\nPlease add '{0}' to the step first.", pinAliasName, condName);
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}

							if (string.IsNullOrEmpty(pinAliasValue))
							{
								warningMsg = string.Format("The value for '{0}' cannot be empty.\nPlease configure it first before setting '{1}'.", pinAliasName, condName);
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}

							// 3. Resolve the module resource using the AMAP file
							string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;
							string moduleName = string.Empty;

							if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
							{
								try
								{
									Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);
									Aemulus.Hardware.Resource HardwareRsrc = RsrcManager.ResolveResource(pinAliasValue)[0];

									if (HardwareRsrc.Hierarchy.Length > 0)
									{
										moduleName = HardwareRsrc.Hierarchy[0];
									}
								}
								catch (Exception ex)
								{
									Console.WriteLine("Warning: Could not parse AMAP for Level validation. " + ex.Message);
								}
							}

							// 4 & 5. Validate the provided double value against the module specs
							if (!string.IsNullOrEmpty(moduleName))
							{
								double levelVal = Convert.ToDouble(conditionObj.Value);

								// Determine if we are checking Voltage or Current based on Mode (0=V, 1=I) or MethodName
								bool isVoltage = (modeValue == "0") || (methodName != null && methodName.Contains("Voltage"));
								bool isCurrent = (modeValue == "1") || (methodName != null && methodName.Contains("Current"));

								// Fallback to Voltage if neither is strictly defined
								if (!isVoltage && !isCurrent) isVoltage = true;

								double minLimit = 0;
								double maxLimit = 0;
								string unit = isVoltage ? "V" : "A";
								bool hasLimits = false;

								// Apply physical limits based on module type
								if (isVoltage)
								{
									if (moduleName.StartsWith("AM471")) { minLimit = -10; maxLimit = 10; hasLimits = true; }
									else if (moduleName.StartsWith("AM430")) { minLimit = -10; maxLimit = 10; hasLimits = true; }
									else if (moduleName.StartsWith("AM450")) { minLimit = -50; maxLimit = 50; hasLimits = true; }
									else if (moduleName.StartsWith("AM451")) { minLimit = -48; maxLimit = 48; hasLimits = true; }
									else if (moduleName.StartsWith("DM483")) { minLimit = -2; maxLimit = 6; hasLimits = true; }
									else if (moduleName.StartsWith("DM481")) { minLimit = -2.5; maxLimit = 10.5; hasLimits = true; }
									else if (moduleName.StartsWith("DM482")) { minLimit = -2; maxLimit = 6; hasLimits = true; }
								}
								else if (isCurrent)
								{
									if (moduleName.StartsWith("AM471")) { minLimit = -3; maxLimit = 3; hasLimits = true; }
									else if (moduleName.StartsWith("AM430")) { minLimit = -0.1; maxLimit = 0.1; hasLimits = true; }
									else if (moduleName.StartsWith("AM450")) { minLimit = -1; maxLimit = 1; hasLimits = true; }
									else if (moduleName.StartsWith("AM451")) { minLimit = -3; maxLimit = 3; hasLimits = true; }
									else if (moduleName.StartsWith("DM483")) { minLimit = -0.025; maxLimit = 0.025; hasLimits = true; }
									else if (moduleName.StartsWith("DM481")) { minLimit = -0.032; maxLimit = 0.032; hasLimits = true; }
									else if (moduleName.StartsWith("DM482")) { minLimit = -0.025; maxLimit = 0.025; hasLimits = true; }
								}

								// 6. Append error and flag validation failure if out of bounds
								if (hasLimits && (levelVal < minLimit || levelVal > maxLimit))
								{
									warningMsg = string.Format("\n[OUT_OF_RANGE]\nThe Level value {0}{1} exceeds the capabilities of the mapped module {2}.\nValid range: {3}{1} to {4}{1}.\nPlease adjust your condition value to match the hardware specs.\n", levelVal, unit, moduleName, minLimit, maxLimit);

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}
							}
						}
						#endregion

						#region Range
						else if (condName.StartsWith("Range"))
						{
							// 1. Identify the index suffix, bypassing it for the trigger source method
							string pinAliasName = "PinAlias";
							if (methodName != "DCCase_AMConfigureSMUOutputTriggerDuringSource")
							{
								string suffix = condName.Substring("Range".Length);
								pinAliasName += suffix;
							}

							// 2. Fetch the PinAlias dynamically using the router
							string pinAliasValue = null;
							bool hasPinAlias = false;
							string modeValue = null;

							if (conditionObj.ParentType == typeof(ControlItem))
							{
								hasPinAlias = FT_TestConditionManager.ControlItemConditionExists(flowItemName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.ControlItemConditionCast(flowItemName, pinAliasName);
								if (FT_TestConditionManager.ControlItemConditionExists(flowItemName, "Mode")) modeValue = FT_TestConditionManager.ControlItemConditionCast(flowItemName, "Mode");
							}
							else if (conditionObj.ParentType == typeof(TestParameter))
							{
								hasPinAlias = FT_TestConditionManager.TestParameterConditionExists(flowItemName, parentName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.TestParameterConditionCast(flowItemName, parentName, pinAliasName);
								if (FT_TestConditionManager.TestParameterConditionExists(flowItemName, parentName, "Mode")) modeValue = FT_TestConditionManager.TestParameterConditionCast(flowItemName, parentName, "Mode");
							}
							else if (conditionObj.ParentType == typeof(ControlStep) || conditionObj.ParentType == typeof(TestStep))
							{
								hasPinAlias = FT_TestConditionManager.FlowStepConditionExists(flowItemName, parentName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.FlowStepConditionCast(flowItemName, parentName, pinAliasName);
								if (FT_TestConditionManager.FlowStepConditionExists(flowItemName, parentName, "Mode")) modeValue = FT_TestConditionManager.FlowStepConditionCast(flowItemName, parentName, "Mode");
							}

							if (!hasPinAlias)
							{
								warningMsg = string.Format("The condition '{0}' is required to evaluate '{1}'.\nPlease add '{0}' to the step first.", pinAliasName, condName);
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}

							if (string.IsNullOrEmpty(pinAliasValue))
							{
								warningMsg = string.Format("The value for '{0}' cannot be empty.\nPlease configure it first before setting '{1}'.", pinAliasName, condName);
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}

							// 3. Resolve the module resource using the AMAP file
							string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;
							string moduleName = string.Empty;

							if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
							{
								try
								{
									Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);
									Aemulus.Hardware.Resource HardwareRsrc = RsrcManager.ResolveResource(pinAliasValue)[0];

									if (HardwareRsrc.Hierarchy.Length > 0)
									{
										moduleName = HardwareRsrc.Hierarchy[0];
									}
								}
								catch (Exception ex)
								{
									Console.WriteLine("Warning: Could not parse AMAP for Range validation. " + ex.Message);
								}
							}

							// 4 & 5. Validate the provided double value against the module specs
							if (!string.IsNullOrEmpty(moduleName))
							{
								double rangeVal = Convert.ToDouble(conditionObj.Value);

								// Determine if we are checking Voltage or Current based on Mode (0=V, 1=I) or MethodName
								bool isVoltage = (modeValue == "0") || (methodName != null && methodName.Contains("Voltage"));
								bool isCurrent = (modeValue == "1") || (methodName != null && methodName.Contains("Current"));

								if (!isVoltage && !isCurrent) isVoltage = true;

								double minLimit = 0;
								double maxLimit = 0;
								string unit = isVoltage ? "V" : "A";
								bool hasLimits = false;

								// Apply physical limits based on module type
								if (isVoltage)
								{
									if (moduleName.StartsWith("AM471")) { minLimit = -10; maxLimit = 10; hasLimits = true; }
									else if (moduleName.StartsWith("AM430")) { minLimit = -10; maxLimit = 10; hasLimits = true; }
									else if (moduleName.StartsWith("AM450")) { minLimit = -50; maxLimit = 50; hasLimits = true; }
									else if (moduleName.StartsWith("AM451")) { minLimit = -48; maxLimit = 48; hasLimits = true; }
									else if (moduleName.StartsWith("DM483")) { minLimit = -2; maxLimit = 6; hasLimits = true; }
									else if (moduleName.StartsWith("DM481")) { minLimit = -2.5; maxLimit = 10.5; hasLimits = true; }
									else if (moduleName.StartsWith("DM482")) { minLimit = -2; maxLimit = 6; hasLimits = true; }
								}
								else if (isCurrent)
								{
									if (moduleName.StartsWith("AM471")) { minLimit = -3; maxLimit = 3; hasLimits = true; }
									else if (moduleName.StartsWith("AM430")) { minLimit = -0.1; maxLimit = 0.1; hasLimits = true; }
									else if (moduleName.StartsWith("AM450")) { minLimit = -1; maxLimit = 1; hasLimits = true; }
									else if (moduleName.StartsWith("AM451")) { minLimit = -3; maxLimit = 3; hasLimits = true; }
									else if (moduleName.StartsWith("DM483")) { minLimit = -0.025; maxLimit = 0.025; hasLimits = true; }
									else if (moduleName.StartsWith("DM481")) { minLimit = -0.032; maxLimit = 0.032; hasLimits = true; }
									else if (moduleName.StartsWith("DM482")) { minLimit = -0.025; maxLimit = 0.025; hasLimits = true; }
								}

								// 6. Append error and flag validation failure if out of bounds
								if (hasLimits && (rangeVal < minLimit || rangeVal > maxLimit))
								{
									warningMsg = string.Format("\n[OUT_OF_RANGE]\nThe Range value {0}{1} exceeds the capabilities of the mapped module {2}.\nValid range: {3}{1} to {4}{1}.\nPlease adjust your condition value to match the hardware specs.\n", rangeVal, unit, moduleName, minLimit, maxLimit);

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}
							}
						}
						#endregion

						#region DriveCurrent
						else if (condName.StartsWith("DriveCurrent"))
						{
							// 1. Identify the index suffix (e.g., "", "_1", "_2")
							string suffix = condName.Substring("DriveCurrent".Length);
							string pinAliasName = "PinMeasure" + suffix;

							// 2. Fetch the PinAlias dynamically using the router
							string pinAliasValue = null;
							bool hasPinAlias = false;

							if (conditionObj.ParentType == typeof(ControlItem))
							{
								hasPinAlias = FT_TestConditionManager.ControlItemConditionExists(flowItemName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.ControlItemConditionCast(flowItemName, pinAliasName);
							}
							else if (conditionObj.ParentType == typeof(TestParameter))
							{
								hasPinAlias = FT_TestConditionManager.TestParameterConditionExists(flowItemName, parentName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.TestParameterConditionCast(flowItemName, parentName, pinAliasName);
							}
							else if (conditionObj.ParentType == typeof(ControlStep) || conditionObj.ParentType == typeof(TestStep))
							{
								hasPinAlias = FT_TestConditionManager.FlowStepConditionExists(flowItemName, parentName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.FlowStepConditionCast(flowItemName, parentName, pinAliasName);
							}

							if (!hasPinAlias)
							{
								warningMsg = string.Format("The condition '{0}' is required to evaluate '{1}'.\nPlease add '{0}' to the step first.", pinAliasName, condName);
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}

							if (string.IsNullOrEmpty(pinAliasValue))
							{
								warningMsg = string.Format("The value for '{0}' cannot be empty.\nPlease configure it first before setting '{1}'.", pinAliasName, condName);
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}

							// 3. Resolve the module resource using the AMAP file
							string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;
							string moduleName = string.Empty;

							if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
							{
								try
								{
									Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);
									Aemulus.Hardware.Resource HardwareRsrc = RsrcManager.ResolveResource(pinAliasValue)[0];

									if (HardwareRsrc.Hierarchy.Length > 0)
									{
										moduleName = HardwareRsrc.Hierarchy[0];
									}
								}
								catch (Exception ex)
								{
									Console.WriteLine("Warning: Could not parse AMAP for DriveCurrent validation. " + ex.Message);
								}
							}

							// 4 & 5. Validate the provided double value against the module specs
							if (!string.IsNullOrEmpty(moduleName))
							{
								double currentVal = Convert.ToDouble(conditionObj.Value);
								double minLimit = 0;
								double maxLimit = 0;
								bool hasLimits = false;

								// Apply physical Current limits based on module type
								if (moduleName.StartsWith("AM471")) { minLimit = -3; maxLimit = 3; hasLimits = true; }
								else if (moduleName.StartsWith("AM430")) { minLimit = -0.1; maxLimit = 0.1; hasLimits = true; }
								else if (moduleName.StartsWith("AM450")) { minLimit = -1; maxLimit = 1; hasLimits = true; }
								else if (moduleName.StartsWith("AM451")) { minLimit = -3; maxLimit = 3; hasLimits = true; }
								else if (moduleName.StartsWith("DM483")) { minLimit = -0.025; maxLimit = 0.025; hasLimits = true; }
								else if (moduleName.StartsWith("DM481")) { minLimit = -0.032; maxLimit = 0.032; hasLimits = true; }
								else if (moduleName.StartsWith("DM482")) { minLimit = -0.025; maxLimit = 0.025; hasLimits = true; }

								// 6. Append error and flag validation failure if out of bounds
								if (hasLimits && (currentVal < minLimit || currentVal > maxLimit))
								{
									warningMsg = string.Format("\n[OUT_OF_RANGE]\nThe DriveCurrent value {0}A exceeds the capabilities of the mapped module {1}.\nValid range: {2}A to {3}A.\nPlease adjust your condition value to match the hardware specs.\n", currentVal, moduleName, minLimit, maxLimit);

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}
							}
						}
						#endregion

						#region ClampVoltage
						else if (condName.StartsWith("ClampVoltage"))
						{
							// 1. Identify the index suffix (e.g., "", "_1", "_2")
							string suffix = condName.Substring("ClampVoltage".Length);
							string pinAliasName = "PinMeasure" + suffix;

							// 2. Fetch the PinAlias dynamically using the router
							string pinAliasValue = null;
							bool hasPinAlias = false;

							if (conditionObj.ParentType == typeof(ControlItem))
							{
								hasPinAlias = FT_TestConditionManager.ControlItemConditionExists(flowItemName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.ControlItemConditionCast(flowItemName, pinAliasName);
							}
							else if (conditionObj.ParentType == typeof(TestParameter))
							{
								hasPinAlias = FT_TestConditionManager.TestParameterConditionExists(flowItemName, parentName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.TestParameterConditionCast(flowItemName, parentName, pinAliasName);
							}
							else if (conditionObj.ParentType == typeof(ControlStep) || conditionObj.ParentType == typeof(TestStep))
							{
								hasPinAlias = FT_TestConditionManager.FlowStepConditionExists(flowItemName, parentName, pinAliasName);
								if (hasPinAlias) pinAliasValue = FT_TestConditionManager.FlowStepConditionCast(flowItemName, parentName, pinAliasName);
							}

							if (!hasPinAlias)
							{
								warningMsg = string.Format("The condition '{0}' is required to evaluate '{1}'.\nPlease add '{0}' to the step first.", pinAliasName, condName);
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}

							if (string.IsNullOrEmpty(pinAliasValue))
							{
								warningMsg = string.Format("The value for '{0}' cannot be empty.\nPlease configure it first before setting '{1}'.", pinAliasName, condName);
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}

							// 3. Resolve the module resource using the AMAP file
							string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;
							string moduleName = string.Empty;

							if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
							{
								try
								{
									Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);
									Aemulus.Hardware.Resource HardwareRsrc = RsrcManager.ResolveResource(pinAliasValue)[0];

									if (HardwareRsrc.Hierarchy.Length > 0)
									{
										moduleName = HardwareRsrc.Hierarchy[0];
									}
								}
								catch (Exception ex)
								{
									Console.WriteLine("Warning: Could not parse AMAP for ClampVoltage validation. " + ex.Message);
								}
							}

							// 4 & 5. Validate the provided double value against the module specs
							if (!string.IsNullOrEmpty(moduleName))
							{
								double voltageVal = Convert.ToDouble(conditionObj.Value);
								double minLimit = 0;
								double maxLimit = 0;
								bool hasLimits = false;

								// Apply physical Voltage limits based on module type
								if (moduleName.StartsWith("AM471")) { minLimit = -10; maxLimit = 10; hasLimits = true; }
								else if (moduleName.StartsWith("AM430")) { minLimit = -10; maxLimit = 10; hasLimits = true; }
								else if (moduleName.StartsWith("AM450")) { minLimit = -50; maxLimit = 50; hasLimits = true; }
								else if (moduleName.StartsWith("AM451")) { minLimit = -48; maxLimit = 48; hasLimits = true; }
								else if (moduleName.StartsWith("DM483")) { minLimit = -2; maxLimit = 6; hasLimits = true; }
								else if (moduleName.StartsWith("DM481")) { minLimit = -2.5; maxLimit = 10.5; hasLimits = true; }
								else if (moduleName.StartsWith("DM482")) { minLimit = -2; maxLimit = 6; hasLimits = true; }

								// 6. Append error and flag validation failure if out of bounds
								if (hasLimits && (voltageVal < minLimit || voltageVal > maxLimit))
								{
									warningMsg = string.Format("\n[OUT_OF_RANGE]\nThe ClampVoltage value {0}V exceeds the capabilities of the mapped module {1}.\nValid range: {2}V to {3}V.\nPlease adjust your condition value to match the hardware specs.\n", voltageVal, moduleName, minLimit, maxLimit);

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}
							}
						}
						#endregion

						#region ResultKey
						else if (condName.StartsWith("ResultKey"))
						{
							string resultKeyValue = conditionObj.Value != null ? conditionObj.Value.ToString() : string.Empty;
							bool isFound = false;

							if (!string.IsNullOrEmpty(resultKeyValue))
							{
								if (FT_TestConditionManager.__site__ != null && FT_TestConditionManager.__site__.Flow != null)
								{
									// Iterate through the global site object to find the TestParameter/TestStep
									foreach (AFlowItem flowItem in FT_TestConditionManager.__site__.Flow.FlowItems)
									{
										if (flowItem is TestItem)
										{
											TestItem ti = flowItem as TestItem;

											// Check Test Parameters
											if (ti.TestParameters != null)
											{
												foreach (var tp in ti.TestParameters)
												{
													if (tp != null)
													{
														string combinedName = ti.Name + "_" + tp.Name;
														if (combinedName == resultKeyValue)
														{
															isFound = true;
															break;
														}
													}
												}
											}

											// Check Flow Steps
											if (!isFound && ti.FlowSteps != null)
											{
												foreach (var step in ti.FlowSteps)
												{
													if (step != null)
													{
														string combinedName = ti.Name + "_" + step.Name;
														if (combinedName == resultKeyValue)
														{
															isFound = true;
															break;
														}
													}
												}
											}
										}
										if (isFound) break;
									}
								}
							}

							if (!isFound)
							{
								warningMsg = string.Format("\n[INVALID_RESULT_KEY]\nThe specified ResultKey '{0}' does not exist in the current flow.\nPlease double-click the condition cell to choose a valid 'TestItemName_TestParameterName' from the list.\n", resultKeyValue);

								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = warningMsg;
								return false;
							}
						}
						#endregion

						#region Expression
						else if (condName.StartsWith("Expression"))
						{
							string expressionVal = conditionObj.Value != null ? conditionObj.Value.ToString() : string.Empty;

							if (!string.IsNullOrEmpty(expressionVal))
							{
								// 1. Validate Expression Format using Regular Expressions
								// Matches anything that is NOT a lowercase letter, standard operator, or space
								System.Text.RegularExpressions.Regex invalidCharsRegex = new System.Text.RegularExpressions.Regex(@"[^a-z\+\-\*\/\(\)\^\s]");
								System.Text.RegularExpressions.MatchCollection invalidMatches = invalidCharsRegex.Matches(expressionVal);

								if (invalidMatches.Count > 0)
								{
									List<string> badChars = new List<string>();
									foreach (System.Text.RegularExpressions.Match match in invalidMatches)
									{
										// Workaround for older .NET frameworks missing IsNullOrWhiteSpace
										if (!badChars.Contains(match.Value) && match.Value != null && match.Value.Trim().Length > 0)
										{
											badChars.Add(match.Value);
										}
									}

									warningMsg = string.Format("\n[INVALID_EXPRESSION_FORMAT]\nThe expression contains unaccepted characters: {0}\n\n" +
										"Value range for Result Key variable: 'a' to 'z' (lowercase only)\n" +
										"Accepted operator keys: +, -, *, /, (, ), ^\n\n" +
										"Sample Expression: (a+b)*c^d\n", string.Join(" ", badChars.ToArray()));

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}

								// 2. Extract all variables (a-z) and check if their respective ResultKey conditions exist
								System.Text.RegularExpressions.Regex varRegex = new System.Text.RegularExpressions.Regex(@"[a-z]");
								System.Text.RegularExpressions.MatchCollection varMatches = varRegex.Matches(expressionVal);

								List<string> missingKeys = new List<string>();
								List<string> checkedVars = new List<string>();

								foreach (System.Text.RegularExpressions.Match match in varMatches)
								{
									string varName = match.Value;
									if (checkedVars.Contains(varName)) continue; // Skip duplicates (e.g., 'a' in "a+a")
									checkedVars.Add(varName);

									string reqResultKey = "ResultKey_" + varName;
									bool keyExists = false;

									// Use the dynamic router to check if the condition exists in the current scope
									if (conditionObj.ParentType == typeof(ControlItem))
									{
										keyExists = FT_TestConditionManager.ControlItemConditionExists(flowItemName, reqResultKey);
									}
									else if (conditionObj.ParentType == typeof(TestParameter))
									{
										keyExists = FT_TestConditionManager.TestParameterConditionExists(flowItemName, parentName, reqResultKey);
									}
									else if (conditionObj.ParentType == typeof(ControlStep) || conditionObj.ParentType == typeof(TestStep))
									{
										keyExists = FT_TestConditionManager.FlowStepConditionExists(flowItemName, parentName, reqResultKey);
									}

									if (!keyExists)
									{
										missingKeys.Add(reqResultKey);
									}
								}

								// 3. Throw error if any required ResultKey conditions are missing
								if (missingKeys.Count > 0)
								{
									warningMsg = string.Format("\n[MISSING_RESULT_KEYS]\nThe expression uses variables that lack corresponding ResultKey definitions.\n\n" +
										"Missing Conditions: {0}\n\n" +
										"Please add these missing conditions to the current step to evaluate the expression properly.\n", string.Join(", ", missingKeys.ToArray()));

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}
							}
						}
						#endregion
					}
					#endregion

					#region DMCase Validations
					else if (methodName.Contains("DMCase"))
					{
						if (condName.StartsWith("MeasureMode") || condName.StartsWith("SenseMode"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 1)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_MODE]\nValue must be 0 or 1.\n";
								return false;
							}
						}
						else if (condName.StartsWith("Nplc"))
						{
							double val = Convert.ToDouble(conditionObj.Value);
							if (val < 0.001 || val > 10) // Standard NPLC bounds
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_NPLC]\nNPLC must be between 0.001 and 10.\n";
								return false;
							}
						}
						else if (condName.StartsWith("PinDirection") || condName.StartsWith("Logic") || condName.StartsWith("PinStatusSelect"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 1)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_STATE]\nValue must be 0 or 1.\n";
								return false;
							}
						}
						else if (condName.StartsWith("Select"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 19 || val > 22)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_TRIGGER]\nSoft trigger constants must be between 19 and 22.\n";
								return false;
							}
						}
						else if (condName.StartsWith("Option"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 3)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_MODE]\nTrigger Mode constants must be between 0 and 3.\n";
								return false;
							}
						}
						else if (condName.StartsWith("IgnoreTriggerCount"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 15)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_COUNT]\nIgnore Trigger Count must be between 0 and 15.\n";
								return false;
							}
						}
					}
					#endregion

					#region IOMCase Validations
					else if (methodName.Contains("IOMCase"))
					{
						if (condName.StartsWith("PinLogic") || condName.StartsWith("PortDirection"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 1)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_STATE]\nValue must be 0 or 1.\n";
								return false;
							}
						}
						else if (condName.StartsWith("PortLogic"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 255)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_PORT_LOGIC]\nIOMCase PortLogic must be between 0 and 255.\n";
								return false;
							}
						}
						else if (condName.StartsWith("ModuleVioMode"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 2)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_MODE]\nModuleVioMode must be 0 (3.3V), 1 (5V), or 2 (External).\n";
								return false;
							}
						}
					}
					#endregion

					#region CMCase Validations
					else if (methodName.Contains("CMCase"))
					{
						if (condName.StartsWith("Pin") && !condName.StartsWith("PinLogic"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 9)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_PIN]\nCMCase Pin index must be between 0 and 9.\n";
								return false;
							}
						}
						else if (condName.StartsWith("PinLogic"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 1)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_STATE]\nPinLogic must be 0 or 1.\n";
								return false;
							}
						}
						else if (condName.StartsWith("PortLogic"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 1023)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_PORT_LOGIC]\nCMCase PortLogic for CMDrivePort must be between 0 and 1023.\n";
								return false;
							}
						}
						else if (condName.StartsWith("PortLogic"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 1)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_DIRECTION]\nCMCase PortLogic direction must be 0 (Input) or 1 (Output).\n";
								return false;
							}
						}
						else if (condName.StartsWith("TriggerEnable") || condName.StartsWith("TriggerDirection"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 255)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_TRIGGER]\nTrigger Enable/Direction bits must be between 0 and 255.\n";
								return false;
							}
						}
					}
					#endregion

					#region RFCase Validations
					else if (methodName.Contains("RFCase"))
					{
						if (condName.StartsWith("SourceFreq") || condName.StartsWith("MeasureFreq"))
						{
							double val = Convert.ToDouble(conditionObj.Value);
							if (val <= 0)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_FREQUENCY]\nFrequency must be greater than 0 MHz.\n";
								return false;
							}
						}
						else if (condName.StartsWith("PlayBackMode") || condName.StartsWith("TrigPolarity") || condName.StartsWith("autoConfigSetup"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 1)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_STATE]\nValue must be 0 or 1.\n";
								return false;
							}
						}
						else if (condName.StartsWith("FilterOption"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 3)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_OPTION]\nFilterOption must be between 0 and 3.\n";
								return false;
							}
						}
						else if (condName.StartsWith("WlanModulationStandard"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 8)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_MODULATION]\nWlanModulationStandard must be between 0 and 8.\n";
								return false;
							}
						}
						else if (condName.StartsWith("TrigDestination"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 8)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_DESTINATION]\nTrigDestination must be between 0 and 8.\n";
								return false;
							}
						}
						else if (condName.StartsWith("TrigOption"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 4)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_OPTION]\nTrigOption must be between 0 and 4.\n";
								return false;
							}
						}
						else if (condName.StartsWith("TrigSource"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 9)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_SOURCE]\nTrigSource must be between 0 and 9.\n";
								return false;
							}
						}
						else if (condName.StartsWith("SampleRate"))
						{
							double val = Convert.ToDouble(conditionObj.Value);
							if (val <= 0)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_SAMPLERATE]\nSampleRate must be greater than 0 Hz.\n";
								return false;
							}
						}
						else if (condName.StartsWith("PeakPercentage"))
						{
							double val = Convert.ToDouble(conditionObj.Value);
							if (val < 0 || val > 100)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_PERCENTAGE]\nPeakPercentage must be between 0 and 100%.\n";
								return false;
							}
						}
						else if (condName.StartsWith("NumberAveraging"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val <= 0)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_AVERAGING]\nAveraging count must be greater than 0.\n";
								return false;
							}
						}
						else if (condName.StartsWith("ServoTolerance"))
						{
							double val = Convert.ToDouble(conditionObj.Value);
							if (val <= 0)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_TOLERANCE]\nServoTolerance must be greater than 0 dB.\n";
								return false;
							}
						}
					}
					#endregion

					else
					{
						//	// If not evaluating a strict TestItem property, fail validation.
						conditionObj.ValidationResult.IsValidatedSuccess = false;
						conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_CONDITION]\n Condition Name " + condName + " is not expected, remove or refer to the Configuration File User Manual. \n";
						return false;
					}

					// If not evaluating a unknown property, pass validation.
					conditionObj.ValidationResult.IsValidatedSuccess = true;
					return true;
				}
				// If not evaluating a unknown property, pass validation.
				conditionObj.ValidationResult.IsValidatedSuccess = true;
				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(String.Format("Run time unhandled error has occurred in the application!\nException Message = {0}", ex.Message), "Exception", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				throw new Aemulus.Tech.Flow.AlarmException(String.Format("Run time unhandled error has occurred in the application.\nException Message = {0}", ex.Message), ex);
			}
		}

		// Prevents the user from accidentally assigning reserved system bins to standard rules.
		public bool ValidateBinSorterRules(Site site, Aemulus.Tech.Flow.BinSorterRuleCollection binSorterRule)
		{
			uint SystemAlarmBin = 2999, systemUndefinedBin = 2998, systemAbortBin = 2997;

			foreach (BinSorterRule binrule in binSorterRule)
			{
				if (!binrule.Bypass)
				{
					if (binrule.SoftBin.ID == SystemAlarmBin || binrule.SoftBin.ID == systemUndefinedBin || binrule.SoftBin.ID == systemAbortBin)
					{
						string binrulecriteriastring = string.Empty;
						binrulecriteriastring += "HardBin[" + binrule.SoftBin.HardBin.ToString() + "] SoftBin[" + binrule.SoftBin.ID.ToString() + "] Type[" + binrule.Type + "]";
						binrulecriteriastring += Environment.NewLine;
						binrulecriteriastring += string.Format("Rule Type [{0}]\n", binrule.Operation);

						if (binrule.Settings.Count != 0 || binrule.Operation == "ANY" || binrule.Operation == "ALL")
						{
							if (!binrule.ForTestItem)
							{
								foreach (Aemulus.Tech.Flow.BinSorterRuleSetting setting in binrule.Settings)
								{
									setting.ParentRuleName = binrule.Name;
									binrulecriteriastring += string.Concat(setting.TestParameter.FullDisplayName, " = ", setting.PassFail.ToString() + ",");
								}
							}
							else
							{
								TestParameterPassFail status = (TestParameterPassFail)Enum.Parse(typeof(TestParameterPassFail), binrule.Status.ToString());
								foreach (TestItem ti in binrule.TiList)
								{
									binrulecriteriastring += string.Concat(ti.Name, " = ", status);
								}
							}

							if ((binrule.SoftBin.ID == SystemAlarmBin))
							{
								MessageBox.Show(string.Format("Alert:\n\nThe selected bin rule assigned with softbin '{0}' [{1}] is invalid.\nBin {2} is designated exclusively for system alarms.\nPlease choose a different bin for your selection.\n\nCriteria:\n{3}",
								SystemAlarmBin, binrule.SoftBin.Description, SystemAlarmBin, binrulecriteriastring), "Bin Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
							}
							else if (binrule.SoftBin.ID == systemUndefinedBin)
							{
								MessageBox.Show(string.Format("Alert:\n\nThe selected bin rule assigned with softbin '{0}' [{1}] is invalid.\nBin {2} is designated exclusively for Undefined.\nPlease choose a different bin for your selection.\n\nCriteria:\n{3}",
								systemUndefinedBin, binrule.SoftBin.Description, systemUndefinedBin, binrulecriteriastring), "Bin Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
							}
							else if (binrule.SoftBin.ID == systemAbortBin)
							{
								MessageBox.Show(string.Format("Alert:\n\nThe selected bin rule assigned with softbin '{0}' [{1}] is invalid.\nBin {2} is designated exclusively for system abort.\nPlease choose a different bin for your selection.\n\nCriteria:\n{3}",
								systemAbortBin, binrule.SoftBin.Description, systemAbortBin, binrulecriteriastring), "Bin Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
							}

							return false;
						}
					}
				}
			}
			return true;
		}
	}
}

/*
 * [2026-08-25][Zhi Kean, v1.0.0.0]
 * Initial release for RF test library REV2P0, mirrored from 5600 Validator v1.0.3.1
 * 
 */
