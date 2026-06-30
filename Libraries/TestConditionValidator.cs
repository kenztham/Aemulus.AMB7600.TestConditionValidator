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

namespace Aemulus.WSH5600.TestConditionValidator.OVT.CP
{
    public class TestConditionValidator : IFlowValidator, IBinSorterRulesValidator
    {
        public TestConditionValidator()
        {
            try
            {
                DirectoryInfo vsDirectoryInfo = new DirectoryInfo(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\");
                FileInfo[] vsProjectDll = vsDirectoryInfo.GetFiles("*.dll", SearchOption.AllDirectories);
                foreach (FileInfo dll in vsProjectDll)
                {
                    if (dll.FullName.Contains("\\Libraries\\Aemulus.WSH5600.RevotronixTestLibrary.CP.dll"))
                    {
                        File.Delete(dll.FullName);
                    }
                }
            }
            catch (IOException ex)
            {
                throw new IOException("Operation failed in TestConditionValidator constructor. " + ex.ToString());
            }
        }

        public bool Enabled
        {
            get
            {
                return true;
            }
        }

        public bool IsEnabled
        {
            get
            {
                return true;
            }
        }
        string flowname = null;
        Dictionary<string, double> ClampIlibrary = new Dictionary<string, double>();
        Dictionary<string, Dictionary<string, double>> DriveVLibrary = new Dictionary<string, Dictionary<string, double>>();
        Dictionary<string, double> DriveVRangeLibrary = new Dictionary<string, double>();
        Dictionary<string, string> AMlibrary = new Dictionary<string, string>();
        Dictionary<string, string> Vectorlibrary = new Dictionary<string, string>();
        Dictionary<string, string> SignalGrouplibrary = new Dictionary<string, string>();
        Dictionary<string, string> PElvllibrary = new Dictionary<string, string>();
        Dictionary<string, string> DMlibrary = new Dictionary<string, string>();
        public FVCondition _conditionObj;
        public static Dictionary<string, bool> OtpState = new Dictionary<string, bool>();
        public Dictionary<string, bool> _vimonitorhandler = new Dictionary<string, bool>(); //20230516, LKL: to avoid multiple vimonitor thread creation

        double height; //use in seq_DM500xCaptureImageCISReceiver
        double width;  //use in seq_DM500xCaptureImageCISReceiver
        bool IsSaveAll = false; //To determine while user press save all, amap/vector/signalgroup file will load again. Value turns to true while load, turn to false while unload
        static string __laststateflowname = string.Empty;

        public bool Validate(FVCondition conditionObj)
        {
            try
            {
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

                        // Remove existing Condition in TestItem Level
                        if (_currentFlowItem is TestItem)
                        {
                            if (_currentFlowItem.DisplayName != _currentFlowItem.DisplayID || _currentFlowItem.DisplayName != _currentFlowItem.Name)
                            {
                                MessageBox.Show(string.Format("Alert:\n\nThe Test Item display name assigned {0} is invalid.", _currentFlowItem.DisplayName), "Display Id Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            else
                            {
                                // Remove existing Condtion for TestParameter
                                foreach (TestParameter tp in ((TestItem)_currentFlowItem).TestParameters)
                                {
                                    if (tp.DisplayID != string.Format("{0}.{1}", _currentFlowItem.Name, tp.DisplayName) || tp.DisplayID != string.Format("{0}.{1}", _currentFlowItem.Name, tp.Name))
                                    {
                                        MessageBox.Show(string.Format("Alert:\n\nThe Test Parameter display name assigned {0}.{1} is invalid.", _currentFlowItem.DisplayName, tp.DisplayID), "Display Id Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        __laststateflowname = tp.Name;
                                    }
                                }
                                foreach (AFlowItem fs in ((TestItem)_currentFlowItem).FlowSteps)
                                {
                                    // Remove existing Condition in ControlStep
                                    if (fs is ControlStep)
                                    {
                                        ControlStep cs = fs as ControlStep;
                                        if (cs != null)
                                        {
                                            if (cs.DisplayID != cs.DisplayName || cs.DisplayID != cs.Name)
                                            {
                                                MessageBox.Show(string.Format("Alert:\n\nThe Control Step display name assigned {0}.{1} is invalid.", _currentFlowItem.DisplayName, cs.DisplayID), "Display Id Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                                __laststateflowname = cs.Name;
                                            }
                                        }
                                    }
                                    // Remove existing Condition in TestStep
                                    if (fs is TestStep)
                                    {
                                        // Add condition to TestStep
                                        TestStep ts = fs as TestStep;
                                        if (ts != null)
                                        {
                                            if (ts.DisplayID != ts.DisplayName || ts.DisplayID != ts.Name)
                                            {
                                                MessageBox.Show(string.Format("Alert:\n\nThe Test Step display name assigned {0}.{1} is invalid.", _currentFlowItem.DisplayName, ts.DisplayID), "Display Id Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                                __laststateflowname = ts.Name;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    __laststateflowname = _currentFlowItem.Name;
                }

                try
                {
                    if (!this.IsSaveAll)
                    {
                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\Libraries\\Aemulus.WSH5600.RevotronixTestLibrary.CP.dll"))
                        {
                            File.Delete(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\Libraries\\Aemulus.WSH5600.RevotronixTestLibrary.CP.dll");
                        }
                        //amap auto change name if meet saveas project rule
                        string amapfilepath = string.Format(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\{0}\AMAP\{1}_DpeDps_DC.amap", conditionObj.FlowName, conditionObj.FlowName);
                        if (!File.Exists(amapfilepath))
                        {
                            DirectoryInfo recipeDirectoryInfo = new DirectoryInfo(string.Format(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\{0}\", conditionObj.FlowName));
                            FileInfo[] files = recipeDirectoryInfo.GetFiles("*.amap", SearchOption.AllDirectories);
                            foreach (FileInfo amapfile in files)
                            {
                                if (amapfile.Name.Contains(("_DpeDps_DC.amap")) && amapfile.DirectoryName.Contains("AMAP") && !amapfile.Name.Contains(conditionObj.FlowName + "_DpeDps_DC.amap"))
                                {
                                    //means after test project saveas DC Mapping doesn't change accordingly 
                                    string trimExistingDCAmap = amapfile.Name.Replace("_DpeDps_DC.amap", ".amap");
                                    if (trimExistingDCAmap != conditionObj.FlowName + ".amap")
                                    {
                                        if (!File.Exists(string.Format("{0}\\{1}", amapfile.DirectoryName, conditionObj.FlowName + "_DpeDps_DC.amap")))
                                        {
                                            File.Move(amapfile.FullName, string.Format("{0}\\{1}", amapfile.DirectoryName, conditionObj.FlowName + "_DpeDps_DC.amap")); // Rename the oldFileName into newFileName
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch (IOException ex)
                {
                    throw new IOException(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\Libraries\\Aemulus.WSH5600.RevotronixTestLibrary.CP.dll delete operation failed. " + ex.ToString());
                }
                if (string.IsNullOrEmpty(conditionObj.FlowName))
                {
                    throw new FileNotFoundException();
                }
                //20250917, FIXED BUGS if user add new files but need to close techflow and load project 
                try
                {
                    Vectorlibrary = GetVectorFiles(flowname);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(string.Format("Alert:\n\nVector libraries setting load Failed!\nException:{0}", ex.Message), "Test Setting", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                try
                {
                    SignalGrouplibrary = GetSignalGroup(flowname);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(string.Format("Alert:\n\nSignal group libraries setting load Failed!\nException:{0}", ex.Message), "Test Setting", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                try
                {
                    PElvllibrary = GetPElevel(flowname);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(string.Format("Alert:\n\nPLevel libraries setting load Failed!\nException:{0}", ex.Message), "Test Setting", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                //everytime init to techflow project(which flowname still maintain null/changed from other project, amap/vector/signalgroup file will load in
                if (flowname == null || flowname != conditionObj.FlowName)
                {
                    //xml and csv filtering 
                    DirectoryInfo recipeDirectoryInfo = new DirectoryInfo(string.Format(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\{0}\", conditionObj.FlowName));
                    FileInfo[] filesxml = recipeDirectoryInfo.GetFiles("*.xml", SearchOption.TopDirectoryOnly);
                    foreach (FileInfo xmlfile in filesxml)
                    {
                        string filename = String.Empty;
                        if (xmlfile.Name.Contains("_BinString.xml"))
                        {
                            filename = xmlfile.Name.Replace("_BinString.xml", "");
                        }
                        else if (xmlfile.Name.Contains("_OTPSum.xml"))
                        {
                            filename = xmlfile.Name.Replace("_OTPSum.xml", "");
                        }
                        else if (xmlfile.Name.Contains("_PatternLogger.xml"))
                        {
                            filename = xmlfile.Name.Replace("_PatternLogger.xml", "");
                        }
                        else if (xmlfile.Name.Contains(".xml"))
                        {
                            filename = xmlfile.Name.Replace(".xml", "");
                        }
                        if (filename != conditionObj.FlowName)
                        {
                            File.Delete(xmlfile.FullName);
                        }
                    }
                    FileInfo[] filescsv = recipeDirectoryInfo.GetFiles("*.csv", SearchOption.TopDirectoryOnly);
                    foreach (FileInfo csvfile in filescsv)
                    {
                        string filename = String.Empty;
                        if (csvfile.Name.Contains("_OTP.csv"))
                        {
                            filename = csvfile.Name.Replace("_OTP.csv", "");
                        }
                        if (filename != conditionObj.FlowName)
                        {
                            File.Delete(csvfile.FullName);
                        }
                    }
                    flowname = conditionObj.FlowName;
                    AMlibrary = GetAMPinValues(flowname);
                    Vectorlibrary = GetVectorFiles(flowname);
                    SignalGrouplibrary = GetSignalGroup(flowname);
                    PElvllibrary = GetPElevel(flowname);
                    DMlibrary = GetDMPinValues(flowname);
                    return Validate(conditionObj);
                }
                else
                {
                    #region otp write control 
                    //20250815, LKL, BMK, GHQ: add condition to control ENG otp write condition //
                    if (conditionObj.ParentType == typeof(TestItem))
                    {
                        // Check if match the function's condition name // verify 
                        if (conditionObj.Name.StartsWith("OtpWriteEnable"))
                        {
                            bool promptmessage = true;
                            string otptrace = @"C:\Aemulus\Debug\Aemulus.WSH5600.RevotronixTestLibrary.CP\" + string.Format("{0}\\OtpWriteControl.trace", conditionObj.FlowName);
                            if (!Directory.Exists(@"C:\Aemulus\Debug\Aemulus.WSH5600.RevotronixTestLibrary.CP\" + string.Format("{0}", conditionObj.FlowName)))
                            {
                                Directory.CreateDirectory(@"C:\Aemulus\Debug\Aemulus.WSH5600.RevotronixTestLibrary.CP\" + string.Format("{0}", conditionObj.FlowName));
                            }
                            StreamWriter writer = new StreamWriter(otptrace, true);
                            writer.AutoFlush = true;
                            string __line = string.Empty;
                            DateTime ___date = DateTime.Now;
                            string __timestamp = string.Format("{0:D4}-{1:D2}-{2:D2} {3:D2}:{4:D2}:{5:D2}", ___date.Year, ___date.Month, ___date.Day, ___date.Hour, ___date.Minute, ___date.Second);

                            if (OtpState.ContainsKey(conditionObj.CurrentFlowItem.Name))
                            {
                                if (OtpState[conditionObj.CurrentFlowItem.Name] != Convert.ToBoolean(conditionObj.Value))
                                {
                                    promptmessage = true;
                                }
                                else
                                {
                                    promptmessage = false;
                                }
                                OtpState[conditionObj.CurrentFlowItem.Name] = Convert.ToBoolean(conditionObj.Value);
                            }
                            else
                            {
                                promptmessage = true;
                                OtpState.Add(conditionObj.CurrentFlowItem.Name, Convert.ToBoolean(conditionObj.Value));
                            }

                            // orp write enable// control all subflow items bypass = false
                            if (Convert.ToBoolean(conditionObj.Value) && promptmessage)
                            {
                                DialogResult diagres = MessageBox.Show("Test Item: " + conditionObj.CurrentFlowItem.Name + "\n\nYou have enabled Otp write control, please take your own risk.\nAre you sure you want continue this operation?", "ENG (Otp Write Control)", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                                if (diagres.ToString() == "Yes")
                                {
#if false
                                    foreach (AFlowSubItem subFlowItem in conditionObj.CurrentFlowItem.SubItems)
                                    {
                                        if (subFlowItem.Data is ControlStep) // Control Step //
                                        {
                                            AFlowStep cstep = subFlowItem.Data as ControlStep;
                                            cstep.Bypass = false;
                                        }
                                        else if (subFlowItem.Data is TestParameter) // Tp //
                                        {
                                            TestParameter tp = subFlowItem.Data as TestParameter;
                                            tp.Bypass = false;
                                        }
                                    }
#endif
                                    __line = string.Format("{0}\t{1} --> OtpWriteEnable={2} [{3}]", __timestamp, conditionObj.CurrentFlowItem.Name, true, conditionObj.ParentMethodName);
                                    writer.WriteLine(__line);
                                }
                                else
                                {
#if false
                                    //bypass = true
                                    foreach (AFlowSubItem subFlowItem in conditionObj.CurrentFlowItem.SubItems)
                                    {
                                        if (subFlowItem.Data is ControlStep) // Control Step //
                                        {
                                            AFlowStep cstep = subFlowItem.Data as ControlStep;
                                            cstep.Bypass = true;
                                        }
                                        else if (subFlowItem.Data is TestParameter) // Tp //
                                        {
                                            TestParameter tp = subFlowItem.Data as TestParameter;
                                            tp.Bypass = true;
                                        }
                                    }
#endif
                                    __line = string.Format("{0}\t{1} --> OtpWriteEnable={2} [{3}]", __timestamp, conditionObj.CurrentFlowItem.Name, false, conditionObj.ParentMethodName);
                                    writer.WriteLine(__line);
                                }

                                writer.Close(); // Still close after write, but now with better control
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation pass
                            }
                            else
                            {
#if false
                                //otp write disable // control all subflow items bypass = true 
                                foreach (AFlowSubItem subFlowItem in conditionObj.CurrentFlowItem.SubItems)
                                {
                                    if (subFlowItem.Data is ControlStep) // Control Step //
                                    {
                                        AFlowStep cstep = subFlowItem.Data as ControlStep;
                                        cstep.Bypass = true;
                                    }
                                    else if (subFlowItem.Data is TestParameter) // Tp //
                                    {
                                        TestParameter tp = subFlowItem.Data as TestParameter;
                                        tp.Bypass = true;
                                    }
                                }
#endif
                                __line = string.Format("{0}\t{1} --> OtpWriteEnable={2} [{3}]", __timestamp, conditionObj.CurrentFlowItem.Name, false, conditionObj.ParentMethodName);
                                writer.WriteLine(__line);
                                writer.Close(); // Still close after write, but now with better control
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation pass
                            }
                        }
                    }
                    ////////////////////////////////////////////////////////////////////////////////
                    #endregion

                    #region test item/ test parameter/ test step flow type condition validator 
                    if (conditionObj.ParentType == typeof(TestItem) || conditionObj.ParentType == typeof(TestParameter) || conditionObj.ParentType == typeof(TestStep))
                    {
                        // Check if match the library method using library defined method name eg. seq_DM500xPMUFIMVOpenTest //
                        if (conditionObj.ParentMethodName == "seq_DM500xPMUFIMVOpenTest" || conditionObj.ParentMethodName == "seq_DM500xPMUFIMVOS_ParallelBroadcast")
                        {
                            // Check if match the function's condition name //
                            if (conditionObj.Name.StartsWith("ClampVL") || conditionObj.Name.StartsWith("ClampVH"))
                            {
                                //-2V to +7V
                                if (Convert.ToDouble(conditionObj.Value) > 7 || Convert.ToDouble(conditionObj.Value) < -2)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_LEVEL]\nThe PPMU voltage clamp level:\n-2V <= clamp volatge <= 7V\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("NPLC"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PinAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    DMlibrary = GetDMPinValues(flowname);
                                }
                                if (DMlibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMDM_E_INVALID_PINALIAS]\n {0} does not exist in the amap.\nPlease select the valid pin map from the amap\n", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xPMUFIMVShortTest" || conditionObj.ParentMethodName == "seq_DM500xPMUFIMVOS_ParallelBroadcast")
                        {
                            // Check if match the function's condition name //
                            if (conditionObj.Name.StartsWith("ClampVL") || conditionObj.Name.StartsWith("ClampVH"))
                            {
                                //-2V to +7V
                                if (Convert.ToDouble(conditionObj.Value) > 7 || Convert.ToDouble(conditionObj.Value) < -2)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_LEVEL]\nThe PPMU voltage clamp level:\n-2V <= clamp volatge <= 7V\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("NPLC"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PinAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    DMlibrary = GetDMPinValues(flowname);
                                }
                                if (DMlibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMDM_E_INVALID_PINALIAS]\n {0} does not exist in the amap.\nPlease select the valid pin map from the amap\n", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_AM500xSMUForceVMeasVOnDemand" ||
                                 conditionObj.ParentMethodName == "seq_AM500xSMUDynamicMeasV" ||
                                 conditionObj.ParentMethodName == "seq_AM500xSMUDynamicMeasI" ||
                                 conditionObj.ParentMethodName == "seq_AM500xSMUMeasVOnDemandSUM" ||
                                 conditionObj.ParentMethodName == "seq_AM500xSMUMeasIOnDemand" ||
                                 conditionObj.ParentMethodName == "seq_AM500xSMUForceIMeasVOnDemand" ||
                                 conditionObj.ParentMethodName == "seq_AM500xSMUForceIMeasVAcquireArray" ||
                                 conditionObj.ParentMethodName == "seq_AM500xSMUMeasVAcquireVArray" ||
                                 conditionObj.ParentMethodName == "seq_AM500xSMUMeasVAcquireVArraySUM")
                        {
                            // Check if match the function's condition name //
                            if (conditionObj.Name.StartsWith("SMUSamplingTime"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUESR"))
                            {
                                //0  <= resistance <= 10000mOhm
                                if (Convert.ToDouble(conditionObj.Value) > 10000 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_RESISTANCE]\nThe Equivalent Series Resistance for C load range:\n0ohm <= ESR <= 10ohm\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUCapLoad"))
                            {
                                //0 <= capacitance <= 160uF
                                if (Convert.ToDouble(conditionObj.Value) > 160e-6 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_AIBANDWIDTH_INVALID_LOAD]\nThe C load range:\n0F <= Capacitive Load <= 160uF\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PinAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    AMlibrary = GetAMPinValues(flowname);
                                }
                                if (AMlibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMDM_E_INVALID_PINALIAS]\n {0} does not exist in the amap.\nPlease select the valid pin map from the amap", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUTransientMode"))
                            {
                                //0  <= slew rate <= 7
                                if ((int)conditionObj.Value > 7 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_TRANSIENT]\nSpecifies the value of output voltage slew rate in V/s on the specified channel(s).\n0(0.3125 V/μs)\n1(0.35 V/μs)\n2(0.43 V/μs)\n3(0.5 V/μs)\n4(0.62 V/μs)\n5(0.75 V/μs)\n6(0.875 V/μs)\n7(1 V/μs)\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUOutputResponseMode"))
                            {
                                //0 <= mode <= 2
                                if ((int)conditionObj.Value > 2 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\nThe compensation mode for targeted channels:\n0 <= Mode <= 2\n0: Safe Mode\n1: Manual compensation Mode\n2: Auto compensation Mode\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUAcquireArrayType"))
                            {
                                var versionInfo = FileVersionInfo.GetVersionInfo("C:\\Aemulus\\techFlow3\\bin\\Aemulus.WSH5600.RevotronixTestLibrary.CP.dll");
                                Version client = new Version("1.0.0.0");
                                Version server = new Version(string.Format("{0}.{1}.{2}.{3}", versionInfo.FileMajorPart, versionInfo.FileMinorPart, versionInfo.FileBuildPart, versionInfo.FilePrivatePart));

                                if (server > client)
                                {
                                    // 0 - Averaging, 1 - Minimum, 2 - Maximum, 3 - Medium
                                    if ((int)conditionObj.Value > 6 || (int)conditionObj.Value < 0)
                                    {
                                        conditionObj.ValidationResult.IsValidatedSuccess = false;
                                        conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\n0 - Averaging, 1 - Minimum, 2 - Maximum, 3 - Medium\n";
                                        return false; //validation failed
                                    }
                                    else
                                    {
                                        conditionObj.ValidationResult.IsValidatedSuccess = true;
                                        return true; //validation pass
                                    }
                                }
                                else
                                {
                                    //0 - Averaging, 1 - Minimum, 2 - Maximum, 3 - Medium
                                    if ((int)conditionObj.Value > 3 || (int)conditionObj.Value < 0)
                                    {
                                        conditionObj.ValidationResult.IsValidatedSuccess = false;
                                        conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\n0 - Averaging, 1 - Minimum, 2 - Maximum, 3 - Medium\n";
                                        return false; //validation failed
                                    }
                                    else
                                    {
                                        conditionObj.ValidationResult.IsValidatedSuccess = true;
                                        return true; //validation pass
                                    }
                                }
                            }
                            else if (conditionObj.Name.StartsWith("RTDataScope"))
                            {
                                if (conditionObj.ParentMethodName != "seq_AM500xSMUMeasVOnDemandSUM" || conditionObj.ParentMethodName != "seq_AM500xSMUMeasVAcquireVArraySUM")
                                {
                                    if (Convert.ToBoolean(conditionObj.Value))
                                    {
                                        bool _opensettingpanel_START = true, _opensettingpanel_STOP = true;
                                        if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                        {
                                            if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                            {
                                                //check is current subitem name is exist in the flow item subitems 
                                                XmlTextReader xmlReader = new XmlTextReader(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                                while (xmlReader.Read())
                                                {
                                                    if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTARTMeasure")
                                                    {
                                                        while (xmlReader.MoveToNextAttribute())
                                                        {
                                                            if (xmlReader.Name == "ID")
                                                            {
                                                                _opensettingpanel_START = false; //the START ID is valid for the exisitng flow item 
                                                            }
                                                        }
                                                    }
                                                    if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTOPMeasure")
                                                    {
                                                        while (xmlReader.MoveToNextAttribute())
                                                        {
                                                            if (xmlReader.Name == "ID")
                                                            {
                                                                _opensettingpanel_STOP = false; //the STOP ID is valid for the exisitng flow item 
                                                            }
                                                        }
                                                    }
                                                }
                                                xmlReader.Close();
                                            }
                                        }
                                        else
                                        {
                                            Directory.CreateDirectory(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\");
                                        }
                                        if (_opensettingpanel_START || _opensettingpanel_STOP)
                                        {
                                            if (!_vimonitorhandler.ContainsKey(conditionObj.ParentFullName))
                                            {
                                                _conditionObj = conditionObj;
                                                _vimonitorhandler.Add(conditionObj.ParentFullName, true);
                                                new Thread(() => new VIMonitorTriggerPanel(this).ShowDialog()).Start();
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                        {
                                            if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                            {
                                                File.Delete(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                            }
                                        }
                                    }
                                }
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation pass
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_AM500xSMUMeasIAcquireIArray" ||
                                 conditionObj.ParentMethodName == "seq_AM500xSMUMeasVAcquireVArray" ||
                                 conditionObj.ParentMethodName == "seq_AM500xSMUMeasVAcquireVArraySUM")
                        {
                            if (conditionObj.Name.StartsWith("SMUSamplingTime"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUESR"))
                            {
                                //0  <= resistance <= 10000mOhm
                                if (Convert.ToDouble(conditionObj.Value) > 10000 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_RESISTANCE]\nThe Equivalent Series Resistance for C load range:\n0ohm <= ESR <= 10ohm\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUCapLoad"))
                            {
                                //0 <= capacitance <= 160uF
                                if (Convert.ToDouble(conditionObj.Value) > 160e-6 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_AIBANDWIDTH_INVALID_LOAD]\nThe C load range:\n0F <= Capacitive Load <= 160uF\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUTransientMode"))
                            {
                                //0  <= slew rate <= 7
                                if ((int)conditionObj.Value > 7 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_TRANSIENT]\nSpecifies the value of output voltage slew rate in V/s on the specified channel(s).\n0(0.3125 V/μs)\n1(0.35 V/μs)\n2(0.43 V/μs)\n3(0.5 V/μs)\n4(0.62 V/μs)\n5(0.75 V/μs)\n6(0.875 V/μs)\n7(1 V/μs)\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUOutputResponseMode"))
                            {
                                //0 <= mode <= 2
                                if ((int)conditionObj.Value > 2 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\nThe compensation mode for targeted channels:\n0 <= Mode <= 2\n0: Safe Mode\n1: Manual compensation Mode\n2: Auto compensation Mode\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUAcquireArrayType"))
                            {
                                var versionInfo = FileVersionInfo.GetVersionInfo("C:\\Aemulus\\techFlow3\\bin\\Aemulus.WSH5600.RevotronixTestLibrary.CP.dll");
                                Version client = new Version("1.0.0.0");
                                Version server = new Version(string.Format("{0}.{1}.{2}.{3}", versionInfo.FileMajorPart, versionInfo.FileMinorPart, versionInfo.FileBuildPart, versionInfo.FilePrivatePart));

                                if (server > client)
                                {
                                    // 0 - Averaging, 1 - Minimum, 2 - Maximum, 3 - Medium
                                    if ((int)conditionObj.Value > 6 || (int)conditionObj.Value < 0)
                                    {
                                        conditionObj.ValidationResult.IsValidatedSuccess = false;
                                        conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\n0 - Averaging, 1 - Minimum, 2 - Maximum, 3 - Medium\n";
                                        return false; //validation failed
                                    }
                                    else
                                    {
                                        conditionObj.ValidationResult.IsValidatedSuccess = true;
                                        return true; //validation pass
                                    }
                                }
                                else
                                {
                                    //0 - Averaging, 1 - Minimum, 2 - Maximum, 3 - Medium
                                    if ((int)conditionObj.Value > 3 || (int)conditionObj.Value < 0)
                                    {
                                        conditionObj.ValidationResult.IsValidatedSuccess = false;
                                        conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\n0 - Averaging, 1 - Minimum, 2 - Maximum, 3 - Medium\n";
                                        return false; //validation failed
                                    }
                                    else
                                    {
                                        conditionObj.ValidationResult.IsValidatedSuccess = true;
                                        return true; //validation pass
                                    }
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xRunPatternTestPatternAcquireFailCount" ||
                                 conditionObj.ParentMethodName.Contains("seq_DM500xRunPatternAcquireFailCount") ||
                                 conditionObj.ParentMethodName == "seq_DM500xRunPatternTestPattern" ||
                                 conditionObj.ParentMethodName == "seq_DM500xRetrieveCaptureDataPerChannel" ||
                                 conditionObj.ParentMethodName == "seq_DM500xRetrieveCaptureDataPerChannelxRunVector" ||
                                 conditionObj.ParentMethodName == "JarvisImage")
                        {
                            // Check if match the function's condition name //

                            if (conditionObj.Name.StartsWith("HRAMStrOption"))
                            {
                                if (Convert.ToDouble(conditionObj.Value) > 4 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\nSpecifies the HRAM store option; 0: Str Opcode; 1: Every pattern line; 2: Pattern line with comparison failure; 3: Pattern lines from vector line vector count or vector line and beyond. 4: Pattern lines from vector count vector count or vector line and beyond.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("HRAMStrMode"))
                            {
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\nSpecifies the HRAM store mode when HRAM is full; 0: Stores the last 4096 data. 1: Stores the first 4096 data. Default set as 1.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("VectorSetName"))
                            {
                                if (!IsSaveAll)
                                {
                                    Vectorlibrary = GetVectorFiles(flowname);
                                }
                                if (Vectorlibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMVECTOR_NOT_FOUND]\n {0}.pbin does not exist in the amap.\nPlease select the valid pbin file", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("RTDataScope"))
                            {
                                if (Convert.ToBoolean(conditionObj.Value))
                                {
                                    bool _opensettingpanel_START = true, _opensettingpanel_STOP = true;
                                    if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                    {
                                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                        {
                                            //check is current subitem name is exist in the flow item subitems 
                                            XmlTextReader xmlReader = new XmlTextReader(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                            while (xmlReader.Read())
                                            {
                                                if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTARTMeasure")
                                                {
                                                    while (xmlReader.MoveToNextAttribute())
                                                    {
                                                        if (xmlReader.Name == "ID")
                                                        {
                                                            _opensettingpanel_START = false; //the START ID is valid for the exisitng flow item 
                                                        }
                                                    }
                                                }
                                                if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTOPMeasure")
                                                {
                                                    while (xmlReader.MoveToNextAttribute())
                                                    {
                                                        if (xmlReader.Name == "ID")
                                                        {
                                                            _opensettingpanel_STOP = false; //the STOP ID is valid for the exisitng flow item 
                                                        }
                                                    }
                                                }
                                            }
                                            xmlReader.Close();
                                        }
                                    }
                                    else
                                    {
                                        Directory.CreateDirectory(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\");
                                    }
                                    if (_opensettingpanel_START || _opensettingpanel_STOP)
                                    {
                                        _conditionObj = conditionObj;
                                        new Thread(() => new VIMonitorTriggerPanel(this).ShowDialog()).Start();
                                    }
                                }
                                else
                                {
                                    if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                    {
                                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                        {
                                            File.Delete(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                        }
                                    }
                                }
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation pass
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xPMUForceVDynamicMeasI")
                        {
                            // Check if match the function's condition name //
                            if (conditionObj.Name.StartsWith("TMUStartPinAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    DMlibrary = GetDMPinValues(flowname);
                                }
                                //check is the sihgnal group exist
                                if (DMlibrary.ContainsKey(conditionObj.Name))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMVECTOR_UNDEFINED_PIN]\nPin not exsist in \n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("NPLC"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xPMUForceVMeasIOnDemand")
                        {
                            // Check if match the function's condition name //

                            if (conditionObj.Name.StartsWith("NPLC"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PinAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    DMlibrary = GetDMPinValues(flowname);
                                }
                                if (DMlibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMDM_E_INVALID_PINALIAS]\n {0} does not exist in the amap.\nPlease select the valid pin map from the amap\n", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("ClampVL") || conditionObj.Name.StartsWith("ClampVH"))
                            {
                                //-2V to +7V
                                if (Convert.ToDouble(conditionObj.Value) > 7 || Convert.ToDouble(conditionObj.Value) < -2)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_LEVEL]\nThe PPMU voltage clamp level:\n-2V <= clamp volatge <= 7V\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("RTDataScope"))
                            {
                                if (Convert.ToBoolean(conditionObj.Value))
                                {
                                    bool _opensettingpanel_START = true, _opensettingpanel_STOP = true;
                                    if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                    {
                                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                        {
                                            //check is current subitem name is exist in the flow item subitems 
                                            XmlTextReader xmlReader = new XmlTextReader(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                            while (xmlReader.Read())
                                            {
                                                if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTARTMeasure")
                                                {
                                                    while (xmlReader.MoveToNextAttribute())
                                                    {
                                                        if (xmlReader.Name == "ID")
                                                        {
                                                            _opensettingpanel_START = false; //the START ID is valid for the exisitng flow item 
                                                        }
                                                    }
                                                }
                                                if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTOPMeasure")
                                                {
                                                    while (xmlReader.MoveToNextAttribute())
                                                    {
                                                        if (xmlReader.Name == "ID")
                                                        {
                                                            _opensettingpanel_STOP = false; //the STOP ID is valid for the exisitng flow item 
                                                        }
                                                    }
                                                }
                                            }
                                            xmlReader.Close();
                                        }
                                    }
                                    else
                                    {
                                        Directory.CreateDirectory(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\");
                                    }
                                    if (_opensettingpanel_START || _opensettingpanel_STOP)
                                    {
                                        _conditionObj = conditionObj;
                                        new Thread(() => new VIMonitorTriggerPanel(this).ShowDialog()).Start();
                                    }
                                }
                                else
                                {
                                    if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                    {
                                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                        {
                                            File.Delete(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                        }
                                    }
                                }
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation pass
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xPMUForceIMeasVOnDemand" ||
                                 conditionObj.ParentMethodName == "seq_DM500xPMUForceIDynamicMeasV" ||
                                 conditionObj.ParentMethodName == "seq_DM500xPMUForceIArmMeasV")
                        {
                            // Check if match the function's condition name //

                            if (conditionObj.Name.StartsWith("NPLC"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PinAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    DMlibrary = GetDMPinValues(flowname);
                                }
                                if (DMlibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMDM_E_INVALID_PINALIAS]\n {0} does not exist in the amap.\nPlease select the valid pin map from the amap\n", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            if (conditionObj.Name.StartsWith("ClampVL") || conditionObj.Name.StartsWith("ClampVH"))
                            {
                                //-2V to +7V
                                if (Convert.ToDouble(conditionObj.Value) > 7 || Convert.ToDouble(conditionObj.Value) < -2)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_LEVEL]\nThe PPMU voltage clamp level:\n-2V <= clamp volatge <= 7V\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("RTDataScope"))
                            {
                                if (Convert.ToBoolean(conditionObj.Value))
                                {
                                    bool _opensettingpanel_START = true, _opensettingpanel_STOP = true;
                                    if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                    {
                                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                        {
                                            //check is current subitem name is exist in the flow item subitems 
                                            XmlTextReader xmlReader = new XmlTextReader(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                            while (xmlReader.Read())
                                            {
                                                if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTARTMeasure")
                                                {
                                                    while (xmlReader.MoveToNextAttribute())
                                                    {
                                                        if (xmlReader.Name == "ID")
                                                        {
                                                            _opensettingpanel_START = false; //the START ID is valid for the exisitng flow item 
                                                        }
                                                    }
                                                }
                                                if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTOPMeasure")
                                                {
                                                    while (xmlReader.MoveToNextAttribute())
                                                    {
                                                        if (xmlReader.Name == "ID")
                                                        {
                                                            _opensettingpanel_STOP = false; //the STOP ID is valid for the exisitng flow item 
                                                        }
                                                    }
                                                }
                                            }
                                            xmlReader.Close();
                                        }
                                    }
                                    else
                                    {
                                        Directory.CreateDirectory(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\");
                                    }
                                    if (_opensettingpanel_START || _opensettingpanel_STOP)
                                    {
                                        _conditionObj = conditionObj;
                                        new Thread(() => new VIMonitorTriggerPanel(this).ShowDialog()).Start();
                                    }
                                }
                                else
                                {
                                    if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                    {
                                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                        {
                                            File.Delete(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                        }
                                    }
                                }
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation pass
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xPMUFVMIMeasLeakage" || conditionObj.ParentMethodName == "seq_DM500xPMUFVMILeakage_ParallelBroadcast" ||
                                 conditionObj.ParentMethodName == "seq_DM500xPMUFVMIAllChannelsMeasLeakage")
                        {
                            // Check if match the function's condition name //

                            if (conditionObj.Name.StartsWith("NPLC"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PinAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    DMlibrary = GetDMPinValues(flowname);
                                }
                                if (DMlibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMDM_E_INVALID_PINALIAS]\n {0} does not exist in the amap.\nPlease select the valid pin map from the amap\n", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_AM500xSMUMeasIOnDemand")
                        {
                            // Check if match the function's condition name //

                            if (conditionObj.Name.StartsWith("SMUESR"))
                            {
                                //0  <= resistance <= 10000mOhm
                                if (Convert.ToDouble(conditionObj.Value) > 10000 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_RESISTANCE]\nThe Equivalent Series Resistance for C load range:\n0ohm <= ESR <= 10ohm\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUCapLoad"))
                            {
                                //0 <= capacitance <= 160uF
                                if (Convert.ToDouble(conditionObj.Value) > 160e-6 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_AIBANDWIDTH_INVALID_LOAD]\nThe C load range:\n0F <= Capacitive Load <= 160uF\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUOutputResponseMode"))
                            {
                                //0 <= mode <= 2
                                if ((int)conditionObj.Value > 2 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\nThe compensation mode for targeted channels:\n0 <= Mode <= 2\n0: Safe Mode\n1: Manual compensation Mode\n2: Auto compensation Mode\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUSense"))
                            {
                                //0  <= sense mode <= 1
                                if ((int)conditionObj.Value > 1 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_SENSE]\nSpecifies whether to use local or remote sensing of the output voltage on the specified channel(s).\n0(LOCAL)\n1(REMOTE)\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUTransientMode"))
                            {
                                //0  <= slew rate <= 7
                                if ((int)conditionObj.Value > 7 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_TRANSIENT]\nSpecifies the value of output voltage slew rate in V/s on the specified channel(s).\n0(0.3125 V/μs)\n1(0.35 V/μs)\n2(0.43 V/μs)\n3(0.5 V/μs)\n4(0.62 V/μs)\n5(0.75 V/μs)\n6(0.875 V/μs)\n7(1 V/μs)\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUSamplingTime"))
                            {
                                //0  <= sampling time <= 7
                                if (Convert.ToDouble(conditionObj.Value) > 7 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_NPLC_TOO_BIG_WARNING]\nSpecifies the sampling time or NPLC on the specified channel(s).\n0.001 < SamplingTime < 13\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_AM500xSMUMeasIOnDemandSUM" ||
                                 conditionObj.ParentMethodName == "seq_AM500xSMUDynamicMeasISUM" ||
                                 conditionObj.ParentMethodName == "seq_AM500xSMUMeasVOnDemand" ||
                                 conditionObj.ParentMethodName == "seq_AM500xSMUDynamicMeasVSUM")
                        {
                            // Check if match the function's condition name //

                            if (conditionObj.Name.StartsWith("SMUESR"))
                            {
                                //0  <= resistance <= 10000mOhm
                                if (Convert.ToDouble(conditionObj.Value) > 10000 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_RESISTANCE]\nThe Equivalent Series Resistance for C load range:\n0ohm <= ESR <= 10ohm\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUCapLoad"))
                            {
                                //0 <= capacitance <= 160uF
                                if (Convert.ToDouble(conditionObj.Value) > 160e-6 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_AIBANDWIDTH_INVALID_LOAD]\nThe C load range:\n0F <= Capacitive Load <= 160uF\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUOutputResponseMode"))
                            {
                                //0 <= mode <= 2
                                if ((int)conditionObj.Value > 2 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\nThe compensation mode for targeted channels:\n0 <= Mode <= 2\n0: Safe Mode\n1: Manual compensation Mode\n2: Auto compensation Mode\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUSense"))
                            {
                                //0  <= sense mode <= 1
                                if ((int)conditionObj.Value > 1 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_SENSE]\nSpecifies whether to use local or remote sensing of the output voltage on the specified channel(s).\n0(LOCAL)\n1(REMOTE)\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUTransientMode"))
                            {
                                //0  <= slew rate <= 7
                                if ((int)conditionObj.Value > 7 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_TRANSIENT]\nSpecifies the value of output voltage slew rate in V/s on the specified channel(s).\n0(0.3125 V/μs)\n1(0.35 V/μs)\n2(0.43 V/μs)\n3(0.5 V/μs)\n4(0.62 V/μs)\n5(0.75 V/μs)\n6(0.875 V/μs)\n7(1 V/μs)\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUSamplingTime"))
                            {
                                //0  <= sampling time <= 7
                                if (Convert.ToDouble(conditionObj.Value) > 7 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_NPLC_TOO_BIG_WARNING]\nSpecifies the sampling time or NPLC on the specified channel(s).\n0.001 < SamplingTime < 13\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("RTDataScope"))
                            {
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation pass
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xCaptureImageCISReceiver")
                        {
                            if (conditionObj.Name.StartsWith("ImageHeight"))
                            {
                                height = Convert.ToDouble(conditionObj.Value);
                            }
                            if (conditionObj.Name.StartsWith("ImageWidth"))
                            {
                                width = Convert.ToDouble(conditionObj.Value);
                            }
                            if (conditionObj.Name.StartsWith("PCLKSamplingEdge"))
                            {
                                //Specifies the sampling edge of PClk. The CIS Receiver core samples the incoming signals at falling edge or rising edge of PClk. 0: PCLK_FALLING_EDGE; 1: PCLK_RISING_EDGE. Default set as 1.
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_PCLKSAMPLINGEDGE]\nSpecifies the sampling edge of PClk. The CIS Receiver core samples the incoming signals at falling edge or rising edge of PClk. 0: PCLK_FALLING_EDGE; 1: PCLK_RISING_EDGE.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("VSYNCActiveState"))
                            {
                                //Specifies the active state of VSync signal. VSync signal is valid only when it is in active low or active high state. 0: VSYNC_ACTIVE_LOW; 1: VSYNC_ACTIVE_HIGH. Default set as 1.
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VSYNCACTIVESTATE]\nSpecifies the active state of VSync signal. VSync signal is valid only when it is in active low or active high state. 0: VSYNC_ACTIVE_LOW; 1: VSYNC_ACTIVE_HIGH.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("HYSNCActiveState"))
                            {
                                //Specifies the active state of HSync signal.HSync signal is valid only when it is in active low or active high state. 0: HSYNC_ACTIVE_LOW; 1: HSYNC_ACTIVE_HIGH. Default set as 1.
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_HSYNCACTIVESTATE]\nSpecifies the active state of VSync signal. VSync signal is valid only when it is in active low or active high state. 0: VSYNC_ACTIVE_LOW; 1: VSYNC_ACTIVE_HIGH.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("FrameOffset"))
                            {
                                //Specifies the memory space offset location to store the acquired single or multiple images. The sum of frame_length and frame_offset shouldn’t exceed the maximum frame allowed. 0 ~= frame_offset ~= frame_max - 1.
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_FRAMEOFFSET]\nSpecifies the memory space offset location to store the acquired single or multiple images. The sum of frame_length and frame_offset shouldn’t exceed the maximum frame allowed. 0 ~= frame_offset ~= frame_max - 1.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("FrameLength"))
                            {
                                //Specifies the number of frame images to be acquired, depending on the image width and height are set in Image_CIS_Receiver_Configure with following equation: Maximum Frame = 2097152/ ((height * width) / 32).
                                if (Convert.ToDouble(conditionObj.Value) > (2097152 / ((height * width) / 32)) || (Convert.ToDouble(conditionObj.Value) < 0))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_FRAMELENGTH]\nSpecifies the number of frame images to be acquired, depending on the image width and height are set in Image_CIS_Receiver_Configure with following equation: Maximum Frame = 2097152/ ((height * width) / 32).";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("AveragingCount"))
                            {
                                //Specifies the number of frames that are required to perform pixel to pixel averaging. 1 ≤ averaging_count ≤ 16.
                                if (Convert.ToDouble(conditionObj.Value) > 16 || Convert.ToDouble(conditionObj.Value) < 1)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_AVERAGINGCOUNT]\nSpecifies the number of frames that are required to perform pixel to pixel averaging. 1 ≤ averaging_count ≤ 16.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("IgnoreCount"))
                            {
                                //Specifies ignore count.0 ~= ignore_count ~= 15.
                                if (Convert.ToDouble(conditionObj.Value) > 15 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_IGNORECOUNT]\nSpecifies ignore count.0 ~= ignore_count ~= 15.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PDataBusWidth"))
                            {
                                //Specifies the width of PData bus. Programmable PData bus width up to 16 bits, 1 ~= data_width ~= 16.
                                if (Convert.ToDouble(conditionObj.Value) > 16 || Convert.ToDouble(conditionObj.Value) < 1)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_PDATABUSWIDTH]\nSpecifies the width of PData bus. Programmable PData bus width up to 16 bits, 1 ~= data_width ~= 16.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("VectorSetName"))
                            {
                                if (!IsSaveAll)
                                {
                                    Vectorlibrary = GetVectorFiles(flowname);
                                }
                                //check is the vector file exist
                                if (Vectorlibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMVECTOR_NOT_FOUND]\n.pbin file is not found in the directory\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("TestOption"))
                            {
                                //Specifies the test parameter type. 0= Mean; 1= StandardDev; 2= DefectCount; 3= MaxDefect; 4= RowDiff; 5= ColDiff; 6= MaxIndex.
                                if (Convert.ToDouble(conditionObj.Value) > 6 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_PDATABUSWIDTH]\nSpecifies the test parameter type. 0= Mean; 1= StandardDev; 2= DefectCount; 3= MaxDefect; 4= RowDiff; 5= ColDiff; 6= MaxIndex.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xFunctionalContinuityTest")
                        {
                            // Check if match the function's condition name //
                            if (conditionObj.Name.StartsWith("OpenTestVectorSetName"))
                            {
                                if (!IsSaveAll)
                                {
                                    Vectorlibrary = GetVectorFiles(flowname);
                                }
                                if (Vectorlibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMVECTOR_NOT_FOUND]\n {0}.pbin does not exist in the amap.\nPlease select the valid pbin file", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("ShortTestVectorSetName"))
                            {
                                if (!IsSaveAll)
                                {
                                    Vectorlibrary = GetVectorFiles(flowname);
                                }
                                if (Vectorlibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMVECTOR_NOT_FOUND]\n {0}.pbin does not exist in the amap.\nPlease select the valid pbin file", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("OpenTestPELevelSet"))
                            {
                                //check is the PE lvl file exist
                                if (PElvllibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format(@"{2}[AEMDM_E_INVALID_PELEVEL]{2} {0}.plevel does not exist{2}Please select the existing PLevel file in {2}C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\{1}\PLevel ", (string)conditionObj.Value, flowname, Environment.NewLine);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("ShortTestPELevelSet"))
                            {
                                //check is the PE lvl file exist
                                if (PElvllibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format(@"{2}[AEMDM_E_INVALID_PELEVEL]{2} {0}.plevel does not exist{2}Please select the existing PLevel file in {2}C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\{1}\PLevel ", (string)conditionObj.Value, flowname, Environment.NewLine);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PinAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    DMlibrary = GetDMPinValues(flowname);
                                }
                                if (DMlibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMDM_E_INVALID_PINALIAS]\n {0} does not exist in the amap.\nPlease select the valid pin map from the amap\n", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }

                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xPMUMeasIOnDemand" ||
                                 conditionObj.ParentMethodName == "seq_DM500xPMUDynamicMeasI" ||
                                 conditionObj.ParentMethodName == "seq_DM500xPMUMeasVOnDemand" ||
                                 conditionObj.ParentMethodName == "seq_DM500xPMUDynamicMeasV")
                        {
                            // Check if match the function's condition name //

                            if (conditionObj.Name.StartsWith("NPLC"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PinAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    DMlibrary = GetDMPinValues(flowname);
                                }
                                if (DMlibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMDM_E_INVALID_PINALIAS]\n {0} does not exist in the amap.\nPlease select the valid pin map from the amap\n", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("RTDataScope"))
                            {
                                if (Convert.ToBoolean(conditionObj.Value))
                                {
                                    bool _opensettingpanel_START = true, _opensettingpanel_STOP = true;
                                    if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                    {
                                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                        {
                                            //check is current subitem name is exist in the flow item subitems 
                                            XmlTextReader xmlReader = new XmlTextReader(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                            while (xmlReader.Read())
                                            {
                                                if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTARTMeasure")
                                                {
                                                    while (xmlReader.MoveToNextAttribute())
                                                    {
                                                        if (xmlReader.Name == "ID")
                                                        {
                                                            _opensettingpanel_START = false; //the START ID is valid for the exisitng flow item 
                                                        }
                                                    }
                                                }
                                                if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTOPMeasure")
                                                {
                                                    while (xmlReader.MoveToNextAttribute())
                                                    {
                                                        if (xmlReader.Name == "ID")
                                                        {
                                                            _opensettingpanel_STOP = false; //the STOP ID is valid for the exisitng flow item 
                                                        }
                                                    }
                                                }
                                            }
                                            xmlReader.Close();
                                        }
                                    }
                                    else
                                    {
                                        Directory.CreateDirectory(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\");
                                    }
                                    if (_opensettingpanel_START || _opensettingpanel_STOP)
                                    {
                                        _conditionObj = conditionObj;
                                        new Thread(() => new VIMonitorTriggerPanel(this).ShowDialog()).Start();
                                    }
                                }
                                else
                                {
                                    if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                    {
                                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                        {
                                            File.Delete(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                        }
                                    }
                                }
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation pass
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xPMUArmMeasI" ||
                                 conditionObj.ParentMethodName == "seq_DM500xPMUForceVArmMeasI")
                        {
                            // Check if match the function's condition name //

                            if (conditionObj.Name.StartsWith("NPLC"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("TriggerOption"))
                            {
                                //Specifies triggering point of physical trigger. 0 = trigger when rising edge; 1: trigger when falling edge; 2: trigger when level is low; 3: trigger when level is high. Default set as 0.
                                if (Convert.ToDouble(conditionObj.Value) > 3 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_TRIGGER_OPTION]\nSpecifies triggering point of physical trigger. 0 = trigger when rising edge; 1: trigger when falling edge; 2: trigger when level is low; 3: trigger when level is high.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PinAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    DMlibrary = GetDMPinValues(flowname);
                                }
                                if (DMlibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMDM_E_INVALID_PINALIAS]\n {0} does not exist in the amap.\nPlease select the valid pin map from the amap\n", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("RTDataScope"))
                            {
                                if (Convert.ToBoolean(conditionObj.Value))
                                {
                                    bool _opensettingpanel_START = true, _opensettingpanel_STOP = true;
                                    if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                    {
                                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                        {
                                            //check is current subitem name is exist in the flow item subitems 
                                            XmlTextReader xmlReader = new XmlTextReader(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                            while (xmlReader.Read())
                                            {
                                                if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTARTMeasure")
                                                {
                                                    while (xmlReader.MoveToNextAttribute())
                                                    {
                                                        if (xmlReader.Name == "ID")
                                                        {
                                                            _opensettingpanel_START = false; //the START ID is valid for the exisitng flow item 
                                                        }
                                                    }
                                                }
                                                if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTOPMeasure")
                                                {
                                                    while (xmlReader.MoveToNextAttribute())
                                                    {
                                                        if (xmlReader.Name == "ID")
                                                        {
                                                            _opensettingpanel_STOP = false; //the STOP ID is valid for the exisitng flow item 
                                                        }
                                                    }
                                                }
                                            }
                                            xmlReader.Close();
                                        }
                                    }
                                    else
                                    {
                                        Directory.CreateDirectory(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\");
                                    }
                                    if (_opensettingpanel_START || _opensettingpanel_STOP)
                                    {
                                        _conditionObj = conditionObj;
                                        new Thread(() => new VIMonitorTriggerPanel(this).ShowDialog()).Start();
                                    }
                                }
                                else
                                {
                                    if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                    {
                                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                        {
                                            File.Delete(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                        }
                                    }
                                }
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation pass
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xPMUMeasISUM" ||
                                 conditionObj.ParentMethodName == "seq_DM500xPMUMeasVSUM")
                        {
                            // Check if match the function's condition name //

                            if (conditionObj.Name.StartsWith("NPLC"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PMUMeasType"))
                            {
                                //Specifies the measure mode where Mode0: PMU Static Measure Mode; Mode1: PMU Dynamic Measure Mode.
                                if (Convert.ToDouble(conditionObj.Value) > 0 || Convert.ToDouble(conditionObj.Value) < 1)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SETTING]\nSpecifies the measure mode where Mode0: PMU Static Measure Mode; Mode1: PMU Dynamic Measure Mode.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xPMUArmMeasV")
                        {
                            // Check if match the function's condition name //

                            if (conditionObj.Name.StartsWith("NPLC"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PMUMeasType"))
                            {
                                //Specifies the measure mode where Mode0: PMU Static Measure Mode; Mode1: PMU Dynamic Measure Mode.
                                if (Convert.ToDouble(conditionObj.Value) > 0 || Convert.ToDouble(conditionObj.Value) < 1)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SETTING]\nSpecifies the measure mode where Mode0: PMU Static Measure Mode; Mode1: PMU Dynamic Measure Mode.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("VectorSetName"))
                            {
                                if (!IsSaveAll)
                                {
                                    Vectorlibrary = GetVectorFiles(flowname);
                                }
                                //check is the vector file exist
                                if (Vectorlibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMVECTOR_NOT_FOUND]\n.pbin file is not found in the directory\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("TriggerOption"))
                            {
                                //Specifies triggering point of physical trigger. 0 = trigger when rising edge; 1: trigger when falling edge; 2: trigger when level is low; 3: trigger when level is high. Default set as 0.
                                if (Convert.ToDouble(conditionObj.Value) > 0 || Convert.ToDouble(conditionObj.Value) < 3)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nSpecifies triggering point of physical trigger. 0 = trigger when rising edge; 1: trigger when falling edge; 2: trigger when level is low; 3: trigger when level is high.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("RTDataScope"))
                            {
                                if (Convert.ToBoolean(conditionObj.Value))
                                {
                                    bool _opensettingpanel_START = true, _opensettingpanel_STOP = true;
                                    if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                    {
                                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                        {
                                            //check is current subitem name is exist in the flow item subitems 
                                            XmlTextReader xmlReader = new XmlTextReader(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                            while (xmlReader.Read())
                                            {
                                                if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTARTMeasure")
                                                {
                                                    while (xmlReader.MoveToNextAttribute())
                                                    {
                                                        if (xmlReader.Name == "ID")
                                                        {
                                                            _opensettingpanel_START = false; //the START ID is valid for the exisitng flow item 
                                                        }
                                                    }
                                                }
                                                if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "TriggerSTOPMeasure")
                                                {
                                                    while (xmlReader.MoveToNextAttribute())
                                                    {
                                                        if (xmlReader.Name == "ID")
                                                        {
                                                            _opensettingpanel_STOP = false; //the STOP ID is valid for the exisitng flow item 
                                                        }
                                                    }
                                                }
                                            }
                                            xmlReader.Close();
                                        }
                                    }
                                    else
                                    {
                                        Directory.CreateDirectory(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\");
                                    }
                                    if (_opensettingpanel_START || _opensettingpanel_STOP)
                                    {
                                        _conditionObj = conditionObj;
                                        new Thread(() => new VIMonitorTriggerPanel(this).ShowDialog()).Start();
                                    }
                                }
                                else
                                {
                                    if (Directory.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\"))
                                    {
                                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml"))
                                        {
                                            File.Delete(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + conditionObj.FlowName + "\\" + conditionObj.FlowName + "\\RTPlotter\\" + conditionObj.CurrentFlowItem.DisplayID + "." + conditionObj.ParentName + ".xml");
                                        }
                                    }
                                }
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation pass
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        //test item func end
                        else
                        {
                            //validation pass
                            conditionObj.ValidationResult.IsValidatedSuccess = true;
                            return true;
                        }
                    }
                    #endregion

                    #region control step flow type condition validator 
                    else if (conditionObj.ParentType == typeof(ControlStep))
                    {
                        if (conditionObj.ParentMethodName == "seq_AM500xDPSFVMIControl")
                        {
                            if (conditionObj.Name.StartsWith("SMUESR"))
                            {
                                //0  <= resistance <= 10000mOhm
                                if (Convert.ToDouble(conditionObj.Value) > 10000 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_RESISTANCE]\nThe Equivalent Series Resistance for C load range:\n0ohm <= ESR <= 10ohm\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUCapLoad"))
                            {
                                //0 <= capacitance <= 160uF
                                if (Convert.ToDouble(conditionObj.Value) > 160e-6 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_AIBANDWIDTH_INVALID_LOAD]\nThe C load range:\n0F <= Capacitive Load <= 160uF\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUOutputResponseMode"))
                            {
                                //0 <= mode <= 2
                                if ((int)conditionObj.Value > 2 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\nThe compensation mode for targeted channels:\n0 <= Mode <= 2\n0: Safe Mode\n1: Manual compensation Mode\n2: Auto compensation Mode\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUSense"))
                            {
                                //0  <= sense mode <= 1
                                if ((int)conditionObj.Value > 1 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_SENSE]\nSpecifies whether to use local or remote sensing of the output voltage on the specified channel(s).\n0(LOCAL)\n1(REMOTE)\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUTransientMode"))
                            {
                                //0  <= slew rate <= 7
                                if ((int)conditionObj.Value > 7 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_TRANSIENT]\nSpecifies the value of output voltage slew rate in V/s on the specified channel(s).\n0(0.3125 V/μs)\n1(0.35 V/μs)\n2(0.43 V/μs)\n3(0.5 V/μs)\n4(0.62 V/μs)\n5(0.75 V/μs)\n6(0.875 V/μs)\n7(1 V/μs)\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUSamplingTime"))
                            {
                                //0  <= sampling time <= 7
                                if (Convert.ToDouble(conditionObj.Value) > 7 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_NPLC_TOO_BIG_WARNING]\nSpecifies the sampling time or NPLC on the specified channel(s).\n0.001 < SamplingTime < 13\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUClampI"))
                            {

                                //-1.2  <= clampI <= 1.2
                                if (Convert.ToDouble(conditionObj.Value) < -1.2 || Convert.ToDouble(conditionObj.Value) > 1.2)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_CURRENT_LIMIT]\nSpecifies the ClampI on range.\n-1.2A < clampI < 1.2A\n\n";
                                    return false; //validation failed
                                }
                                else
                                {

                                    //check is library exist any stored value 
                                    if (DriveVLibrary.Count > 0 && DriveVLibrary.ContainsKey(conditionObj.ParentFullName))
                                    {
                                        DriveVLibrary.TryGetValue(conditionObj.ParentFullName, out DriveVRangeLibrary);
                                        foreach (var item in DriveVRangeLibrary)
                                        {
                                            if (DriveVRangeLibrary.ContainsValue(4))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 1.2 || Convert.ToDouble(conditionObj.Value) < -1.2)
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_CURRENT_LIMIT]\nSpecifies the ClampI on range.\n-1.2A < clampI < 1.2A\n\n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            if (DriveVRangeLibrary.ContainsValue(8))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 500e-3 || Convert.ToDouble(conditionObj.Value) < -500e-3)
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_CURRENT_LIMIT]\nSpecifies the ClampI on range.\n-500mA < clampI < 500mA\n\n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            if (DriveVRangeLibrary.ContainsValue(20))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 25e-3 || Convert.ToDouble(conditionObj.Value) < -25e-3)
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n\n[AEMDCPWR_E_INVALID_CURRENT_LIMIT]\nSpecifies the ClampI on range.\n-25mA < clampI < 25mA\n\n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            else
                                            {
                                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                return true; //validation pass
                                            }
                                        }
                                        conditionObj.ValidationResult.IsValidatedSuccess = true;
                                        return true; //validation pass

                                    }
                                    //make sure clampI suite in the voltage range                             }
                                    else
                                    {
                                        //clear library before adding in new value, due to value will keep changing 
                                        ClampIlibrary.Clear();
                                        ClampIlibrary = DriveIRange(Convert.ToDouble(conditionObj.Value), conditionObj.ParentFullName);
                                        conditionObj.ValidationResult.IsValidatedSuccess = true;
                                        return true; //validation pass
                                    }
                                }

                            }
                            //check is am pin exist in amap
                            else if (AMlibrary.ContainsKey(conditionObj.Name))
                            {
                                if (AMlibrary[conditionObj.Name].ToLower().Contains("am575x"))
                                {
                                    if (Convert.ToDouble(conditionObj.Value) > 20 || Convert.ToDouble(conditionObj.Value) < -4)
                                    {
                                        conditionObj.ValidationResult.IsValidatedSuccess = false;
                                        conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nSpecifies the Voltage on the specified channel(s).\n-4V  <= Voltage <= 20V \n";
                                        return false; //validation failed
                                    }
                                    else
                                    {
                                        if (ClampIlibrary.Count > 0 && ClampIlibrary.ContainsKey(conditionObj.ParentFullName))
                                        {
                                            if (ClampIlibrary.ContainsValue(1.2))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 4)
                                                {

                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nVoltage out of range -4 < Voltage < 4V @ current range of 1.2A \n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {
                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            if (ClampIlibrary.ContainsValue(500e-3))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 8)
                                                {

                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nVoltage out of range -4V < Voltage < 8V @ current range of 500mA\n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {

                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            if (ClampIlibrary.ContainsValue(25e-3))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 20)
                                                {

                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nVoltage out of range -4V < Voltage < 20V @ current range of 25mA\n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {

                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            else
                                            {
                                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                return true; //validation pass
                                            }
                                        }
                                        else
                                        {
                                            DriveVRangeLibrary = StoreDriveVRange(conditionObj.Name, Convert.ToDouble(conditionObj.Value));
                                            DriveVLibrary = DriveVRange(conditionObj.ParentFullName, DriveVRangeLibrary);
                                            conditionObj.ValidationResult.IsValidatedSuccess = true;
                                            return true; //validation pass
                                        }
                                    }
                                }
                                else if (AMlibrary[conditionObj.Name].ToLower().Contains("am570x"))
                                {
                                    if (Convert.ToDouble(conditionObj.Value) > 2 || Convert.ToDouble(conditionObj.Value) < -2)
                                    {
                                        conditionObj.ValidationResult.IsValidatedSuccess = false;
                                        conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nVoltage out of range -2 < Voltage < 2V @ current range of 300mA \n";
                                        return false; //validation failed
                                    }
                                    else
                                    {
                                        if (ClampIlibrary.Count > 0 && ClampIlibrary.ContainsKey(conditionObj.ParentFullName))
                                        {
                                            if (ClampIlibrary.ContainsValue(1.2))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 4)
                                                {

                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nVoltage out of range -6 < Voltage < 6V @ current range of 300mA \n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {
                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            if (ClampIlibrary.ContainsValue(500e-3))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 8)
                                                {

                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nVoltage out of range -20V < Voltage < 20V @ current range of 300mA\n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {

                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            if (ClampIlibrary.ContainsValue(25e-3))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 20)
                                                {

                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nVoltage out of range -60V < Voltage < 60V @ current range of 100mA\n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {

                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            else
                                            {
                                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                return true; //validation pass
                                            }
                                        }
                                        else
                                        {
                                            DriveVRangeLibrary = StoreDriveVRange(conditionObj.Name, Convert.ToDouble(conditionObj.Value));
                                            DriveVLibrary = DriveVRange(conditionObj.ParentFullName, DriveVRangeLibrary);
                                            conditionObj.ValidationResult.IsValidatedSuccess = true;
                                            return true; //validation pass
                                        }
                                    }
                                }
                                return true;
                            }
                            else
                            {
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation fail
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_AM500xDPSFIMVControl")
                        {
                            if (conditionObj.Name.StartsWith("SMUESR"))
                            {
                                //0  <= resistance <= 10000mOhm
                                if (Convert.ToDouble(conditionObj.Value) > 10000 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_RESISTANCE]\nThe Equivalent Series Resistance for C load range:\n0ohm <= ESR <= 10ohm\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUCapLoad"))
                            {
                                //0 <= capacitance <= 160uF
                                if (Convert.ToDouble(conditionObj.Value) > 160e-6 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_AIBANDWIDTH_INVALID_LOAD]\nThe C load range:\n0F <= Capacitive Load <= 160uF\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUOutputResponseMode"))
                            {
                                //0 <= mode <= 2
                                if ((int)conditionObj.Value > 2 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\nThe compensation mode for targeted channels:\n0 <= Mode <= 2\n0: Safe Mode\n1: Manual compensation Mode\n2: Auto compensation Mode\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUSense"))
                            {
                                //0  <= sense mode <= 1
                                if ((int)conditionObj.Value > 1 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_SENSE]\nSpecifies whether to use local or remote sensing of the output voltage on the specified channel(s).\n0(LOCAL)\n1(REMOTE)\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUTransientMode"))
                            {
                                //0  <= slew rate <= 7
                                if ((int)conditionObj.Value > 7 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_TRANSIENT]\nSpecifies the value of output voltage slew rate in V/s on the specified channel(s).\n0(0.3125 V/μs)\n1(0.35 V/μs)\n2(0.43 V/μs)\n3(0.5 V/μs)\n4(0.62 V/μs)\n5(0.75 V/μs)\n6(0.875 V/μs)\n7(1 V/μs)\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUSamplingTime"))
                            {
                                //0  <= sampling time <= 7
                                if (Convert.ToDouble(conditionObj.Value) > 7 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_NPLC_TOO_BIG_WARNING]\nSpecifies the sampling time or NPLC on the specified channel(s).\n0.001 < SamplingTime < 13\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (AMlibrary.ContainsKey(conditionObj.Name))
                            {

                                //-1.2  <= clampI <= 1.2
                                if (Convert.ToDouble(conditionObj.Value) < -1.2 || Convert.ToDouble(conditionObj.Value) > 1.2)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_CURRENT_LIMIT]\nSpecifies the ClampI on range.\n-1.2A < clampI < 1.2A\n\n";
                                    return false; //validation failed
                                }
                                else
                                {

                                    //check is library exist any stored value 
                                    if (DriveVLibrary.Count > 0 && DriveVLibrary.ContainsKey(conditionObj.ParentFullName))
                                    {
                                        DriveVLibrary.TryGetValue(conditionObj.ParentFullName, out DriveVRangeLibrary);
                                        foreach (var item in DriveVRangeLibrary)
                                        {
                                            if (DriveVRangeLibrary.ContainsValue(4))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 1.2 || Convert.ToDouble(conditionObj.Value) < -1.2)
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_CURRENT_LIMIT]\nSpecifies the ClampI on range.\n-1.2A < clampI < 1.2A\n\n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            if (DriveVRangeLibrary.ContainsValue(8))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 500e-3 || Convert.ToDouble(conditionObj.Value) < -500e-3)
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_CURRENT_LIMIT]\nSpecifies the ClampI on range.\n-500mA < clampI < 500mA\n\n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            if (DriveVRangeLibrary.ContainsValue(20))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 25e-3 || Convert.ToDouble(conditionObj.Value) < -25e-3)
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n\n[AEMDCPWR_E_INVALID_CURRENT_LIMIT]\nSpecifies the ClampI on range.\n-25mA < clampI < 25mA\n\n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            else
                                            {
                                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                return true; //validation pass
                                            }
                                        }
                                        conditionObj.ValidationResult.IsValidatedSuccess = true;
                                        return true; //validation pass

                                    }
                                    //make sure clampI suite in the voltage range                             }
                                    else
                                    {
                                        //clear library before adding in new value, due to value will keep changing 
                                        ClampIlibrary.Clear();
                                        ClampIlibrary = DriveIRange(Convert.ToDouble(conditionObj.Value), conditionObj.ParentFullName);
                                        conditionObj.ValidationResult.IsValidatedSuccess = true;
                                        return true; //validation pass
                                    }
                                }

                            }
                            //check is am pin exist in amap
                            else if (conditionObj.Name.StartsWith("SMUClampV"))
                            {
                                if (Convert.ToDouble(conditionObj.Value) > 20 || Convert.ToDouble(conditionObj.Value) < -4)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nSpecifies the Voltage on the specified channel(s).\n-4V  <= Voltage <= 20V \n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    if (ClampIlibrary.Count > 0 && ClampIlibrary.ContainsKey(conditionObj.ParentFullName))
                                    {
                                        if (ClampIlibrary.ContainsValue(1.2))
                                        {
                                            if (Convert.ToDouble(conditionObj.Value) > 4)
                                            {

                                                conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nVoltage out of range -4 < Voltage < 4V @ current range of 1.2A \n";
                                                return false; //validation failed
                                            }
                                            else
                                            {
                                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                return true; //validation pass
                                            }
                                        }
                                        if (ClampIlibrary.ContainsValue(500e-3))
                                        {
                                            if (Convert.ToDouble(conditionObj.Value) > 8)
                                            {

                                                conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nVoltage out of range -4V < Voltage < 8V @ current range of 500mA\n";
                                                return false; //validation failed
                                            }
                                            else
                                            {

                                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                return true; //validation pass
                                            }
                                        }
                                        if (ClampIlibrary.ContainsValue(25e-3))
                                        {
                                            if (Convert.ToDouble(conditionObj.Value) > 20)
                                            {

                                                conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nVoltage out of range -4V < Voltage < 20V @ current range of 25mA\n";
                                                return false; //validation failed
                                            }
                                            else
                                            {

                                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                return true; //validation pass
                                            }
                                        }
                                        else
                                        {
                                            conditionObj.ValidationResult.IsValidatedSuccess = true;
                                            return true; //validation pass
                                        }
                                    }
                                    else
                                    {
                                        DriveVRangeLibrary = StoreDriveVRange(conditionObj.Name, Convert.ToDouble(conditionObj.Value));
                                        DriveVLibrary = DriveVRange(conditionObj.ParentFullName, DriveVRangeLibrary);
                                        conditionObj.ValidationResult.IsValidatedSuccess = true;
                                        return true; //validation pass
                                    }
                                }
                            }
                            else
                            {
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation fail
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xFunctionControl")
                        {
                            if (conditionObj.Name.StartsWith("PEOutputTransient"))
                            {
                                //0  <= PEOutputTransient <= 31
                                if (Convert.ToDouble(conditionObj.Value) > 31 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_TRANSIENT]\nSpecifies the PE output transient to configures the PE slew rate. Range from 0(slowest) ~ option ~ 31(fastest). Default set as 31 (Fastest).";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PELevelSet"))
                            {
                                //check is the PE lvl file exist
                                if (PElvllibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format(@"{2}[AEMDM_E_INVALID_PELEVEL]{2} {0}.plevel does not exist{2}Please select the existing PLevel file in {2}C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\{1}\PLevel ", (string)conditionObj.Value, flowname, Environment.NewLine);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_AM500xDPSFVMIVoltageLevelCurrentLimitControl")
                        {
                            if (conditionObj.Name.StartsWith("SMUClampI"))
                            {

                                //-1.2  <= clampI <= 1.2
                                if (Convert.ToDouble(conditionObj.Value) < -1.2 || Convert.ToDouble(conditionObj.Value) > 1.2)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_CURRENT_LIMIT]\nSpecifies the ClampI on range.\n-1.2A < clampI < 1.2A\n";
                                    return false; //validation failed
                                }
                                else
                                {

                                    //check is library exist any stored value 
                                    if (DriveVLibrary.Count > 0 && DriveVLibrary.ContainsKey(conditionObj.ParentFullName))
                                    {
                                        DriveVLibrary.TryGetValue(conditionObj.ParentFullName, out DriveVRangeLibrary);
                                        foreach (var item in DriveVRangeLibrary)
                                        {
                                            if (DriveVRangeLibrary.ContainsValue(4))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 1.2 || Convert.ToDouble(conditionObj.Value) < -1.2)
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_CURRENT_LIMIT]\nClampI out of Range .\n-1.2A < ClampI < 1.2A\n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            if (DriveVRangeLibrary.ContainsValue(8))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 500e-3 || Convert.ToDouble(conditionObj.Value) < -500e-3)
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_CURRENT_LIMIT]\nClampI out of Range .\n-500mA < ClampI < 500mA\n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            if (DriveVRangeLibrary.ContainsValue(20))
                                            {
                                                if (Convert.ToDouble(conditionObj.Value) > 25e-3 || Convert.ToDouble(conditionObj.Value) < -25e-3)
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_CURRENT_LIMIT]\nClampI out of Range .\n-25mA < ClampI < 25mA\n";
                                                    return false; //validation failed
                                                }
                                                else
                                                {
                                                    DriveVLibrary.Clear();
                                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                    return true; //validation pass
                                                }
                                            }
                                            else
                                            {
                                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                return true; //validation pass
                                            }
                                        }
                                        conditionObj.ValidationResult.IsValidatedSuccess = true;
                                        return true; //validation pass

                                    }
                                    //make sure clampI suite in the voltage range                             }
                                    else
                                    {
                                        //clear library before adding in new value, due to value will keep changing 
                                        ClampIlibrary.Clear();
                                        ClampIlibrary = DriveIRange(Convert.ToDouble(conditionObj.Value), conditionObj.ParentFullName);
                                        conditionObj.ValidationResult.IsValidatedSuccess = true;
                                        return true; //validation pass
                                    }
                                }

                            }
                            //check is am pin exist in amap
                            else if (AMlibrary.ContainsKey(conditionObj.Name))
                            {
                                if (Convert.ToDouble(conditionObj.Value) > 20 || Convert.ToDouble(conditionObj.Value) < -4)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nSpecifies the Voltage on the specified channel(s).\n-4V  <= Voltage <= 20V\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    if (ClampIlibrary.Count > 0 && ClampIlibrary.ContainsKey(conditionObj.ParentFullName))
                                    {
                                        if (ClampIlibrary.ContainsValue(1.2))
                                        {
                                            if (Convert.ToDouble(conditionObj.Value) > 4)
                                            {

                                                conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nVoltage out of range -4 < Voltage < 4V @ current range of 1.2A \n";
                                                return false; //validation failed
                                            }
                                            else
                                            {
                                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                return true; //validation pass
                                            }
                                        }
                                        if (ClampIlibrary.ContainsValue(500e-3))
                                        {
                                            if (Convert.ToDouble(conditionObj.Value) > 8)
                                            {

                                                conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nVoltage out of range -4V < Voltage < 8V @ current range of 500mA\n";
                                                return false; //validation failed
                                            }
                                            else
                                            {

                                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                return true; //validation pass
                                            }
                                        }
                                        if (ClampIlibrary.ContainsValue(25e-3))
                                        {
                                            if (Convert.ToDouble(conditionObj.Value) > 20)
                                            {

                                                conditionObj.ValidationResult.IsValidatedSuccess = false;
                                                conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nVoltage out of range -4V < Voltage < 20V @ current range of 25mA\n";
                                                return false; //validation failed
                                            }
                                            else
                                            {

                                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                                return true; //validation pass
                                            }
                                        }
                                        else
                                        {
                                            conditionObj.ValidationResult.IsValidatedSuccess = true;
                                            return true; //validation pass
                                        }
                                    }
                                    else
                                    {
                                        DriveVRangeLibrary = StoreDriveVRange(conditionObj.Name, Convert.ToDouble(conditionObj.Value));
                                        DriveVLibrary = DriveVRange(conditionObj.ParentFullName, DriveVRangeLibrary);
                                        conditionObj.ValidationResult.IsValidatedSuccess = true;
                                        return true; //validation pass
                                    }
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUSamplingTime"))
                            {
                                //0.001 <= SMUSamplingTime <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_AM500xConfigureVoltageLimitRangeControl" ||
                                 conditionObj.ParentMethodName == "seq_AM500xConfigureOutputSwitchControl")
                        {

                            //check is am pin exist in amap
                            if (AMlibrary.ContainsKey(conditionObj.Name))
                            {
                                if (Convert.ToDouble(conditionObj.Value) > 20 || Convert.ToDouble(conditionObj.Value) < -4)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LEVEL]\nSpecifies the Voltage on the specified channel(s).\n-4V  <= Voltage <= 20V\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUSamplingTime"))
                            {
                                //0.001 <= SMUSamplingTime <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xRunVectorControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xDPINVecLoadRunVectorControl")
                        {
                            if (conditionObj.Name.StartsWith("VectorSetName"))
                            {
                                if (!IsSaveAll)
                                {
                                    Vectorlibrary = GetVectorFiles(flowname);
                                }
                                //check is the vector file exist
                                if (Vectorlibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMVECTOR_NOT_FOUND]\n.pbin file is not found in the directory\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("TriggerOption"))
                            {
                                //Specifies triggering point of physical trigger. 0 = trigger when rising edge; 1: trigger when falling edge; 2: trigger when level is low; 3: trigger when level is high. Default set as 0.
                                if (Convert.ToDouble(conditionObj.Value) > 3 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SETTING]\nSpecifies triggering point of physical trigger. 0 = trigger when rising edge; 1: trigger when falling edge; 2: trigger when level is low; 3: trigger when level is high.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xDPinOffControl")
                        {
                            if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_AM575xConfigureOutputResponseControl")
                        {
                            if (conditionObj.Name.StartsWith("SMUOutputResponseMode"))
                            {
                                //0 <= mode <= 2
                                if ((int)conditionObj.Value > 2 || (int)conditionObj.Value < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\nThe compensation mode for targeted channels:\n0 <= Mode <= 2\n0: Safe Mode\n1: Manual compensation Mode\n2: Auto compensation Mode\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUESR"))
                            {
                                //0  <= resistance <= 10000mOhm
                                if (Convert.ToDouble(conditionObj.Value) > 10000 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_RESISTANCE]\nThe Equivalent Series Resistance for C load range:\n0ohm <= ESR <= 10ohm\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SMUCapLoad"))
                            {
                                //0 <= capacitance <= 160uF
                                if (Convert.ToDouble(conditionObj.Value) > 160e-6 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_AIBANDWIDTH_INVALID_LOAD]\nThe C load range:\n0F <= Capacitive Load <= 160uF\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_CM500xDUTOutCbitControl")
                        {
                            if (conditionObj.Name.StartsWith("CBIT1") || conditionObj.Name.StartsWith("CBIT2") || conditionObj.Name.StartsWith("CBIT3")
                                || conditionObj.Name.StartsWith("CBIT4") || conditionObj.Name.StartsWith("CBIT5") || conditionObj.Name.StartsWith("CBIT6")
                                || conditionObj.Name.StartsWith("CBIT7") || conditionObj.Name.StartsWith("CBIT8") || conditionObj.Name.StartsWith("CBIT9")
                                || conditionObj.Name.StartsWith("CBIT10") || conditionObj.Name.StartsWith("CBIT11") || conditionObj.Name.StartsWith("CBIT12")
                                || conditionObj.Name.StartsWith("CBIT13") || conditionObj.Name.StartsWith("CBIT14") || conditionObj.Name.StartsWith("CBIT15")
                                || conditionObj.Name.StartsWith("CBIT16") || conditionObj.Name.StartsWith("CBIT17") || conditionObj.Name.StartsWith("CBIT18")
                                || conditionObj.Name.StartsWith("CBIT19") || conditionObj.Name.StartsWith("CBIT20") || conditionObj.Name.StartsWith("CBIT21")
                                || conditionObj.Name.StartsWith("CBIT22") || conditionObj.Name.StartsWith("CBIT23") || conditionObj.Name.StartsWith("CBIT24")
                                || conditionObj.Name.StartsWith("CBIT25") || conditionObj.Name.StartsWith("CBIT26") || conditionObj.Name.StartsWith("CBIT27")
                                || conditionObj.Name.StartsWith("CBIT28") || conditionObj.Name.StartsWith("CBIT29") || conditionObj.Name.StartsWith("CBIT30")
                                || conditionObj.Name.StartsWith("CBIT31") || conditionObj.Name.StartsWith("CBIT32") || conditionObj.Name.StartsWith("CBIT33")
                                || conditionObj.Name.StartsWith("CBIT34") || conditionObj.Name.StartsWith("CBIT35") || conditionObj.Name.StartsWith("CBIT36"))
                            {
                                //Specifies the Cbit output pin value where 1: CM_CONST_IO_HI 0: CM_CONST_IO_LO. Pin direction depends on CM501x_SetPortDirection() API settings based on set as CbitPort.
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_SETTING]\nSpecifies the Cbit output pin value where 1: CM_CONST_IO_HI 0: CM_CONST_IO_LO.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xCaptureImageCISReceiverControl")
                        {
                            if (conditionObj.Name.StartsWith("ImageHeight"))
                            {
                                height = Convert.ToDouble(conditionObj.Value);
                            }
                            if (conditionObj.Name.StartsWith("ImageWidth"))
                            {
                                width = Convert.ToDouble(conditionObj.Value);
                            }
                            if (conditionObj.Name.StartsWith("PCLKSamplingEdge"))
                            {
                                //Specifies the sampling edge of PClk. The CIS Receiver core samples the incoming signals at falling edge or rising edge of PClk. 0: PCLK_FALLING_EDGE; 1: PCLK_RISING_EDGE. Default set as 1.
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_PCLKSAMPLINGEDGE]\nSpecifies the sampling edge of PClk. The CIS Receiver core samples the incoming signals at falling edge or rising edge of PClk. 0: PCLK_FALLING_EDGE; 1: PCLK_RISING_EDGE.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("VSYNCActiveState"))
                            {
                                //Specifies the active state of VSync signal. VSync signal is valid only when it is in active low or active high state. 0: VSYNC_ACTIVE_LOW; 1: VSYNC_ACTIVE_HIGH. Default set as 1.
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VSYNCACTIVESTATE]\nSpecifies the active state of VSync signal. VSync signal is valid only when it is in active low or active high state. 0: VSYNC_ACTIVE_LOW; 1: VSYNC_ACTIVE_HIGH.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("HYSNCActiveState"))
                            {
                                //Specifies the active state of HSync signal.HSync signal is valid only when it is in active low or active high state. 0: HSYNC_ACTIVE_LOW; 1: HSYNC_ACTIVE_HIGH. Default set as 1.
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_HSYNCACTIVESTATE]\nSpecifies the active state of VSync signal. VSync signal is valid only when it is in active low or active high state. 0: VSYNC_ACTIVE_LOW; 1: VSYNC_ACTIVE_HIGH.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("FrameOffset"))
                            {
                                //Specifies the memory space offset location to store the acquired single or multiple images. The sum of frame_length and frame_offset shouldn’t exceed the maximum frame allowed. 0 ~= frame_offset ~= frame_max - 1.
                                if (Convert.ToDouble(conditionObj.Value) > (height - 1) || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_FRAMEOFFSET]\nSpecifies the memory space offset location to store the acquired single or multiple images. The sum of frame_length and frame_offset shouldn’t exceed the maximum frame allowed. 0 ~= frame_offset ~= frame_max - 1.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("FrameLength"))
                            {
                                //Specifies the number of frame images to be acquired, depending on the image width and height are set in Image_CIS_Receiver_Configure with following equation: Maximum Frame = 2097152/ ((height * width) / 32).
                                if (Convert.ToDouble(conditionObj.Value) > (2097152 / ((height * width) / 32)) || (Convert.ToDouble(conditionObj.Value) < 0))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_FRAMELENGTH]\nSpecifies the number of frame images to be acquired, depending on the image width and height are set in Image_CIS_Receiver_Configure with following equation: Maximum Frame = 2097152/ ((height * width) / 32).";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("AveragingCount"))
                            {
                                //Specifies the number of frames that are required to perform pixel to pixel averaging. 1 ≤ averaging_count ≤ 16.
                                if (Convert.ToDouble(conditionObj.Value) > 16 || Convert.ToDouble(conditionObj.Value) < 1)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_AVERAGINGCOUNT]\nSpecifies the number of frames that are required to perform pixel to pixel averaging. 1 ≤ averaging_count ≤ 16.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("IgnoreCount"))
                            {
                                //Specifies ignore count.0 ~= ignore_count ~= 15.
                                if (Convert.ToDouble(conditionObj.Value) > 15 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_IGNORECOUNT]\nSpecifies ignore count.0 ~= ignore_count ~= 15.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PDataBusWidth"))
                            {
                                //Specifies the width of PData bus. Programmable PData bus width up to 16 bits, 1 ~= data_width ~= 16.
                                if (Convert.ToDouble(conditionObj.Value) > 16 || Convert.ToDouble(conditionObj.Value) < 1)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_PDATABUSWIDTH]\nSpecifies the width of PData bus. Programmable PData bus width up to 16 bits, 1 ~= data_width ~= 16.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("VectorSetName"))
                            {
                                if (!IsSaveAll)
                                {
                                    Vectorlibrary = GetVectorFiles(flowname);
                                }
                                //check is the vector file exist
                                if (Vectorlibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMVECTOR_NOT_FOUND]\n.pbin file is not found in the directory\n";
                                    return false; //validation fail
                                }
                            }

                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xClockGenerator_1_Control" ||
                                conditionObj.ParentMethodName == "seq_DM500xClockGenerator_2_Control" ||
                                conditionObj.ParentMethodName == "seq_DM500xClockGenerator_3_Control" ||
                                conditionObj.ParentMethodName == "seq_DM500xClockGenerator_4_Control")
                        {
                            if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PELevelSet"))
                            {
                                //check is the PE lvl file exist
                                if (PElvllibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format(@"{2}[AEMDM_E_INVALID_PELEVEL]{2} {0}.plevel does not exist{2}Please select the existing PLevel file in {2}C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\{1}\PLevel ", (string)conditionObj.Value, flowname, Environment.NewLine);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PEOutputTransient"))
                            {
                                //0  <= PEOutputTransient <= 31
                                if (Convert.ToDouble(conditionObj.Value) > 31 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_TRANSIENT]\nSpecifies the PE output transient to configures the PE slew rate. Range from 0(slowest) ~ option ~ 31(fastest). Default set as 31 (Fastest).";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (DMlibrary.ContainsKey(conditionObj.Name))
                            {
                                //Specifies the mapped digital pin alias in AMAP resource file. Drive Clock Signal for specified pin with frequency range of 1 ~= frequency ~= 400Mhz.
                                if (Convert.ToDouble(conditionObj.Value) > 400E6 || Convert.ToDouble(conditionObj.Value) < 1)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_FREQUENCY]\nSpecifies the mapped digital pin alias in AMAP resource file as drive clock pin. Drive Clock Signal for specified pin with frequency range of 1 ~= frequency ~= 400Mhz.";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xDIODrivePinControl")
                        {
                            if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PELevelSet"))
                            {
                                //check is the PE lvl file exist
                                if (PElvllibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format(@"{2}[AEMDM_E_INVALID_PELEVEL]{2} {0}.plevel does not exist{2}Please select the existing PLevel file in {2}C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\{1}\PLevel ", (string)conditionObj.Value, flowname, Environment.NewLine);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PEOutputTransient"))
                            {
                                //0  <= PEOutputTransient <= 31
                                if (Convert.ToDouble(conditionObj.Value) > 31 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_TRANSIENT]\nSpecifies the PE output transient to configures the PE slew rate. Range from 0(slowest) ~ option ~ 31(fastest). Default set as 31 (Fastest).";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("DIOSetPinDirection"))
                            {
                                //Specifies the direction 0(input), 1(output) of the specified pin in the specified signal group. Default set as output where drive signals (logic low/high) output from DM module to the DUT.
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_SETTING]\nSpecifies the direction 0(input), 1(output) of the specified pin in the specified signal group.";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (DMlibrary.ContainsKey(conditionObj.Name))
                            {
                                //Specifies the logic state, 0(logic low), 1(logic high) of the specified pin to be acted upon.
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_SETTING]\nSpecifies the logic state, 0(logic low), 1(logic high) of the specified pin to be acted upon. group.";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xDIODrivePortControl")
                        {
                            if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PELevelSet"))
                            {
                                //check is the PE lvl file exist
                                if (PElvllibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format(@"{2}[AEMDM_E_INVALID_PELEVEL]{2} {0}.plevel does not exist{2}Please select the existing PLevel file in {2}C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\{1}\PLevel ", (string)conditionObj.Value, flowname, Environment.NewLine);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PEOutputTransient"))
                            {
                                //0  <= PEOutputTransient <= 31
                                if (Convert.ToDouble(conditionObj.Value) > 31 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_TRANSIENT]\nSpecifies the PE output transient to configures the PE slew rate. Range from 0(slowest) ~ option ~ 31(fastest). Default set as 31 (Fastest).\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("DIOSetPortDirection"))
                            {
                                //Specifies the direction 0(input), 1(output) of the specified pin in the specified signal group. DIOSetPortDirection is a 16 bits register ranged from 0x0 to 0xFFFF. Every bit of this register represents port direction of one channel as 0(input) and 1(output). Every port consists of 16 pins.
                                if (Convert.ToDouble(conditionObj.Value) > 65535 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_SETTING]\nSpecifies the direction 0(input), 1(output) of the specified pin in the specified signal group. DIOSetPortDirection is a 16 bits register ranged from 0x0 to 0xFFFF. Every bit of this register represents port direction of one channel as 0(input) and 1(output). Every port consists of 16 pins.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (DMlibrary.ContainsKey(conditionObj.Name))
                            {
                                //Specifies the logic state, 0(logic low), 1(logic high) of the specified pin to be acted upon.
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_SETTING]\nSpecifies the logic state, 0(logic low), 1(logic high) of the specified pin to be acted upon. group.";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xDPinOffControl")
                        {
                            if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xLogicAnalyzerControl")
                        {
                            if (conditionObj.Name.StartsWith("SamplingMode"))
                            {
                                //Specifies the sampling length. 0: Logic Analyzer core starts to capture data after executing this API. 1: Logic Analyzer core arms and starts capturing data after receiving trigger. 2: Logic Analyzer core arms and starts capturing data when vector line / offset is matched. 3: Logic Analyzer core arms and starts capturing data when vector count is matched.
                                if (Convert.ToDouble(conditionObj.Value) > 3 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_SETTING]\nSpecifies the sampling length.\n 0: Logic Analyzer core starts to capture data after executing this API.\n 1: Logic Analyzer core arms and starts capturing data after receiving trigger.\n 2: Logic Analyzer core arms and starts capturing data when vector line / offset is matched.\n 3: Logic Analyzer core arms and starts capturing data when vector count is matched.";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SamplingFrequency"))
                            {
                                //Specifies the sampling length. 0 : 800M; 1 : 400M; 2 : 200M; 3 : 100M; 4 : 50M; 5 : 25M; 6 : 12.5M; 7 : 6.25M; 8 : 3.125M; 9 : 1.5625M
                                if (Convert.ToDouble(conditionObj.Value) > 9 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_FREQUENCY]\nSpecifies the sampling length. 0 : 800M; 1 : 400M; 2 : 200M; 3 : 100M; 4 : 50M; 5 : 25M; 6 : 12.5M; 7 : 6.25M; 8 : 3.125M; 9 : 1.5625M";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("LogicAnalyzerCompareEdge"))
                            {
                                //Specifies the compare edge type. For datatype input compare high/low/mid valid and input compare fail, user may select to store R0 (0) only, R1 (1) only or both R0 and R1 (2).
                                if (Convert.ToDouble(conditionObj.Value) > 2 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_SETTING]\nSpecifies the compare edge type. For datatype input compare high/low/mid valid and input compare fail, user may select to store R0 (0) only, R1 (1) only or both R0 and R1 (2).";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xPMUForceVControl")
                        {
                            if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("NPLC"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("ClampI"))
                            {
                                //Specifies the current clamp compliance (for source/sink operations), in Amps for specified pin.
                                if (Convert.ToDouble(conditionObj.Value) > 50e-3 || Convert.ToDouble(conditionObj.Value) < -50e-3)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_CURRENT_LIMIT]\nSpecifies the current clamp compliance (for source/sink operations), between -50mA > value > 50mA \n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (DMlibrary.ContainsKey(conditionObj.Name))
                            {
                                //Specifies the force voltage value (Drive voltage, DVCI (PMU.FV)) for specified pin.
                                if (Convert.ToDouble(conditionObj.Value) > 7 || Convert.ToDouble(conditionObj.Value) < -2)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\nSpecifies the force voltage value (Drive voltage, DVCI (PMU.FV)) for {0}. In range -2 < value < 7\n ", conditionObj.Name);
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xPMUForceIControl")
                        {
                            if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("NPLC"))
                            {
                                //0.001 <= NPLC <= 10
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0.001)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nThe range of sampling time depend on the units:\n0.001 <= samplingTIme (DM500X_CONST_SAMPLING_PLF) <= 10;\n20 microsecond <= samplingTime (DM500X_CONST_SAMPLING_TIME) <= 200 milisecond\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("ClampVL"))
                            {
                                //Specifies the low clamp/ compliance voltage value in PMU DICV mode, in Volts for specified pin. -2V ~= ClampVL ~= +2V
                                if (Convert.ToDouble(conditionObj.Value) > 2 || Convert.ToDouble(conditionObj.Value) < -2)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LIMIT]\nSpecifies the low clamp/ compliance voltage value in PMU DICV mode, in Volts for specified pin. In Range -2V < ClampVL < 2V \n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("ClampVH"))
                            {
                                //Specifies the high clamp/ compliance voltage value in PMU DICV mode, in Volts for specified pin. +4V ~= ClampVH ~= +7V
                                if (Convert.ToDouble(conditionObj.Value) > 7 || Convert.ToDouble(conditionObj.Value) < 4)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_VOLTAGE_LIMIT]\nSpecifies the low clamp/ compliance voltage value in PMU DICV mode, in Volts for specified pin. In Range 4V < ClampVH < 7V \n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (DMlibrary.ContainsKey(conditionObj.Name))
                            {
                                //Specifies the force voltage value (Drive current, DICV (PMU.FI)) for specified pin.
                                if (Convert.ToDouble(conditionObj.Value) > 50e-3 || Convert.ToDouble(conditionObj.Value) < -50e-3)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_CURRENT]\nSpecifies the current clamp compliance (for source/sink operations), between -50mA > value > 50mA \n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xConfigureSourceWaveformPerChannel" ||
                            conditionObj.ParentMethodName == "seq_DM500x16BytesOTPSourceWaveformPerChannel")
                        {
                            if (conditionObj.Name.StartsWith("SourceEngineChannel"))
                            {
                                if (DMlibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMDM_E_INVALID_CHANNEL]\n {0} does not exist in the amap.\nPlease select the valid pin map from the amap\n", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SourceWaveformSet"))
                            {
                                //Specifies the Source Waveform Set to be loaded into the Source Waveform FIFO with opcode selsou SOURCE_WAVEx. 0 ~= waveform_set ~= 8191. Support single source waveform index per control flow item only.
                                if (Convert.ToDouble(conditionObj.Value) > 8191 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_WAVEFORM_SET]\nSpecifies the Source Waveform Set to be loaded into the Source Waveform FIFO with opcode selsou SOURCE_WAVEx. 0 ~= waveform_set ~= 8191.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xConfigureSourceWaveformPerChannelWithRunVector" ||
                            conditionObj.ParentMethodName == "seq_DM500xOTPSourceWaveformPerChannelWithRunVector")
                        {
                            if (conditionObj.Name.StartsWith("SourceEngineChannel"))
                            {
                                if (DMlibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMDM_E_INVALID_CHANNEL]\n {0} does not exist in the amap.\nPlease select the valid pin map from the amap\n", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SourceWaveformSet"))
                            {
                                //Specifies the Source Waveform Set to be loaded into the Source Waveform FIFO with opcode selsou SOURCE_WAVEx. 0 ~= waveform_set ~= 8191. Support single source waveform index per control flow item only.
                                if (Convert.ToDouble(conditionObj.Value) > 8191 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_WAVEFORM_SET]\nSpecifies the Source Waveform Set to be loaded into the Source Waveform FIFO with opcode selsou SOURCE_WAVEx. 0 ~= waveform_set ~= 8191.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("VectorSetName"))
                            {
                                if (!IsSaveAll)
                                {
                                    Vectorlibrary = GetVectorFiles(flowname);
                                }
                                if (Vectorlibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMVECTOR_NOT_FOUND]\n {0}.pbin does not exist in the amap.\nPlease select the valid pbin file", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xTMUArmMode0TimingIntervalPeriodMeasControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xTMUArmMode1TimingIntervalPeriodMeasWithInputTrigControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xTMUArmMode2PeriodMeasWithStartSignalControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xTMUArmMode3PeriodMeasWithInputTrigControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xTMUArmMode4PulseCounterWithStartSignalControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xTMUArmMode5PulseCounterWithInputTrigControl")
                        {
                            if (conditionObj.Name.StartsWith("TMUStartPinAlias") || conditionObj.Name.StartsWith("TMUStopPinAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    DMlibrary = GetDMPinValues(flowname);
                                }
                                //Specifies start signal pin alias of target measure pin.
                                if (DMlibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMDM_E_INVALID_PINALIAS]\n {0} does not exist in the amap.\nPlease select the valid pin map from the amap\n", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("TMUStartSlope") ||
                                conditionObj.Name.StartsWith("TMUStopSlope"))
                            {
                                //Specifies the slope for START signal, 0: Positive edge.  1: Negative edge.
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SETTING]\nSpecifies the slope for START/STOP signal, 0: Positive edge.  1: Negative edge.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("TMUStartCompareSelect") ||
                               conditionObj.Name.StartsWith("TMUStopCompareSelect"))
                            {
                                //Specifies the compare signal selection as the START signal. 0: COMPARE_LOW signal of the selected pin will be used as the START signal.  1:  COMPARE_HIGH signal of the selected pin will be used as the START signal.
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SETTING]\nSpecifies the compare signal selection as the START signal. 0: COMPARE_LOW signal of the selected pin will be used as the START signal.  1:  COMPARE_HIGH signal of the selected pin will be used as the START signal.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("TMUTimeout"))
                            {
                                //Specifies the tm timeout. 0 ~ timeout_s ~ 10s. Timeout counter starts from the moment it is armed (by calling DM500x_TMU_ARM API). If timeout_s = 0, it means no timeout.
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_TIMEOUT]\nSpecifies the tm timeout. 0 ~ timeout_s ~ 100ms. Timeout counter starts from the moment it is armed (by calling DM500x_TMU_ARM API). If timeout_s = 0, it means no timeout\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name == "TMUPulseCountDuration")
                            {
                                //Specifies the duration for number of pulse measurement. 0 ~ duration ~ 10seconds.
                                if (Convert.ToDouble(conditionObj.Value) > 10 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_TMU_PULSE_COUNT_DURATION]\nSpecifies the duration for number of pulse measurement. 0 ~ timeout_s ~ 10seconds.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name == "TMUPulseCount")
                            {
                                //Specifies the count of pulse period for that many encounters. 2 - pulse_count - 4,294,967,295 (~4G)
                                if (Convert.ToDouble(conditionObj.Value) > 4294967295 || Convert.ToDouble(conditionObj.Value) < 2)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PULSE_COUNT]\nSpecifies the count of pulse period for that many encounters. 2 - pulse_count - 4,294,967,295 (~4G)\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xFunctionExtendedModeControl")
                        {
                            if (conditionObj.Name.StartsWith("PELevelSet"))
                            {
                                //check is the PE lvl file exist
                                if (PElvllibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format(@"{2}[AEMDM_E_INVALID_PELEVEL]{2} {0}.plevel does not exist{2}Please select the existing PLevel file in {2}C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\{1}\PLevel ", (string)conditionObj.Value, flowname, Environment.NewLine);
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PEOutputTransient"))
                            {
                                //0  <= PEOutputTransient <= 31
                                if (Convert.ToDouble(conditionObj.Value) > 31 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_OUTPUT_TRANSIENT]\nSpecifies the PE output transient to configures the PE slew rate. Range from 0(slowest) ~ option ~ 31(fastest). Default set as 31 (Fastest).";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("PinAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    DMlibrary = GetDMPinValues(flowname);
                                }
                                if (DMlibrary.ContainsKey((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = String.Format("\n[AEMDM_E_INVALID_PINALIAS]\n {0} does not exist in the amap.\nPlease select the valid pin map from the amap\n", (string)conditionObj.Value);
                                    return false; //validation fail
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xRunVectorExtendedModeControl")
                        {
                            if (conditionObj.Name.StartsWith("VectorSetName"))
                            {
                                if (!IsSaveAll)
                                {
                                    Vectorlibrary = GetVectorFiles(flowname);
                                }
                                //check is the vector file exist
                                if (Vectorlibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMVECTOR_NOT_FOUND]\n.pbin file is not found in the directory\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("TriggerOption"))
                            {
                                //Specifies triggering point of physical trigger. 0 = trigger when rising edge; 1: trigger when falling edge; 2: trigger when level is low; 3: trigger when level is high. Default set as 0.
                                if (Convert.ToDouble(conditionObj.Value) > 0 || Convert.ToDouble(conditionObj.Value) < 3)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_SAMPLE_SIZE]\nSpecifies triggering point of physical trigger. 0 = trigger when rising edge; 1: trigger when falling edge; 2: trigger when level is low; 3: trigger when level is high.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("HRAMStrOption"))
                            {
                                if (Convert.ToDouble(conditionObj.Value) > 4 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\nSpecifies the HRAM store option; 0: Str Opcode; 1: Every pattern line; 2: Pattern line with comparison failure; 3: Pattern lines from vector line vector count or vector line and beyond. 4: Pattern lines from vector count vector count or vector line and beyond.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("HRAMStrMode"))
                            {
                                if (Convert.ToDouble(conditionObj.Value) > 1 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMSMU_E_INVALID_SETTING]\nSpecifies the HRAM store mode when HRAM is full; 0: Stores the last 4096 data. 1: Stores the first 4096 data. Default set as 1.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xStopVectorWithDpinoffChannel")
                        {
                            if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xConfigurePeriodTimingControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xUpdatePTimingToHardwareControl")
                        {
                            if (conditionObj.Name.StartsWith("TimingSetNumber"))
                            {
                                //Specifies the timing set  number to be used where 0 ~= TimingSetNumber ~= 255.
                                if (Convert.ToDouble(conditionObj.Value) < 0 || Convert.ToDouble(conditionObj.Value) > 255)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_TIMINGSET]\nSpecifies the timing set  number to be used where 0 ~= TimingSetNumber ~= 255.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    //validation pass
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true;
                                }

                            }

                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xConfigureVectorEngineFailModeControl")
                        {
                            if (conditionObj.Name.StartsWith("TriggerFlag"))
                            {
                                //Specifies the trigger flag to be acted upon, 0 ~ trigger_flag ~ 7.
                                if (Convert.ToDouble(conditionObj.Value) < 0 || Convert.ToDouble(conditionObj.Value) > 7)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_TRIGGERFLAG]\nSpecifies the trigger flag to be acted upon, 0 ~ trigger_flag ~ 7.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    //validation pass
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true;
                                }

                            }

                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "seq_DM500xConfigureTSetEdgesControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xConfigureTSetEdgesPTimingControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xConfigureR0SamplingEdge0DelayControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xConfigureR1SamplingEdge1DelayControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xConfigureD0DirectionalEdge0TimingControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xConfigureD3DirectionalEdge1TimingControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xConfigureD1DataEdge0TimingControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xConfigureD2DataEdge1TimingControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xConfigureD4D5DataEdgesTimingControl" ||
                            conditionObj.ParentMethodName == "seq_DM500xConfigureD5DataEdge3TimingControl")
                        {
                            if (conditionObj.Name.StartsWith("SignalGroupAlias"))
                            {
                                if (!IsSaveAll)
                                {
                                    SignalGrouplibrary = GetSignalGroup(flowname);
                                }
                                //check is the sihgnal group exist
                                if (SignalGrouplibrary.ContainsValue((string)conditionObj.Value))
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDM_E_INVALID_PINGROUP]\nSignal pin group is not exist\n";
                                    return false; //validation fail
                                }
                            }
                            else if (conditionObj.Name.StartsWith("TimingSetNumber"))
                            {
                                //Specifies the timing set  number to be used where 0 ~= TimingSetNumber ~= 255.
                                if (Convert.ToDouble(conditionObj.Value) < 0 || Convert.ToDouble(conditionObj.Value) > 255)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\n[AEMDCPWR_E_INVALID_TIMINGSET]\nSpecifies the timing set  number to be used where 0 ~= TimingSetNumber ~= 255.\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    //validation pass
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true;
                                }

                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        //control step function end
                        else
                        {
                            conditionObj.ValidationResult.IsValidatedSuccess = true;
                            return true; //validation pass
                        }
                    }
                    #endregion

                    #region control item flow type condition validator 
                    else if (conditionObj.ParentType == typeof(ControlItem))
                    {
                        if (conditionObj.ParentMethodName == "Load")
                        {
                            IsSaveAll = true;
                            flowname = conditionObj.FlowName;
                            AMlibrary = GetAMPinValues(flowname);
                            Vectorlibrary = GetVectorFiles(flowname);
                            SignalGrouplibrary = GetSignalGroup(flowname);
                            PElvllibrary = GetPElevel(flowname);
                            DMlibrary = GetDMPinValues(flowname);

                            if (conditionObj.Name.StartsWith("DMPinGroupUUTs"))
                            {

                                if (Convert.ToDouble(conditionObj.Value) > 192 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\nInvalid UUT\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass
                                }
                            }
                            else if (conditionObj.Name.StartsWith("AMInitOptionUUTs"))
                            {
                                //(binary) 1111111 = 127
                                if (Convert.ToDouble(conditionObj.Value) > 127 || Convert.ToDouble(conditionObj.Value) < 0)
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = false;
                                    conditionObj.ValidationResult.ResultsMessage = "\nInvalid Option UUT\n";
                                    return false; //validation failed
                                }
                                else
                                {
                                    conditionObj.ValidationResult.IsValidatedSuccess = true;
                                    return true; //validation pass

                                }
                            }
                            else
                            {
                                //validation pass
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true;
                            }
                        }
                        else if (conditionObj.ParentMethodName == "Postprocessing")
                        {
                            IsSaveAll = false;
                            return true;
                        }
                        else if (conditionObj.ParentMethodName == "Unload")
                        {
                            IsSaveAll = false;
                            flowname = string.Empty;
                            return true;
                        }
                        else
                        {
                            //validation pass
                            conditionObj.ValidationResult.IsValidatedSuccess = true;
                            return true;
                        }
                    }
                    #endregion

                    #region flow type condition validator 
                    else if (conditionObj.ParentType == typeof(Flow))
                    {
                        if (conditionObj.Name.StartsWith("ParallelVectorSite"))
                        {

                            if (Convert.ToDouble(conditionObj.Value) < 0)
                            {
                                conditionObj.ValidationResult.IsValidatedSuccess = false;
                                conditionObj.ValidationResult.ResultsMessage = "\nInvalid Vector Site\n";
                                return false; //validation failed
                            }
                            else
                            {
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation pass
                            }
                        }
                        else if (conditionObj.Name.StartsWith("ParallelDCSite"))
                        {

                            if (Convert.ToDouble(conditionObj.Value) < 0)
                            {
                                conditionObj.ValidationResult.IsValidatedSuccess = false;
                                conditionObj.ValidationResult.ResultsMessage = "\nInvalid DC Site\n";
                                return false; //validation failed
                            }
                            else
                            {
                                conditionObj.ValidationResult.IsValidatedSuccess = true;
                                return true; //validation pass
                            }
                        }
                        else
                        {
                            //validation pass
                            conditionObj.ValidationResult.IsValidatedSuccess = true;
                            return true;
                        }

                    }
                    #endregion

                    #region misc 
                    else
                    {
                        conditionObj.ValidationResult.IsValidatedSuccess = true;
                        return true; //validation pass
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(String.Format("Run time unhandled error has occurred in the application!\nException Message = {0}", ex.Message), "Exception", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw new Aemulus.Tech.Flow.AlarmException(String.Format("Run time unhandled error has occurred in the application.\nException Message = {0}", ex.Message), ex);
            }
        }

        public bool ValidateBinSorterRules(Site site, Aemulus.Tech.Flow.BinSorterRuleCollection binSorterRule)
        {
            uint SystemAlarmBin = 2999, systemUndefinedBin = 2998, systemAbortBin = 2997;
            foreach (BinSorterRule binrule in binSorterRule)
            {
                if (!binrule.Bypass)
                {
                    //Case1: when any of test item assigned with 2999 binning as bin rule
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
            //if validate all rules ok
            return true;
        }

        public Dictionary<string, double> StoreDriveVRange(string PinName, double DriveV)
        {
            Dictionary<string, double> DriveVRangeLib = new Dictionary<string, double>();
            if (DriveV <= 4)
            {
                DriveVRangeLib.Add(PinName, 4);
            }
            if (DriveV > 4 && DriveV <= 8)
            {
                DriveVRangeLib.Add(PinName, 8);
            }
            if (DriveV > 8)
            {
                DriveVRangeLib.Add(PinName, 20);
            }
            return DriveVRangeLib;
        }

        public Dictionary<string, double> DriveIRange(double ClampI, string TestItemName)
        {
            Dictionary<string, double> ClampILib = new Dictionary<string, double>();
            if (ClampI <= 1.2 && ClampI > 500e-3 || ClampI >= -1.2 && ClampI < -500e-3)
            {
                ClampILib.Add(TestItemName, 1.2);
            }
            else if (ClampI <= 500e-3 && ClampI > 25e-3 || ClampI >= -500e-3 && ClampI < -25e-3)
            {
                ClampILib.Add(TestItemName, 500e-3);
            }
            else if (ClampI <= 25e-3 && ClampI >= -25e-3)
            {
                ClampILib.Add(TestItemName, 25e-3);
            }
            return ClampILib;
        }

        public Dictionary<string, Dictionary<string, double>> DriveVRange(string TestItemName, Dictionary<string, double> VRange)
        {
            Dictionary<string, Dictionary<string, double>> ClampVLib = new Dictionary<string, Dictionary<string, double>>();
            ClampVLib.Add(TestItemName, VRange);
            return ClampVLib;
        }

        public Dictionary<string, string> GetAMPinValues(string FlowName)
        {
            Dictionary<string, string> pinmaplibrary = new Dictionary<string, string>();
            try
            {
                List<string> amapPinMaps = new List<string>();
                List<string> pinMapsGroup = new List<string>();
                ResourceManager RsrcManagerSPG = new ResourceManager(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", FlowName, FlowName));
                ResourceManager RsrcManager = new ResourceManager(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", FlowName, FlowName), 0, 0);

                //Filter the pin group alias from the pin maps
                if (RsrcManagerSPG.PinGroups != null)
                {
                    for (int iPinGroup = 0; iPinGroup < RsrcManagerSPG.PinGroups.Count; iPinGroup++)
                    {
                        pinMapsGroup.Add(RsrcManagerSPG.PinGroups[iPinGroup].Name);
                    }
                }
                //Get all the pin alias in the DC amap file 
                foreach (string Rsrc in RsrcManager.MapNames)
                {
                    Resource HardwareRsrc = RsrcManager.ResolveResource(Rsrc)[0];
                    //Filter the module alias 
                    if ((HardwareRsrc.Hierarchy[0].StartsWith("AM57") == true) && HardwareRsrc.Hierarchy.Length != 1)
                    {
                        if (!pinMapsGroup.Contains(Rsrc.ToString()))
                        {
                            if (!amapPinMaps.Contains(Rsrc.ToString()))
                            {
                                amapPinMaps.Add(Rsrc.ToString());
                                pinmaplibrary.Add(Rsrc.ToString(), HardwareRsrc.Hierarchy[0]);
                            }
                        }
                    }
                }
            }
            catch (FileNotFoundException ex)
            {
                string errmsg = "The file or directory cannot be found";
                throw new Aemulus.Tech.Flow.AlarmException(errmsg, ex);
            }

            return pinmaplibrary;
        }

        public Dictionary<string, string> GetDMPinValues(string FlowName)
        {
            List<string> amapPinMaps = new List<string>();
            List<string> pinMapsGroup = new List<string>();
            string amapfiledirectory = string.Empty;
            if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", FlowName, FlowName)))
            {
                amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", FlowName, FlowName);
            }
            else if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", FlowName, FlowName)))
            {
                amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", FlowName, FlowName);
            }
            ResourceManager RsrcManagerSPG = new ResourceManager(amapfiledirectory);
            ResourceManager RsrcManager = new ResourceManager(amapfiledirectory, 0, 0);
            Dictionary<string, string> pinmaplibrary = new Dictionary<string, string>();

            //Filter the pin group alias from the pin maps 
            if (RsrcManagerSPG.PinGroups != null)
            {
                for (int iPinGroup = 0; iPinGroup < RsrcManagerSPG.PinGroups.Count; iPinGroup++)
                {
                    pinMapsGroup.Add(RsrcManagerSPG.PinGroups[iPinGroup].Name);
                }
            }
            //Get all the pin alias in the DC amap file 
            foreach (string Rsrc in RsrcManager.MapNames)
            {
                Resource HardwareRsrc = RsrcManager.ResolveResource(Rsrc)[0];
                //Filter the module alias 
                if ((HardwareRsrc.Hierarchy[0].StartsWith("DM58") == true) && HardwareRsrc.Hierarchy.Length != 1)
                {
                    if (!pinMapsGroup.Contains(Rsrc.ToString()))
                    {
                        if (!amapPinMaps.Contains(Rsrc.ToString()))
                        {
                            amapPinMaps.Add(Rsrc.ToString());
                            pinmaplibrary.Add(Rsrc.ToString(), HardwareRsrc.Hierarchy[0]);
                        }
                    }
                }
            }

            return pinmaplibrary;
        }

        public Dictionary<string, string> GetVectorFiles(string FlowName)
        {
            Dictionary<string, string> vectorfilelibrary = new Dictionary<string, string>();
            try
            {
                List<string> vectorfilenames = new List<string>();
                DirectoryInfo pbinDirectoryInfo = new DirectoryInfo(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\Vector\\", FlowName));
                DirectoryInfo BypasspbinDirectoryInfo = new DirectoryInfo(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\Vector\\ByPassVecLoad\\", FlowName));
                FileInfo[] files = pbinDirectoryInfo.GetFiles("*.pbin");
                FileInfo[] Bypassfiles = BypasspbinDirectoryInfo.GetFiles("*.pbin");

                foreach (FileInfo vectorfile in files)
                {
                    //while vector file not exist in bypass file
                    if (Array.IndexOf(Bypassfiles, vectorfile) == -1)
                    {
                        //20230329, LKL added to fixed bugs of "An item with the same key has already been added.   at System.ThrowHelper.ThrowArgumentException(ExceptionResource resource)"
                        if (!vectorfilenames.Contains(Path.GetFileNameWithoutExtension(vectorfile.FullName)))
                        {
                            vectorfilenames.Add(Path.GetFileNameWithoutExtension(vectorfile.FullName));
                        }
                    }

                }
                foreach (FileInfo vectorfile in Bypassfiles)
                {
                    //while bypass file not exist in vector file 
                    if (Array.IndexOf(files, vectorfile) == -1)
                    {
                        //20230329, LKL added to fixed bugs of "An item with the same key has already been added.   at System.ThrowHelper.ThrowArgumentException(ExceptionResource resource)"
                        if (!vectorfilenames.Contains(Path.GetFileNameWithoutExtension(vectorfile.FullName)))
                        {
                            vectorfilenames.Add(Path.GetFileNameWithoutExtension(vectorfile.FullName));
                        }
                    }

                }
                foreach (string vectorfilename in vectorfilenames)
                {
                    //20230329, LKL added to fixed bugs of "An item with the same key has already been added.   at System.ThrowHelper.ThrowArgumentException(ExceptionResource resource)"
                    if (!vectorfilelibrary.ContainsKey(vectorfilename))
                    {
                        vectorfilelibrary.Add(vectorfilename, vectorfilename);
                    }
                }

            }
            catch (FileNotFoundException)
            {
                throw new Aemulus.Tech.Flow.AlarmException();
            }
            return vectorfilelibrary;
        }

        public Dictionary<string, string> GetSignalGroup(string FlowName)
        {
            List<string> pinMapsGroup = new List<string>();
            if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", FlowName, FlowName)))
            {
                ResourceManager RsrcManagerSPGAMAP = new ResourceManager(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", FlowName, FlowName));

                //Filter the pin group alias from the pin maps 
                if (RsrcManagerSPGAMAP.PinGroups != null)
                {
                    for (int iPinGroup = 0; iPinGroup < RsrcManagerSPGAMAP.PinGroups.Count; iPinGroup++)
                    {
                        pinMapsGroup.Add(RsrcManagerSPGAMAP.PinGroups[iPinGroup].Name);
                    }
                }
            }
            if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", FlowName, FlowName)))
            {
                ResourceManager RsrcManagerSPG = new ResourceManager(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + FlowName + "\\" + FlowName + ".amap");
                if (RsrcManagerSPG.PinGroups != null)
                {
                    for (int iPinGroup = 0; iPinGroup < RsrcManagerSPG.PinGroups.Count; iPinGroup++)
                    {
                        if (!pinMapsGroup.Contains(RsrcManagerSPG.PinGroups[iPinGroup].Name))
                        {
                            pinMapsGroup.Add(RsrcManagerSPG.PinGroups[iPinGroup].Name);
                        }
                    }
                }
            }
            Dictionary<string, string> pingrouplibrary = new Dictionary<string, string>();
            foreach (string pingroupname in pinMapsGroup)
            {
                pingrouplibrary.Add(pingroupname, pingroupname);
            }
            return pingrouplibrary;
        }

        public Dictionary<string, string> GetPElevel(string FlowName)
        {
            List<string> plevelcollection = new List<string>();
            DirectoryInfo plevelDirectoryInfo = new DirectoryInfo(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\PLevel\\", FlowName));
            FileInfo[] files = plevelDirectoryInfo.GetFiles("*.plevel");

            foreach (FileInfo plevelfile in files)
            {
                plevelcollection.Add(Path.GetFileNameWithoutExtension(plevelfile.FullName));
            }
            Dictionary<string, string> plevellibrary = new Dictionary<string, string>();
            foreach (string plevel in plevelcollection)
            {
                plevellibrary.Add(plevel, plevel);
            }
            return plevellibrary;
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
