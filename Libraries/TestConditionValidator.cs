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
				if (conditionObj.ParentType == typeof(TestItem) || conditionObj.ParentType == typeof(TestParameter) ||
					conditionObj.ParentType == typeof(TestStep) || conditionObj.ParentType == typeof(ControlStep))
				{
					string parentMethod = conditionObj.ParentMethodName;
					string condName = conditionObj.Name;

					#region DMCase Validations
					if (parentMethod.Contains("DMCase_"))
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
							if (val < 0.001 || val > 10)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_NPLC]\nNPLC must be between 0.001 and 10.\n";
								return false;
							}
						}
					}
					#endregion

					#region IOMCase Validations
					else if (parentMethod.Contains("IOMCase_"))
					{
						if (condName.StartsWith("PinLogic"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 1)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_LOGIC]\nPinLogic must be 0 or 1.\n";
								return false;
							}
						}
						else if (condName.StartsWith("PortLogic"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 255)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_PORT_LOGIC]\nPortLogic for IOMCase must be between 0 and 255.\n";
								return false;
							}
						}
					}
					#endregion

					#region CMCase Validations
					else if (parentMethod.Contains("CMCase_"))
					{
						if (condName.StartsWith("Pin"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 9)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_PIN]\nCMCase Pin index must be between 0 and 9.\n";
								return false;
							}
						}
						else if (condName.StartsWith("PortLogic"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 1023)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_PORT_LOGIC]\nPortLogic for CMCase must be between 0 and 1023.\n";
								return false;
							}
						}
						else if (condName.StartsWith("PinLogic") || condName.StartsWith("TriggerEnable") || condName.StartsWith("TriggerDirection"))
						{
							int val = Convert.ToInt32(conditionObj.Value);
							if (val < 0 || val > 1)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_STATE]\nValue must be 0 or 1.\n";
								return false;
							}
						}
					}
					#endregion

					#region RFCase Validations
					else if (parentMethod.Contains("RFCase_"))
					{
						if (condName.StartsWith("SourceFreq"))
						{
							double val = Convert.ToDouble(conditionObj.Value);
							if (val <= 0)
							{
								conditionObj.ValidationResult.IsValidatedSuccess = false;
								conditionObj.ValidationResult.ResultsMessage = "\n[INVALID_FREQUENCY]\nSource Frequency must be greater than 0 MHz.\n";
								return false;
							}
						}
					}
					#endregion

					// If no explicit failure is hit, it passes.
					conditionObj.ValidationResult.IsValidatedSuccess = true;
					return true;
				}

				// If not evaluating a strict TestItem property, pass validation.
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
