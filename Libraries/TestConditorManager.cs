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

		public bool IsEnabled
		{
			get { return _enabled; }
			set { _enabled = true; }
		}

		// Global / App-Wide Conditions
		public List<FlowValidationCustomProperty> ConditionsToAdd(Flow flow)
		{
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
				string methodName = ((ManagedLoader)_currentFlowItem.Loader).MethodName;

				// Loop through TestParameters to inject conditions
				foreach (TestParameter tp in ((TestItem)_currentFlowItem).TestParameters)
				{
					#region DCCase Methods
					if (methodName.Contains("DCCase_DriveVoltage") || methodName.Contains("DCCase_DriveCurrent"))
					{
						if (!tp.Conditions.ContainsKey("PinAlias"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("PinAlias", DataType.String, "VDD", "Specifies the Pin Alias."));

						if (!tp.Conditions.ContainsKey("Force"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("Force", DataType.Double, 0.0, "Force Value (Voltage or Current)."));

						if (methodName.Contains("DCCase_DriveCurrent") && !tp.Conditions.ContainsKey("Clamp"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("Clamp", DataType.Double, 3.3, "Voltage Clamp Limit."));
					}
					#endregion

					#region DMCase Methods
					else if (methodName.Contains("DMCase_DMConfigurePinToVector"))
					{
						if (!tp.Conditions.ContainsKey("PinAlias"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("PinAlias", DataType.String, "SCLK", "Specifies the Pin Alias."));

						if (!tp.Conditions.ContainsKey("DPinLevelSet"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("DPinLevelSet", DataType.Int32, 0, "Digital Pin Level Set Index."));

						if (!tp.Conditions.ContainsKey("PEAttSet"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("PEAttSet", DataType.Int32, 0, "Pin Electronics Attenuation Set Index."));
					}
					else if (methodName.Contains("DMCase_DMConfigurePinToPMU"))
					{
						if (!tp.Conditions.ContainsKey("PinAlias"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("PinAlias", DataType.String, "SCLK", "Specifies the Pin Alias."));

						if (!tp.Conditions.ContainsKey("MeasureMode"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("MeasureMode", DataType.Int32, 0, "Measure Mode (0: DVCI, 1: DICV)."));

						if (!tp.Conditions.ContainsKey("SenseMode"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("SenseMode", DataType.Int32, 0, "Sense Mode (0: Local, 1: Remote)."));

						if (!tp.Conditions.ContainsKey("Compliance"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("Compliance", DataType.Double, 1.0, "PMU Clamp/Compliance Limit."));

						if (!tp.Conditions.ContainsKey("DriveValue"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("DriveValue", DataType.Double, 0.0, "PMU Drive Value."));

						if (!tp.Conditions.ContainsKey("Nplc"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("Nplc", DataType.Double, 0.02, "Number of Power Line Cycles for integration time."));
					}
					#endregion

					#region IOMCase Methods
					else if (methodName.Contains("IOMCase_DIODrivePin"))
					{
						if (!tp.Conditions.ContainsKey("PinAlias"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("PinAlias", DataType.String, "DIO1", "Specifies the Pin Alias."));

						if (!tp.Conditions.ContainsKey("PinLogic"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("PinLogic", DataType.Int32, 0, "Pin Logic Level (0 or 1)."));
					}
					else if (methodName.Contains("IOMCase_DIODrivePort"))
					{
						if (!tp.Conditions.ContainsKey("PortAlias"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("PortAlias", DataType.String, "Port1", "Specifies the Port Alias."));

						if (!tp.Conditions.ContainsKey("PortLogic"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("PortLogic", DataType.Int32, 0, "Port Logic Value (0~255)."));
					}
					#endregion

					#region CMCase Methods
					else if (methodName.Contains("CMCase_CMDrivePin"))
					{
						if (!tp.Conditions.ContainsKey("ModuleAlias"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("ModuleAlias", DataType.String, "CM401e", "Specifies the Module Alias."));

						if (!tp.Conditions.ContainsKey("Pin"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("Pin", DataType.Int32, 0, "Pin Index (0~9)."));

						if (!tp.Conditions.ContainsKey("PinLogic"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("PinLogic", DataType.Int32, 0, "Pin Logic Level (0 or 1)."));
					}
					else if (methodName.Contains("CMCase_CMDrivePort"))
					{
						if (!tp.Conditions.ContainsKey("PortAlias"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("PortAlias", DataType.String, "CM401e", "Specifies the Port Alias."));

						if (!tp.Conditions.ContainsKey("PortLogic"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("PortLogic", DataType.Int32, 0, "Port Logic Value (0~1023)."));
					}
					#endregion

					#region RFCase Methods
					else if (methodName.Contains("RFCase_SourcePower"))
					{
						if (!tp.Conditions.ContainsKey("SourceChannel"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceChannel", DataType.String, "RF1", "Specifies the RF Source Channel."));

						if (!tp.Conditions.ContainsKey("SourceFreq"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceFreq", DataType.Double, 1000.0, "RF Source Frequency."));

						if (!tp.Conditions.ContainsKey("SourcePin"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourcePin", DataType.Double, -20.0, "RF Source Power (dBm)."));

						if (!tp.Conditions.ContainsKey("SourceAttenuation"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("SourceAttenuation", DataType.Double, 0.0, "(Optional) Source Attenuation."));

						if (!tp.Conditions.ContainsKey("InputBoardLossItem"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputBoardLossItem", DataType.String, "MB1_IN", "(Optional) Input Board Loss Item."));

						if (!tp.Conditions.ContainsKey("InputExtAtt"))
							itemCollection.AddToTestParameter(tp.ID, CreateCondition("InputExtAtt", DataType.Double, 0.0, "(Optional) Input External Attenuation."));
					}
					#endregion
				}

				foreach (AFlowItem fs in ((TestItem)_currentFlowItem).FlowSteps)
				{
					if (fs is ControlStep)
					{
						// Using safe casting for older C# versions
						ControlStep cs = fs as ControlStep;
						if (cs != null)
						{
							string csMethodName = ((ManagedLoader)cs.Loader).MethodName;
							// Add logic for ControlSteps if needed
						}
					}
				}
			}

			return itemCollection;
		}

		public List<string> ConditionsToRemove(Flow flow)
		{
			List<string> _listtoremove_ = new List<string>();
			return _listtoremove_;
		}

		public FlowItemValidationRemoveCollection ConditionsToRemove(FlowItemValidationRemoveCollection itemCollection)
		{
			AFlowItem _currentFlowItem = itemCollection.CurrentFlowItem;

			if (_currentFlowItem is TestItem)
			{
				string methodName = ((ManagedLoader)_currentFlowItem.Loader).MethodName;

				foreach (TestParameter tp in ((TestItem)_currentFlowItem).TestParameters)
				{
					if (!methodName.Contains("DCCase_"))
					{
						if (tp.Conditions.ContainsKey("Force")) itemCollection.AddToTestParameter(tp.ID, "Force");
						if (tp.Conditions.ContainsKey("Clamp")) itemCollection.AddToTestParameter(tp.ID, "Clamp");
					}

					if (!methodName.Contains("RFCase_"))
					{
						if (tp.Conditions.ContainsKey("SourceChannel")) itemCollection.AddToTestParameter(tp.ID, "SourceChannel");
						if (tp.Conditions.ContainsKey("SourceFreq")) itemCollection.AddToTestParameter(tp.ID, "SourceFreq");
						if (tp.Conditions.ContainsKey("SourcePin")) itemCollection.AddToTestParameter(tp.ID, "SourcePin");
					}
				}
			}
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
