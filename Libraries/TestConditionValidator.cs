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

				// Dynamically fetch the MethodName based on the exact techFlow Hierarchy
				if (conditionObj.ParentType == typeof(ControlItem))
				{
					if (FT_TestConditionManager.ControlItemConditionExists(flowItemName, "MethodName"))
						methodName = FT_TestConditionManager.ControlItemConditionCast(flowItemName, "MethodName");
				}
				else if (conditionObj.ParentType == typeof(TestParameter))
				{
					if (FT_TestConditionManager.TestParameterConditionExists(flowItemName, parentName, "MethodName"))
						methodName = FT_TestConditionManager.TestParameterConditionCast(flowItemName, parentName, "MethodName");
				}
				else if (conditionObj.ParentType == typeof(ControlStep) || conditionObj.ParentType == typeof(TestStep))
				{
					if (FT_TestConditionManager.FlowStepConditionExists(flowItemName, parentName, "MethodName"))
						methodName = FT_TestConditionManager.FlowStepConditionCast(flowItemName, parentName, "MethodName");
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
								try
								{
									Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);

									// Iterate through the AMAP MapNames to verify existence
									foreach (string rsrc in RsrcManager.MapNames)
									{
										if (rsrc.Equals(pinAliasValue, StringComparison.OrdinalIgnoreCase))
										{
											resourceFound = true;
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

								// Throw the validation error if the pin is genuinely missing
								if (!resourceFound)
								{
									warningMsg = string.Format("\n[INVALID_RESOURCE]\nThe specified PinAlias '{0}' does not exist in the mapped AMAP file.\nPlease update the AMAP or choose a valid resource.\n", pinAliasValue);

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}
							}
						}
					}
					#endregion

					#region DCCase Validations
					else if (methodName.Contains("DCCase"))
					{
						#region Force
						if(condName.StartsWith("Force"))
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
								if (hasLimits && (clampVal<minLimit || clampVal> maxLimit))
								{
									warningMsg = string.Format("\n[OUT_OF_RANGE]\nThe Clamp value {0}{1} exceeds the capabilities of the mapped module {2}.\nValid range: {3}{1} to {4}{1}.\nPlease adjust your condition value to match the hardware specs.\n", clampVal, unit, moduleName, minLimit, maxLimit);

									conditionObj.ValidationResult.IsValidatedSuccess = false;
									conditionObj.ValidationResult.ResultsMessage = warningMsg;
									return false;
								}
							}
						}
						#endregion

						else if(condName.StartsWith("PinOn"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 1)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_STATE]\nPinOn must be 0 (Off) or 1 (On).\n";
								return false;
							}
						}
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
						else if (condName.StartsWith("TrigMode") || condName.StartsWith("EdgeSetting") || condName.StartsWith("TriggerMode"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 3)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_MODE]\nTrigger Mode constants must be between 0 and 3.\n";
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

					//	// If not evaluating a strict TestItem property, fail validation.
					conditionObj.ValidationResult.IsValidatedSuccess = false;
					conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_CONDITION]\n Condition Name " + condName + " is not expected, remove or refer to the Configuration File User Manual. \n";
					return false;
					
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
 * [16052023][LKL, v1.0.3.1]
 * Fix bugs when handle on VIMonitorTriggerPanel thread creation if enable RTDataScope
 * Support vector triggering for Run Pattern Test Pattern & Acquire Fail Count test methods
 * 
 * [21042023][LKL, v1.0.3.0]
 * Modified the vimonitor panel to support run pattern test pattern requirement 
 * Modified GetAMPinValues & GetDMPinValues function to return Dictionary<pinmapname, pinmapresourcetype>
 * 
 * [17102022][LKL, v1.0.2.1]
 * Added new function to validate existence of DC amap for customer Revotronix, rename the existence DC amap to current flow DC amap name
 * Added to check the existence of amap file path before resolved the resource amap with resource manager to avoid file not exist error 
 * *
 * [17102022][LKL, v1.0.1.1]
 * Remove run time copy before 1. Load phase loadding, 2. techFlow recipe editor validation process for Aemulus.WSH5600.RevotronixTestLibrary.CP.dll to the project /Libraries/ folder
 * Add new function in contructor to delete all Aemulus.WSH5600.RevotronixTestLibrary.CP.dll from the Libraries\ folder for each TP in VSProject as per customer batech request. 
 * *
 * [15102022][LKL, v1.0.1.0]
 * Support run time copy before 1. Load phase loadding, 2. techFlow recipe editor validation process for Aemulus.WSH5600.RevotronixTestLibrary.CP.dll to the project /Libraries/ folder
 * *
 * [11102022][LKL, v1.0.0.8]
 * Changed GetDMPinValues(flowname) to GetAMPinValues(flowname) in SMU related test function validation. 
 * *
 * [19042022][JS][Added clampI,commend out Pin Alias function due to half developing]
 * [20042022][JS][Added seq_DM500xRunVectorControl, seq_DM500xFunctionControl, seq_AM500xDPSFVMIVoltageLevelCurrentLimitControl,seq_DM500xDPinOffControl]
 * [21042022][JS][Added common function that OV10635 used]
 * [22042022][JS][added if else for control step, pending fix all control step function to the control step if else catogerise]
 * [25042022][JS][Changed converting double to Convert.toDouble(value),added function to determine clampI and clampV,fixed categorise in control step] 
 * [26042022][JS][ added condition to validate force V or force I value with clampI and clampV range.Fixed with multiple AM pin will overwrite dictionary issue]
 * [28042022][JS][Fixed save all bug,modified library to store all pin and range ]
 * [29042022][JS][Added flowname in fvcondition so that able to detect flowname and removed hardcode flowname]
 * [13052022][JS][updated plvl error msg]
 * [17052022][JS][fixed pin alias in test parameter]
 * [27052022][JS][complete AM500x test method. added 3 in seq_AM500xSMUMeasIAcquireIArray.SMUAcquireArrayType]
 * [10062022][JS][commplete added all control steps/method condition and test steps/method]
 * [20062022][JS][fixed bug. able to load in amap/vector file/signal group alias every time save all and apply]
 */
