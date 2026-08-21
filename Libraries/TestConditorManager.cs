using System;
using Aemulus.Tech.Flow;
using System.Collections.Generic;
using Aemulus.Tech.Flow.FlowValidator;
using Aemulus.Hardware;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using System.Diagnostics;

namespace Aemulus.AMB7600.TestConditionValidator
{
	public class FT_TestConditionManager : IFlowConditions
	{
		private bool _enabled = true;
        public static Site __site__ = null;
		public static string GlobalAmapFilePath = string.Empty;

		public bool IsEnabled
		{
			get { return _enabled; }
			set { _enabled = true; }
		}

		#region --- CONTROL STEP MACROS ---
		public static bool FlowStepConditionExists(string flowItemName ,string flowStepName , string conditionName)
		{
			// Safely check if the site and flow item exist in the current editor context
			if (__site__ != null)
			{
				return __site__.Flow.FlowItems[flowItemName].FlowSteps[flowStepName].Conditions.ContainsKey(conditionName);
				
			}
			return false;
		}

		public static string FlowStepConditionCast(string flowItemName ,string flowStepName, string conditionName)
		{
			// Safely check if the site and flow item exist in the current editor context
			if (__site__ != null)
			{
				return __site__.Flow.FlowItems[flowItemName].FlowSteps[flowStepName].Conditions[conditionName][__site__].Value as string;
			}
			return null;
		}
		#endregion

		#region --- TEST PARAMETER MACROS ---
		public static bool TestParameterConditionExists(string flowItemName, string tpName, string conditionName)
		{
			if (__site__ != null)
			{
				TestItem testItem = __site__.Flow.FlowItems[flowItemName] as TestItem;
				return testItem.TestParameters[tpName].Conditions.ContainsKey(conditionName);
			}
			return false;
		}

		public static string TestParameterConditionCast(string flowItemName, string tpName, string conditionName)
		{
			if (__site__ != null)
			{
				TestItem testItem = __site__.Flow.FlowItems[flowItemName] as TestItem;
				return testItem.TestParameters[tpName].Conditions[conditionName][__site__].Value as string;
			}
			return null;
		}
		#endregion

		#region --- CONTROL ITEM MACROS ---
		public static bool ControlItemConditionExists(string flowItemName, string conditionName)
		{
			if (__site__ != null)
			{
				return __site__.Flow.FlowItems[flowItemName].Conditions.ContainsKey(conditionName);
			}
			return false;
		}

		public static string ControlItemConditionCast(string flowItemName, string conditionName)
		{
			if (__site__ != null)
			{ 
				return __site__.Flow.FlowItems[flowItemName].Conditions[conditionName][__site__].Value as string;
			}
			return null;
		}
		#endregion

		// Global / App-Wide Conditions
		public List<FlowValidationCustomProperty> ConditionsToAdd(Flow flow)
		{
			//assume single test site for wsh5600 project 
			__site__ = flow.FlowEngine.Sites[0];

			if (flow != null && flow.FlowEngine != null && flow.FlowEngine.Recipes.Count > 0)
			{
				// This grabs the exact .amap file assigned to the current recipe in the editor
				GlobalAmapFilePath = flow.FlowEngine.Recipes[0].ResourceMappingFilePath;
			}

			List<FlowValidationCustomProperty> __condtoadd__ = new List<FlowValidationCustomProperty>();

			if (!flow.Conditions.ContainsKey("AMB7600_DebugMode"))
			{
				__condtoadd__.Add(CreateCondition("AMB7600_DebugMode", DataType.Boolean, false, "Set True to enable AMB7600 library debug logging, else False to disable."));
			}

			return __condtoadd__;
		}

		// Dynamically add conditions based on selected method
		public FlowItemValidationAddCollection ConditionsToAdd(FlowItemValidationAddCollection itemCollection)
		{
			AFlowItem _currentFlowItem = itemCollection.CurrentFlowItem;

			if (_currentFlowItem is TestItem)
			{
				#region "Not in use"
				//string methodName = ((ManagedLoader)_currentFlowItem.Loader).MethodName;

				//// Loop through TestParameters to inject conditions
				//foreach (TestParameter tp in ((TestItem)_currentFlowItem).TestParameters)
				//{
				//	#region DCCase Test Methods
				//	if (methodName.Contains("DCCase_OS"))
				//	{
				//		if (!tp.Conditions.ContainsKey("PinMeasure")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("PinMeasure", DataType.String, "VDD", "Pin to Measure."));
				//		if (!tp.Conditions.ContainsKey("DriveCurrent")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("DriveCurrent", DataType.Double, 0.001, "Drive Current."));
				//		if (!tp.Conditions.ContainsKey("ClampVoltage")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ClampVoltage", DataType.Double, 3.3, "Clamp Voltage."));
				//		if (!tp.Conditions.ContainsKey("Delay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Delay", DataType.Double, 0.002, "Delay in seconds."));
				//	}
				//	else if (methodName.Contains("DCCase_MeasureCurrent") || methodName.Contains("DCTest_MeasureVoltage"))
				//	{
				//		if (!tp.Conditions.ContainsKey("PinMeasure")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("PinMeasure", DataType.String, "VDD", "Pin to Measure."));
				//		if (!tp.Conditions.ContainsKey("WaitSecond")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("WaitSecond", DataType.Double, 0.002, "Wait in seconds."));
				//	}
				//	else if (methodName.Contains("DCCase_AMMeasureBurstCurrent"))
				//	{
				//		if (!tp.Conditions.ContainsKey("PinMeasure")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("PinMeasure", DataType.String, "VDD", "Pin to Measure."));
				//		if (!tp.Conditions.ContainsKey("Duration")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Duration", DataType.Double, 0.02, "Duration in seconds."));
				//		if (!tp.Conditions.ContainsKey("PeakPercentage")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("PeakPercentage", DataType.Double, 50.0, "Peak Percentage (0~100%)."));
				//	}
				//	else if (methodName.Contains("DCCase_AMMeasureBurstVoltage"))
				//	{
				//		if (!tp.Conditions.ContainsKey("PinAlias")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("PinAlias", DataType.String, "VDD", "Pin Alias."));
				//		if (!tp.Conditions.ContainsKey("Duration")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Duration", DataType.Double, 0.02, "Duration in seconds."));
				//		if (!tp.Conditions.ContainsKey("PeakPercentage")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("PeakPercentage", DataType.Double, 50.0, "Peak Percentage (0~100%)."));
				//	}
				//	else if (methodName.Contains("DCCase_DifferentialResult"))
				//	{
				//		if (!tp.Conditions.ContainsKey("ResultKey_a")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultKey_a", DataType.String, "Pre_Leakage", "Result Key A."));
				//		if (!tp.Conditions.ContainsKey("ResultKey_b")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultKey_b", DataType.String, "Post_Leakage", "Result Key B."));
				//		if (!tp.Conditions.ContainsKey("Expression")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Expression", DataType.String, "b-(a+1)", "Expression Formula."));
				//		if (!tp.Conditions.ContainsKey("ResultKey_c")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultKey_c", DataType.String, "", "Optional Result Key C."));
				//		if (!tp.Conditions.ContainsKey("ResultKey_d")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultKey_d", DataType.String, "", "Optional Result Key D."));
				//	}
				//	#endregion

				//	#region DMCase Test Methods
				//	if (methodName.Contains("DMCase_MIPIReadVector"))
				//	{
				//		if (!tp.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ModuleAlias", DataType.String, "DM483e", "Module Alias."));
				//		if (!tp.Conditions.ContainsKey("VectorFileName")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("VectorFileName", DataType.String, "", "Name of the vector file (.pbin)."));
				//		if (!tp.Conditions.ContainsKey("DataPinAlias")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("DataPinAlias", DataType.String, "SDATA", "Data Pin Alias."));
				//		if (!tp.Conditions.ContainsKey("ChannelInputDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ChannelInputDelay", DataType.Double, 0.0, "Channel Input Delay."));

				//		// Optional Sweep Operation parameters
				//		if (!tp.Conditions.ContainsKey("SweepOperation")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SweepOperation", DataType.Boolean, false, "Enable Sweep Operation."));
				//		if (!tp.Conditions.ContainsKey("StartChannelInputDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StartChannelInputDelay", DataType.Double, 0.0, "Start Channel Input Delay."));
				//		if (!tp.Conditions.ContainsKey("StopChannelInputDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StopChannelInputDelay", DataType.Double, 30.0, "Stop Channel Input Delay."));
				//		if (!tp.Conditions.ContainsKey("IncrementChannelInputDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("IncrementChannelInputDelay", DataType.Double, 1.0, "Increment Channel Input Delay."));
				//	}
				//	#endregion

				//	#region IOMCase Methods
				//	else if (methodName.Contains("IOMCase_DIODrivePin"))
				//	{
				//		if (!tp.Conditions.ContainsKey("PinAlias"))
				//			itemCollection.AddToTestParameter(tp.ID, CreateCondition("PinAlias", DataType.String, "DIO1", "Specifies the Pin Alias."));

				//		if (!tp.Conditions.ContainsKey("PinLogic"))
				//			itemCollection.AddToTestParameter(tp.ID, CreateCondition("PinLogic", DataType.Int32, 0, "Pin Logic Level (0 or 1)."));
				//	}
				//	else if (methodName.Contains("IOMCase_DIODrivePort"))
				//	{
				//		if (!tp.Conditions.ContainsKey("PortAlias"))
				//			itemCollection.AddToTestParameter(tp.ID, CreateCondition("PortAlias", DataType.String, "Port1", "Specifies the Port Alias."));

				//		if (!tp.Conditions.ContainsKey("PortLogic"))
				//			itemCollection.AddToTestParameter(tp.ID, CreateCondition("PortLogic", DataType.Int32, 0, "Port Logic Value (0~255)."));
				//	}
				//	#endregion

				//	#region RFCase Test Methods
				//	else if (methodName.Contains("RFCase_MeasureChannelFast"))
				//	{
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureDelay", DataType.Double, 0.005, "Measure Delay (s)."));
				//		if (!tp.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("FilterOption", DataType.Int32, 3, "0:HP1, 1:HPF2, 2:HPF3, 3:BYPASS."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Output Board Loss Item."));
				//		if (!tp.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Attenuation."));
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_MeasureChannelIQ"))
				//	{
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("SampleRate")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SampleRate", DataType.Double, 100000.0, "Sample Rate (Hz)."));
				//		if (!tp.Conditions.ContainsKey("SampleSize")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SampleSize", DataType.Int32, 1000, "Sample Size."));
				//		if (!tp.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureDelay", DataType.Double, 0.005, "Measure Delay (s)."));
				//		if (!tp.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("FilterOption", DataType.Int32, 3, "0:HP1, 1:HPF2, 2:HPF3, 3:BYPASS."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Output Board Loss Item."));
				//		if (!tp.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Attenuation."));
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_MeasureChannel"))
				//	{
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureDelay", DataType.Double, 0.005, "Measure Delay (s)."));
				//		if (!tp.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("FilterOption", DataType.Int32, 3, "0:HP1, 1:HPF2, 2:HPF3, 3:BYPASS."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Output Board Loss Item."));
				//		if (!tp.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Attenuation."));
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_MeasureIIP3"))
				//	{
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("TwoToneFrequencySpacing")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("TwoToneFrequencySpacing", DataType.Double, 1.0, "Spacing (MHz)."));
				//		if (!tp.Conditions.ContainsKey("SampleRate")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SampleRate", DataType.Double, 100000.0, "Sample Rate (Hz)."));
				//		if (!tp.Conditions.ContainsKey("SampleSize")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SampleSize", DataType.Int32, 1000, "Sample Size."));
				//		if (!tp.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureDelay", DataType.Double, 0.005, "Measure Delay (s)."));
				//		if (!tp.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("FilterOption", DataType.Int32, 3, "0:HP1, 1:HPF2, 2:HPF3, 3:BYPASS."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem_0")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem_0", DataType.String, "MB1_OUT", "Board Loss 0."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem_1")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem_1", DataType.String, "MB1_OUT", "Board Loss 1."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem_2")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem_2", DataType.String, "MB1_OUT", "Board Loss 2."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem_3")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem_3", DataType.String, "MB1_OUT", "Board Loss 3."));
				//		if (!tp.Conditions.ContainsKey("SweepOperation")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SweepOperation", DataType.Boolean, true, "Enable Sweep."));
				//		if (!tp.Conditions.ContainsKey("StartSweepFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StartSweepFreq", DataType.Double, 1998.0, "Start Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("StopSweepFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StopSweepFreq", DataType.Double, 2002.0, "Stop Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("IncrementFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("IncrementFreq", DataType.Double, 0.01, "Increment Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_MeasureBurstPower"))
				//	{
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("TriggerVectorFileName")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("TriggerVectorFileName", DataType.String, "MB1_LPM_Rise", "Trigger Vector File."));
				//		if (!tp.Conditions.ContainsKey("InitVectorFileName")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InitVectorFileName", DataType.String, "MB1_LPM_Init", "Init Vector File."));
				//		if (!tp.Conditions.ContainsKey("DmModuleAlias")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("DmModuleAlias", DataType.String, "DM483e", "DM Module."));
				//		if (!tp.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("SampleRate")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SampleRate", DataType.Double, 100000.0, "Sample Rate (Hz)."));
				//		if (!tp.Conditions.ContainsKey("SampleSize")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SampleSize", DataType.Int32, 1000, "Sample Size."));
				//		if (!tp.Conditions.ContainsKey("PeakPercentage")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("PeakPercentage", DataType.Double, 50.0, "Peak Percentage."));
				//		if (!tp.Conditions.ContainsKey("DelayAfterInitVector")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("DelayAfterInitVector", DataType.Double, 0.001, "Delay (s)."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Board Loss Item."));
				//		if (!tp.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Att."));
				//	}
				//	else if (methodName.Contains("RFCase_MeasureSwitchingTime"))
				//	{
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("TriggerVectorFileName")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("TriggerVectorFileName", DataType.String, "MB1_LPM_Rise", "Trigger Vector File."));
				//		if (!tp.Conditions.ContainsKey("InitVectorFileName")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InitVectorFileName", DataType.String, "MB1_LPM_Init", "Init Vector File."));
				//		if (!tp.Conditions.ContainsKey("DmModuleAlias")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("DmModuleAlias", DataType.String, "DM483e", "DM Module."));
				//		if (!tp.Conditions.ContainsKey("MeasureMode")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureMode", DataType.String, "Fall", "Measure Mode (Fall/Rise)."));
				//		if (!tp.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("SampleRate")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SampleRate", DataType.Double, 100000.0, "Sample Rate (Hz)."));
				//		if (!tp.Conditions.ContainsKey("SampleSize")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SampleSize", DataType.Int32, 1000, "Sample Size."));
				//		if (!tp.Conditions.ContainsKey("DelayAfterInitVector")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("DelayAfterInitVector", DataType.Double, 0.001, "Delay (s)."));
				//		if (!tp.Conditions.ContainsKey("ThresholdUncertainty")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ThresholdUncertainty", DataType.Double, 0.0, "Threshold Uncertainty."));
				//		if (!tp.Conditions.ContainsKey("DigitizerTriggerDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("DigitizerTriggerDelay", DataType.Double, 0.0, "Digitizer Trigger Delay."));
				//		if (!tp.Conditions.ContainsKey("NumberAveragingInit")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("NumberAveragingInit", DataType.Int32, 10, "Averaging Init."));
				//		if (!tp.Conditions.ContainsKey("NumberAveragingFinal")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("NumberAveragingFinal", DataType.Int32, 10, "Averaging Final."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Board Loss Item."));
				//	}
				//	else if (methodName.Contains("RFCase_MeasureSParamIQ"))
				//	{
				//		if (!tp.Conditions.ContainsKey("Channel_0")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Channel_0", DataType.String, "RF5", "Channel 0."));
				//		if (!tp.Conditions.ContainsKey("Channel_1")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Channel_1", DataType.String, "RF6", "Channel 1."));
				//		if (!tp.Conditions.ContainsKey("SourcePower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourcePower", DataType.Double, -10.0, "Source Power (dBm)."));
				//		if (!tp.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasurePower", DataType.Double, 0.0, "Measure Power (dBm)."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("SampleRate")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SampleRate", DataType.Double, 100000.0, "Sample Rate (Hz)."));
				//		if (!tp.Conditions.ContainsKey("SampleSize")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SampleSize", DataType.Int32, 1000, "Sample Size."));
				//		if (!tp.Conditions.ContainsKey("PreAmpOn")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("PreAmpOn", DataType.Boolean, true, "Pre Amp On."));
				//		if (!tp.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Measure Delay (s)."));
				//		if (!tp.Conditions.ContainsKey("BoardLossItem_0")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("BoardLossItem_0", DataType.String, "MB1_OUT", "Board Loss 0."));
				//		if (!tp.Conditions.ContainsKey("BoardLossItem_1")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("BoardLossItem_1", DataType.String, "MB1_OUT", "Board Loss 1."));
				//		if (!tp.Conditions.ContainsKey("ExtAtt_1")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ExtAtt_1", DataType.Double, 0.0, "Ext Att 1."));
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "S11_Re", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_MeasureSParam"))
				//	{
				//		if (!tp.Conditions.ContainsKey("Channel_0")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Channel_0", DataType.String, "RF5", "Channel 0."));
				//		if (!tp.Conditions.ContainsKey("Channel_1")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Channel_1", DataType.String, "RF6", "Channel 1."));
				//		if (!tp.Conditions.ContainsKey("SourcePower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourcePower", DataType.Double, -10.0, "Source Power (dBm)."));
				//		if (!tp.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasurePower", DataType.Double, 0.0, "Measure Power (dBm)."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Measure Delay (s)."));
				//		if (!tp.Conditions.ContainsKey("BoardLossItem_0")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("BoardLossItem_0", DataType.String, "MB1_OUT", "Board Loss 0."));
				//		if (!tp.Conditions.ContainsKey("BoardLossItem_1")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("BoardLossItem_1", DataType.String, "MB1_OUT", "Board Loss 1."));
				//		if (!tp.Conditions.ContainsKey("ExtAtt_1")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ExtAtt_1", DataType.Double, 0.0, "Ext Att 1."));
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "S11_Re", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_P1dB_DirectSearch"))
				//	{
				//		if (!tp.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("ReferenceGainItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ReferenceGainItem", DataType.String, "PowerServoBinarySearch_Gain", "Reference Gain Item."));
				//		if (!tp.Conditions.ContainsKey("TargetPoutP1dbMin")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("TargetPoutP1dbMin", DataType.Double, 29.5, "Target Pout."));
				//		if (!tp.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter Option."));
				//		if (!tp.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceAttenuation", DataType.Double, 0.0, "Source Attenuation."));
				//		if (!tp.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Measure Delay."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Output Board Loss."));
				//		if (!tp.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Att."));
				//		if (!tp.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "Input Ext Att."));
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_P1dB_BinarySearch"))
				//	{
				//		if (!tp.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("Gain")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Gain", DataType.Double, 28.0, "Gain (dB)."));
				//		if (!tp.Conditions.ContainsKey("StartSourceLevel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StartSourceLevel", DataType.Double, -6.0, "Start Source."));
				//		if (!tp.Conditions.ContainsKey("StopSourceLevel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StopSourceLevel", DataType.Double, 0.0, "Stop Source."));
				//		if (!tp.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter Option."));
				//		if (!tp.Conditions.ContainsKey("MaxServoCount")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MaxServoCount", DataType.Double, 10.0, "Max Servo Count."));
				//		if (!tp.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceAttenuation", DataType.Double, 0.0, "Source Attenuation."));
				//		if (!tp.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Measure Delay."));
				//		if (!tp.Conditions.ContainsKey("ServoTolerance")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ServoTolerance", DataType.Double, 0.05, "Servo Tolerance."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem", DataType.String, "HB_TRX2", "Output Board Loss."));
				//		if (!tp.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputBoardLossItem", DataType.String, "HB_OUT2", "Input Board Loss."));
				//		if (!tp.Conditions.ContainsKey("ReferenceGainItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ReferenceGainItem", DataType.String, "PowerServoBinarySearch_Gain", "Reference Gain Item."));
				//		if (!tp.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Att."));
				//		if (!tp.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "Input Ext Att."));
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_PowerServo_BinarySearch"))
				//	{
				//		if (!tp.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("TargetPout")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("TargetPout", DataType.Double, 25.0, "Target Pout."));
				//		if (!tp.Conditions.ContainsKey("StartSourceLevel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StartSourceLevel", DataType.Double, -6.0, "Start Source."));
				//		if (!tp.Conditions.ContainsKey("StopSourceLevel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StopSourceLevel", DataType.Double, 0.0, "Stop Source."));
				//		if (!tp.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter Option."));
				//		if (!tp.Conditions.ContainsKey("MaxServoCount")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MaxServoCount", DataType.Double, 10.0, "Max Servo Count."));
				//		if (!tp.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceAttenuation", DataType.Double, 0.0, "Source Attenuation."));
				//		if (!tp.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Measure Delay."));
				//		if (!tp.Conditions.ContainsKey("ServoTolerance")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ServoTolerance", DataType.Double, 0.05, "Servo Tolerance."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem", DataType.String, "HB_TRX2", "Output Board Loss."));
				//		if (!tp.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputBoardLossItem", DataType.String, "HB_OUT2", "Input Board Loss."));
				//		if (!tp.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Att."));
				//		if (!tp.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "Input Ext Att."));
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_PowerServo_LinearSearch"))
				//	{
				//		if (!tp.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("TargetPout")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("TargetPout", DataType.Double, 25.0, "Target Pout."));
				//		if (!tp.Conditions.ContainsKey("StartSourceLevel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StartSourceLevel", DataType.Double, -6.0, "Start Source."));
				//		if (!tp.Conditions.ContainsKey("StopSourceLevel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StopSourceLevel", DataType.Double, 0.0, "Stop Source."));
				//		if (!tp.Conditions.ContainsKey("SourceIncrement")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceIncrement", DataType.Double, 0.1, "Source Increment."));
				//		if (!tp.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter Option."));
				//		if (!tp.Conditions.ContainsKey("MaxServoCount")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MaxServoCount", DataType.Double, 10.0, "Max Servo Count."));
				//		if (!tp.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceAttenuation", DataType.Double, 0.0, "Source Attenuation."));
				//		if (!tp.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Measure Delay."));
				//		if (!tp.Conditions.ContainsKey("ServoTolerance")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ServoTolerance", DataType.Double, 0.05, "Servo Tolerance."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem", DataType.String, "HB_TRX2", "Output Board Loss."));
				//		if (!tp.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputBoardLossItem", DataType.String, "HB_OUT2", "Input Board Loss."));
				//		if (!tp.Conditions.ContainsKey("SweepOperation")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SweepOperation", DataType.Boolean, true, "Sweep Operation."));
				//		if (!tp.Conditions.ContainsKey("TypGainSweepOperation")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("TypGainSweepOperation", DataType.Double, 28.0, "Typ Gain Sweep Operation."));
				//		if (!tp.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Att."));
				//		if (!tp.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "Input Ext Att."));
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_PowerServo"))
				//	{
				//		if (!tp.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("Gain")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Gain", DataType.Double, 28.0, "Gain (dB)."));
				//		if (!tp.Conditions.ContainsKey("TargetPout")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("TargetPout", DataType.Double, 25.0, "Target Pout."));
				//		if (!tp.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter Option."));
				//		if (!tp.Conditions.ContainsKey("MaxServoCount")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MaxServoCount", DataType.Double, 10.0, "Max Servo Count."));
				//		if (!tp.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceAttenuation", DataType.Double, 0.0, "Source Attenuation."));
				//		if (!tp.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Measure Delay."));
				//		if (!tp.Conditions.ContainsKey("ServoTolerance")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ServoTolerance", DataType.Double, 0.05, "Servo Tolerance."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem", DataType.String, "HB_TRX2", "Output Board Loss."));
				//		if (!tp.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputBoardLossItem", DataType.String, "HB_OUT2", "Input Board Loss."));
				//		if (!tp.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Att."));
				//		if (!tp.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "Input Ext Att."));
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_ReadEvmAsync"))
				//	{
				//		// No conditions
				//	}
				//	else if (methodName.Contains("RFCase_ReadEvm"))
				//	{
				//		// No conditions
				//	}
				//	else if (methodName.Contains("RFCase_ReadSemAsyn"))
				//	{
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "SemData_0", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_ReadSem"))
				//	{
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "SemData_0", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_WlanPowerServo"))
				//	{
				//		if (!tp.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("Freq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Freq", DataType.Double, 2000.0, "Freq."));
				//		if (!tp.Conditions.ContainsKey("SourcePin")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourcePin", DataType.Double, -20.0, "Source Pin."));
				//		if (!tp.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasurePower", DataType.Double, -28.0, "Measure Power."));
				//		if (!tp.Conditions.ContainsKey("TargetPower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("TargetPower", DataType.Double, -30.0, "Target Power."));
				//		if (!tp.Conditions.ContainsKey("ServoEnable")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ServoEnable", DataType.Boolean, true, "Servo Enable."));
				//		if (!tp.Conditions.ContainsKey("WlanModulationStandard")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("WlanModulationStandard", DataType.Int32, 2, "Modulation Std."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem", DataType.String, "HB_TRX2", "Output Loss."));
				//		if (!tp.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputBoardLossItem", DataType.String, "HB_OUT2", "Input Loss."));
				//		if (!tp.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Att."));
				//		if (!tp.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "Input Ext Att."));
				//		if (!tp.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceAttenuation", DataType.Double, 0.0, "Source Attenuation."));
				//		if (!tp.Conditions.ContainsKey("ServoTolerance")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ServoTolerance", DataType.Double, 0.05, "Tolerance."));
				//		if (!tp.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Delay."));
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
				//	}
				//	else if (methodName.Contains("RFCase_WlanResidualEVM"))
				//	{
				//		if (!tp.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("StartFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StartFreq", DataType.Double, 2400.0, "Start Freq."));
				//		if (!tp.Conditions.ContainsKey("StopFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StopFreq", DataType.Double, 2500.0, "Stop Freq."));
				//		if (!tp.Conditions.ContainsKey("IncrementFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("IncrementFreq", DataType.Double, 100.0, "Increment Freq."));
				//		if (!tp.Conditions.ContainsKey("StartTargetPower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StartTargetPower", DataType.Double, -10.0, "Start Target Power."));
				//		if (!tp.Conditions.ContainsKey("StopTargetPower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StopTargetPower", DataType.Double, 0.0, "Stop Target Power."));
				//		if (!tp.Conditions.ContainsKey("IncrementTargetPower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("IncrementTargetPower", DataType.Double, 1.0, "Inc Target Power."));
				//		if (!tp.Conditions.ContainsKey("StartMeasureLevel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StartMeasureLevel", DataType.Double, 0.0, "Start Measure Level."));
				//		if (!tp.Conditions.ContainsKey("StopMeasureLevel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StopMeasureLevel", DataType.Double, 20.0, "Stop Measure Level."));
				//		if (!tp.Conditions.ContainsKey("IncrementMeasureLevel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("IncrementMeasureLevel", DataType.Double, 5.0, "Inc Measure Level."));
				//		if (!tp.Conditions.ContainsKey("StartSourceAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StartSourceAtt", DataType.Double, 0.0, "Start Source Att."));
				//		if (!tp.Conditions.ContainsKey("StopSourceAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("StopSourceAtt", DataType.Double, 10.0, "Stop Source Att."));
				//		if (!tp.Conditions.ContainsKey("IncrementSourceAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("IncrementSourceAtt", DataType.Double, 10.0, "Inc Source Att."));
				//		if (!tp.Conditions.ContainsKey("WlanModulationStandard")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("WlanModulationStandard", DataType.Int32, 2, "WLAN Mod."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem", DataType.String, "HB_TRX2", "Output Loss."));
				//		if (!tp.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputBoardLossItem", DataType.String, "HB_OUT2", "Input Loss."));
				//		if (!tp.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Att."));
				//		if (!tp.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "Input Ext Att."));
				//		if (!tp.Conditions.ContainsKey("ServoTolerance")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ServoTolerance", DataType.Double, 0.05, "Tolerance."));
				//		if (!tp.Conditions.ContainsKey("Setting_0")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Setting_0", DataType.Int32, 1, "Setting 0."));
				//		if (!tp.Conditions.ContainsKey("Setting_1")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Setting_1", DataType.Int32, 0, "Setting 1."));
				//		if (!tp.Conditions.ContainsKey("Setting_2")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Setting_2", DataType.Int32, 1, "Setting 2."));
				//		if (!tp.Conditions.ContainsKey("Setting_3")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Setting_3", DataType.Int32, 1, "Setting 3."));
				//		if (!tp.Conditions.ContainsKey("Setting_4")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("Setting_4", DataType.Int32, 0, "Setting 4."));
				//	}
				//	else if (methodName.Contains("RFCase_WoferMeasureChannel"))
				//	{
				//		if (!tp.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
				//		if (!tp.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
				//		if (!tp.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
				//		if (!tp.Conditions.ContainsKey("MeasureMode")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureMode", DataType.String, "Bypass", "Measure Mode."));
				//		if (!tp.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureDelay", DataType.Double, 0.005, "Delay."));
				//		if (!tp.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter."));
				//		if (!tp.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Output Loss."));
				//		if (!tp.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Att."));
				//		if (!tp.Conditions.ContainsKey("MeasureIQ")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureIQ", DataType.Boolean, true, "Measure IQ."));
				//		if (!tp.Conditions.ContainsKey("SampleRate")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SampleRate", DataType.Double, 100000.0, "Sample Rate."));
				//		if (!tp.Conditions.ContainsKey("SampleSize")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("SampleSize", DataType.Int32, 1000, "Sample Size."));
				//		if (!tp.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestParameter(tp.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result."));
				//	}
				//	#endregion
				#endregion
			
				foreach (AFlowItem fs in ((TestItem)_currentFlowItem).FlowSteps)
				{
					if (fs is ControlStep)
					{
						// Using safe casting for older C# versions
						ControlStep cs = fs as ControlStep;
						if (cs != null)
						{
							string csMethodName = ((ManagedLoader)cs.Loader).MethodName;
							#region DCCase Control Methods
							if (csMethodName.Contains("DCCase_DriveVoltage") || csMethodName.Contains("DCCase_DriveCurrent"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "VDD", "Specifies the Pin Alias."));
								if (!cs.Conditions.ContainsKey("Force")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Force", DataType.Double, 0.0, "Force Value."));
							}
							else if (csMethodName.Contains("DCCase_ClampVoltage") || csMethodName.Contains("DCCase_ClampCurrent"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "VDD", "Specifies the Pin Alias."));
								if (!cs.Conditions.ContainsKey("Clamp")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Clamp", DataType.Double, 3.3, "Clamp Value."));
							}
							else if (csMethodName.Contains("DCCase_SetNPLC"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "VDD", "Specifies the Pin Alias."));
								if (!cs.Conditions.ContainsKey("NPLC")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("NPLC", DataType.Double, 0.02, "NPLC Value."));
							}
							else if (csMethodName.Contains("DCCase_SetPinOnOff"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "VDD", "Specifies the Pin Alias."));
								if (!cs.Conditions.ContainsKey("PinOn")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinOn", DataType.Int32, 1, "0 = Off, 1 = On."));
							}
							else if (csMethodName.Contains("DCCase_AMConfigureTriggerEdgeLevel"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "AM430e_0", "Module Alias."));
								if (!cs.Conditions.ContainsKey("TrigSource")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigSource", DataType.Int32, 0, "Trigger Source."));
								if (!cs.Conditions.ContainsKey("TrigMode")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigMode", DataType.Int32, 0, "Trigger Mode (0-3)."));

								if (csMethodName.Contains("Extra"))
								{
									if (!cs.Conditions.ContainsKey("IgnoreTrigCount")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("IgnoreTrigCount", DataType.Int32, 0, "Ignore Trigger Count."));
								}
							}
							else if (csMethodName.Contains("DCCase_ConfigureTriggerEdgeLevel")) // Assuming Row 28 variant
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "AM430e_0", "Module Alias."));
								if (!cs.Conditions.ContainsKey("InputTerminal")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("InputTerminal", DataType.Int32, 0, "Input Terminal."));
								if (!cs.Conditions.ContainsKey("OutputTerminal")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("OutputTerminal", DataType.Int32, 0, "Output Terminal."));
							}
							else if (csMethodName.Contains("DCCase_DriveSoftwareTrigger"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "AM430e_0", "Module Alias."));
								if (!cs.Conditions.ContainsKey("Select")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Select", DataType.Int32, 19, "Soft trigger constants (19~22)."));
								if (!cs.Conditions.ContainsKey("PulseWidth")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PulseWidth", DataType.Double, 0.001, "Pulse Width in seconds (e.g. 1us to 10ms)."));
							}
							else if (csMethodName.Contains("DCCase_WaitSecond"))
							{
								if (!cs.Conditions.ContainsKey("Delay")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Delay", DataType.Double, 0.002, "Delay in seconds."));
							}
							else if (csMethodName.Contains("DCCase_AMConfigureInputTriggerSelect"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "VDD", "Pin Alias."));
								if (!cs.Conditions.ContainsKey("TrigSource")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigSource", DataType.Int32, 0, "Trigger Source."));
								if (!cs.Conditions.ContainsKey("MeasureDelayAfterTrig")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("MeasureDelayAfterTrig", DataType.Double, 0.0, "Measure Delay After Trigger (0~0.05s)."));
							}
							else if (csMethodName.Contains("DCCase_AMConfigureSMUOutputTriggerPulseWidth"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "VDD", "Pin Alias."));
								if (!cs.Conditions.ContainsKey("PulseWidth")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PulseWidth", DataType.Double, 0.001, "Pulse Width in seconds (1us ~ 50ms)."));
							}
							else if (csMethodName.Contains("DCCase_AMConfigureSMUOutputTriggerDuringSource"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "VDD", "Pin Alias."));
								if (!cs.Conditions.ContainsKey("Level")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Level", DataType.Double, 3.3, "Trigger Level."));
								if (!cs.Conditions.ContainsKey("Range")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Range", DataType.Double, 0.001, "Trigger Range."));
								if (!cs.Conditions.ContainsKey("Mode")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Mode", DataType.Int32, 0, "0: Compare V, 1: Compare I."));
								if (!cs.Conditions.ContainsKey("EdgeSetting")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("EdgeSetting", DataType.Int32, 0, "Trigger Mode Constants (0~3)."));
							}
							else if (csMethodName.Contains("DCCase_AMConfigureSMUOutputTriggerMode"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "VDD", "Pin Alias."));
								if (!cs.Conditions.ContainsKey("TriggerMode")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TriggerMode", DataType.Int32, 0, "Trigger Mode Constants (0~3)."));
							}
							else if (csMethodName.Contains("DCCase_AMConfigureOutputTriggerSelect"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "VDD", "Pin Alias."));
								if (!cs.Conditions.ContainsKey("TriggerOutput")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TriggerOutput", DataType.Int32, 0, "Trigger Output."));
								if (!cs.Conditions.ContainsKey("TriggerDelay")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TriggerDelay", DataType.Double, 0.0, "Trigger Delay (0~0.05s)."));
							}
							#endregion

							#region DMCase Control Methods
							if (csMethodName.Contains("DMCase_DMConfigurePinToVector"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "SCLK", "Pin Alias."));
								if (!cs.Conditions.ContainsKey("DPinLevelSet")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("DPinLevelSet", DataType.Int32, 0, "DPin Level Set."));
								if (!cs.Conditions.ContainsKey("PEAttSet")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PEAttSet", DataType.Int32, 0, "PE Attenuation Set."));
							}
							else if (csMethodName.Contains("DMCase_DMConfigurePinToPMU"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "SCLK", "Pin Alias."));
								if (!cs.Conditions.ContainsKey("MeasureMode")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("MeasureMode", DataType.Int32, 0, "Measure Mode (0: DVCI, 1: DICV)."));
								if (!cs.Conditions.ContainsKey("SenseMode")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SenseMode", DataType.Int32, 0, "Sense Mode (0: Local, 1: Remote)."));
								if (!cs.Conditions.ContainsKey("Compliance")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Compliance", DataType.Double, 1.0, "Compliance limit."));
								if (!cs.Conditions.ContainsKey("DriveValue")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("DriveValue", DataType.Double, 0.0, "Drive value."));
								if (!cs.Conditions.ContainsKey("Nplc")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Nplc", DataType.Double, 0.02, "NPLC."));
							}
							else if (csMethodName.Contains("DMCase_DMConfigurePinToDIO"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "SCLK", "Pin Alias."));
								if (!cs.Conditions.ContainsKey("DPinLevelSet")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("DPinLevelSet", DataType.Int32, 0, "DPin Level Set."));
								if (!cs.Conditions.ContainsKey("PinDirection")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinDirection", DataType.Int32, 0, "Pin Direction (0: Input, 1: Output)."));
							}
							else if (csMethodName.Contains("DMCase_DMLoadVectorFile"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "DM483e", "Module Alias."));
							}
							else if (csMethodName.Contains("DMCase_WriteVector"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "DM483e", "Module Alias."));
								if (!cs.Conditions.ContainsKey("VectorFileName")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("VectorFileName", DataType.String, "", "Vector file name."));
							}
							else if (csMethodName.Contains("DMCase_DMDioModeDrivePin"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "SCLK", "Pin Alias."));
								if (!cs.Conditions.ContainsKey("Logic")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Logic", DataType.Int32, 0, "Drive Logic (0 or 1)."));
							}
							else if (csMethodName.Contains("DMCase_DMDriveSoftwareTrigger"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "DM483e", "Module Alias."));
								if (!cs.Conditions.ContainsKey("Select")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Select", DataType.Int32, 19, "Soft trigger select (19~22)."));
								if (!cs.Conditions.ContainsKey("PulseWidth")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PulseWidth", DataType.Double, 0.001, "Pulse width in seconds."));
							}
							else if (csMethodName.Contains("DMCase_DMMapTriggerIntToTriggerOut"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "DM483e", "Module Alias."));
								if (!cs.Conditions.ContainsKey("InputTerminal")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("InputTerminal", DataType.Int32, 0, "Input Terminal."));
								if (!cs.Conditions.ContainsKey("OutputTerminal")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("OutputTerminal", DataType.Int32, 0, "Output Terminal."));
							}
							else if (csMethodName.Contains("DMCase_DMConfigureTriggerEdgeLevel"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "DM483e", "Module Alias."));
								if (!cs.Conditions.ContainsKey("TriggerEnum")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TriggerEnum", DataType.Int32, 0, "Trigger Enum."));
								if (!cs.Conditions.ContainsKey("Option")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Option", DataType.Int32, 0, "Option (0~3)."));
								if (!cs.Conditions.ContainsKey("IgnoreTriggerCount")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("IgnoreTriggerCount", DataType.Int32, 0, "Ignore Trigger Count (0~15)."));
							}
							else if (csMethodName.Contains("DMCase_DMConfigureInputTriggerSelect"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "DM483e", "Module Alias."));
								if (!cs.Conditions.ContainsKey("TriggerInput")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TriggerInput", DataType.Int32, 0, "Trigger Input."));
								if (!cs.Conditions.ContainsKey("TriggerDelay")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TriggerDelay", DataType.Double, 0.0, "Trigger Delay (0~0.05s)."));
							}
							else if (csMethodName.Contains("DMCase_DMConfigureOutputTriggerSelect"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "DM483e", "Module Alias."));
								if (!cs.Conditions.ContainsKey("TriggerOutput0")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TriggerOutput0", DataType.Int32, 0, "Trigger Output 0."));
								if (!cs.Conditions.ContainsKey("TriggerOutput1")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TriggerOutput1", DataType.Int32, 0, "Trigger Output 1."));
							}
							else if (csMethodName.Contains("DMCase_DMConfigureReadPin_TriggerOutput"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "SCLK", "Pin Alias."));
								if (!cs.Conditions.ContainsKey("PinStatusSelect")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinStatusSelect", DataType.Int32, 0, "Pin Status Select (0: High, 1: Low)."));
							}
							else if (csMethodName.Contains("DMCase_DMCastDPinLevel"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "SCLK", "Pin Alias."));
								if (!cs.Conditions.ContainsKey("VIH")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("VIH", DataType.Double, 1.8, "Input High Voltage."));
								if (!cs.Conditions.ContainsKey("VIL")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("VIL", DataType.Double, 0.0, "Input Low Voltage."));
								if (!cs.Conditions.ContainsKey("VOH")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("VOH", DataType.Double, 0.9, "Output High Voltage."));
								if (!cs.Conditions.ContainsKey("VOL")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("VOL", DataType.Double, 0.7, "Output Low Voltage."));
								if (!cs.Conditions.ContainsKey("IOH")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("IOH", DataType.Double, 0.001, "Output High Current."));
								if (!cs.Conditions.ContainsKey("IOL")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("IOL", DataType.Double, 0.001, "Output Low Current."));
								if (!cs.Conditions.ContainsKey("VCH")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("VCH", DataType.Double, 5.0, "Clamp High Voltage."));
								if (!cs.Conditions.ContainsKey("VCL")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("VCL", DataType.Double, 0.0, "Clamp Low Voltage."));
								if (!cs.Conditions.ContainsKey("VTERM")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("VTERM", DataType.Double, 0.9, "Termination Voltage."));
							}
							else if (csMethodName.Contains("DMCase_DMCastTimingSetPeriod"))
							{
								if (!cs.Conditions.ContainsKey("TimingSetPeriod")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TimingSetPeriod", DataType.Double, 0.000001, "Timing Set Period (e.g. 1us)."));
							}
							else if (csMethodName.Contains("DMCase_DMCastPEAttribute"))
							{
								if (!cs.Conditions.ContainsKey("InputTermEnable")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("InputTermEnable", DataType.Boolean, true, "Enable Input Termination."));
								if (!cs.Conditions.ContainsKey("HVEnable")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("HVEnable", DataType.Boolean, true, "Enable High Voltage Mode."));
								if (!cs.Conditions.ContainsKey("ActiveLoadEnable")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ActiveLoadEnable", DataType.Boolean, false, "Enable Active Load."));
								if (!cs.Conditions.ContainsKey("DifferentialComparatorEnable")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("DifferentialComparatorEnable", DataType.Boolean, false, "Enable Differential Comparator."));
							}
							#endregion

							#region IOMCase Control Methods
							if (csMethodName.Contains("IOMCase_DIODrivePin"))
							{
								if (!cs.Conditions.ContainsKey("PinAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinAlias", DataType.String, "DIO1", "Specifies the Pin Alias."));
								if (!cs.Conditions.ContainsKey("PinLogic")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinLogic", DataType.Int32, 0, "Pin Logic Level (0 or 1)."));
							}
							else if (csMethodName.Contains("IOMCase_DIODrivePort"))
							{
								if (!cs.Conditions.ContainsKey("PortAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PortAlias", DataType.String, "Port1", "Specifies the Port Alias."));
								if (!cs.Conditions.ContainsKey("PortLogic")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PortLogic", DataType.Int32, 0, "Port Logic Value (0~255)."));
							}
							else if (csMethodName.Contains("IOMCase_DIOSetModuleVIO"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "IOM421e", "Module Alias."));
								if (!cs.Conditions.ContainsKey("ModuleVioMode")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleVioMode", DataType.Int32, 0, "0: 3.3V, 1: 5V, 2: External Input."));
							}
							else if (csMethodName.Contains("IOMCase_DIOSetPortDirection"))
							{
								if (!cs.Conditions.ContainsKey("PortAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PortAlias", DataType.String, "Port1", "Specifies the Port Alias."));
								if (!cs.Conditions.ContainsKey("PortDirection")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PortDirection", DataType.Int32, 0, "0: Input, 1: Output."));
							}
							#endregion

							#region CMCase Control Methods
							if (csMethodName.Contains("CMCase_CMDrivePin"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "CM401e", "Module Alias."));
								if (!cs.Conditions.ContainsKey("Pin")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Pin", DataType.Int32, 0, "Pin Index (0~9)."));
								if (!cs.Conditions.ContainsKey("PinLogic")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PinLogic", DataType.Int32, 0, "Pin Logic Level (0 or 1)."));
							}
							else if (csMethodName.Contains("CMCase_CMDrivePort"))
							{
								if (!cs.Conditions.ContainsKey("PortAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PortAlias", DataType.String, "CM401e", "Specifies the Port Alias."));
								if (!cs.Conditions.ContainsKey("PortLogic")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PortLogic", DataType.Int32, 0, "Port Logic Value (0~1023)."));
							}
							else if (csMethodName.Contains("CMCase_CMConfigurePXES2780_TriggerBus"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "CM401e", "Module Alias."));
								if (!cs.Conditions.ContainsKey("TriggerBus")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TriggerBus", DataType.String, "AB", "Trigger Bus (AB or BC)."));
								if (!cs.Conditions.ContainsKey("TriggerEnable")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TriggerEnable", DataType.Int32, 0, "Trigger Enable (0~255)."));
								if (!cs.Conditions.ContainsKey("TriggerDirection")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TriggerDirection", DataType.Int32, 0, "Trigger Direction (0~255)."));
							}
							else if (csMethodName.Contains("CMCase_CMSetPortDirection"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "CM401e", "Module Alias."));
								if (!cs.Conditions.ContainsKey("PortLogic")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PortLogic", DataType.Int32, 0, "0: Input, 1: Output."));
							}
							#endregion

							#region RFCase Control Methods
							else if (csMethodName.Contains("RFCase_SourcePowerFast"))
							{
								if (!cs.Conditions.ContainsKey("SourceChannel")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourceChannel", DataType.String, "RF1", "RF Source Channel."));
								if (!cs.Conditions.ContainsKey("SourceFreq")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourceFreq", DataType.Double, 1000.0, "RF Source Frequency."));
								if (!cs.Conditions.ContainsKey("SourcePin")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourcePin", DataType.Double, -20.0, "Source Power (dBm)."));
								if (!cs.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourceAttenuation", DataType.Double, 20.0, "(Optional) Source Attenuation."));
								if (!cs.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("InputBoardLossItem", DataType.String, "MB1_IN", "(Optional) Input Board Loss Item."));
								if (!cs.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "(Optional) Input External Attenuation."));
							}
							else if (csMethodName.Contains("RFCase_SourcePowerLow"))
							{
								if (!cs.Conditions.ContainsKey("SourceChannel")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourceChannel", DataType.String, "RF1", "RF Source Channel."));
								if (!cs.Conditions.ContainsKey("SourceFreq")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourceFreq", DataType.Double, 1000.0, "RF Source Frequency."));
							}
							else if (csMethodName.Contains("RFCase_SourcePower"))
							{
								if (!cs.Conditions.ContainsKey("SourceChannel")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourceChannel", DataType.String, "RF1", "RF Source Channel."));
								if (!cs.Conditions.ContainsKey("SourceFreq")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourceFreq", DataType.Double, 1000.0, "RF Source Frequency."));
								if (!cs.Conditions.ContainsKey("SourcePin")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourcePin", DataType.Double, -20.0, "Source Power (dBm)."));
								if (!cs.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourceAttenuation", DataType.Double, 20.0, "(Optional) Source Attenuation."));
								if (!cs.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("InputBoardLossItem", DataType.String, "MB1_IN", "(Optional) Input Board Loss Item."));
								if (!cs.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "(Optional) Input External Attenuation."));
							}
							else if (csMethodName.Contains("RFCase_IsolateChannel"))
							{
								if (!cs.Conditions.ContainsKey("SourceChannel")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourceChannel", DataType.String, "RF1", "RF Source Channel to isolate."));
							}
							else if (csMethodName.Contains("RFCase_TriggerSigenStartModulation"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAliasSigen")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAliasSigen", DataType.String, "VSG1", "SIGEN Module Alias."));
								if (!cs.Conditions.ContainsKey("ModulationFile")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModulationFile", DataType.String, "WLAN.awf", "Modulation File."));
								if (!cs.Conditions.ContainsKey("PlayBackMode")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PlayBackMode", DataType.Int32, 0, "Playback Mode."));
								if (!cs.Conditions.ContainsKey("VectorFileName")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("VectorFileName", DataType.String, "DynamicEVM", "Vector File Name."));
								if (!cs.Conditions.ContainsKey("ModuleAliasDM")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAliasDM", DataType.String, "DM483E", "DM Module Alias."));
							}
							else if (csMethodName.Contains("RFCase_StartModulation"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "VSG1", "Module Alias."));
								if (!cs.Conditions.ContainsKey("ModulationFile")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModulationFile", DataType.String, "2Tones_1MHz.awf", "Modulation File Name."));
								if (!cs.Conditions.ContainsKey("PlayBackMode")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PlayBackMode", DataType.Int32, 0, "0: Single, 1: Continuous."));
							}
							else if (csMethodName.Contains("RFCase_StopModulation"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "VSG1", "Module Alias."));
							}
							else if (csMethodName.Contains("RFCase_SetSourceTriggerRouting"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "VSG1", "Module Alias."));
								if (!cs.Conditions.ContainsKey("Enable")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Enable", DataType.Boolean, true, "Enable Trigger Routing."));
								if (!cs.Conditions.ContainsKey("TrigIn")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigIn", DataType.Int32, 0, "Trigger In."));
								if (!cs.Conditions.ContainsKey("TrigOut")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigOut", DataType.Int32, 0, "Trigger Out."));
							}
							else if (csMethodName.Contains("RFCase_SetSourceTriggerIn"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "VSG1", "Module Alias."));
								if (!cs.Conditions.ContainsKey("Enable")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Enable", DataType.Boolean, false, "Enable Trigger."));
								if (!cs.Conditions.ContainsKey("TrigSource")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigSource", DataType.Int32, 0, "Trigger Source (0~9)."));
								if (!cs.Conditions.ContainsKey("TrigPolarity")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigPolarity", DataType.Int32, 0, "0: Positive, 1: Negative."));
								if (!cs.Conditions.ContainsKey("TrigDelay")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigDelay", DataType.Double, 0.001, "Trigger Delay (seconds)."));
							}
							else if (csMethodName.Contains("RFCase_SetSourceTriggerOut"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "VSG1", "Module Alias."));
								if (!cs.Conditions.ContainsKey("Enable")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Enable", DataType.Boolean, false, "Enable Trigger Out."));
								if (!cs.Conditions.ContainsKey("TrigDestination")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigDestination", DataType.Int32, 0, "Trigger Destination (0~8)."));
								if (!cs.Conditions.ContainsKey("TrigOption")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigOption", DataType.Int32, 0, "Trigger Option (0~4)."));
							}
							else if (csMethodName.Contains("RFCase_SetMeasureTriggerRouting"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "VSG1", "Module Alias."));
								if (!cs.Conditions.ContainsKey("Enable")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Enable", DataType.Boolean, true, "Enable Trigger Routing."));
								if (!cs.Conditions.ContainsKey("TrigIn")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigIn", DataType.Int32, 0, "Trigger In."));
								if (!cs.Conditions.ContainsKey("TrigOut")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigOut", DataType.Int32, 0, "Trigger Out."));
							}
							else if (csMethodName.Contains("RFCase_SetMeasureTriggerIn"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "VSG1", "Module Alias."));
								if (!cs.Conditions.ContainsKey("Enable")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Enable", DataType.Boolean, false, "Enable Trigger."));
								if (!cs.Conditions.ContainsKey("TrigSource")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigSource", DataType.Int32, 0, "Trigger Source (0~9)."));
								if (!cs.Conditions.ContainsKey("TrigPolarity")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigPolarity", DataType.Int32, 0, "0: Positive, 1: Negative."));
								if (!cs.Conditions.ContainsKey("TrigDelay")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TrigDelay", DataType.Double, 0.001, "Trigger Delay (seconds)."));
							}
							else if (csMethodName.Contains("RFCase_RunSourceAlignment"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "VSG1", "Module Alias."));
							}
							else if (csMethodName.Contains("RFCase_LoadModulation"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAlias", DataType.String, "VSG1", "Module Alias."));
								if (!cs.Conditions.ContainsKey("ModulationFile")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModulationFile", DataType.String, "2Tones_1MHz.awf", "Modulation File Name."));
							}
							else if (csMethodName.Contains("RFCase_WlanInit"))
							{
								if (!cs.Conditions.ContainsKey("ModuleAliasVSG")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAliasVSG", DataType.String, "VSG1", "VSG Module Alias."));
								if (!cs.Conditions.ContainsKey("ModuleAliasVSA")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("ModuleAliasVSA", DataType.String, "VSA1", "VSA Module Alias."));
								if (!cs.Conditions.ContainsKey("measureOption_ACAX")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("measureOption_ACAX", DataType.Boolean, true, "Measure ACAX Option."));
								if (!cs.Conditions.ContainsKey("measureOption_ABGN")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("measureOption_ABGN", DataType.Boolean, true, "Measure ABGN Option."));
							}
							else if (csMethodName.Contains("RFCase_EvmMeasurementSetup"))
							{
								if (!cs.Conditions.ContainsKey("WlanModulationStandard")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("WlanModulationStandard", DataType.Int32, 0, "WLAN Modulation Standard (0~8)."));
								if (!cs.Conditions.ContainsKey("AcqTime")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("AcqTime", DataType.String, "1mS", "Acquisition Time."));
								if (!cs.Conditions.ContainsKey("viewConstellation")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("viewConstellation", DataType.Boolean, true, "View Constellation."));
								if (!cs.Conditions.ContainsKey("mcsIndex")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("mcsIndex", DataType.Int32, 8, "MCS Index."));
								if (!cs.Conditions.ContainsKey("PSDULength")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("PSDULength", DataType.Int32, 1, "PSDU Length."));
								if (!cs.Conditions.ContainsKey("autoConfigSetup")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("autoConfigSetup", DataType.Int32, 1, "0: False, 1: True."));
							}
							else if (csMethodName.Contains("RFCase_SemMeasurementSetup"))
							{
								if (!cs.Conditions.ContainsKey("WlanModulationStandard")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("WlanModulationStandard", DataType.Int32, 0, "WLAN Modulation Standard (0~8)."));
								if (!cs.Conditions.ContainsKey("SemAvg")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SemAvg", DataType.Int32, 0, "SEM Average."));
								if (!cs.Conditions.ContainsKey("AcqTime")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("AcqTime", DataType.String, "1mS", "Acquisition Time."));
								if (!cs.Conditions.ContainsKey("viewSpectrum")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("viewSpectrum", DataType.Int32, 0, "View Spectrum."));
							}
							else if (csMethodName.Contains("RFCase_MeasureSetupIQ"))
							{
								if (!cs.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("MeasureChannel", DataType.String, "RF1", "Measure Channel."));
								if (!cs.Conditions.ContainsKey("MeasurePower")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("MeasurePower", DataType.Double, 5.0, "Measure Power (dBm)."));
								if (!cs.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("MeasureFreq", DataType.Double, 1000.0, "Measure Frequency."));
								if (!cs.Conditions.ContainsKey("SampleRate")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SampleRate", DataType.Double, 10000.0, "Sample Rate (Hz)."));
								if (!cs.Conditions.ContainsKey("SampleSize")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SampleSize", DataType.Int32, 1000, "Sample Size."));
								if (!cs.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("MeasureDelay", DataType.Double, 0.0, "Measure Delay."));
								if (!cs.Conditions.ContainsKey("FilterOption")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter Option (0:HPF1, 1:HPF2, 2:HPF3, 3:BYPASS)."));
							}
							else if (csMethodName.Contains("RFCase_MeasureSetup"))
							{
								if (!cs.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("MeasureChannel", DataType.String, "RF1", "Measure Channel."));
								if (!cs.Conditions.ContainsKey("MeasurePower")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("MeasurePower", DataType.Double, 5.0, "Measure Power (dBm)."));
								if (!cs.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("MeasureFreq", DataType.Double, 1000.0, "Measure Frequency."));
								if (!cs.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("MeasureDelay", DataType.Double, 0.0, "Measure Delay."));
								if (!cs.Conditions.ContainsKey("FilterOption")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter Option (0:HPF1, 1:HPF2, 2:HPF3, 3:BYPASS)."));
							}
							else if (csMethodName.Contains("RFCase_WolferInit"))
							{
								// No conditions specified for WolferInit
							}
							else if (csMethodName.Contains("RFCase_WolferSelectPath"))
							{
								if (!cs.Conditions.ContainsKey("SourceFreq")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourceFreq", DataType.Double, 1000.0, "Source Frequency."));
								if (!cs.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("MeasureFreq", DataType.Double, 1000.0, "Measure Frequency."));
								if (!cs.Conditions.ContainsKey("SelectTxPath")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SelectTxPath", DataType.String, "TX1", "TX Path."));
								if (!cs.Conditions.ContainsKey("SelectRxPath")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SelectRxPath", DataType.String, "RX1", "RX Path."));
								if (!cs.Conditions.ContainsKey("TxBypassOn")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TxBypassOn", DataType.Boolean, false, "Tx Bypass."));
								if (!cs.Conditions.ContainsKey("TxInternalPath")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("TxInternalPath", DataType.String, "T1", "Tx Internal Path."));
								if (!cs.Conditions.ContainsKey("RxInternalPath")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("RxInternalPath", DataType.String, "R1", "Rx Internal Path."));
							}
							else if (csMethodName.Contains("RFCase_WolferSourcePower"))
							{
								if (!cs.Conditions.ContainsKey("SourceChannel")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourceChannel", DataType.String, "RF1", "RF Source Channel."));
								if (!cs.Conditions.ContainsKey("SourceFreq")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourceFreq", DataType.Double, 1000.0, "RF Source Frequency."));
								if (!cs.Conditions.ContainsKey("SourcePin")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourcePin", DataType.Double, -20.0, "Source Power (dBm)."));
								if (!cs.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("SourceAttenuation", DataType.Double, 20.0, "Source Attenuation."));
								if (!cs.Conditions.ContainsKey("Coupler_CH")) itemCollection.AddtoControlStep(cs.ID, CreateCondition("Coupler_CH", DataType.String, "RF2", "Coupler Channel."));
							}
							#endregion
						}
					}
					else if (fs is TestStep)
					{
						TestStep ts = fs as TestStep;
						if (ts != null)
						{
							TestParameter tp = ts.TestParameter;

							// Ensure the tp is not null before checking its keys
							if (tp != null)
							{
								#region DCCase Test Methods
								if (tp.Conditions.ContainsKey("DCCase_OS"))
								{
									if (!ts.Conditions.ContainsKey("PinMeasure")) itemCollection.AddToTestStep(ts.ID, CreateCondition("PinMeasure", DataType.String, "VDD", "Pin to Measure."));
									if (!ts.Conditions.ContainsKey("DriveCurrent")) itemCollection.AddToTestStep(ts.ID, CreateCondition("DriveCurrent", DataType.Double, 0.001, "Drive Current."));
									if (!ts.Conditions.ContainsKey("ClampVoltage")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ClampVoltage", DataType.Double, 3.3, "Clamp Voltage."));
									if (!ts.Conditions.ContainsKey("Delay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Delay", DataType.Double, 0.002, "Delay in seconds."));
								}
								else if (tp.Conditions.ContainsKey("DCCase_MeasureCurrent"))
								{
									if (!ts.Conditions.ContainsKey("PinMeasure")) itemCollection.AddToTestStep(ts.ID, CreateCondition("PinMeasure", DataType.String, "VDD", "Pin to Measure."));
									if (!ts.Conditions.ContainsKey("WaitSecond")) itemCollection.AddToTestStep(ts.ID, CreateCondition("WaitSecond", DataType.Double, 0.002, "Wait in seconds."));
								}
								else if (tp.Conditions.ContainsKey("DCTest_MeasureVoltage"))
								{
									if (!ts.Conditions.ContainsKey("PinMeasure")) itemCollection.AddToTestStep(ts.ID, CreateCondition("PinMeasure", DataType.String, "VDD", "Pin to Measure."));
									if (!ts.Conditions.ContainsKey("WaitSecond")) itemCollection.AddToTestStep(ts.ID, CreateCondition("WaitSecond", DataType.Double, 0.002, "Wait in seconds."));
								}
								else if (tp.Conditions.ContainsKey("DCCase_AMMeasureBurstCurrent"))
								{
									if (!ts.Conditions.ContainsKey("PinMeasure")) itemCollection.AddToTestStep(ts.ID, CreateCondition("PinMeasure", DataType.String, "VDD", "Pin to Measure."));
									if (!ts.Conditions.ContainsKey("Duration")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Duration", DataType.Double, 0.02, "Duration in seconds."));
									if (!ts.Conditions.ContainsKey("PeakPercentage")) itemCollection.AddToTestStep(ts.ID, CreateCondition("PeakPercentage", DataType.Double, 50.0, "Peak Percentage (0~100%)."));
								}
								else if (tp.Conditions.ContainsKey("DCCase_AMMeasureBurstVoltage"))
								{
									if (!ts.Conditions.ContainsKey("PinAlias")) itemCollection.AddToTestStep(ts.ID, CreateCondition("PinAlias", DataType.String, "VDD", "Pin Alias."));
									if (!ts.Conditions.ContainsKey("Duration")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Duration", DataType.Double, 0.02, "Duration in seconds."));
									if (!ts.Conditions.ContainsKey("PeakPercentage")) itemCollection.AddToTestStep(ts.ID, CreateCondition("PeakPercentage", DataType.Double, 50.0, "Peak Percentage (0~100%)."));
								}
								else if (tp.Conditions.ContainsKey("DCCase_DifferentialResult"))
								{
									if (!ts.Conditions.ContainsKey("ResultKey_a")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultKey_a", DataType.String, "Pre_Leakage", "Result Key A."));
									if (!ts.Conditions.ContainsKey("ResultKey_b")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultKey_b", DataType.String, "Post_Leakage", "Result Key B."));
									if (!ts.Conditions.ContainsKey("Expression")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Expression", DataType.String, "b-(a+1)", "Expression Formula."));
									if (!ts.Conditions.ContainsKey("ResultKey_c")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultKey_c", DataType.String, "", "Optional Result Key C."));
									if (!ts.Conditions.ContainsKey("ResultKey_d")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultKey_d", DataType.String, "", "Optional Result Key D."));
								}
								#endregion

								#region DMCase Test Methods
								else if (tp.Conditions.ContainsKey("DMCase_MIPIReadVector"))
								{
									if (!ts.Conditions.ContainsKey("ModuleAlias")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ModuleAlias", DataType.String, "DM483e", "Module Alias."));
									if (!ts.Conditions.ContainsKey("VectorFileName")) itemCollection.AddToTestStep(ts.ID, CreateCondition("VectorFileName", DataType.String, "", "Name of the vector file (.pbin)."));
									if (!ts.Conditions.ContainsKey("DataPinAlias")) itemCollection.AddToTestStep(ts.ID, CreateCondition("DataPinAlias", DataType.String, "SDATA", "Data Pin Alias."));
									if (!ts.Conditions.ContainsKey("ChannelInputDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ChannelInputDelay", DataType.Double, 0.0, "Channel Input Delay."));
									if (!ts.Conditions.ContainsKey("SweepOperation")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SweepOperation", DataType.Boolean, false, "Enable Sweep Operation."));
									if (!ts.Conditions.ContainsKey("StartChannelInputDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StartChannelInputDelay", DataType.Double, 0.0, "Start Channel Input Delay."));
									if (!ts.Conditions.ContainsKey("StopChannelInputDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StopChannelInputDelay", DataType.Double, 30.0, "Stop Channel Input Delay."));
									if (!ts.Conditions.ContainsKey("IncrementChannelInputDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("IncrementChannelInputDelay", DataType.Double, 1.0, "Increment Channel Input Delay."));
								}
								#endregion

								#region RFCase Test Methods
								else if (tp.Conditions.ContainsKey("RFCase_MeasureChannelFast"))
								{
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureDelay", DataType.Double, 0.005, "Measure Delay (s)."));
									if (!ts.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestStep(ts.ID, CreateCondition("FilterOption", DataType.Int32, 3, "0:HP1, 1:HPF2, 2:HPF3, 3:BYPASS."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Output Board Loss Item."));
									if (!ts.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Attenuation."));
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_MeasureChannelIQ"))
								{
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("SampleRate")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SampleRate", DataType.Double, 100000.0, "Sample Rate (Hz)."));
									if (!ts.Conditions.ContainsKey("SampleSize")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SampleSize", DataType.Int32, 1000, "Sample Size."));
									if (!ts.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureDelay", DataType.Double, 0.005, "Measure Delay (s)."));
									if (!ts.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestStep(ts.ID, CreateCondition("FilterOption", DataType.Int32, 3, "0:HP1, 1:HPF2, 2:HPF3, 3:BYPASS."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Output Board Loss Item."));
									if (!ts.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Attenuation."));
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_MeasureChannel"))
								{
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureDelay", DataType.Double, 0.005, "Measure Delay (s)."));
									if (!ts.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestStep(ts.ID, CreateCondition("FilterOption", DataType.Int32, 3, "0:HP1, 1:HPF2, 2:HPF3, 3:BYPASS."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Output Board Loss Item."));
									if (!ts.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Attenuation."));
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_MeasureIIP3"))
								{
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("TwoToneFrequencySpacing")) itemCollection.AddToTestStep(ts.ID, CreateCondition("TwoToneFrequencySpacing", DataType.Double, 1.0, "Spacing (MHz)."));
									if (!ts.Conditions.ContainsKey("SampleRate")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SampleRate", DataType.Double, 100000.0, "Sample Rate (Hz)."));
									if (!ts.Conditions.ContainsKey("SampleSize")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SampleSize", DataType.Int32, 1000, "Sample Size."));
									if (!ts.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureDelay", DataType.Double, 0.005, "Measure Delay (s)."));
									if (!ts.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestStep(ts.ID, CreateCondition("FilterOption", DataType.Int32, 3, "0:HP1, 1:HPF2, 2:HPF3, 3:BYPASS."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem_0")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem_0", DataType.String, "MB1_OUT", "Board Loss 0."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem_1")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem_1", DataType.String, "MB1_OUT", "Board Loss 1."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem_2")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem_2", DataType.String, "MB1_OUT", "Board Loss 2."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem_3")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem_3", DataType.String, "MB1_OUT", "Board Loss 3."));
									if (!ts.Conditions.ContainsKey("SweepOperation")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SweepOperation", DataType.Boolean, true, "Enable Sweep."));
									if (!ts.Conditions.ContainsKey("StartSweepFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StartSweepFreq", DataType.Double, 1998.0, "Start Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("StopSweepFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StopSweepFreq", DataType.Double, 2002.0, "Stop Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("IncrementFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("IncrementFreq", DataType.Double, 0.01, "Increment Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result Display."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_MeasureBurstPower"))
								{
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("TriggerVectorFileName")) itemCollection.AddToTestStep(ts.ID, CreateCondition("TriggerVectorFileName", DataType.String, "MB1_LPM_Rise", "Trigger Vector File."));
									if (!ts.Conditions.ContainsKey("InitVectorFileName")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InitVectorFileName", DataType.String, "MB1_LPM_Init", "Init Vector File."));
									if (!ts.Conditions.ContainsKey("DmModuleAlias")) itemCollection.AddToTestStep(ts.ID, CreateCondition("DmModuleAlias", DataType.String, "DM483e", "DM Module."));
									if (!ts.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("SampleRate")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SampleRate", DataType.Double, 100000.0, "Sample Rate (Hz)."));
									if (!ts.Conditions.ContainsKey("SampleSize")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SampleSize", DataType.Int32, 1000, "Sample Size."));
									if (!ts.Conditions.ContainsKey("PeakPercentage")) itemCollection.AddToTestStep(ts.ID, CreateCondition("PeakPercentage", DataType.Double, 50.0, "Peak Percentage."));
									if (!ts.Conditions.ContainsKey("DelayAfterInitVector")) itemCollection.AddToTestStep(ts.ID, CreateCondition("DelayAfterInitVector", DataType.Double, 0.001, "Delay (s)."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Board Loss Item."));
									if (!ts.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Att."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_MeasureSwitchingTime"))
								{
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("TriggerVectorFileName")) itemCollection.AddToTestStep(ts.ID, CreateCondition("TriggerVectorFileName", DataType.String, "MB1_LPM_Rise", "Trigger Vector File."));
									if (!ts.Conditions.ContainsKey("InitVectorFileName")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InitVectorFileName", DataType.String, "MB1_LPM_Init", "Init Vector File."));
									if (!ts.Conditions.ContainsKey("DmModuleAlias")) itemCollection.AddToTestStep(ts.ID, CreateCondition("DmModuleAlias", DataType.String, "DM483e", "DM Module."));
									if (!ts.Conditions.ContainsKey("MeasureMode")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureMode", DataType.String, "Fall", "Fall or Rise."));
									if (!ts.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("SampleRate")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SampleRate", DataType.Double, 100000.0, "Sample Rate (Hz)."));
									if (!ts.Conditions.ContainsKey("SampleSize")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SampleSize", DataType.Int32, 1000, "Sample Size."));
									if (!ts.Conditions.ContainsKey("DelayAfterInitVector")) itemCollection.AddToTestStep(ts.ID, CreateCondition("DelayAfterInitVector", DataType.Double, 0.001, "Delay (s)."));
									if (!ts.Conditions.ContainsKey("ThresholdUncertainty")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ThresholdUncertainty", DataType.Double, 0.0, "Threshold."));
									if (!ts.Conditions.ContainsKey("DigitizerTriggerDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("DigitizerTriggerDelay", DataType.Double, 0.0, "Digitizer Delay."));
									if (!ts.Conditions.ContainsKey("NumberAveragingInit")) itemCollection.AddToTestStep(ts.ID, CreateCondition("NumberAveragingInit", DataType.Int32, 10, "Averaging Init."));
									if (!ts.Conditions.ContainsKey("NumberAveragingFinal")) itemCollection.AddToTestStep(ts.ID, CreateCondition("NumberAveragingFinal", DataType.Int32, 10, "Averaging Final."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Board Loss Item."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_MeasureSParamIQ"))
								{
									if (!ts.Conditions.ContainsKey("Channel_0")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Channel_0", DataType.String, "RF5", "Channel 0."));
									if (!ts.Conditions.ContainsKey("Channel_1")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Channel_1", DataType.String, "RF6", "Channel 1."));
									if (!ts.Conditions.ContainsKey("SourcePower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourcePower", DataType.Double, -10.0, "Source Power (dBm)."));
									if (!ts.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasurePower", DataType.Double, 0.0, "Measure Power (dBm)."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("SampleRate")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SampleRate", DataType.Double, 100000.0, "Sample Rate (Hz)."));
									if (!ts.Conditions.ContainsKey("SampleSize")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SampleSize", DataType.Int32, 1000, "Sample Size."));
									if (!ts.Conditions.ContainsKey("PreAmpOn")) itemCollection.AddToTestStep(ts.ID, CreateCondition("PreAmpOn", DataType.Boolean, true, "Pre Amp On."));
									if (!ts.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Measure Delay (s)."));
									if (!ts.Conditions.ContainsKey("BoardLossItem_0")) itemCollection.AddToTestStep(ts.ID, CreateCondition("BoardLossItem_0", DataType.String, "MB1_OUT", "Board Loss 0."));
									if (!ts.Conditions.ContainsKey("BoardLossItem_1")) itemCollection.AddToTestStep(ts.ID, CreateCondition("BoardLossItem_1", DataType.String, "MB1_OUT", "Board Loss 1."));
									if (!ts.Conditions.ContainsKey("ExtAtt_1")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ExtAtt_1", DataType.Double, 0.0, "Ext Att 1."));
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "S11_Re", "Result Display."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_MeasureSParam"))
								{
									if (!ts.Conditions.ContainsKey("Channel_0")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Channel_0", DataType.String, "RF5", "Channel 0."));
									if (!ts.Conditions.ContainsKey("Channel_1")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Channel_1", DataType.String, "RF6", "Channel 1."));
									if (!ts.Conditions.ContainsKey("SourcePower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourcePower", DataType.Double, -10.0, "Source Power (dBm)."));
									if (!ts.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasurePower", DataType.Double, 0.0, "Measure Power (dBm)."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Measure Delay (s)."));
									if (!ts.Conditions.ContainsKey("BoardLossItem_0")) itemCollection.AddToTestStep(ts.ID, CreateCondition("BoardLossItem_0", DataType.String, "MB1_OUT", "Board Loss 0."));
									if (!ts.Conditions.ContainsKey("BoardLossItem_1")) itemCollection.AddToTestStep(ts.ID, CreateCondition("BoardLossItem_1", DataType.String, "MB1_OUT", "Board Loss 1."));
									if (!ts.Conditions.ContainsKey("ExtAtt_1")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ExtAtt_1", DataType.Double, 0.0, "Ext Att 1."));
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "S11_Re", "Result Display."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_P1dB_DirectSearch"))
								{
									if (!ts.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("ReferenceGainItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ReferenceGainItem", DataType.String, "PowerServoBinarySearch_Gain", "Ref Gain."));
									if (!ts.Conditions.ContainsKey("TargetPoutP1dbMin")) itemCollection.AddToTestStep(ts.ID, CreateCondition("TargetPoutP1dbMin", DataType.Double, 29.5, "Target Pout."));
									if (!ts.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestStep(ts.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter."));
									if (!ts.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceAttenuation", DataType.Double, 0.0, "Src Att."));
									if (!ts.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Delay."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Output Loss."));
									if (!ts.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Out Ext Att."));
									if (!ts.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "In Ext Att."));
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_P1dB_BinarySearch"))
								{
									if (!ts.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("Gain")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Gain", DataType.Double, 28.0, "Gain (dB)."));
									if (!ts.Conditions.ContainsKey("StartSourceLevel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StartSourceLevel", DataType.Double, -6.0, "Start Source."));
									if (!ts.Conditions.ContainsKey("StopSourceLevel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StopSourceLevel", DataType.Double, 0.0, "Stop Source."));
									if (!ts.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestStep(ts.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter."));
									if (!ts.Conditions.ContainsKey("MaxServoCount")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MaxServoCount", DataType.Double, 10.0, "Max Count."));
									if (!ts.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceAttenuation", DataType.Double, 0.0, "Src Att."));
									if (!ts.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Delay."));
									if (!ts.Conditions.ContainsKey("ServoTolerance")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ServoTolerance", DataType.Double, 0.05, "Tolerance."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem", DataType.String, "HB_TRX2", "Output Loss."));
									if (!ts.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InputBoardLossItem", DataType.String, "HB_OUT2", "Input Loss."));
									if (!ts.Conditions.ContainsKey("ReferenceGainItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ReferenceGainItem", DataType.String, "PowerServoBinarySearch_Gain", "Ref Gain."));
									if (!ts.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Out Ext Att."));
									if (!ts.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "In Ext Att."));
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_PowerServo_BinarySearch"))
								{
									if (!ts.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("TargetPout")) itemCollection.AddToTestStep(ts.ID, CreateCondition("TargetPout", DataType.Double, 25.0, "Target Pout."));
									if (!ts.Conditions.ContainsKey("StartSourceLevel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StartSourceLevel", DataType.Double, -6.0, "Start Source."));
									if (!ts.Conditions.ContainsKey("StopSourceLevel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StopSourceLevel", DataType.Double, 0.0, "Stop Source."));
									if (!ts.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestStep(ts.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter."));
									if (!ts.Conditions.ContainsKey("MaxServoCount")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MaxServoCount", DataType.Double, 10.0, "Max Count."));
									if (!ts.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceAttenuation", DataType.Double, 0.0, "Src Att."));
									if (!ts.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Delay."));
									if (!ts.Conditions.ContainsKey("ServoTolerance")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ServoTolerance", DataType.Double, 0.05, "Tolerance."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem", DataType.String, "HB_TRX2", "Output Loss."));
									if (!ts.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InputBoardLossItem", DataType.String, "HB_OUT2", "Input Loss."));
									if (!ts.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Out Ext Att."));
									if (!ts.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "In Ext Att."));
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_PowerServo_LinearSearch"))
								{
									if (!ts.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("TargetPout")) itemCollection.AddToTestStep(ts.ID, CreateCondition("TargetPout", DataType.Double, 25.0, "Target Pout."));
									if (!ts.Conditions.ContainsKey("StartSourceLevel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StartSourceLevel", DataType.Double, -6.0, "Start Source."));
									if (!ts.Conditions.ContainsKey("StopSourceLevel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StopSourceLevel", DataType.Double, 0.0, "Stop Source."));
									if (!ts.Conditions.ContainsKey("SourceIncrement")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceIncrement", DataType.Double, 0.1, "Source Inc."));
									if (!ts.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestStep(ts.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter."));
									if (!ts.Conditions.ContainsKey("MaxServoCount")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MaxServoCount", DataType.Double, 10.0, "Max Count."));
									if (!ts.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceAttenuation", DataType.Double, 0.0, "Src Att."));
									if (!ts.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Delay."));
									if (!ts.Conditions.ContainsKey("ServoTolerance")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ServoTolerance", DataType.Double, 0.05, "Tolerance."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem", DataType.String, "HB_TRX2", "Output Loss."));
									if (!ts.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InputBoardLossItem", DataType.String, "HB_OUT2", "Input Loss."));
									if (!ts.Conditions.ContainsKey("SweepOperation")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SweepOperation", DataType.Boolean, true, "Sweep."));
									if (!ts.Conditions.ContainsKey("TypGainSweepOperation")) itemCollection.AddToTestStep(ts.ID, CreateCondition("TypGainSweepOperation", DataType.Double, 28.0, "Typ Gain Sweep."));
									if (!ts.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Out Ext Att."));
									if (!ts.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "In Ext Att."));
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_PowerServo"))
								{
									if (!ts.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("Gain")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Gain", DataType.Double, 28.0, "Gain (dB)."));
									if (!ts.Conditions.ContainsKey("TargetPout")) itemCollection.AddToTestStep(ts.ID, CreateCondition("TargetPout", DataType.Double, 25.0, "Target Pout."));
									if (!ts.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestStep(ts.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter."));
									if (!ts.Conditions.ContainsKey("MaxServoCount")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MaxServoCount", DataType.Double, 10.0, "Max Count."));
									if (!ts.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceAttenuation", DataType.Double, 0.0, "Src Att."));
									if (!ts.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Delay."));
									if (!ts.Conditions.ContainsKey("ServoTolerance")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ServoTolerance", DataType.Double, 0.05, "Tolerance."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem", DataType.String, "HB_TRX2", "Output Loss."));
									if (!ts.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InputBoardLossItem", DataType.String, "HB_OUT2", "Input Loss."));
									if (!ts.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Out Ext Att."));
									if (!ts.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "In Ext Att."));
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_ReadEvmAsync"))
								{
								}
								else if (tp.Conditions.ContainsKey("RFCase_ReadEvm"))
								{
								}
								else if (tp.Conditions.ContainsKey("RFCase_ReadSemAsyn"))
								{
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "SemData_0", "Result Display."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_ReadSem"))
								{
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "SemData_0", "Result Display."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_WlanPowerServo"))
								{
									if (!ts.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("Freq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Freq", DataType.Double, 2000.0, "Freq."));
									if (!ts.Conditions.ContainsKey("SourcePin")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourcePin", DataType.Double, -20.0, "Source Pin."));
									if (!ts.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasurePower", DataType.Double, -28.0, "Measure Power."));
									if (!ts.Conditions.ContainsKey("TargetPower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("TargetPower", DataType.Double, -30.0, "Target Power."));
									if (!ts.Conditions.ContainsKey("ServoEnable")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ServoEnable", DataType.Boolean, true, "Servo Enable."));
									if (!ts.Conditions.ContainsKey("WlanModulationStandard")) itemCollection.AddToTestStep(ts.ID, CreateCondition("WlanModulationStandard", DataType.Int32, 2, "Modulation Std."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem", DataType.String, "HB_TRX2", "Output Loss."));
									if (!ts.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InputBoardLossItem", DataType.String, "HB_OUT2", "Input Loss."));
									if (!ts.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Out Ext Att."));
									if (!ts.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "In Ext Att."));
									if (!ts.Conditions.ContainsKey("SourceAttenuation")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceAttenuation", DataType.Double, 0.0, "Source Att."));
									if (!ts.Conditions.ContainsKey("ServoTolerance")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ServoTolerance", DataType.Double, 0.05, "Tolerance."));
									if (!ts.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureDelay", DataType.Double, 0.001, "Delay."));
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_WlanResidualEVM"))
								{
									if (!ts.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SourceChannel", DataType.String, "RF5", "Source Channel."));
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("StartFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StartFreq", DataType.Double, 2400.0, "Start Freq."));
									if (!ts.Conditions.ContainsKey("StopFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StopFreq", DataType.Double, 2500.0, "Stop Freq."));
									if (!ts.Conditions.ContainsKey("IncrementFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("IncrementFreq", DataType.Double, 100.0, "Increment Freq."));
									if (!ts.Conditions.ContainsKey("StartTargetPower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StartTargetPower", DataType.Double, -10.0, "Start Target Power."));
									if (!ts.Conditions.ContainsKey("StopTargetPower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StopTargetPower", DataType.Double, 0.0, "Stop Target Power."));
									if (!ts.Conditions.ContainsKey("IncrementTargetPower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("IncrementTargetPower", DataType.Double, 1.0, "Inc Target Power."));
									if (!ts.Conditions.ContainsKey("StartMeasureLevel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StartMeasureLevel", DataType.Double, 0.0, "Start Measure Level."));
									if (!ts.Conditions.ContainsKey("StopMeasureLevel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StopMeasureLevel", DataType.Double, 20.0, "Stop Measure Level."));
									if (!ts.Conditions.ContainsKey("IncrementMeasureLevel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("IncrementMeasureLevel", DataType.Double, 5.0, "Inc Measure Level."));
									if (!ts.Conditions.ContainsKey("StartSourceAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StartSourceAtt", DataType.Double, 0.0, "Start Source Att."));
									if (!ts.Conditions.ContainsKey("StopSourceAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("StopSourceAtt", DataType.Double, 10.0, "Stop Source Att."));
									if (!ts.Conditions.ContainsKey("IncrementSourceAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("IncrementSourceAtt", DataType.Double, 10.0, "Inc Source Att."));
									if (!ts.Conditions.ContainsKey("WlanModulationStandard")) itemCollection.AddToTestStep(ts.ID, CreateCondition("WlanModulationStandard", DataType.Int32, 2, "WLAN Mod."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem", DataType.String, "HB_TRX2", "Output Loss."));
									if (!ts.Conditions.ContainsKey("InputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InputBoardLossItem", DataType.String, "HB_OUT2", "Input Loss."));
									if (!ts.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Att."));
									if (!ts.Conditions.ContainsKey("InputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "Input Ext Att."));
									if (!ts.Conditions.ContainsKey("ServoTolerance")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ServoTolerance", DataType.Double, 0.05, "Tolerance."));
									if (!ts.Conditions.ContainsKey("Setting_0")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Setting_0", DataType.Int32, 1, "Setting 0."));
									if (!ts.Conditions.ContainsKey("Setting_1")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Setting_1", DataType.Int32, 0, "Setting 1."));
									if (!ts.Conditions.ContainsKey("Setting_2")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Setting_2", DataType.Int32, 1, "Setting 2."));
									if (!ts.Conditions.ContainsKey("Setting_3")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Setting_3", DataType.Int32, 1, "Setting 3."));
									if (!ts.Conditions.ContainsKey("Setting_4")) itemCollection.AddToTestStep(ts.ID, CreateCondition("Setting_4", DataType.Int32, 0, "Setting 4."));
								}
								else if (tp.Conditions.ContainsKey("RFCase_WoferMeasureChannel"))
								{
									if (!ts.Conditions.ContainsKey("MeasureChannel")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureChannel", DataType.String, "RF6", "Measure Channel."));
									if (!ts.Conditions.ContainsKey("MeasurePower")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasurePower", DataType.Double, -10.0, "Measure Power (dBm)."));
									if (!ts.Conditions.ContainsKey("MeasureFreq")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureFreq", DataType.Double, 2000.0, "Measure Freq (MHz)."));
									if (!ts.Conditions.ContainsKey("MeasureMode")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureMode", DataType.String, "Bypass", "Measure Mode."));
									if (!ts.Conditions.ContainsKey("MeasureDelay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureDelay", DataType.Double, 0.005, "Delay."));
									if (!ts.Conditions.ContainsKey("FilterOption")) itemCollection.AddToTestStep(ts.ID, CreateCondition("FilterOption", DataType.Int32, 3, "Filter."));
									if (!ts.Conditions.ContainsKey("OutputBoardLossItem")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputBoardLossItem", DataType.String, "MB1_OUT", "Output Loss."));
									if (!ts.Conditions.ContainsKey("OutputExtAtt")) itemCollection.AddToTestStep(ts.ID, CreateCondition("OutputExtAtt", DataType.Double, 0.0, "Output Ext Att."));
									if (!ts.Conditions.ContainsKey("MeasureIQ")) itemCollection.AddToTestStep(ts.ID, CreateCondition("MeasureIQ", DataType.Boolean, true, "Measure IQ."));
									if (!ts.Conditions.ContainsKey("SampleRate")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SampleRate", DataType.Double, 100000.0, "Sample Rate."));
									if (!ts.Conditions.ContainsKey("SampleSize")) itemCollection.AddToTestStep(ts.ID, CreateCondition("SampleSize", DataType.Int32, 1000, "Sample Size."));
									if (!ts.Conditions.ContainsKey("ResultDisplay")) itemCollection.AddToTestStep(ts.ID, CreateCondition("ResultDisplay", DataType.String, "Measure", "Result."));
								}
								#endregion
							}
						}
					}
				}
			}

			return itemCollection;
		}

		public List<string> ConditionsToRemove(Flow flow)
		{
			return new List<string>();
		}

		public FlowItemValidationRemoveCollection ConditionsToRemove(FlowItemValidationRemoveCollection itemCollection)
		{
			// Similar flat if structure for cleanup logic...
			return itemCollection;
		}

		private FlowValidationCustomProperty CreateCondition(string fieldName, DataType dataType, object defaultValue, string description)
		{
			FlowValidationCustomProperty prop = new FlowValidationCustomProperty();
			prop.FieldName = fieldName;
			prop.DataType = dataType;
			prop.Description = description;
			prop.Value = defaultValue;
			prop.Unit = "";
			prop.Prefix = UnitPrefix.None;
			return prop;
		}
	}
}


//[20230417]    [LKL]   [Added IFlowConditions interface class to cater add or remove the conditions]
