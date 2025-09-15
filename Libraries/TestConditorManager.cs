using System;
using Aemulus.Tech.Flow;
using System.Collections.Generic;
using Aemulus.Tech.Flow.FlowValidator;
using Aemulus.Hardware;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using System.Diagnostics;

namespace Aemulus.WSH5600.TestConditionValidator.OVT.CP
{
    public class FT_TestConditionManager : IFlowConditions
    {
        private bool _enabled = true;
        public Site __site__ = null;
        public int totaluutoffset = 1;
        public string __testrecipedirectory__ = string.Empty;
        public string __sampleprofile__ = string.Empty;
        public string __testrecipename__ = string.Empty;
        public List<string> AMamapPinMaps = new List<string>();
        public List<string> DMamapPinMaps = new List<string>();
        public List<string> CMamapPinMaps = new List<string>();
        public List<string> pinMapsGroup = new List<string>();
        public List<string> vectorfilenames = new List<string>();
        public List<string> plevelcollection = new List<string>();
        public List<string> ptimingcollection = new List<string>();
        public List<string> ResourcesTypeInAmap = new List<string>();
        const string OMNIVISION = "OmniVisionTechnology";
        const string AM575x = "AM575x"; //AM575x-A, AM575x-B, AM575x-C
        const string DM585x = "DM585x";

        public bool IsEnabled
        {
            get { return _enabled; }
            set { _enabled = true; }
        }

        public double ProcessPTimingUnitPrefix(string inputTiming)
        {
            double timing = 0.0;
            string[] splitter = { " ", "ns", "us", "ps", "ms", "s" };
            string[] vars = inputTiming.Split(splitter, System.StringSplitOptions.RemoveEmptyEntries);
            if (inputTiming.Contains("ns"))
            {
                timing = Convert.ToDouble(vars[0]) * 1e-9;
            }
            else if (inputTiming.Contains("ps"))
            {
                timing = Convert.ToDouble(vars[0]) * 1e-12;
            }
            else if (inputTiming.Contains("us"))
            {
                timing = Convert.ToDouble(vars[0]) * 1e-6;
            }
            else if (inputTiming.Contains("ms"))
            {
                timing = Convert.ToDouble(vars[0]) * 1e-3;
            }
            else if (inputTiming.Contains("s"))
            {
                timing = Convert.ToDouble(vars[0]) * 1;
            }
            else
            {
                timing = Convert.ToDouble(inputTiming);
            }

            return timing;
        }

        public List<FlowValidationCustomProperty> ConditionsToAdd(Flow flow)
        {
            //assume single test site for wsh5600 project 
            __site__ = flow.FlowEngine.Sites[0];

            //retrieve the sample profile 
            if (__sampleprofile__ == string.Empty || __sampleprofile__ == null)
            {
                XmlDocument xmlReader = new XmlDocument();
                xmlReader.Load(@"C:\Aemulus\techFlow3\Profiles\SampleProfile\SampleProfile.tprof");
                XmlNodeList infocollections = xmlReader.SelectNodes("profilecollection/profile");
                foreach (XmlNode infocollection in infocollections)
                {
                    foreach (XmlNode __node in infocollection.ChildNodes)
                    {
                        try
                        {
                            if (__node.Name == "description" && __node.NodeType == XmlNodeType.Element)
                            {
                                if (__node.FirstChild.NodeType == XmlNodeType.Text)
                                {
                                    __sampleprofile__ = __node.FirstChild.Value.ToString();

                                    if (File.Exists(@"C:\Aemulus\techFlow3\bin\Aemulus.Tech.Flow.Core.dll"))
                                    {
                                        FileVersionInfo verinfo = FileVersionInfo.GetVersionInfo(@"C:\Aemulus\techFlow3\bin\Aemulus.Tech.Flow.Core.dll");
                                        string fileversion__ = verinfo.FileVersion;
                                        if (fileversion__.CompareTo("3.12.9001.1993") >= 0) //release after techFlow package v1.0.0.8 
                                        {
                                            if (!__sampleprofile__.Contains(OMNIVISION))
                                            {
                                                MessageBox.Show("Please check the customer profile in the SampleProfile.tprof to make sure \"OmniVisionTechnology\" profile is selected for customer Omni Vision Technology (OVT)", "SampleProfile.tprof", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Please check the customer profile in the SampleProfile.tprof to make sure \"CIS\" profile is selected\nError = " + ex.ToString(), "SampleProfile.tprof", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                if (__testrecipename__ == string.Empty || __testrecipename__ == null)
                {
                    try
                    {
                        __testrecipename__ = Path.GetFileNameWithoutExtension(flow.FlowEngine.Recipes[0].ResourceMappingFilePath);
                        __testrecipedirectory__ = Path.GetDirectoryName(flow.FlowEngine.Recipes[0].ResourceMappingFilePath);
                        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.trcp", __testrecipename__, __testrecipename__)))
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            xmlDoc.Load(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.trcp", __testrecipename__, __testrecipename__));
                            XmlNodeList uutoffsets = xmlDoc.SelectNodes("/trcp/recipe/sitecollection/site/uutoffsets/offset");
                            totaluutoffset = uutoffsets.Count;
                        }
                        ResourceManager RsrcManagerSPG = new ResourceManager(flow.FlowEngine.Recipes[0].ResourceMappingFilePath);
                        //Filter the pin group alias from the pin maps
                        if (RsrcManagerSPG.PinGroups != null)
                        {
                            for (int iPinGroup = 0; iPinGroup < RsrcManagerSPG.PinGroups.Count; iPinGroup++)
                            {
                                pinMapsGroup.Add(RsrcManagerSPG.PinGroups[iPinGroup].Name);
                            }
                        }
                        //Get all the pin alias in the DC amap file 
                        for (int uutoffset = 0; uutoffset < totaluutoffset; uutoffset++)
                        {
                            ResourceManager RsrcManager = new ResourceManager(flow.FlowEngine.Recipes[0].ResourceMappingFilePath, 0, uutoffset);
                            foreach (string Rsrc in RsrcManager.MapNames)
                            {
                                Resource HardwareRsrc = RsrcManager.ResolveResource(Rsrc)[0];
                                //Filter the module alias 
                                if (((HardwareRsrc.Hierarchy[0].StartsWith("AM57") == true) && HardwareRsrc.Hierarchy.Length != 1))
                                {
                                    if (!pinMapsGroup.Contains(Rsrc.ToString()))
                                    {
                                        if (!AMamapPinMaps.Contains(Rsrc.ToString()))
                                        {
                                            AMamapPinMaps.Add(Rsrc.ToString());
                                            if (!ResourcesTypeInAmap.Contains(HardwareRsrc.Hierarchy[0]))
                                                ResourcesTypeInAmap.Add(HardwareRsrc.Hierarchy[0]);
                                        }
                                    }
                                }
                                if (((HardwareRsrc.Hierarchy[0].StartsWith("DM58") == true) && HardwareRsrc.Hierarchy.Length != 1))
                                {
                                    if (!pinMapsGroup.Contains(Rsrc.ToString()))
                                    {
                                        if (!DMamapPinMaps.Contains(Rsrc.ToString()))
                                        {
                                            DMamapPinMaps.Add(Rsrc.ToString());
                                            if (!ResourcesTypeInAmap.Contains(HardwareRsrc.Hierarchy[0]))
                                                ResourcesTypeInAmap.Add(HardwareRsrc.Hierarchy[0]);
                                        }
                                    }
                                }
                                if (((HardwareRsrc.Hierarchy[0].StartsWith("CM") == true) && HardwareRsrc.Hierarchy.Length != 1))
                                {
                                    if (!pinMapsGroup.Contains(Rsrc.ToString()))
                                    {
                                        if (!CMamapPinMaps.Contains(Rsrc.ToString()))
                                        {
                                            CMamapPinMaps.Add(Rsrc.ToString());
                                            if (!ResourcesTypeInAmap.Contains(HardwareRsrc.Hierarchy[0]))
                                                ResourcesTypeInAmap.Add(HardwareRsrc.Hierarchy[0]);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error occurred when parsing the pin map information from the amap [" + flow.FlowEngine.Recipes[0].ResourceMappingFilePath + "]", "RetrieveAmap.Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        throw new Aemulus.Tech.Flow.AlarmException(ex.Message.ToString(), ex);
                    }
                }
                try
                {
                    DirectoryInfo pbinDirectoryInfo = new DirectoryInfo(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\Vector\\", __testrecipename__));
                    FileInfo[] files = pbinDirectoryInfo.GetFiles("*.pbin");
                    foreach (FileInfo vectorfile in files)
                    {
                        //while vector file not exist in bypass file
                        if (Array.IndexOf(files, vectorfile) == -1)
                        {
                            //20230329, LKL added to fixed bugs of "An item with the same key has already been added.   at System.ThrowHelper.ThrowArgumentException(ExceptionResource resource)"
                            if (!vectorfilenames.Contains(Path.GetFileNameWithoutExtension(vectorfile.FullName)))
                            {
                                vectorfilenames.Add(Path.GetFileNameWithoutExtension(vectorfile.FullName));
                            }
                        }

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error occurred when parsing the vector files", "RetrieveVector.Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    throw new Aemulus.Tech.Flow.AlarmException(ex.Message.ToString(), ex);
                }
                try
                {
                    DirectoryInfo plevelDirectoryInfo = new DirectoryInfo(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\PLevel\\", __testrecipename__));
                    FileInfo[] files = plevelDirectoryInfo.GetFiles("*.plevel");
                    foreach (FileInfo plevelfile in files)
                    {
                        plevelcollection.Add(Path.GetFileNameWithoutExtension(plevelfile.FullName));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error occurred when parsing the plevel files", "RetrievePLevel.Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    throw new Aemulus.Tech.Flow.AlarmException(ex.Message.ToString(), ex);
                }
                try
                {
                    DirectoryInfo ptimingDirectoryInfo = new DirectoryInfo(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\Vector\\", __testrecipename__));
                    FileInfo[] files = ptimingDirectoryInfo.GetFiles("*.ptiming");
                    foreach (FileInfo ptiming in files)
                    {
                        ptimingcollection.Add(Path.GetFileNameWithoutExtension(ptiming.FullName));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error occurred when parsing the ptiming files", "RetrievePTiming.Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    throw new Aemulus.Tech.Flow.AlarmException(ex.Message.ToString(), ex);
                }
            }
            List<FlowValidationCustomProperty> __condtoadd__ = new List<FlowValidationCustomProperty>();
            if (!flow.Conditions.ContainsKey("PowerSequenceINI"))
            {
                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                fvcp.FieldName = "PowerSequenceINI";
                fvcp.DataType = DataType.String;
                fvcp.Description = "Specifies the Device Under Test (DUT) power sequence setting file name (.ini). NOTE: DUT's mapped pin name must be same as pin alias defined in AMAP.";
                fvcp.Value = "DevicePowerSequence";
                fvcp.Unit = ".ini";
                fvcp.Prefix = UnitPrefix.None;
                __condtoadd__.Add(fvcp);
            }
            if (!flow.Conditions.ContainsKey("ParallelVectorSite"))
            {
                //Name	Description	Value	Prefix	Unit	DataType ParallelVectorSite Specifies the maximum support parallel sites for functional / AC test using all DM500x resources[In parallel testing case for DPE AC site].	16  None        Int32
                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                fvcp.FieldName = "ParallelVectorSite";
                fvcp.DataType = DataType.Int32;
                fvcp.Description = "Specifies the maximum support parallel sites for functional/AC test using all DM500x resources[In parallel testing case for DPE AC site].";
                fvcp.Value = 16;
                fvcp.Unit = "";
                fvcp.Prefix = UnitPrefix.None;
                __condtoadd__.Add(fvcp);
            }
            if (!flow.Conditions.ContainsKey("ParallelDCSite"))
            {
                //Name	Description	Value	Prefix	Unit	DataType ParallelDCSite Specifies the maximum support parallel sites for DC test using all DM500x resources[In parallel testing case for DPE DC site].	8   None        Int32
                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                fvcp.FieldName = "ParallelDCSite";
                fvcp.DataType = DataType.Int32;
                fvcp.Description = "Specifies the maximum support parallel sites for DC test using all DM500x resources[In parallel testing case for DPE DC site].";
                fvcp.Value = 8;
                fvcp.Unit = "";
                fvcp.Prefix = UnitPrefix.None;
                __condtoadd__.Add(fvcp);
            }
            if (!flow.Conditions.ContainsKey("AM500xProgramableAMAP"))
            {
                //Name	Description	Value	Prefix	Unit	DataType AM500xProgramableAMAP Set True to enable Programable AMAP feature in the core library, else False to disable where core library is using the main resourece mapping in the recipe AMAP.True None        Boolean
                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                fvcp.FieldName = "AM500xProgramableAMAP";
                fvcp.DataType = DataType.Boolean;
                fvcp.Description = "Set True to enable AM500x Programable AMAP feature for SMU wrapper in the core library, else False to disable where core library is using the main resourece mapping in the recipe AMAP.";
                fvcp.Value = true;
                fvcp.Unit = "";
                fvcp.Prefix = UnitPrefix.None;
                __condtoadd__.Add(fvcp);
            }
            if (!flow.Conditions.ContainsKey("DM500xProgramableAMAP"))
            {
                //Name	Description	Value	Prefix	Unit	DataType DM500xProgramableAMAP Set True to enable Programable AMAP feature in the core library, else False to disable where core library is using the main resourece mapping in the recipe AMAP.True None        Boolean
                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                fvcp.FieldName = "DM500xProgramableAMAP";
                fvcp.DataType = DataType.Boolean;
                fvcp.Description = "Set True to enable DM500x Programable AMAP feature for DM wrapper in the core library, else False to disable where core library is using the main resourece mapping in the recipe AMAP.";
                fvcp.Value = true;
                fvcp.Unit = "";
                fvcp.Prefix = UnitPrefix.None;
                __condtoadd__.Add(fvcp);
            }
            if (!flow.Conditions.ContainsKey("DPINVecLoadTracer"))
            {
                //Name	Description	Value	Prefix	Unit	DataTypeDPINVecLoadTracer Set True to enable DPINVecLoad progress logging on the Tracer Logger, else False to disable.Default set as True.True    None Boolean
                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                fvcp.FieldName = "DPINVecLoadTracer";
                fvcp.DataType = DataType.Boolean;
                fvcp.Description = "Set True to enable DPINVecLoad progress logging on the Tracer Logger, else False to disable.Default set as True.";
                fvcp.Value = true;
                fvcp.Unit = "";
                fvcp.Prefix = UnitPrefix.None;
                __condtoadd__.Add(fvcp);
            }
            if (!flow.Conditions.ContainsKey("CustomerPMUExternalFHResistance"))
            {
                //Name	Description	Value	Prefix	Unit	DataType CustomerPMUExternalFHResistance Set True to enable customer DM500x PMU External FH resistance feature to store customer board's path resistance beyond RTM level to DC on board flash, else False to disable this feature.	True	None		Boolean
                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                fvcp.FieldName = "CustomerPMUExternalFHResistance";
                fvcp.DataType = DataType.Boolean;
                fvcp.Description = "Set True to enable customer DM500x PMU External FH resistance feature to store customer board's path resistance beyond RTM level to DC on board flash, else False to disable this feature.";
                fvcp.Value = true;
                fvcp.Unit = "";
                fvcp.Prefix = UnitPrefix.None;
                __condtoadd__.Add(fvcp);
            }
            if (!flow.Conditions.ContainsKey("AcquireVectorSetModuleState"))
            {
                //Name	Description	Value	Prefix	Unit	DataType AcquireVectorSetModuleState Set True to acquire the vectorSet file path to check whelther the same pattern file is loaded with the same patset, skip when same pattern file is loaded before, False to vecload patten as usual.NOTE: Only applicable to engineering mode.True None        Boolean
                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                fvcp.FieldName = "AcquireVectorSetModuleState";
                fvcp.DataType = DataType.Boolean;
                fvcp.Description = "Set True to acquire the vectorSet file path to check whelther the same pattern file is loaded with the same patset, skip when same pattern file is loaded before, False to vecload patten as usual. NOTE: Only applicable to engineering mode.";
                fvcp.Value = false;
                fvcp.Unit = "";
                fvcp.Prefix = UnitPrefix.None;
                __condtoadd__.Add(fvcp);
            }
            if (!flow.Conditions.ContainsKey("DLLVersionValidator"))
            {
                //Name	Description	Value	Prefix	Unit	DataType DLLVersionValidator Set True to enable the techFlow3 software and hardware DLL validation feature to compare against Master DLL list in the core library, else False to disable.Log files is generated in the directory of C:\Aemulus\techFlow3\Profiles\SampleProfile\DLLVersionChecker\	False None        Boolean
                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                fvcp.FieldName = "DLLVersionValidator";
                fvcp.DataType = DataType.Boolean;
                fvcp.Description = "Set True to enable the techFlow3 software and hardware DLL validation feature to compare against Master DLL list in the core library, else False to disable.Log files is generated in the directory of C:\\Aemulus\\techFlow3\\Profiles\\SampleProfile\\DLLVersionChecker\\";
                fvcp.Value = true;
                fvcp.Unit = "";
                fvcp.Prefix = UnitPrefix.None;
                __condtoadd__.Add(fvcp);
            }
            if (!flow.Conditions.ContainsKey("FirmwareVersionValidator"))
            {
                //Name	Description	Value	Prefix	Unit	DataType  FirmwareVersionValidator Set True to enable the module firmware version validation feature to compare against Master Firmware list in the core library, else False to disable.Log files is generated in the directory of C:\Aemulus\techFlow3\Profiles\SampleProfile\FirmwareVersionChecker\	False None        Boolean
                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                fvcp.FieldName = "FirmwareVersionValidator";
                fvcp.DataType = DataType.Boolean;
                fvcp.Description = "Set True to enable the module firmware version validation feature to compare against Master Firmware list in the core library, else False to disable.Log files is generated in the directory of C:\\Aemulus\\techFlow3\\Profiles\\SampleProfile\\FirmwareVersionChecker\\";
                fvcp.Value = true;
                fvcp.Unit = "";
                fvcp.Prefix = UnitPrefix.None;
                __condtoadd__.Add(fvcp);
            }
            if (!flow.Conditions.ContainsKey("FirmwareVersionValidator"))
            {
                //Name	Description	Value	Prefix	Unit	DataType  FirmwareVersionValidator Set True to enable the module firmware version validation feature to compare against Master Firmware list in the core library, else False to disable.Log files is generated in the directory of C:\Aemulus\techFlow3\Profiles\SampleProfile\FirmwareVersionChecker\	False None        Boolean
                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                fvcp.FieldName = "FirmwareVersionValidator";
                fvcp.DataType = DataType.Boolean;
                fvcp.Description = "Set True to enable the module firmware version validation feature to compare against Master Firmware list in the core library, else False to disable.Log files is generated in the directory of C:\\Aemulus\\techFlow3\\Profiles\\SampleProfile\\FirmwareVersionChecker\\";

                if (__sampleprofile__.Contains(OMNIVISION))
                {
                    if (File.Exists(@"C:\Aemulus\techFlow3\bin\Aemulus.WSH5600.RevotronixTestLibrary.FT.dll"))
                    {
                        FileVersionInfo verinfo = FileVersionInfo.GetVersionInfo(@"C:\Aemulus\techFlow3\bin\Aemulus.WSH5600.RevotronixTestLibrary.FT.dll");
                        string fileversion__ = verinfo.FileVersion;
                        if (fileversion__.CompareTo("1.1.1.30") >= 0)
                        {
                            fvcp.Value = true;
                        }
                        else
                        {
                            fvcp.Value = false;
                        }
                    }
                    else
                    {
                        fvcp.Value = true;
                    }
                }
                else
                {
                    fvcp.Value = true;
                }
                fvcp.Unit = "";
                fvcp.Prefix = UnitPrefix.None;
                __condtoadd__.Add(fvcp);
            }

            return __condtoadd__;
        }

        public FlowItemValidationAddCollection ConditionsToAdd(FlowItemValidationAddCollection itemCollection)
        {
            AFlowItem _currentFlowItem = itemCollection.CurrentFlowItem;

            #region OTP write control
            // 20250815, LKL, BMK, GHQ: Add New Test Item Condition
            if (_currentFlowItem.Conditions.ContainsKey("SourceWaveformMode") && _currentFlowItem.Conditions.ContainsKey("SourceEngineChannel") &&
                _currentFlowItem.Conditions.ContainsKey("SourceWaveformSet") && _currentFlowItem.Conditions.ContainsKey("SourceWaveformLength"))
            {
                if (!_currentFlowItem.Conditions.ContainsKey("OtpWriteEnable"))
                {
                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                    fvcp.FieldName = "OtpWriteEnable";
                    fvcp.DataType = DataType.Boolean;
                    fvcp.Description = "ENG ONLY! True to enable OTP write in ENG mode, False to bypass Otp write feature in ENG mode";
                    fvcp.Value = (bool)false;
                    fvcp.Unit = "";
                    fvcp.Prefix = UnitPrefix.None;
                    itemCollection.AddToCurrentFlowItem(fvcp);

#if FALSE
                    //otp write disable // control all subflow items bypass = true 
                    foreach (AFlowSubItem subFlowItem in _currentFlowItem.SubItems)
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
                }
            }
            ////////////////////////////////////////////////////////
            #endregion

            #region Add New Condition in TestItem Level

            if (_currentFlowItem is TestItem)
            {
                #region DM500x PMU FIMV Open Test & Short Test (Test Item and Test Parameter Condition)
                if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFIMVOpenTest") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFIMVShortTest") ||
                     ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFIMVOS_ParallelBroadcast"))
                {
                    // Add New Test Item Condition
                    if (!_currentFlowItem.Conditions.ContainsKey("NPLC"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "NPLC";
                        fvcp.DataType = DataType.Double;
                        fvcp.Description = "Specifies the number of power line cycle used on the specified channel. 0.001 ~ NPLC ~ 10.";
                        fvcp.Value = (double)0.01;
                        fvcp.Unit = "PLC";
                        fvcp.Prefix = UnitPrefix.None;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }
                    if (!_currentFlowItem.Conditions.ContainsKey("PMUDelay"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "PMUDelay";
                        fvcp.DataType = DataType.Double;
                        fvcp.Description = "Specifies the PMU delay after force current(FI) and prior voltage measurement(MV).";
                        fvcp.Value = (double)1;
                        fvcp.Unit = "S";
                        fvcp.Prefix = UnitPrefix.Micro;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }
                    if (!_currentFlowItem.Conditions.ContainsKey("ClampVL"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "ClampVL";
                        fvcp.DataType = DataType.Double;
                        fvcp.Description = "Specifies the low clamp/ compliance voltage value in range of -2V to +2V with accuracy (VCH) of 5% of value + 450mV in PMU DICV/FIMV mode; in Volts for specified pin.";
                        fvcp.Value = (double)-2;
                        fvcp.Unit = "V";
                        fvcp.Prefix = UnitPrefix.None;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }
                    if (!_currentFlowItem.Conditions.ContainsKey("ClampVH"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "ClampVH";
                        fvcp.DataType = DataType.Double;
                        fvcp.Description = "Specifies the high clamp/ compliance voltage value in range of +4V to +7V with accuracy (VCH) of 5% of value + 450mV in PMU DICV mode; in Volts for specified pin.";
                        fvcp.Value = (double)3;
                        fvcp.Unit = "V";
                        fvcp.Prefix = UnitPrefix.None;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }
                    if (!_currentFlowItem.Conditions.ContainsKey("CompensationRVal") && __sampleprofile__.Contains(OMNIVISION))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "CompensationRVal";
                        fvcp.DataType = DataType.Double;
                        fvcp.Description = "[Revotronix Setting] Specifies the DPE Open Short R compensation factor for correlation matching purpose. Default set as 17.516.";
                        fvcp.Value = (double)17.516;
                        fvcp.Unit = "Ohm";
                        fvcp.Prefix = UnitPrefix.None;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }

                    // Add New Condtion for TestParameter
                    foreach (TestParameter tp in ((TestItem)_currentFlowItem).TestParameters)
                    {
                        if (!tp.Conditions.ContainsKey("PinAlias") && DMamapPinMaps.Count > 0)
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "PinAlias";
                            fvcp.DataType = DataType.String;
                            fvcp.Description = "Specifies the mapped pin alias/ name in AMAP resource file.";
                            fvcp.Value = DMamapPinMaps[0];
                            fvcp.Unit = "";
                            fvcp.Prefix = UnitPrefix.None;
                            itemCollection.AddToTestParameter(tp.ID, fvcp);
                        }
                        //exclude DriveI
                        if (!((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFIMVOS_ParallelBroadcast"))
                        {
                            if (!tp.Conditions.ContainsKey("DriveI"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "DriveI";
                                fvcp.DataType = DataType.Double;
                                fvcp.Description = "Specifies the force voltage value (Drive current; DICV (PMU.FI)) for specified pin.";
                                if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFIMVOpenTest") || !((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFIMVOS_ParallelBroadcast"))
                                {
                                    fvcp.Value = (double)-20;
                                    fvcp.Prefix = UnitPrefix.Milli;
                                }
                                else if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFIMVShortTest") || !((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFIMVOS_ParallelBroadcast"))
                                {
                                    fvcp.Value = (double)-200;
                                    fvcp.Prefix = UnitPrefix.Micro;
                                }
                                fvcp.Unit = "A";
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                        }
                    }
                }
                #endregion

                #region [AM500x SMU ForceV/ ForceI MeasV OnDemand & AcquireVArray / AM500x SMU FIMV OpenTest] || [AM500x SMU MeasI OnDemand & AcquireIArray & DynamicMeasI / AM500x SMU ForceV MeasI OnDemand & AcquireArray] (Test Item and Test Parameter Condition)
                else if (
                    //voltage measurement //
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasVOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasVAcquireVArray") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName == "seq_AM500xSMUMeasVOnDemand" || ((ManagedLoader)_currentFlowItem.Loader).MethodName == "seq_AM500xSMUMeasVAcquireVArray" ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName == "seq_AM500xSMUDynamicMeasV" ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceIMeasVAcquireArray") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceIMeasVOnDemand") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUFIMVOpenTest") ||
                    //current measurement //
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName == "seq_AM500xSMUMeasIOnDemand" || ((ManagedLoader)_currentFlowItem.Loader).MethodName == "seq_AM500xSMUMeasIAcquireIArray" ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName == "seq_AM500xSMUDynamicMeasI" ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasIOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasIAcquireArray") ||
                     //IDDQ
                     ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xDM500xRunPatternTestPatternIDDQ"))
                {
                    // Add New Test Item Condition
                    if (!_currentFlowItem.Conditions.ContainsKey("SMUSamplingTime"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "SMUSamplingTime";
                        fvcp.DataType = DataType.Double;
                        fvcp.Description = "Specifies the sampling time on the specified channel where the measurement result is the average value of all samples taken for nth number of PLC. Default set at 0.5 NPLC in Power Line Cyle (PLC) mode. NOTE: The NPLC setting of an instrument allows adjustment of the tradeoff between speed and accuracy.";
                        fvcp.Value = (double)0.1;
                        fvcp.Unit = "PLC";
                        fvcp.Prefix = UnitPrefix.None;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }
                    if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasVAcquireVArray") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceIMeasVAcquireArray") ||
                        ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUMeasIAcquireIArray") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasIAcquireArray"))
                    {
                        if (!_currentFlowItem.Conditions.ContainsKey("SamplingInterval"))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "SamplingInterval";
                            fvcp.DataType = DataType.Double;
                            fvcp.Description = "Specifies the acquire array samppling interval used in measurement or acquire array (Range from 4us to 1.02ms); unit in seconds. The sampling interval is between each measurement. By default, upon power-up interval_s is 4us. Resolution of interval_s is 4us. Unit of interval_s is in seconds and therefore automatically rounded to the closest us.";
                            if (ResourcesTypeInAmap.Contains(AM575x))
                            {
                                fvcp.Value = (double)4;
                            }
                            else
                            {
                                fvcp.Value = (double)4;
                            }
                            fvcp.Unit = "S";
                            fvcp.Prefix = UnitPrefix.Micro;
                            itemCollection.AddToCurrentFlowItem(fvcp);
                        }
                        if (!_currentFlowItem.Conditions.ContainsKey("MeasArrayTimeout"))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "MeasArrayTimeout";
                            fvcp.DataType = DataType.Double;
                            fvcp.Description = "Specifies the maximum time allowed for this function to complete, in seconds. If the function does not complete within this time interval, an error will be returned.";
                            fvcp.Value = (double)500;
                            fvcp.Unit = "S";
                            fvcp.Prefix = UnitPrefix.Milli;
                            itemCollection.AddToCurrentFlowItem(fvcp);
                        }
                    }
                    else if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xDM500xRunPatternTestPatternIDDQ"))
                    {
                        if (!_currentFlowItem.Conditions.ContainsKey("MeasArrayTimeout"))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "MeasArrayTimeout";
                            fvcp.DataType = DataType.Double;
                            fvcp.Description = "Specifies the maximum time allowed for this function to complete, in seconds. If the function does not complete within this time interval, an error will be returned.";
                            fvcp.Value = (double)500;
                            fvcp.Unit = "S";
                            fvcp.Prefix = UnitPrefix.Milli;
                            itemCollection.AddToCurrentFlowItem(fvcp);
                        }
                    }
                    else if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUDynamicMeasV") ||
                        ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUDynamicMeasI"))
                    {
                        if (!_currentFlowItem.Conditions.ContainsKey("DynMeasPeriod"))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "DynMeasPeriod";
                            fvcp.DataType = DataType.Double;
                            fvcp.Description = "Specifies the dynamic measure period, unit in seconds.";
                            fvcp.Value = (double)5;
                            fvcp.Unit = "S";
                            fvcp.Prefix = UnitPrefix.Milli;
                            itemCollection.AddToCurrentFlowItem(fvcp);
                        }
                        if (!_currentFlowItem.Conditions.ContainsKey("SamplingInterval"))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "SamplingInterval";
                            fvcp.DataType = DataType.Double;
                            fvcp.Description = "Specifies the acquire array samppling interval used in measurement or acquire array (Range from 4us to 1.02ms); unit in seconds. The sampling interval is between each measurement. By default, upon power-up interval_s is 4us. Resolution of interval_s is 4us. Unit of interval_s is in seconds and therefore automatically rounded to the closest us.";
                            if (ResourcesTypeInAmap.Contains(AM575x))
                            {
                                fvcp.Value = (double)4;
                            }
                            else
                            {
                                fvcp.Value = (double)4;
                            }
                            fvcp.Unit = "S";
                            fvcp.Prefix = UnitPrefix.Micro;
                            itemCollection.AddToCurrentFlowItem(fvcp);
                        }
                    }
                    if (!__sampleprofile__.Contains(OMNIVISION)) //generic profile for all customer 
                    {
                        if (!_currentFlowItem.Conditions.ContainsKey("SMUESR") && (ResourcesTypeInAmap.Contains(AM575x)))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "SMUESR";
                            fvcp.DataType = DataType.Double;
                            fvcp.Description = "Specifies the ESR in unit Ohm, range from 0 to 1000mOhm. Do not underestimate ESR because this can cause oscillations. Overestimating ESR gives suboptimal but stable performance.";
                            fvcp.Value = (double)3;
                            fvcp.Unit = "Ohm";
                            fvcp.Prefix = UnitPrefix.None;
                            itemCollection.AddToCurrentFlowItem(fvcp);
                        }
                        if (!_currentFlowItem.Conditions.ContainsKey("SMUCapLoad") && (ResourcesTypeInAmap.Contains(AM575x)))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "SMUCapLoad";
                            fvcp.DataType = DataType.Double;
                            fvcp.Description = "Specifies the capacitance load in unit Farad, range from 0 to 160uF. Do not overestimate CDUT because this can cause oscillations. Underestimating CDUT gives suboptimal but stable performance.";
                            fvcp.Value = (double)0.22;
                            fvcp.Unit = "F";
                            fvcp.Prefix = UnitPrefix.Micro;
                            itemCollection.AddToCurrentFlowItem(fvcp);
                        }
                        if (!_currentFlowItem.Conditions.ContainsKey("SMUOutputResponseMode") && (ResourcesTypeInAmap.Contains(AM575x)))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "SMUOutputResponseMode";
                            fvcp.DataType = DataType.Int32;
                            fvcp.Description = "Specifies the DPS output compensation mode: 0 = safe mode; 1 = manual mode, compensation based on cap_load_F; 2 = auto mode, compensation based on cap_load_F and esr_ohm. Default set as Safe mode.";
                            fvcp.Value = 2;
                            fvcp.Unit = "Mode";
                            fvcp.Prefix = UnitPrefix.None;
                            itemCollection.AddToCurrentFlowItem(fvcp);
                        }
                    }

                    if (!((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xDM500xRunPatternTestPatternIDDQ"))
                    {
                        // Add New Condtion for TestParameter
                        foreach (TestParameter tp in ((TestItem)_currentFlowItem).TestParameters)
                        {
                            //added to indentify whether test parameter is belong to test item or test step
                            bool isTestStepTestParameter = false;
                            foreach (AFlowItem subfi in ((TestItem)_currentFlowItem).FlowSteps)
                            {
                                if (subfi is TestStep)
                                {
                                    TestStep ts = (TestStep)((TestItem)_currentFlowItem).FlowSteps[subfi.Name];
                                    if (ts.TestParameter.Name == tp.Name)
                                        isTestStepTestParameter = true;
                                }
                            }
                            if (!tp.Conditions.ContainsKey("PinAlias") && AMamapPinMaps.Count > 0 && !isTestStepTestParameter)
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "PinAlias";
                                fvcp.DataType = DataType.String;
                                fvcp.Description = "Specifies the device pin alias/name.";
                                fvcp.Value = AMamapPinMaps[0];
                                fvcp.Unit = "";
                                fvcp.Prefix = UnitPrefix.None;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                            if (!tp.Conditions.ContainsKey("SMUMeasDelay"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "SMUMeasDelay";
                                fvcp.DataType = DataType.Double;
                                fvcp.Description = "Specify the SMU measure delay time in unit Second (S).";
                                fvcp.Value = (double)1;
                                fvcp.Unit = "S";
                                fvcp.Prefix = UnitPrefix.Milli;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                            if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasVOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasVAcquireVArray") ||
                                ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasIOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasIAcquireArray"))
                            {
                                if (!tp.Conditions.ContainsKey("SMUDriveV"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SMUDriveV";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the drive voltage, in volts (V).";
                                    fvcp.Value = (double)2;
                                    fvcp.Unit = "V";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddToTestParameter(tp.ID, fvcp);
                                }
                                if (!tp.Conditions.ContainsKey("SMUClampI"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SMUClampI";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the current limit, in amps (A).";
                                    fvcp.Value = (double)5;
                                    fvcp.Unit = "A";
                                    fvcp.Prefix = UnitPrefix.Milli;
                                    itemCollection.AddToTestParameter(tp.ID, fvcp);
                                }
                            }
                            else if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceIMeasVAcquireArray") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceIMeasVOnDemand") ||
                                ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUFIMVOpenTest"))
                            {
                                if (!tp.Conditions.ContainsKey("SMUDriveI"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SMUDriveI";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the drive current, in amps (A).";
                                    fvcp.Value = (double)5;
                                    fvcp.Unit = "A";
                                    fvcp.Prefix = UnitPrefix.Milli;
                                    itemCollection.AddToTestParameter(tp.ID, fvcp);
                                }
                                if (!tp.Conditions.ContainsKey("SMUClampV"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SMUClampV";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the voltage limit, in volts (V).";
                                    fvcp.Value = (double)2;
                                    fvcp.Unit = "V";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddToTestParameter(tp.ID, fvcp);
                                }
                            }
                            if (!((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUFIMVOpenTest"))
                            {
                                if (!tp.Conditions.ContainsKey("RTDataScope") && !isTestStepTestParameter)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "RTDataScope";
                                    fvcp.DataType = DataType.Boolean;
                                    fvcp.Description = "[Debugger] Set True to enable real time data scope during VI measurement to provides the data visualization in graphical form to monitor the output of a measurement in real time; else False to disable. NOTE: Supported multiple measurement plot across multiple test parameters.";
                                    fvcp.Value = false;
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddToTestParameter(tp.ID, fvcp);
                                }
                                if (!tp.Conditions.ContainsKey("ContinuousAcquire"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "ContinuousAcquire";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "Specify the sampling loop, default is 1.";
                                    fvcp.Value = 1;
                                    fvcp.Unit = "Loop";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddToTestParameter(tp.ID, fvcp);
                                }
                                if (!tp.Conditions.ContainsKey("SMUAcquireArrayType"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SMUAcquireArrayType";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "0 = Averaging, 1 = Median Min Average, 2 = Maximum , 3 = Median Max Average, 4 = Medium, 5 = Minimum, 6 = Root Mean Square";
                                    fvcp.Value = 0;
                                    fvcp.Unit = "Mode";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddToTestParameter(tp.ID, fvcp);
                                }
                                if (!tp.Conditions.ContainsKey("SMUStableMeasureMode"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SMUStableMeasureMode";
                                    fvcp.DataType = DataType.Boolean;
                                    fvcp.Description = "Specifies True to enable VI measurement in stable mode, else False to disable this feature. Test library default with False setting.";
                                    fvcp.Value = false;
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddToTestParameter(tp.ID, fvcp);
                                }
                            }
                            if (!tp.Conditions.ContainsKey("SMUOffPin"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "SMUOffPin";
                                fvcp.DataType = DataType.Boolean;
                                fvcp.Description = "Set True to off the specified SMU pin after measurement completed, else False the specified pin is programmed to maintain at the last driving state after test measurement.";
                                fvcp.Value = false;
                                fvcp.Unit = "";
                                fvcp.Prefix = UnitPrefix.None;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                        }
                    }
                }
                #endregion

                #region DM500x Run Pattern Test Pattern || Acquire Fail Count (Test Item and Test Parameter Condition)
                else if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xRunPatternTestPattern") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xRunPatternTestPatternAcquireFailCount") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xRunPatternAcquireFailCount") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xDM500xRunPatternTestPatternIDDQ"))
                {
                    // Add New Test Item Condition
                    if (!_currentFlowItem.Conditions.ContainsKey("AcquireVecEngineStatusTime"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "AcquireVecEngineStatusTime";
                        fvcp.DataType = DataType.Double;
                        fvcp.Description = "Specify the acquire vector engine status time span for running vector. Default set as 5 seconds.";
                        fvcp.Value = (double)3;
                        fvcp.Unit = "S";
                        fvcp.Prefix = UnitPrefix.None;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }
                    if (!_currentFlowItem.Conditions.ContainsKey("ReadFullHRAM"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "ReadFullHRAM";
                        fvcp.DataType = DataType.Boolean;
                        fvcp.Description = "Set True to enable returns both HRAM data of R0 and R1 and their corresponding vector line and vector count.";
                        fvcp.Value = false;
                        fvcp.Unit = "";
                        fvcp.Prefix = UnitPrefix.None;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }
                    if (!_currentFlowItem.Conditions.ContainsKey("HRAMStrOption"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "HRAMStrOption";
                        fvcp.DataType = DataType.Int32;
                        fvcp.Description = "Specifies the HRAM store option; 0: Str Opcode; 1: Every pattern line; 2: Pattern line with comparison failure; 3: Pattern lines from vector line vector count or vector line and beyond. 4: Pattern lines from vector count vector count or vector line and beyond.";
                        fvcp.Value = 1;
                        fvcp.Unit = "Mode";
                        fvcp.Prefix = UnitPrefix.None;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }
                    else
                    {
                        //get the value and decide to add other related condition 
                        Condition __cond__hramstroption = _currentFlowItem.Conditions["HRAMStrOption"];
                        int __hramstroption__ = Convert.ToInt32(__cond__hramstroption[__site__].Value.ToString());
                        if (__hramstroption__ == 3)
                        {
                            if (!_currentFlowItem.Conditions.ContainsKey("HRAMStartVectorLine"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "HRAMStartVectorLine";
                                fvcp.DataType = DataType.Int32;
                                fvcp.Description = "Specifies the start pattern lines from vector line vector count of HRAM for the error dump/ pattern logger";
                                fvcp.Value = 1;
                                fvcp.Unit = "Line";
                                fvcp.Prefix = UnitPrefix.None;
                                itemCollection.AddToCurrentFlowItem(fvcp);
                            }
                        }
                        else if (__hramstroption__ == 4)
                        {
                            if (!_currentFlowItem.Conditions.ContainsKey("HRAMStartVectorCycle"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "HRAMStartVectorCycle";
                                fvcp.DataType = DataType.Int32;
                                fvcp.Description = "Specifies the start pattern cycle from vector cycle vector count of HRAM for the error dump/ pattern logger";
                                fvcp.Value = 1;
                                fvcp.Unit = "Cycle";
                                fvcp.Prefix = UnitPrefix.None;
                                itemCollection.AddToCurrentFlowItem(fvcp);
                            }
                        }
                    }
                    if (!_currentFlowItem.Conditions.ContainsKey("HRAMStrMode"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "HRAMStrMode";
                        fvcp.DataType = DataType.Int32;
                        fvcp.Description = "Specifies the HRAM store mode when HRAM is full; 0: Stores the last 4096 data. 1: Stores the first 4096 data. Default set as 1.";
                        fvcp.Value = 0;
                        fvcp.Unit = "Mode";
                        fvcp.Prefix = UnitPrefix.None;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }

                    // Add New Condtion for TestParameter
                    foreach (TestParameter tp in ((TestItem)_currentFlowItem).TestParameters)
                    {
                        if (!((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xDM500xRunPatternTestPatternIDDQ"))
                        {
                            if (!tp.Conditions.ContainsKey("VectorSetName") && vectorfilenames.Count > 0)
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "VectorSetName";
                                fvcp.DataType = DataType.String;
                                fvcp.Description = "Specifies the vector set name set during vector load/ DPINVecLoad.";
                                fvcp.Value = vectorfilenames[0];
                                fvcp.Unit = ".pbin";
                                fvcp.Prefix = UnitPrefix.None;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                            if (!tp.Conditions.ContainsKey("RTDataScope"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "RTDataScope";
                                fvcp.DataType = DataType.Boolean;
                                fvcp.Description = "[Debugger] Set True to enable real time data scope during run pattern test pattern to provides the data visualization in graphical form to monitor the output of a measurement in real time; else False to disable. NOTE: Supported multiple measurement plot across multiple test parameters.";
                                fvcp.Value = false;
                                fvcp.Unit = "";
                                fvcp.Prefix = UnitPrefix.None;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                        }
                    }
                }
                #endregion

                #region DM500x PMU FVMI Meas Leakage || DM500x PMU ForceV MeasI OnDemand || Acquire Array MeasI (Test Item and Test Parameter Condition)
                else if (
                    //current measurement //
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFVMIMeasLeakage") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVMeasIOnDemand") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVDynamicMeasI") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVAcquireArrayMeasI") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUMeasIOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUDynamicMeasI") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUAcquireArrayMeasI") ||

                    //voltage measurement //
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceIMeasVOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceIDynamicMeasV") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceIAcquireArrayMeasV") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUMeasVOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUDynamicMeasV") ||
                    (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUAcquireArrayMeasV")))
                {
                    // Add New Test Item Condition
                    if (!_currentFlowItem.Conditions.ContainsKey("NPLC"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "NPLC";
                        fvcp.DataType = DataType.Double;
                        fvcp.Description = "Specifies the number of power line cycle used on the specified channel. 0.001 ~ NPLC ~ 10.";
                        fvcp.Value = (double)0.1;
                        fvcp.Unit = "PLC";
                        fvcp.Prefix = UnitPrefix.None;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }
                    if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFVMIMeasLeakage") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFVMILeakage_ParallelBroadcast"))
                    {
                        if (!_currentFlowItem.Conditions.ContainsKey("PMUDelay"))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "PMUDelay";
                            fvcp.DataType = DataType.Double;
                            fvcp.Description = "Specifies the PMU delay after force voltage and prior measurement.";
                            fvcp.Value = (double)1;
                            fvcp.Unit = "S";
                            fvcp.Prefix = UnitPrefix.Milli;
                            itemCollection.AddToCurrentFlowItem(fvcp);
                        }
                        if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFVMILeakage_ParallelBroadcast"))
                        {
                            if (!_currentFlowItem.Conditions.ContainsKey("ClampI"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "ClampI";
                                fvcp.DataType = DataType.Double;
                                fvcp.Description = "Specifies the current clamp compliance (for source/sink operations), in Amps for specified pin.";
                                fvcp.Value = (double)30;
                                fvcp.Unit = "A";
                                fvcp.Prefix = UnitPrefix.Micro;
                                itemCollection.AddToCurrentFlowItem(fvcp);
                            }
                            else if (!_currentFlowItem.Conditions.ContainsKey("DriveV"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "DriveV";
                                fvcp.DataType = DataType.Double;
                                fvcp.Description = "Specifies the force voltage value (Drive voltage, DVCI (PMU.FV)) for specified pin.";
                                fvcp.Value = (double)0;
                                fvcp.Unit = "V";
                                fvcp.Prefix = UnitPrefix.None;
                                itemCollection.AddToCurrentFlowItem(fvcp);
                            }
                        }
                    }
                    else if ((((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVAcquireArrayMeasI") ||
                        ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUAcquireArrayMeasI")) && ResourcesTypeInAmap.Contains(DM585x)) //only dm585x dc firmware supported for acquire array measurement 
                    {
                        if (!_currentFlowItem.Conditions.ContainsKey("SamplingInterval"))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "SamplingInterval";
                            fvcp.DataType = DataType.Double;
                            fvcp.Description = "Specifies the acquire array samppling interval used in measurement or acquire array (Range from 8us to 25.6ms); unit in seconds. The sampling interval is between each measurement. By default, upon power-up interval_s is 12.5us. Resolution of interval_s is 12.5us. Unit of interval_s is in seconds and therefore automatically rounded to the closest us.";
                            if (ResourcesTypeInAmap.Contains(AM575x))
                            {
                                fvcp.Value = (double)12.5;
                            }
                            else
                            {
                                fvcp.Value = (double)12.5;
                            }
                            fvcp.Unit = "S";
                            fvcp.Prefix = UnitPrefix.Micro;
                            itemCollection.AddToCurrentFlowItem(fvcp);
                        }
                        if (!_currentFlowItem.Conditions.ContainsKey("MeasArrayTimeout"))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "MeasArrayTimeout";
                            fvcp.DataType = DataType.Double;
                            fvcp.Description = "Specifies the maximum time allowed for this function to complete, in seconds. If the function does not complete within this time interval, an error will be returned.";
                            fvcp.Value = (double)500;
                            fvcp.Unit = "S";
                            fvcp.Prefix = UnitPrefix.Milli;
                            itemCollection.AddToCurrentFlowItem(fvcp);
                        }
                    }
                    else if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVDynamicMeasI"))
                    {
                        if (!_currentFlowItem.Conditions.ContainsKey("DynMeasPeriod"))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "DynMeasPeriod";
                            fvcp.DataType = DataType.Double;
                            fvcp.Description = "Specifies the dynamic measure period, unit in seconds.";
                            fvcp.Value = (double)5;
                            fvcp.Unit = "S";
                            fvcp.Prefix = UnitPrefix.Milli;
                            itemCollection.AddToCurrentFlowItem(fvcp);
                        }
                        if (!_currentFlowItem.Conditions.ContainsKey("SamplingInterval"))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "SamplingInterval";
                            fvcp.DataType = DataType.Double;
                            fvcp.Description = "Specifies the acquire array samppling interval used in measurement or acquire array (Range from 8us to 25.6ms); unit in seconds. The sampling interval is between each measurement. By default, upon power-up interval_s is 12.5us. Resolution of interval_s is 12.5us. Unit of interval_s is in seconds and therefore automatically rounded to the closest us.";
                            if (ResourcesTypeInAmap.Contains(AM575x))
                            {
                                fvcp.Value = (double)12.5;
                            }
                            else
                            {
                                fvcp.Value = (double)12.5;
                            }
                            fvcp.Unit = "S";
                            fvcp.Prefix = UnitPrefix.Micro;
                            itemCollection.AddToCurrentFlowItem(fvcp);
                        }
                    }

                    // Add New Condtion for TestParameter
                    foreach (TestParameter tp in ((TestItem)_currentFlowItem).TestParameters)
                    {
                        if (!tp.Conditions.ContainsKey("PinAlias"))
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "PinAlias";
                            fvcp.DataType = DataType.String;
                            fvcp.Description = "Specifies the mapped pin alias/ name in AMAP resource file.";
                            fvcp.Value = DMamapPinMaps[0];
                            fvcp.Unit = "";
                            fvcp.Prefix = UnitPrefix.None;
                            itemCollection.AddToTestParameter(tp.ID, fvcp);
                        }
                        if (!((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFVMIMeasLeakage") || !((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFVMILeakage_ParallelBroadcast"))
                        {
                            if (!_currentFlowItem.Conditions.ContainsKey("PMUDelay"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "PMUDelay";
                                fvcp.DataType = DataType.Double;
                                fvcp.Description = "Specifies the PMU delay after force voltage and prior measurement.";
                                fvcp.Value = (double)1;
                                fvcp.Unit = "S";
                                fvcp.Prefix = UnitPrefix.Milli;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                            if (!tp.Conditions.ContainsKey("ContinuousAcquire"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "ContinuousAcquire";
                                fvcp.DataType = DataType.Int32;
                                fvcp.Description = "Specify the sampling loop, default is 1.";
                                fvcp.Value = 1;
                                fvcp.Unit = "Loop";
                                fvcp.Prefix = UnitPrefix.None;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                            if (!tp.Conditions.ContainsKey("PMUAcquireArrayType"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "PMUAcquireArrayType";
                                fvcp.DataType = DataType.Int32;
                                fvcp.Description = "0 = Averaging, 1 = Median Min Average, 2 = Maximum , 3 = Median Max Average, 4 = Medium, 5 = Minimum, 6 = Root Mean Square";
                                fvcp.Value = 0;
                                fvcp.Unit = "Mode";
                                fvcp.Prefix = UnitPrefix.None;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                            if (!tp.Conditions.ContainsKey("RTDataScope"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "RTDataScope";
                                fvcp.DataType = DataType.Boolean;
                                fvcp.Description = "[Debugger] Set True to enable real time data scope during VI measurement to provides the data visualization in graphical form to monitor the output of a measurement in real time, else False to disable. NOTE: Supported multiple measurement plot across multiple test parameters.";
                                fvcp.Value = false;
                                fvcp.Unit = "";
                                fvcp.Prefix = UnitPrefix.None;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                        }
                        if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFVMIMeasLeakage") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVMeasIOnDemand") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVDynamicMeasI") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVAcquireArrayMeasI"))
                        {
                            if (!((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFVMILeakage_ParallelBroadcast"))
                            {
                                if (!tp.Conditions.ContainsKey("ClampI"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "ClampI";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the current clamp compliance (for source/sink operations), in Amps for specified pin.";
                                    fvcp.Value = (double)30;
                                    fvcp.Unit = "A";
                                    fvcp.Prefix = UnitPrefix.Micro;
                                    itemCollection.AddToTestParameter(tp.ID, fvcp);
                                }
                            }
                        }
                        if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceIMeasVOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceIDynamicMeasV") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceIAcquireArrayMeasV"))
                        {
                            if (!tp.Conditions.ContainsKey("DriveI"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "DriveI";
                                fvcp.DataType = DataType.Double;
                                fvcp.Description = "Specifies the force voltage value (Drive current, DICV (PMU.FI)) for specified pin.";
                                fvcp.Value = (double)-20;
                                fvcp.Unit = "A";
                                fvcp.Prefix = UnitPrefix.Milli;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                            if (!tp.Conditions.ContainsKey("ClampVL"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "ClampVL";
                                fvcp.DataType = DataType.Double;
                                fvcp.Description = "Specifies the low clamp/ compliance voltage value in range of -2V to +2V with accuracy (VCH) of 5% of value + 450mV in PMU DICV/FIMV mode; in Volts for specified pin.";
                                fvcp.Value = (double)-2;
                                fvcp.Unit = "V";
                                fvcp.Prefix = UnitPrefix.None;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                            if (!tp.Conditions.ContainsKey("ClampVH"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "ClampVH";
                                fvcp.DataType = DataType.Double;
                                fvcp.Description = "Specifies the high clamp/ compliance voltage value in range of +4V to +7V with accuracy (VCH) of 5% of value + 450mV in PMU DICV mode; in Volts for specified pin.";
                                fvcp.Value = (double)3;
                                fvcp.Unit = "V";
                                fvcp.Prefix = UnitPrefix.None;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                        }
                        if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVMeasIOnDemand") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVDynamicMeasI") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVAcquireArrayMeasI"))
                        {
                            if (!tp.Conditions.ContainsKey("PMUF0VAfterMeasure"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "PMUF0VAfterMeasure";
                                fvcp.DataType = DataType.Double;
                                fvcp.Description = "Set True to enable feature source 0V after measurement is done, else False (Default) to disable feature source 0V after measurement is done.";
                                fvcp.Value = (double)30;
                                fvcp.Unit = "A";
                                fvcp.Prefix = UnitPrefix.Micro;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                            if (!tp.Conditions.ContainsKey("DPINOffAfterMeasure"))
                            {
                                FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                fvcp.FieldName = "DPINOffAfterMeasure";
                                fvcp.DataType = DataType.Boolean;
                                fvcp.Description = "Set True to off and tristate the specified pin to be acted upon after leakage measurement to isolate potential leakage leak to connected/adjecent pins. Default set as False.";
                                fvcp.Value = false;
                                fvcp.Unit = "";
                                fvcp.Prefix = UnitPrefix.None;
                                itemCollection.AddToTestParameter(tp.ID, fvcp);
                            }
                        }
                    }
                }
                #endregion

                #region DM500x TMU Retrieve Frequency Results || Period Results || Pulse Counter Results (Test Item and Test Parameter Condition)
                else if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xTMURetrieveFrequencyResults") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xTMURetrievePeriodResults") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xTMURetrievePulseCounterResults"))
                {
                    // Add New Test Item Condition
                    if (!_currentFlowItem.Conditions.ContainsKey("AcquireTMUStatusTime"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "AcquireTMUStatusTime";
                        fvcp.DataType = DataType.Double;
                        fvcp.Description = "Specifies the acquire TMU core status timeout period.";
                        fvcp.Value = (double)500;
                        fvcp.Unit = "S";
                        fvcp.Prefix = UnitPrefix.Milli;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }
                }
                #endregion

                #region
                else if (
                    //voltage measurement //
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("JarvisImage"))
                {
                    // Add New Condtion for TestParameter
                    foreach (TestParameter tp in ((TestItem)_currentFlowItem).TestParameters)
                    {
                        //added to indentify whether test parameter is belong to test item or test step
                        bool isTestStepTestParameter = false;
                        foreach (AFlowItem subfi in ((TestItem)_currentFlowItem).FlowSteps)
                        {
                            if (subfi is TestStep)
                            {
                                TestStep ts = (TestStep)((TestItem)_currentFlowItem).FlowSteps[subfi.Name];
                                if (ts.TestParameter.Name == tp.Name)
                                    isTestStepTestParameter = true;
                            }
                        }
                        if (!tp.Conditions.ContainsKey("RTDataScope") && !isTestStepTestParameter)
                        {
                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                            fvcp.FieldName = "RTDataScope";
                            fvcp.DataType = DataType.Boolean;
                            fvcp.Description = "[Debugger] Set True to enable real time data scope during VI measurement to provides the data visualization in graphical form to monitor the output of a measurement in real time; else False to disable. NOTE: Supported multiple measurement plot across multiple test parameters.";
                            fvcp.Value = false;
                            fvcp.Unit = "";
                            fvcp.Prefix = UnitPrefix.None;
                            itemCollection.AddToTestParameter(tp.ID, fvcp);
                        }
                    }
                }
                #endregion

                foreach (AFlowItem fs in ((TestItem)_currentFlowItem).FlowSteps)
                {
                    // Add New Condition for ControlStep
                    if (fs is ControlStep)
                    {
                        ControlStep cs = fs as ControlStep;
                        if (cs != null)
                        {
                            #region seq_AM500xDPSFVMIControl || seq_AM500xDPSFIMVControl
                            if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFVMIControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFIMVControl") ||
                                ((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFIMVCurrentLevelVoltageLimitControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFVMIVoltageLevelCurrentLimitControl"))
                            {
                                if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFVMIControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFVMIVoltageLevelCurrentLimitControl"))
                                {
                                    if (!cs.Conditions.ContainsKey("SMUClampI"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "SMUClampI";
                                        fvcp.DataType = DataType.Double;
                                        fvcp.Description = "Specifies the drive current (Current Clamp and Sink Ranges Up to 25.6mA for -1.8V to 11V DC)/ ((DC Current Clamp and Sink Ranges Up to 512mA for -1.8V to 4.85V)) in volts (V); in amps (A). The current limit range will be updated automatically based on the current limit.";
                                        fvcp.Value = (double)250;
                                        fvcp.Unit = "A";
                                        fvcp.Prefix = UnitPrefix.Milli;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                }
                                if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFIMVControl"))
                                {
                                    if (!cs.Conditions.ContainsKey("SMUClampV"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "SMUClampV";
                                        fvcp.DataType = DataType.Double;
                                        fvcp.Description = "Specifies the voltage limit (-1.8V to 11V for DC Current Source and Sink Ranges Up to 25.6mA)/ ((-1.8V to 4.85V for DC Current Source and Sink Ranges Up to 512mA)) in volts (V). The voltage limit range will be updated automatically based on the voltage limit.";
                                        fvcp.Value = (double)2;
                                        fvcp.Unit = "V";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                }
                                if (!cs.Conditions.ContainsKey("SMUSourceDelay"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SMUSourceDelay";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the SMU source delay time in unit Second (S) before execute AemDCPwr_ConfigureVoltageLevel/ AemDCPwr_ConfigureCurrentLevel() APIs.";
                                    fvcp.Value = (double)1;
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Milli;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!__sampleprofile__.Contains(OMNIVISION) &&
                                    (((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFVMIControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFIMVControl") ||
                                ((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFIMVCurrentLevelVoltageLimitControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFVMIVoltageLevelCurrentLimitControl")))
                                {
                                    if (!cs.Conditions.ContainsKey("SMUESR") && (ResourcesTypeInAmap.Contains(AM575x)))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "SMUESR";
                                        fvcp.DataType = DataType.Double;
                                        fvcp.Description = "Specifies the ESR in unit Ohm, range from 0 to 1000mOhm. Do not underestimate ESR because this can cause oscillations. Overestimating ESR gives suboptimal but stable performance.";
                                        fvcp.Value = (double)3;
                                        fvcp.Unit = "Ohm";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                    if (!cs.Conditions.ContainsKey("SMUCapLoad") && (ResourcesTypeInAmap.Contains(AM575x)))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "SMUCapLoad";
                                        fvcp.DataType = DataType.Double;
                                        fvcp.Description = "Specifies the capacitance load in unit Farad, range from 0 to 160uF. Do not overestimate CDUT because this can cause oscillations. Underestimating CDUT gives suboptimal but stable performance.";
                                        fvcp.Value = (double)0.22;
                                        fvcp.Unit = "F";
                                        fvcp.Prefix = UnitPrefix.Micro;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                    if (!cs.Conditions.ContainsKey("SMUOutputResponseMode") && (ResourcesTypeInAmap.Contains(AM575x)))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "SMUOutputResponseMode";
                                        fvcp.DataType = DataType.Int32;
                                        fvcp.Description = "Specifies the DPS output compensation mode: 0 = safe mode; 1 = manual mode, compensation based on cap_load_F; 2 = auto mode, compensation based on cap_load_F and esr_ohm. Default set as Safe mode.";
                                        fvcp.Value = 2;
                                        fvcp.Unit = "Mode";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                }
                            }
                            #endregion

                            #region seq_AM500xConfigureOutputSwitchControl
                            if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xConfigureOutputSwitchControl"))
                            {
                                if (!cs.Conditions.ContainsKey("ThreadHoldTime"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "ThreadHoldTime";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the delay time use to suspends the current thread after called API ConfigureOutputSwitch with the specified number of milliseconds (ThreadHoldTime)";
                                    fvcp.Value = (double)1;
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Milli;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                            }
                            #endregion

                            #region TMU Control Function 
                            if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode0TimingIntervalPeriodMeasControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode1TimingIntervalPeriodMeasWithInputTrigControl") ||
                                ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode2PeriodMeasWithStartSignalControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode3PeriodMeasWithInputTrigControl") ||
                                ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode4PulseCounterWithStartSignalControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode5PulseCounterWithInputTrigControl"))
                            {
                                if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode0TimingIntervalPeriodMeasControl") ||
                                    ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode1TimingIntervalPeriodMeasWithInputTrigControl"))
                                {
                                    if (!cs.Conditions.ContainsKey("TMUStopPinAlias") && DMamapPinMaps.Count > 0)
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "TMUStopPinAlias";
                                        fvcp.DataType = DataType.String;
                                        fvcp.Description = "Specifies stop signal pin alias of target stop signal pin.";
                                        fvcp.Value = DMamapPinMaps[0];
                                        fvcp.Unit = "";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                    if (!cs.Conditions.ContainsKey("TMUStopSlope"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "TMUStopSlope";
                                        fvcp.DataType = DataType.Int32;
                                        fvcp.Description = "Specifies the slope for STOP signal, 0: Positive edge.  1: Negative edge.";
                                        fvcp.Value = 0;
                                        fvcp.Unit = "Edge";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                    if (!cs.Conditions.ContainsKey("TMUStopCompareSelect"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "TMUStopCompareSelect";
                                        fvcp.DataType = DataType.Int32;
                                        fvcp.Description = "Specifies the compare signal selection as the STOP signal. 0: COMPARE_LOW signal of the selected pin will be used as the STOP signal.  1:  COMPARE_HIGH signal of the selected pin will be used as the STOP signal.";
                                        fvcp.Value = 0;
                                        fvcp.Unit = "Mode";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                }
                                if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode0TimingIntervalPeriodMeasControl") ||
                                    ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode2PeriodMeasWithStartSignalControl") ||
                                    ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode3PeriodMeasWithInputTrigControl") ||
                                    ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode4PulseCounterWithStartSignalControl") ||
                                    ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode5PulseCounterWithInputTrigControl"))
                                {
                                    if (!cs.Conditions.ContainsKey("TMUStartPinAlias") && DMamapPinMaps.Count > 1)
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "TMUStartPinAlias";
                                        fvcp.DataType = DataType.String;
                                        fvcp.Description = "Specifies start signal pin alias of target measure pin.";
                                        fvcp.Value = DMamapPinMaps[1];
                                        fvcp.Unit = "";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                    if (!cs.Conditions.ContainsKey("TMUStartSlope"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "TMUStartSlope";
                                        fvcp.DataType = DataType.Int32;
                                        fvcp.Description = "Specifies the slope for START signal, 0: Positive edge.  1: Negative edge.";
                                        fvcp.Value = 0;
                                        fvcp.Unit = "Edge";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                    if (!cs.Conditions.ContainsKey("TMUStartCompareSelect"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "TMUStartCompareSelect";
                                        fvcp.DataType = DataType.Int32;
                                        fvcp.Description = "Specifies the compare signal selection as the START signal. 0: COMPARE_LOW signal of the selected pin will be used as the START signal.  1:  COMPARE_HIGH signal of the selected pin will be used as the START signal.";
                                        fvcp.Value = 0;
                                        fvcp.Unit = "Mode";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                }
                                if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode1TimingIntervalPeriodMeasWithInputTrigControl") ||
                                    ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode3PeriodMeasWithInputTrigControl") ||
                                    ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode5PulseCounterWithInputTrigControl"))
                                {
                                    if (!cs.Conditions.ContainsKey("TrigInputTriggerSelect"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "TrigInputTriggerSelect";
                                        fvcp.DataType = DataType.Int32;
                                        fvcp.Description = "Selects the input trigger when vector is in arm mode.";
                                        fvcp.Value = 1;
                                        fvcp.Unit = "TRIG";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                    if (!cs.Conditions.ContainsKey("TrigInputTerminal"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "TrigInputTerminal";
                                        fvcp.DataType = DataType.Int32;
                                        fvcp.Description = "Specifies the triggering line to be connected to output terminal.";
                                        fvcp.Value = 29;
                                        fvcp.Unit = "TRIG";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                    if (!cs.Conditions.ContainsKey("TriggerOption"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "TriggerOption";
                                        fvcp.DataType = DataType.Int32;
                                        fvcp.Description = "Specifies triggering point of physical trigger. 0 = trigger when rising edge; 1: trigger when falling edge; 2: trigger when level is low; 3: trigger when level is high. Default set as 0.";
                                        fvcp.Value = 0;
                                        fvcp.Unit = "Mode";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                }
                                if (!cs.Conditions.ContainsKey("TMUTimeout"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "TMUTimeout";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the tm timeout. 0 ~ timeout_s ~ 100ms. Timeout counter starts from the moment it is armed (by calling DM500x_TMU_ARM API). If timeout_s = 0, it means no timeout.";
                                    fvcp.Value = 100;
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Milli;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode0TimingIntervalPeriodMeasControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode1TimingIntervalPeriodMeasWithInputTrigControl") ||
                                ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode2PeriodMeasWithStartSignalControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xTMUArmMode3PeriodMeasWithInputTrigControl"))
                                {
                                    if (!cs.Conditions.ContainsKey("TMUPulseCount"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "TMUPulseCount";
                                        fvcp.DataType = DataType.Int32;
                                        fvcp.Description = "Specifies the count of pulse period for that many encounters. 2 <= pulse_count <= 4,294,967,295 (~4G)";
                                        fvcp.Value = 10;
                                        fvcp.Unit = "Pulse";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                    if (!cs.Conditions.ContainsKey("TMUIgnorePulseCount"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "TMUIgnorePulseCount";
                                        fvcp.DataType = DataType.Int32;
                                        fvcp.Description = "Specifies the pulse count to be ignored upon the start of test. 2 <= ignore_pulse_count <= 256";
                                        fvcp.Value = 2;
                                        fvcp.Unit = "Pulse";
                                        fvcp.Prefix = UnitPrefix.None;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                }
                            }
                            #endregion

                            #region seq_DM500xRunVectorControl
                            else if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xRunVectorControl"))
                            {
                                if (!cs.Conditions.ContainsKey("VectorSetName"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "VectorSetName";
                                    fvcp.DataType = DataType.String;
                                    fvcp.Description = "Specifies the vector set name set during vector load/ DPINVecLoad.";
                                    fvcp.Value = vectorfilenames[0];
                                    fvcp.Unit = ".pbin";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("AcquireVecEngineStatusTime"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "AcquireVecEngineStatusTime";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the acquire vector engine status time span for running vector. Default set as 1 seconds.";
                                    fvcp.Value = (double)3;
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("ReadFullHRAM"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "ReadFullHRAM";
                                    fvcp.DataType = DataType.Boolean;
                                    fvcp.Description = "Set True to enable returns both HRAM data of R0 and R1 and their corresponding vector line and vector count.";
                                    fvcp.Value = false;
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("HRAMStrOption"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "HRAMStrOption";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "Specifies the HRAM store option; 0: Str Opcode; 1: Every pattern line; 2: Pattern line with comparison failure; 3: Pattern lines from vector line vector count or vector line and beyond. 4: Pattern lines from vector count vector count or vector line and beyond.";
                                    fvcp.Value = 1;
                                    fvcp.Unit = "Mode";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                else
                                {
                                    //get the value and decide to add other related condition 
                                    Condition __cond__hramstroption = cs.Conditions["HRAMStrOption"];
                                    int __hramstroption__ = Convert.ToInt32(__cond__hramstroption[__site__].Value.ToString());
                                    if (__hramstroption__ == 3)
                                    {
                                        if (!cs.Conditions.ContainsKey("HRAMStartVectorLine"))
                                        {
                                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                            fvcp.FieldName = "HRAMStartVectorLine";
                                            fvcp.DataType = DataType.Int32;
                                            fvcp.Description = "Specifies the start pattern lines from vector line vector count of HRAM for the error dump/ pattern logger";
                                            fvcp.Value = 1;
                                            fvcp.Unit = "Line";
                                            fvcp.Prefix = UnitPrefix.None;
                                            itemCollection.AddtoControlStep(cs.ID, fvcp);
                                        }
                                    }
                                    else if (__hramstroption__ == 4)
                                    {
                                        if (!cs.Conditions.ContainsKey("HRAMStartVectorCycle"))
                                        {
                                            FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                            fvcp.FieldName = "HRAMStartVectorCycle";
                                            fvcp.DataType = DataType.Int32;
                                            fvcp.Description = "Specifies the start pattern cycle from vector cycle vector count of HRAM for the error dump/ pattern logger";
                                            fvcp.Value = 1;
                                            fvcp.Unit = "Cycle";
                                            fvcp.Prefix = UnitPrefix.None;
                                            itemCollection.AddtoControlStep(cs.ID, fvcp);
                                        }
                                    }
                                }
                                if (!cs.Conditions.ContainsKey("HRAMStrMode"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "HRAMStrMode";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "Specifies the HRAM store mode when HRAM is full; 0: Stores the last 4096 data. 1: Stores the first 4096 data. Default set as 1.";
                                    fvcp.Value = 0;
                                    fvcp.Unit = "Mode";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("PatternFreeRun"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "PatternFreeRun";
                                    fvcp.DataType = DataType.Boolean;
                                    fvcp.Description = "Set True to enable the pattern free run mode to repeats the current pattern set after opcode stop is encountered. Default set as False.";
                                    fvcp.Value = false;
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("PatternKeepAlive"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "PatternKeepAlive";
                                    fvcp.DataType = DataType.Boolean;
                                    fvcp.Description = "Set True to enable the pattern keep alive mode to repeats the pattern set line with pausb or waitb before opcode stop is encountered. Default set as False.";
                                    fvcp.Value = false;
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                            }
                            #endregion

                            #region seq_DM500xClockGeneratorControl
                            else if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xClockGenerator_1_Control") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xClockGenerator_2_Control") ||
                                ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xClockGenerator_3_Control") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xClockGenerator_4_Control"))
                            {
                                if (!cs.Conditions.ContainsKey("PELevelSet") && plevelcollection.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "PELevelSet";
                                    fvcp.DataType = DataType.String;
                                    fvcp.Description = "Specifies the PE level setting identifier.";
                                    fvcp.Value = plevelcollection[0];
                                    fvcp.Unit = ".plevel";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                            }
                            #endregion

                            #region seq_DM500xDIODrivePortControl || seq_DM500xDIODrivePinControl
                            else if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xDIODrivePinControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xDIODrivePortControl"))
                            {
                                if (!cs.Conditions.ContainsKey("PELevelSet") && plevelcollection.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "PELevelSet";
                                    fvcp.DataType = DataType.String;
                                    fvcp.Description = "Specifies the PE level setting identifier.";
                                    fvcp.Value = plevelcollection[0];
                                    fvcp.Unit = ".plevel";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("DIOSetPortDirection"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "DIOSetPortDirection";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "Specifies the direction 0(input), 1(output) of the specified pin in the specified signal group. DIOSetPortDirection is a 16 bits register ranged from 0x0 to 0xFFFF. Every bit of this register represents port direction of one channel as 0(input) and 1(output). Every port consists of 16 pins.";
                                    fvcp.Value = 65535;
                                    fvcp.Unit = "DIR";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                            }
                            #endregion

                            #region seq_DM500xUpdatePTimingToHardwareControl
                            else if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xUpdatePTimingToHardwareControl"))
                            {
                                if (!cs.Conditions.ContainsKey("TimingSetNumber") && ptimingcollection.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "TimingSetNumber";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "Specifies the timing set  number to be used where 0 ~= TimingSetNumber ~= 255.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = Convert.ToInt32(tsetNode.Attributes["Number"].Value);
                                        break;
                                    }
                                    fvcp.Unit = "TS";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("PTimingFileName") && ptimingcollection.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "PTimingFileName";
                                    fvcp.DataType = DataType.String;
                                    fvcp.Description = "Specifies the PTiming filename to be use to configure period and edges timing.";
                                    fvcp.Value = ptimingcollection[0];
                                    fvcp.Unit = ".ptiming";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                            }
                            #endregion

                            #region seq_DM500xConfigureTSetEdgesOnTheFlyControl
                            else if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xConfigureTSetEdgesOnTheFlyControl"))
                            {
                                if (!cs.Conditions.ContainsKey("TimingSetNumber") && ptimingcollection.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "TimingSetNumber";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "Specifies the timing set  number to be used where 0 ~= TimingSetNumber ~= 255.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = Convert.ToInt32(tsetNode.Attributes["Number"].Value);
                                        break;
                                    }
                                    fvcp.Unit = "TS";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("SignalGroupAlias") && pinMapsGroup.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SignalGroupAlias";
                                    fvcp.DataType = DataType.String;
                                    fvcp.Description = "Specifies the signal pin group name used to cast the pin members grouped in AMAP resource mapping file.";
                                    fvcp.Value = pinMapsGroup[0];
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("D0"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "D0";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the timing for the directional edge 0(D0) settings for where 0 ~ edge_setting ~ 1 milisecond. Edge timing of D0 has to be smaller or equal to D3.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                        break;
                                    }
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Nano;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("D1"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "D1";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the timing for the data edge 0(D1) settings for where 0 ~ edge_setting ~ 1 milisecond. Edge timing of D1 has to be smaller or equal to D2.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                        break;
                                    }
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Nano;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("D2"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "D2";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the timing for the data edge 1(D1) settings for where 0 ~ edge_setting ~ 1 milisecond. Edge timing of D2 has to be smaller or equal to D4.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                        break;
                                    }
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Nano;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("D3"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "D3";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the timing for the directional edge 1(D1) settings for where 0 ~ edge_setting ~ 1 milisecond.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                        break;
                                    }
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Nano;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("D4"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "D4";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the timing for the data edge 2(D2) settings for where 0 ~ edge_setting ~ 1 milisecond. Edge timing of D4 has to be smaller or equal to D5.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                        break;
                                    }
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Nano;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("D5"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "D5";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the timing for the data edge 3(D3) settings for where 0 ~ edge_setting ~ 1 milisecond.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                        break;
                                    }
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Nano;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("R0"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "R0";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the timing for the sampling edge 0(R0) settings for where 0 ~ edge_setting ~ 1 milisecond. Edge timing of R0 has to be smaller or equal to R1.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                        break;
                                    }
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Nano;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("R1"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "R1";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the timing for the sampling edge 1(R1) settings for where 0 ~ edge_setting ~ 1 milisecond.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                        break;
                                    }
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Nano;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                            }
                            #endregion

                            #region seq_DM500xConfigurePeriodTimingControl
                            else if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xConfigurePeriodTimingControl"))
                            {
                                if (!cs.Conditions.ContainsKey("TimingSetNumber") && ptimingcollection.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "TimingSetNumber";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "Specifies the timing set  number to be used where 0 ~= TimingSetNumber ~= 255.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = Convert.ToInt32(tsetNode.Attributes["Number"].Value);
                                        break;
                                    }
                                    fvcp.Unit = "TS";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("Period") && ptimingcollection.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "Period";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the period timing to be execute to any value in double format but they are going to be rounddowned to the nearest value before being programmed into the module. The resolution of period timing is 1.25ns for DM582x and DM582x, 0.625ns for DM583x and DM585x.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = (double)ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString());
                                        break;
                                    }
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Nano;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("ThreadHoldTime"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "ThreadHoldTime";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the thread hold delay time in second unit after configure timing set to the modules. Default set as 0 second.";
                                    fvcp.Value = (double)1;
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Milli;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                            }
                            #endregion

                            #region Sequencer Per Pin Control Method 
                            else if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xSPPVectorConfigurePinGroupSamplingEdgeTimingControl") ||
                                ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xSPPConfigurePinGroupDrivingD1245EdgesDelayControl") ||
                                ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xSPPConfigurePinGroupDrivingD2D5EdgesDelayControl"))
                            {
                                if (!cs.Conditions.ContainsKey("TimingSetNumber") && ptimingcollection.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "TimingSetNumber";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "Specifies the timing set  number to be used where 0 ~= TimingSetNumber ~= 255.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = Convert.ToInt32(tsetNode.Attributes["Number"].Value);
                                        break;
                                    }
                                    fvcp.Unit = "TS";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("SignalGroupAlias") && pinMapsGroup.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SignalGroupAlias";
                                    fvcp.DataType = DataType.String;
                                    fvcp.Description = "Specifies the signal pin group name used to cast the pin members grouped in AMAP resource mapping file.";
                                    fvcp.Value = pinMapsGroup[0];
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xSPPVectorConfigurePinGroupSamplingEdgeTimingControl"))
                                {
                                    if (!cs.Conditions.ContainsKey("CompareTsetEdge"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "CompareTsetEdge";
                                        fvcp.DataType = DataType.Double;
                                        fvcp.Description = "Specifies the timing for the sampling edge R0, R1 settings for where DM581x;DM582x [0 ~ edge_setting ~ (1 milisecond - 1.25 nanosecond)] DM583x;DM585x[0 ~ edge_setting ~ (1 milisecond - 0.625 nanosecond)]. Edge timing of R0 has to be smaller or equal to R1.";
                                        XmlDocument xmlDoc = new XmlDocument();
                                        xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                        XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                        foreach (XmlNode tsetNode in tsetNodes)
                                        {
                                            fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                            break;
                                        }
                                        fvcp.Unit = "S";
                                        fvcp.Prefix = UnitPrefix.Nano;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                }
                                if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xSPPConfigurePinGroupDrivingD1245EdgesDelayControl"))
                                {
                                    if (!cs.Conditions.ContainsKey("D1D4TsetEdge"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "D1D4TsetEdge";
                                        fvcp.DataType = DataType.Double;
                                        fvcp.Description = "Specifies the timing for the data edge D1, D4 settings for where DM581x;DM582x [0 ~ edge_setting ~ (1 milisecond - 1.25 nanosecond)] DM583x;DM585x[0 ~ edge_setting ~ (1 milisecond - 0.625 nanosecond)]. Edge timing of D2 has to be smaller or equal to D4.";
                                        XmlDocument xmlDoc = new XmlDocument();
                                        xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                        XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                        foreach (XmlNode tsetNode in tsetNodes)
                                        {
                                            fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                            break;
                                        }
                                        fvcp.Unit = "S";
                                        fvcp.Prefix = UnitPrefix.Nano;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                    if (!cs.Conditions.ContainsKey("D2D5TsetEdge"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "D2D5TsetEdge";
                                        fvcp.DataType = DataType.Double;
                                        fvcp.Description = "Specifies the timing for the data edge D2, D5 settings for where DM581x;DM582x [0 ~ edge_setting ~ (1 milisecond - 1.25 nanosecond)] DM583x;DM585x[0 ~ edge_setting ~ (1 milisecond - 0.625 nanosecond)]. Edge timing of D2 has to be smaller or equal to D4.";
                                        XmlDocument xmlDoc = new XmlDocument();
                                        xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                        XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                        foreach (XmlNode tsetNode in tsetNodes)
                                        {
                                            fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                            break;
                                        }
                                        fvcp.Unit = "S";
                                        fvcp.Prefix = UnitPrefix.Nano;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                }
                                if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xSPPConfigurePinGroupDrivingD2D5EdgesDelayControl"))
                                {
                                    if (!cs.Conditions.ContainsKey("D2D5TsetEdge"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "D2D5TsetEdge";
                                        fvcp.DataType = DataType.Double;
                                        fvcp.Description = "Specifies the timing for the data edge D2, D5 settings for where DM581x;DM582x [0 ~ edge_setting ~ (1 milisecond - 1.25 nanosecond)] DM583x;DM585x[0 ~ edge_setting ~ (1 milisecond - 0.625 nanosecond)]. Edge timing of D2 has to be smaller or equal to D4.";
                                        XmlDocument xmlDoc = new XmlDocument();
                                        xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                        XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                        foreach (XmlNode tsetNode in tsetNodes)
                                        {
                                            fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                            break;
                                        }
                                        fvcp.Unit = "S";
                                        fvcp.Prefix = UnitPrefix.Nano;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                }
                                if (!cs.Conditions.ContainsKey("EnableLog"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "EnableLog";
                                    fvcp.DataType = DataType.Boolean;
                                    fvcp.Description = "Set True to logs all the Tsetedges timing setting for each test sites in the directory of C:\\Aemulus\\Debug\\PTIMING, else False to disable the logging during Tsetedge operation.";
                                    fvcp.Value = false;
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                            }
                            #endregion

                            #region Timing Pin Group Control Method 
                            else if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xConfigurePinGroupD1D2DataEdgesTimingControl") ||
                                ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xConfigurePinGroupD4D5DataEdgesTimingControl"))
                            {
                                if (!cs.Conditions.ContainsKey("TimingSetNumber") && ptimingcollection.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "TimingSetNumber";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "Specifies the timing set  number to be used where 0 ~= TimingSetNumber ~= 255.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = Convert.ToInt32(tsetNode.Attributes["Number"].Value);
                                        break;
                                    }
                                    fvcp.Unit = "TS";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("SignalGroupAlias") && pinMapsGroup.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SignalGroupAlias";
                                    fvcp.DataType = DataType.String;
                                    fvcp.Description = "Specifies the signal pin group name used to cast the pin members grouped in AMAP resource mapping file.";
                                    fvcp.Value = pinMapsGroup[0];
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xConfigurePinGroupD1D2DataEdgesTimingControl"))
                                {
                                    if (!cs.Conditions.ContainsKey("D1D2TsetEdge"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "D1D2TsetEdge";
                                        fvcp.DataType = DataType.Double;
                                        fvcp.Description = "Specifies the timing for the data edge 1(D2) settings for where DM581x;DM582x [0 ~ edge_setting ~ (1 milisecond - 1.25 nanosecond)] DM583x;DM585x[0 ~ edge_setting ~ (1 milisecond - 0.625 nanosecond)]. Edge timing of D2 has to be smaller or equal to D4.";
                                        XmlDocument xmlDoc = new XmlDocument();
                                        xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                        XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                        foreach (XmlNode tsetNode in tsetNodes)
                                        {
                                            fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                            break;
                                        }
                                        fvcp.Unit = "S";
                                        fvcp.Prefix = UnitPrefix.Nano;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                }
                                if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xConfigurePinGroupD4D5DataEdgesTimingControl"))
                                {
                                    if (!cs.Conditions.ContainsKey("D4D5TsetEdge"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "D4D5TsetEdge";
                                        fvcp.DataType = DataType.Double;
                                        fvcp.Description = "Specifies the timing for the data edge 2(D4) settings for where DM581x;DM582x [0 ~ edge_setting ~ (1 milisecond - 1.25 nanosecond)] DM583x;DM585x[0 ~ edge_setting ~ (1 milisecond - 0.625 nanosecond)]. Edge timing of D4 has to be smaller or equal to D5.";
                                        XmlDocument xmlDoc = new XmlDocument();
                                        xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                        XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                        foreach (XmlNode tsetNode in tsetNodes)
                                        {
                                            fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                            break;
                                        }
                                        fvcp.Unit = "S";
                                        fvcp.Prefix = UnitPrefix.Nano;
                                        itemCollection.AddtoControlStep(cs.ID, fvcp);
                                    }
                                }
                            }
                            else if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xConfigurePinGroupInputChannelCompareTimingDelayControl"))
                            {
                                if (!cs.Conditions.ContainsKey("SignalGroupAlias") && pinMapsGroup.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SignalGroupAlias";
                                    fvcp.DataType = DataType.String;
                                    fvcp.Description = "Specifies the signal pin group name used to cast the pin members grouped in AMAP resource mapping file.";
                                    fvcp.Value = pinMapsGroup[0];
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("ChannelDelay"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "ChannelDelay";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the input delay for each pin that are caused by the long cable delay from the DUT to the DM500x Pin Electronic IC to be acted upon, range from -50 nanosecond  to 50 nanosecond.";
                                    fvcp.Value = (double)0;
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Nano;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                            }
                            else if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xConfigurePeriodTimingControl"))
                            {
                                if (!cs.Conditions.ContainsKey("Period"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "Period";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the period timing to be execute to any value in double format but they are going to be rounddowned to the nearest value before being programmed into the module. The resolution of period timing is 1.25ns for DM582x and DM582x, 0.625ns for DM583x and DM585x.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                        break;
                                    }
                                    fvcp.Unit = "S";
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("TimingSetNumber") && ptimingcollection.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "TimingSetNumber";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "Specifies the timing set number to be used where 0 ~= TimingSetNumber ~= 255.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = Convert.ToInt32(tsetNode.Attributes["Number"].Value);
                                        break;
                                    }
                                    fvcp.Unit = "TS";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("ThreadHoldTime"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "ThreadHoldTime";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the thread hold delay time in second unit after configure timing set to the modules. Default set as 0 second.";
                                    fvcp.Value = (double)1;
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Milli;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                            }
                            else if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xConfigurePinGroupR0SamplingEdge0DelayControl") ||
                                ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xConfigurePinGroupR1SamplingEdge1DelayControl"))
                            {
                                if (!cs.Conditions.ContainsKey("SignalGroupAlias") && pinMapsGroup.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SignalGroupAlias";
                                    fvcp.DataType = DataType.String;
                                    fvcp.Description = "Specifies the signal pin group name used to cast the pin members grouped in AMAP resource mapping file.";
                                    fvcp.Value = pinMapsGroup[0];
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("TimingSetNumber") && ptimingcollection.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "TimingSetNumber";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "Specifies the timing set number to be used where 0 ~= TimingSetNumber ~= 255.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = Convert.ToInt32(tsetNode.Attributes["Number"].Value);
                                        break;
                                    }
                                    fvcp.Unit = "TS";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("EnableLog"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "EnableLog";
                                    fvcp.DataType = DataType.Boolean;
                                    fvcp.Description = "Set True to logs all the Tsetedges timing setting for each test sites in the directory of C:\\Aemulus\\Debug\\, else False to disable the logging during Tsetedge operation.";
                                    fvcp.Value = false;
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("R0TsetEdge") && ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xConfigurePinGroupR0SamplingEdge0DelayControl"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "R0TsetEdge";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the timing for the sampling edge 0(R0) settings for where DM581x;DM582x [0 ~ edge_setting ~ (1 milisecond - 1.25 nanosecond)] DM583x;DM585x[0 ~ edge_setting ~ (1 milisecond - 0.625 nanosecond)]. Edge timing of R0 has to be smaller or equal to R1.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                        break;
                                    }
                                    fvcp.Unit = "S";
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                                if (!cs.Conditions.ContainsKey("R1TsetEdge") && ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xConfigurePinGroupR1SamplingEdge1DelayControl"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "R1TsetEdge";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the timing for the sampling edge 1(R1) settings for where DM581x;DM582x [0 ~ edge_setting ~ (1 milisecond - 1.25 nanosecond)] DM583x;DM585x[0 ~ edge_setting ~ (1 milisecond - 0.625 nanosecond)]. Edge timing of R1 has to be larger or less than Period.";
                                    XmlDocument xmlDoc = new XmlDocument();
                                    xmlDoc.Load(__testrecipedirectory__ + "\\Vector\\" + ptimingcollection[0] + ".ptiming");
                                    XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                                    foreach (XmlNode tsetNode in tsetNodes)
                                    {
                                        fvcp.Value = (double)(ProcessPTimingUnitPrefix(tsetNode.Attributes["Period"].Value.ToString()) / 2);
                                        break;
                                    }
                                    fvcp.Unit = "S";
                                    itemCollection.AddtoControlStep(cs.ID, fvcp);
                                }
                            }
                            #endregion
                        }
                    }

                    // Add New Condition for TestStep
                    if (fs is TestStep)
                    {
                        TestStep ts = fs as TestStep;
                        if (ts != null)
                        {
                            #region AM500x SMU MeasI OnDemand Summation (Test Item and Test Parameter Condition)
                            if (((ManagedLoader)ts.Loader).MethodName == "seq_AM500xSMUMeasIOnDemandSUM" || ((ManagedLoader)ts.Loader).MethodName == "seq_AM500xSMUMeasVOnDemandSUM" ||
                                ((ManagedLoader)ts.Loader).MethodName == "seq_AM500xSMUMeasIAcquireIArraySUM" || ((ManagedLoader)ts.Loader).MethodName == "seq_AM500xSMUMeasVAcquireVArraySUM" ||
                                ((ManagedLoader)ts.Loader).MethodName == "seq_AM500xSMUDynamicMeasISUM" || ((ManagedLoader)ts.Loader).MethodName == "seq_AM500xSMUDynamicMeasVSUM")
                            {
                                if (!ts.Conditions.ContainsKey("SMUSamplingTime"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SMUSamplingTime";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specifies the sampling time on the specified channel where the measurement result is the average value of all samples taken for nth number of PLC. Default set at 0.5 NPLC in Power Line Cyle (PLC) mode. NOTE: The NPLC setting of an instrument allows adjustment of the tradeoff between speed and accuracy.";
                                    fvcp.Value = (double)0.1;
                                    fvcp.Unit = "PLC";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddToTestStep(ts.ID, fvcp);
                                }
                                if (!ts.Conditions.ContainsKey("SignalGroupAlias") && pinMapsGroup.Count > 0)
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SignalGroupAlias";
                                    fvcp.DataType = DataType.String;
                                    fvcp.Description = "Specifies the signal pin group name used to cast the pin members grouped in AMAP resource mapping file. .";
                                    fvcp.Value = pinMapsGroup[0];
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddToTestStep(ts.ID, fvcp);
                                }
                                if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUMeasIAcquireIArraySUM") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUMeasVAcquireVArraySUM"))
                                {
                                    if (!ts.Conditions.ContainsKey("SamplingInterval"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "SamplingInterval";
                                        fvcp.DataType = DataType.Double;
                                        fvcp.Description = "Specifies the acquire array samppling interval used in measurement or acquire array (Range from 4us to 1.02ms); unit in seconds. The sampling interval is between each measurement. By default, upon power-up interval_s is 4us. Resolution of interval_s is 4us. Unit of interval_s is in seconds and therefore automatically rounded to the closest us.";
                                        if (ResourcesTypeInAmap.Contains(AM575x))
                                        {
                                            fvcp.Value = (double)4;
                                        }
                                        else
                                        {
                                            fvcp.Value = (double)4;
                                        }
                                        fvcp.Unit = "S";
                                        fvcp.Prefix = UnitPrefix.Micro;
                                        itemCollection.AddToTestStep(ts.ID, fvcp);
                                    }
                                    if (!ts.Conditions.ContainsKey("MeasArrayTimeout"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "MeasArrayTimeout";
                                        fvcp.DataType = DataType.Double;
                                        fvcp.Description = "Specifies the maximum time allowed for this function to complete, in seconds. If the function does not complete within this time interval, an error will be returned.";
                                        fvcp.Value = (double)500;
                                        fvcp.Unit = "S";
                                        fvcp.Prefix = UnitPrefix.Milli;
                                        itemCollection.AddToTestStep(ts.ID, fvcp);
                                    }
                                }
                                else if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUDynamicMeasISUM") ||
                                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUDynamicMeasVSUM"))
                                {
                                    if (!ts.Conditions.ContainsKey("DynMeasPeriod"))
                                    {
                                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                        fvcp.FieldName = "DynMeasPeriod";
                                        fvcp.DataType = DataType.Double;
                                        fvcp.Description = "Specifies the dynamic measure period, unit in seconds.";
                                        fvcp.Value = (double)5;
                                        fvcp.Unit = "S";
                                        fvcp.Prefix = UnitPrefix.Milli;
                                        itemCollection.AddToTestStep(ts.ID, fvcp);
                                    }
                                }

                                // New condition to TestStep-TestParameter
                                TestParameter tstp = ts.TestParameter;
                                if (!tstp.Conditions.ContainsKey("SMUAcquireArrayType"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SMUAcquireArrayType";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "0 = Averaging, 1 = Median Min Average, 2 = Maximum , 3 = Median Max Average, 4 = Medium, 5 = Minimum, 6 = Root Mean Square";
                                    fvcp.Value = 3;
                                    fvcp.Unit = "Mode";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddToTestParameter(tstp.ID, fvcp);
                                }
                                if (!tstp.Conditions.ContainsKey("SMUMeasDelay"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SMUMeasDelay";
                                    fvcp.DataType = DataType.Double;
                                    fvcp.Description = "Specify the SMU measure delay time in unit Second (S).";
                                    fvcp.Value = (double)1;
                                    fvcp.Unit = "S";
                                    fvcp.Prefix = UnitPrefix.Milli;
                                    itemCollection.AddToTestParameter(tstp.ID, fvcp);
                                }
                                if (!tstp.Conditions.ContainsKey("ContinuousAcquire"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "ContinuousAcquire";
                                    fvcp.DataType = DataType.Int32;
                                    fvcp.Description = "Specify the sampling loop, default is 1.";
                                    fvcp.Value = 1;
                                    fvcp.Unit = "Loop";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddToTestParameter(tstp.ID, fvcp);
                                }
                                if (!tstp.Conditions.ContainsKey("SMUStableMeasureMode"))
                                {
                                    FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                                    fvcp.FieldName = "SMUStableMeasureMode";
                                    fvcp.DataType = DataType.Boolean;
                                    fvcp.Description = "Specifies True to enable VI measurement in stable mode, else False to disable this feature. Test library default with False setting.";
                                    fvcp.Value = false;
                                    fvcp.Unit = "";
                                    fvcp.Prefix = UnitPrefix.None;
                                    itemCollection.AddToTestParameter(tstp.ID, fvcp);
                                }
                            }
                            #endregion
                        }
                    }
                }
            }

            #endregion

            #region Add New Condition in ControlItem Level
            if (_currentFlowItem is ControlItem)
            {
                if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("Load"))
                {
                    if (!_currentFlowItem.Conditions.ContainsKey("DMPinGroupUUTs"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "DMPinGroupUUTs";
                        fvcp.DataType = DataType.Int32;
                        fvcp.Description = "Specifies the pin group to be selected through bit value. It is a 3 bits argument hence its value range begin from 0 to 7. There are total 192 channels in this module where every single bit represents 64 channels.";
                        fvcp.Value = 15;
                        fvcp.Unit = "";
                        fvcp.Prefix = UnitPrefix.None;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }
                }
                if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("PostProcessing"))
                {
                    if (!_currentFlowItem.Conditions.ContainsKey("ResetDM500xResources"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "ResetDM500xResources";
                        fvcp.DataType = DataType.Boolean;
                        fvcp.Description = "Set True to enable reset DM500x modules to default state such as reset every relay; firmware of FPGA to stop any on-going operation; every PMU parameter and force every pin to Vector mode; else False to by-pass the reset operation on AM500x modules.";
                        fvcp.Value = true;
                        fvcp.Unit = "";
                        fvcp.Prefix = UnitPrefix.None;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }
                    if (!_currentFlowItem.Conditions.ContainsKey("ResetAM500xResources"))
                    {
                        FlowValidationCustomProperty fvcp = new FlowValidationCustomProperty();
                        fvcp.FieldName = "ResetAM500xResources";
                        fvcp.DataType = DataType.Boolean;
                        fvcp.Description = "Set True to enable reset AM500x modules to default state such as reset all session attributes to default value on hardware and turn off all 64 DPS channels; else False to by-pass the reset operation on DM500x modules.";
                        fvcp.Value = true;
                        fvcp.Unit = "";
                        fvcp.Prefix = UnitPrefix.None;
                        itemCollection.AddToCurrentFlowItem(fvcp);
                    }
                }
            }
            #endregion

            return itemCollection;
        }

        public List<string> ConditionsToRemove(Flow flow)
        {
            List<string> _listtoremove_ = new List<string>();
            if (flow.Conditions.ContainsKey("AssemblyResolver"))
            {
                _listtoremove_.Add("AssemblyResolver");
            }
            if (flow.Conditions.ContainsKey("XYCoordinateMap"))
            {
                _listtoremove_.Add("XYCoordinateMap");
            }
            if (flow.Conditions.ContainsKey("PinTypeCategory"))
            {
                _listtoremove_.Add("PinTypeCategory");
            }
            if (flow.Conditions.ContainsKey("RTWaferMaptFView"))
            {
                _listtoremove_.Add("RTWaferMaptFView");
            }
            if (flow.Conditions.ContainsKey("AcquireVectorSetModuleState"))
            {
                _listtoremove_.Add("AcquireVectorSetModuleState");
            }
            //20231122, LKL added to remove by default cause it's default enable in FT.dll for Revotronix customer
            if (flow.Conditions.ContainsKey("AM575xApplicationINulling"))
            {
                _listtoremove_.Add("AM575xApplicationINulling");
            }
            if (flow.Conditions.ContainsKey("AM575xApplicationINullingValidation"))
            {
                _listtoremove_.Add("AM575xApplicationINullingValidation");
            }
            if (flow.Conditions.ContainsKey("AM575xApplicationINullingLoadFactor"))
            {
                _listtoremove_.Add("AM575xApplicationINullingLoadFactor");
            }
            if (flow.Conditions.ContainsKey("DCLogUnresolvedPath"))
            {
                _listtoremove_.Add("DCLogUnresolvedPath");
            }
            if (flow.Conditions.ContainsKey("AutoSelfDiagnostic"))
            {
                _listtoremove_.Add("AutoSelfDiagnostic");
            }
            //20250815, add to remove for CP mode for OVT.CP //
            if (flow.Conditions.ContainsKey("ArmourSNCheck"))
            {
                _listtoremove_.Add("ArmourSNCheck");
            }
            if (flow.Conditions.ContainsKey("FirstSecondSitesTDR"))
            {
                _listtoremove_.Add("FirstSecondSitesTDR");
            }
            /////////////////////////////////////////////////

            return _listtoremove_;
        }

        public FlowItemValidationRemoveCollection ConditionsToRemove(FlowItemValidationRemoveCollection itemCollection)
        {
            string __condition__ = string.Empty;
            AFlowItem _currentFlowItem = itemCollection.CurrentFlowItem;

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
                                }
                            }
                        }
                    }
                }
            }


            #region OTP write control
            // 20250815, LKL, BMK, GHQ: Add New Test Item Condition
            if (_currentFlowItem.Conditions.ContainsKey("SourceWaveformMode") && _currentFlowItem.Conditions.ContainsKey("SourceEngineChannel") &&
_currentFlowItem.Conditions.ContainsKey("SourceWaveformSet") && _currentFlowItem.Conditions.ContainsKey("SourceWaveformLength"))
            {
                if (_currentFlowItem.Conditions.ContainsKey("OtpWriteEnable"))
                {
                    itemCollection.AddToCurrentFlowItem("OtpWriteEnable");
                }
            }
            ////////////////////////////////////////////////////////
            #endregion

            #region Remove existing Condition in FlowItemLevel (TestItem/ControlItem)

            #region AM500x FVMI/ FIMV Test Item Condition 
            if ( //voltage measurement //
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasVOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasVAcquireVArray") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUMeasVOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUMeasVAcquireVArray") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUDynamicMeasV") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceIMeasVAcquireArray") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceIMeasVOnDemand") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUFIMVOpenTest") ||
                    //current measurement //
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUMeasIOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUMeasIAcquireIArray") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUDynamicMeasI") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasIOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_AM500xSMUForceVMeasIAcquireArray"))
            {
                if (_currentFlowItem.Conditions.ContainsKey("ContinuousAcquire"))
                    itemCollection.AddToCurrentFlowItem("ContinuousAcquire");

                if (_currentFlowItem.Conditions.ContainsKey("SMUAcquireArrayType"))
                    itemCollection.AddToCurrentFlowItem("SMUAcquireArrayType");

                if (__sampleprofile__.Contains(OMNIVISION))
                {
                    if (_currentFlowItem.Conditions.ContainsKey("SMUTransientMode"))
                        itemCollection.AddToCurrentFlowItem("SMUTransientMode");

                    if (_currentFlowItem.Conditions.ContainsKey("SMUESR"))
                        itemCollection.AddToCurrentFlowItem("SMUESR");

                    if (_currentFlowItem.Conditions.ContainsKey("SMUCapLoad"))
                        itemCollection.AddToCurrentFlowItem("SMUCapLoad");

                    if (_currentFlowItem.Conditions.ContainsKey("SMUOutputResponseMode"))
                        itemCollection.AddToCurrentFlowItem("SMUOutputResponseMode");

                    if (_currentFlowItem.Conditions.ContainsKey("SMUIRangeDriverBuffer"))
                        itemCollection.AddToCurrentFlowItem("SMUIRangeDriverBuffer");
                }
            }
            #endregion

            #region DM500x Run Pattern Test Pattern || Acquire Fail Count
            else if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xRunPatternTestPattern") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xRunPatternTestPatternAcquireFailCount") ||
                ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xRunPatternAcquireFailCount"))
            {
                if (__sampleprofile__.Contains(OMNIVISION))
                {
                    if (_currentFlowItem.Conditions.ContainsKey("PatternFreeRun"))
                        itemCollection.AddToCurrentFlowItem("PatternFreeRun");

                    if (_currentFlowItem.Conditions.ContainsKey("PatternKeepAlive"))
                        itemCollection.AddToCurrentFlowItem("PatternKeepAlive");
                }
            }
            #endregion

            #region DM500x PPMU FIMV || FVMI
            else if (//current measurement //
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFVMIMeasLeakage") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFVMILeakage_ParallelBroadcast") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVMeasIOnDemand") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVDynamicMeasI") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVAcquireArrayMeasI") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUMeasIOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUDynamicMeasI") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUAcquireArrayMeasI") ||

                    //voltage measurement //
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceIMeasVOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceIDynamicMeasV") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceIAcquireArrayMeasV") ||
                    ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUMeasVOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUDynamicMeasV") ||
                    (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUAcquireArrayMeasV")))
            {
                if (__sampleprofile__.Contains(OMNIVISION))
                {
                    if (_currentFlowItem.Conditions.ContainsKey("QueryHardwareStatus"))
                        itemCollection.AddToCurrentFlowItem("QueryHardwareStatus");

                    if (_currentFlowItem.Conditions.ContainsKey("PMUOutputTransient"))
                        itemCollection.AddToCurrentFlowItem("PMUOutputTransient");

                    if (_currentFlowItem.Conditions.ContainsKey("PMUDriveInitialize0V"))
                        itemCollection.AddToCurrentFlowItem("PMUDriveInitialize0V");

                    if (_currentFlowItem.Conditions.ContainsKey("PMUClampCheck"))
                        itemCollection.AddToCurrentFlowItem("PMUClampCheck");

                    if (_currentFlowItem.Conditions.ContainsKey("ConfigureSenseLow"))
                        itemCollection.AddToCurrentFlowItem("ConfigureSenseLow");
                }
            }
            if (
            //current measurement //
            ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVMeasIOnDemand") ||
            ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVDynamicMeasI") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVAcquireArrayMeasI") ||
            ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUMeasIOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUDynamicMeasI") ||
            ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUAcquireArrayMeasI") ||

            //voltage measurement //
            ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceIMeasVOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceIDynamicMeasV") ||
            ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceIAcquireArrayMeasV") ||
            ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUMeasVOnDemand") || ((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUDynamicMeasV") ||
            (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUAcquireArrayMeasV")))
            {
                if (_currentFlowItem.Conditions.ContainsKey("PMUDelay"))
                    itemCollection.AddToCurrentFlowItem("PMUDelay");
            }
            #endregion

            // Remove existing Condition in TestItem Level
            if (_currentFlowItem is TestItem)
            {
                // Remove existing Condtion for TestParameter
                foreach (TestParameter tp in ((TestItem)_currentFlowItem).TestParameters)
                {
                    #region DM500x FVMI Test Parameter Condition 
                    if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUForceVMeasIOnDemand"))
                    {
                        if (tp.Conditions.ContainsKey("SMUAcquireArrayType"))
                            itemCollection.AddToTestParameter(tp.ID, "SMUAcquireArrayType");
                        if (tp.Conditions.ContainsKey("SMUStableMeasureMode"))
                            itemCollection.AddToTestParameter(tp.ID, "SMUStableMeasureMode");
                    }
                    #endregion

                    #region DM500x FVMI Leakage Test Parameter Condition 
                    else if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("seq_DM500xPMUFVMIMeasLeakage"))
                    {
                        if (tp.Conditions.ContainsKey("DPINOffAfterMeasure"))
                            itemCollection.AddToTestParameter(tp.ID, "DPINOffAfterMeasure");
                    }
                    #endregion
                }

                foreach (AFlowItem fs in ((TestItem)_currentFlowItem).FlowSteps)
                {
                    // Remove existing Condition in ControlStep
                    if (fs is ControlStep)
                    {
                        ControlStep cs = fs as ControlStep;
                        if (cs != null)
                        {
                            #region AM500x FVMI/ FIMV Control Function 
                            if ((((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFVMIControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFIMVControl") ||
                                ((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFVMIVoltageLevelCurrentLimitControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_AM500xDPSFIMVCurrentLevelVoltageLimitControl")) && __sampleprofile__.Contains(OMNIVISION))
                            {

                                if (cs.Conditions.ContainsKey("SMUSamplingTime"))
                                    itemCollection.AddtoControlStep(cs.ID, "SMUSamplingTime");

                                if (cs.Conditions.ContainsKey("SMUESR"))
                                    itemCollection.AddtoControlStep(cs.ID, "SMUESR");

                                if (cs.Conditions.ContainsKey("SMUCapLoad"))
                                    itemCollection.AddtoControlStep(cs.ID, "SMUCapLoad");

                                if (cs.Conditions.ContainsKey("SMUOutputResponseMode"))
                                    itemCollection.AddtoControlStep(cs.ID, "SMUOutputResponseMode");

                                if (cs.Conditions.ContainsKey("SMUIRangeDriverBuffer"))
                                    itemCollection.AddtoControlStep(cs.ID, "SMUIRangeDriverBuffer");
                            }
                            #endregion

                            #region DM500x Function Control Function 
                            else if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xFunctionControl") && __sampleprofile__.Contains(OMNIVISION))
                            {
                                if (cs.Conditions.ContainsKey("PEOutputTransient"))
                                    itemCollection.AddtoControlStep(cs.ID, "PEOutputTransient");

                                if (cs.Conditions.ContainsKey("ConfigureTSetPeriod"))
                                    itemCollection.AddtoControlStep(cs.ID, "ConfigureTSetPeriod");

                                if (cs.Conditions.ContainsKey("Period"))
                                    itemCollection.AddtoControlStep(cs.ID, "Period");

                                if (cs.Conditions.ContainsKey("QueryDPINLevel"))
                                    itemCollection.AddtoControlStep(cs.ID, "QueryDPINLevel");

                                if (cs.Conditions.ContainsKey("QueryPeriod"))
                                    itemCollection.AddtoControlStep(cs.ID, "QueryPeriod");
                            }
                            else if ((((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xDIODrivePinControl") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xDIODrivePinControl")) && __sampleprofile__.Contains(OMNIVISION))
                            {
                                if (cs.Conditions.ContainsKey("PEOutputTransient"))
                                    itemCollection.AddtoControlStep(cs.ID, "PEOutputTransient");

                                if (cs.Conditions.ContainsKey("DIOReadPin"))
                                    itemCollection.AddtoControlStep(cs.ID, "DIOReadPin");

                                if (cs.Conditions.ContainsKey("QueryDPINLevel"))
                                    itemCollection.AddtoControlStep(cs.ID, "QueryDPINLevel");

                                if (cs.Conditions.ContainsKey("DIOReadPort"))
                                    itemCollection.AddtoControlStep(cs.ID, "DIOReadPort");
                            }
                            #endregion

                            #region DM500x Clock Control Function  
                            else if (((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xClockGenerator_1_Control") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xClockGenerator_3_Control") ||
                                ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xClockGenerator_3_Control") || ((ManagedLoader)cs.Loader).MethodName.Contains("seq_DM500xClockGenerator_4_Control"))
                            {
                                if (__sampleprofile__.Contains(OMNIVISION))
                                {
                                    if (cs.Conditions.ContainsKey("QueryDPINLevel"))
                                        itemCollection.AddtoControlStep(cs.ID, "QueryDPINLevel");
                                }
                            }
                            #endregion
                        }
                    }

                    // Remove existing Condition in TestStep
                    if (fs is TestStep)
                    {
                        // Add condition to TestStep
                        TestStep ts = fs as TestStep;
                        if (ts != null)
                        {
                            #region SMU measurement current in Summation 
                            if ((((ManagedLoader)ts.Loader).MethodName.Contains("seq_AM500xSMUMeasIOnDemandSUM") || ((ManagedLoader)ts.Loader).MethodName.Contains("seq_AM500xSMUMeasIAcquireIArraySUM")) && __sampleprofile__.Contains(OMNIVISION))
                            {
                                //20230822, LKL need to loop through all conditions to checking, it's different with Add as it's based on contains key
                                if (ts.Conditions.ContainsKey("SMUTransientMode"))
                                    itemCollection.AddToTestStep(ts.ID, "SMUTransientMode");

                                if (ts.Conditions.ContainsKey("SMUESR"))
                                    itemCollection.AddToTestStep(ts.ID, "SMUESR");

                                if (ts.Conditions.ContainsKey("SMUCapLoad"))
                                    itemCollection.AddToTestStep(ts.ID, "SMUCapLoad");

                                if (ts.Conditions.ContainsKey("SMUOutputResponseMode"))
                                    itemCollection.AddToTestStep(ts.ID, "SMUOutputResponseMode");

                                if (ts.Conditions.ContainsKey("ContinuousAcquire"))
                                    itemCollection.AddToTestStep(ts.ID, "ContinuousAcquire");

                                if (ts.Conditions.ContainsKey("SMUAcquireArrayType"))
                                    itemCollection.AddToTestStep(ts.ID, "SMUAcquireArrayType");

                                // Remove existing condition to TestStep-TestParameter
                                TestParameter tstp = ts.TestParameter;
                                if (tstp.Conditions.ContainsKey("SMUSamplingTime"))
                                    itemCollection.AddToTestParameter(tstp.ID, "SMUSamplingTime");

                                //20230822, LKL added to remove 
                                if (tstp.Conditions.ContainsKey("RTDataScope"))
                                    itemCollection.AddToTestParameter(tstp.ID, "RTDataScope");
                            }
                            #endregion
                        }
                    }
                }
            }
            #endregion

            #region Remove existing Condition in ControlItem Level
            if (_currentFlowItem is ControlItem)
            {
                if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("Load"))
                {
                    if (_currentFlowItem.Conditions.ContainsKey("AutoPat2Pbin"))
                        itemCollection.AddToCurrentFlowItem("AutoPat2Pbin");

                    if (_currentFlowItem.Conditions.ContainsKey("ContOSPatGenerator"))
                        itemCollection.AddToCurrentFlowItem("ContOSPatGenerator");

                    if (_currentFlowItem.Conditions.ContainsKey("SingleSitePat2MultiSitePat"))
                        itemCollection.AddToCurrentFlowItem("SingleSitePat2MultiSitePat");

                    if (_currentFlowItem.Conditions.ContainsKey("TCPProtocol"))
                        itemCollection.AddToCurrentFlowItem("TCPProtocol");

                    if (__sampleprofile__ != OMNIVISION)
                    {
                        if (_currentFlowItem.Conditions.ContainsKey("WaveSetDebugger"))
                            itemCollection.AddToCurrentFlowItem("WaveSetDebugger");

                        if (_currentFlowItem.Conditions.ContainsKey("TSetEdgeDebugger"))
                            itemCollection.AddToCurrentFlowItem("TSetEdgeDebugger");
                    }
                }
                if (((ManagedLoader)_currentFlowItem.Loader).MethodName.Contains("PostProcessing"))
                {
                    if (_currentFlowItem.Conditions.ContainsKey("ArmourIdleMode") && !__sampleprofile__.Contains(OMNIVISION))
                        itemCollection.AddToCurrentFlowItem("ArmourIdleMode");
                }
            }
            #endregion

            return itemCollection;
        }
    }
}


//[20230417]    [LKL]   [Added IFlowConditions interface class to cater add or remove the conditions]
