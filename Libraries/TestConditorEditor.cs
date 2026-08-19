using System;
using Aemulus.Tech.Flow;
using System.Collections.Generic;
using Aemulus.Tech.Flow.FlowValidator;
using Aemulus.Hardware;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace Aemulus.AMB7600.TestConditionValidator
{

    public enum MathLibrary
    {
        AbsDiff = 0,
        AbsMax = 1,
        AbsMin = 2,
        Add = 3,
        Diff = 4,
        Multiply = 5,
        Divide = 6,
        Max = 7,
        Min = 8,
        Pow = 9,
        Equal = 10,
        Sqrt = 11,
    };

    #region "Test Condiiton"

    public class GCTestMode : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("TestMode"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public GCTestMode() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "GCTestMode"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> modelibrary = new Dictionary<string, string>();
            return modelibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int mode = 0; mode <= 2; mode++)
            {
                //0 = safe mode 
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                //... Zi Feng modify here ..
                if (mode == 0) _library.Add("Mode 0: Safe Mode", _cond);
                //1 = manual mode 
                else if (mode == 1) _library.Add("Mode 1: Manual Mode (Compensation based on Cap Load (F))", _cond);
                //2 = auto mode 
                else if (mode == 2) _library.Add("Mode 2: Auto Mode (Compensation based on Cap Load (F) and ESR (ohm))", _cond);
            }
            return _library;
        }
    }

    public class SMUOutputResponseMode : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("SMUOutputResponseMode"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public SMUOutputResponseMode() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "SMUOutputResponseMode"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            //Specifies the DPS output compensation mode: 0 = safe mode; 1 = manual mode, compensation based on cap_load_F; 2 = auto mode, compensation based on cap_load_F and esr_ohm. Default set as Safe mode.
            Dictionary<string, string> caploadmodelibrary = new Dictionary<string, string>();
            return caploadmodelibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            //Specifies the DPS output compensation mode: 0 = safe mode; 1 = manual mode, compensation based on cap_load_F; 2 = auto mode, compensation based on cap_load_F and esr_ohm. Default set as Safe mode.
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int mode = 0; mode <= 2; mode++)
            {
                //0 = safe mode 
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "Specifies the DPS output compensation mode: 0 = safe mode; 1 = manual mode, compensation based on cap_load_F; 2 = auto mode, compensation based on cap_load_F and esr_ohm. Default set as Safe mode.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (mode == 0) _library.Add("Mode 0: Safe Mode", _cond);
                //1 = manual mode 
                else if (mode == 1) _library.Add("Mode 1: Manual Mode (Compensation based on Cap Load (F))", _cond);
                //2 = auto mode 
                else if (mode == 2) _library.Add("Mode 2: Auto Mode (Compensation based on Cap Load (F) and ESR (ohm))", _cond);
            }
            return _library;
        }
    }

    public class FailMode : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("FailMode"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public FailMode() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "FailMode"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            //Specifies the vector fail mode where 0 (Proceed to next pattern lines when compare failure is encountered), 1 (Stop when compare failure is encountered).
            Dictionary<string, string> _library = new Dictionary<string, string>();
            return _library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            //Specifies the vector fail mode where 0 (Proceed to next pattern lines when compare failure is encountered), 1 (Stop when compare failure is encountered).
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int mode = 0; mode < 1; mode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "Specifies the vector fail mode where 0 (Proceed to next pattern lines when compare failure is encountered), 1 (Stop when compare failure is encountered).";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                //0 = proceed
                if (mode == 0) _library.Add("Mode 0: Proceed", _cond);
                //1 = stop
                else if(mode == 1) _library.Add("Mode 1: Stop", _cond);
            }
            return _library;
        }
    }
    public class SMUAcquireArrayType : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("SMUAcquireArrayType"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public SMUAcquireArrayType() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "SMUAcquireArrayType"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            //0 - Averaging, 1 - Minimum, 2 - Maximum, 3 - Medium
            Dictionary<string, string> _library = new Dictionary<string, string>();
            return _library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            //Averaging = 0, Median Min Average = 1, Maximum = 2, Median Max Average = 3, Medium = 4, Minimum = 5, Root Mean Square = 6
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int acquiremode = 0; acquiremode <= 6; acquiremode++)
            {
                //0 = Averaging
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = acquiremode.ToString();
                _cond.Description = "0 = Averaging, 1 = Median Min Average, 2 = Maximum , 3 = Median Max Average, 4 = Medium, 5 = Minimum, 6 = Root Mean Square";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;

                if (acquiremode == 0) _library.Add("Acquisition Type 0: Averaging", _cond);
                //1 = Median Min Average
                else if (acquiremode == 1) _library.Add("Acquisition Type 1: Median Min Average", _cond);
                //2 = Maximum
                else if (acquiremode == 2) _library.Add("Acquisition Type 2: Maximum", _cond);
                //3 = Median Max Average
                else if (acquiremode == 3) _library.Add("Acquisition Type 3: Median Max Average", _cond);
                //4 = Minimum
                else if (acquiremode == 4) _library.Add("Acquisition Type 4: Medium", _cond);
                //5 = Minimum
                else if (acquiremode == 5) _library.Add("Acquisition Type 5: Minimum", _cond);
                //6 = Root Mean Square
                else if (acquiremode == 6) _library.Add("Acquisition Type 6: Root Mean Square", _cond);
            }
            return _library;
        }
    }

    public class TriggerOption : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("TriggerOption"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public TriggerOption() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "TriggerOption"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            //Specifies triggering point of physical trigger. 0 = trigger when rising edge; 1: trigger when falling edge; 2: trigger when level is low; 3: trigger when level is high. Default set as 0.
            Dictionary<string, string> caploadmodelibrary = new Dictionary<string, string>();
            return caploadmodelibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            //Specifies triggering point of physical trigger. 0 = trigger when rising edge; 1: trigger when falling edge; 2: trigger when level is low; 3: trigger when level is high. Default set as 0.
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            //0 = trigger when rising edge
            for (int triggeroption = 0; triggeroption <= 3; triggeroption++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = triggeroption.ToString();
                _cond.Description = "Specifies triggering point of physical trigger. 0 = trigger when rising edge; 1: trigger when falling edge; 2: trigger when level is low; 3: trigger when level is high. Default set as 0.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;

                if (triggeroption == 0) _library.Add("Mode 0: Trigger when rising edge", _cond);
                //1 = trigger when falling edge
                else if (triggeroption == 1) _library.Add("Mode 1: Trigger when falling edge", _cond);
                //2 = trigger when level is low
                else if (triggeroption == 2) _library.Add("Mode 2: Trigger when level is low", _cond);
                //3 = trigger when level is high
                else if (triggeroption == 3) _library.Add("Mode 3: Trigger when level is high", _cond);
            }
            return _library;
        }
    }
    public class SMUTransientMode : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("SMUTransientMode"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public SMUTransientMode() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "SMUTransientMode"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            //[AM571x] Mode 0 - 7 [Slowest to Fatest]. [AM575x] 0: 1 V/us (slowest); 1: 0.875 V/us; 2: 0.75 V/us; 3: 0.62 V/us; 4: 0.5 V/us; 5: 0.43 V/us; 6: 0.35 V/us; 7: 0.3125 V/us (fastest).
            Dictionary<string, string> transientmodelibrary = new Dictionary<string, string>();
            return transientmodelibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            //[AM571x] Mode 0 - 7 [Slowest to Fatest]. [AM575x] 0: 1 V/us (slowest); 1: 0.875 V/us; 2: 0.75 V/us; 3: 0.62 V/us; 4: 0.5 V/us; 5: 0.43 V/us; 6: 0.35 V/us; 7: 0.3125 V/us (fastest).
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

            for (int mode = 0; mode <= 7; mode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "[AM571x] Mode 0 - 7 [Slowest to Fatest]. [AM575x] 0: 1 V/us (slowest); 1: 0.875 V/us; 2: 0.75 V/us; 3: 0.62 V/us; 4: 0.5 V/us; 5: 0.43 V/us; 6: 0.35 V/us; 7: 0.3125 V/us (fastest).";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;

                if (mode == 0) _library.Add("AM575x Transient Mode 0: 1 V/us (Slowest)", _cond);
                else if (mode == 1) _library.Add("AM575x Transient Mode 1: 0.875 V/us", _cond);
                else if (mode == 2) _library.Add("AM575x Transient Mode 2: 0.75 V/us", _cond);
                else if (mode == 3) _library.Add("AM575x Transient Mode 3: 0.62 V/us", _cond);
                else if (mode == 4) _library.Add("AM575x Transient Mode 4: 0.5 V/us", _cond);
                else if (mode == 5) _library.Add("AM575x Transient Mode 5: 0.43 V/us", _cond);
                else if (mode == 6) _library.Add("AM575x Transient Mode 6: 0.35 V/us", _cond);
                else if (mode == 7) _library.Add("AM575x Transient Mode 7: 0.3125 V/us (Fastest)", _cond);
            }
            return _library;
        }
    }

    public class SMUSense : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("SMUSense"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public SMUSense() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "SMUSense"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            //Specifies the SMU Sensing mode betwwen Mode0 - Mode1.Mode0: Local sense; Mode1: Remote Sense(Default)
            Dictionary<string, string> sensemodelibrary = new Dictionary<string, string>();
            return sensemodelibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            //Specifies the SMU Sensing mode betwwen Mode0 - Mode1.Mode0: Local sense; Mode1: Remote Sense(Default)
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

            for (int sensemode = 0; sensemode <= 1; sensemode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = sensemode.ToString();
                _cond.Description = "Specifies the SMU Sensing mode betwwen Mode0 - Mode1.Mode0: Local sense; Mode1: Remote Sense(Default)";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (sensemode == 0) _library.Add("Mode 0: Local Sense (2-wires)", _cond);
                else if (sensemode == 1) _library.Add("Mode 1: Remote Sense (4-wires)", _cond);
            }
            return _library;
        }
    }

    //public class PinAlias : IValidationCustomField
    //{
    //    private Guid _guid;
    //    private bool _enabled = true;

    //    public void OnRowInitialize(string name)
    //    {
    //        if (name.Equals("PinAlias"))
    //        {
    //            _enabled = true;
    //        }
    //        else
    //        {
    //            _enabled = false;
    //        }
    //    }

    //    public PinAlias() { _guid = Guid.NewGuid(); }

    //    public ValidationDataType DataType { get { return ValidationDataType.Value; } }

    //    public bool Enabled { get { return _enabled; } set { _enabled = true; } }

    //    public Guid GUID { get { return _guid; } }

    //    public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

    //    public string Name { get { return "PinAlias"; } }

    //    public bool UseNameAutoFill { get { return true; } }

    //    public Dictionary<string, string> GetValues(string FlowName)
    //    {
    //        Dictionary<string, string> pinmaplibrary = new Dictionary<string, string>();
    //        return pinmaplibrary;
    //    }

    //    public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
    //    {
    //        Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
    //        List<string> amapPinMaps = new List<string>();
    //        List<string> pinMapsGroup = new List<string>();
    //        string amapfiledirectory = string.Empty;
    //        if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName)))
    //        {
    //            amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName);
    //        }
    //        else if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", flowName, flowName)))
    //        {
    //            amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", flowName, flowName);
    //        }
    //        if (amapfiledirectory != null || amapfiledirectory != string.Empty)
    //        {
    //            ResourceManager RsrcManagerSPG = new ResourceManager(amapfiledirectory);
    //            ResourceManager RsrcManager = new ResourceManager(amapfiledirectory, 0, 0);

    //            //Filter the pin group alias from the pin maps 
    //            if (RsrcManagerSPG.PinGroups != null)
    //            {
    //                for (int iPinGroup = 0; iPinGroup < RsrcManagerSPG.PinGroups.Count; iPinGroup++)
    //                {
    //                    pinMapsGroup.Add(RsrcManagerSPG.PinGroups[iPinGroup].Name);
    //                }
    //            }
    //            //Get all the pin alias in the DC amap file 
    //            foreach (string Rsrc in RsrcManager.MapNames)
    //            {
    //                Resource HardwareRsrc = RsrcManager.ResolveResource(Rsrc)[0];
    //                //Filter the module alias 
    //                if (((HardwareRsrc.Hierarchy[0].StartsWith("DM58") == true && methodname.Contains("seq_DM500x")) || 
    //                    (HardwareRsrc.Hierarchy[0].StartsWith("AM57") == true) && methodname.Contains("seq_AM500x")) && HardwareRsrc.Hierarchy.Length != 1)
    //                {
    //                    if (!pinMapsGroup.Contains(Rsrc.ToString()))
    //                    {
    //                        if (!amapPinMaps.Contains(Rsrc.ToString()))
    //                        {
    //                            amapPinMaps.Add(Rsrc.ToString());
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //        foreach (string pinmap in amapPinMaps)
    //        {
    //            FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
    //            _cond.Unit = "";
    //            _cond.Prefix = UnitPrefix.None;
    //            _cond.Value = pinmap;
    //            _cond.Description = "Specifies the device pin alias/name.";
    //            _cond.DataType = Aemulus.Tech.Flow.DataType.String;
    //            _library.Add(pinmap, _cond);
    //        }
    //        return _library;
    //    }
    //}

    public class TMUStartPinAlias : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("TMUStartPinAlias"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public TMUStartPinAlias() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "TMUStartPinAlias"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> pinmaplibrary = new Dictionary<string, string>();
            return pinmaplibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            List<string> amapPinMaps = new List<string>();
            List<string> pinMapsGroup = new List<string>();
            string amapfiledirectory = string.Empty;
            if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName)))
            {
                amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName);
            }
            else if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", flowName, flowName)))
            {
                amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", flowName, flowName);
            }
            if (amapfiledirectory != null || amapfiledirectory != string.Empty)
            {
                ResourceManager RsrcManagerSPG = new ResourceManager(amapfiledirectory);
                ResourceManager RsrcManager = new ResourceManager(amapfiledirectory, 0, 0);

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
                    if ((HardwareRsrc.Hierarchy[0].StartsWith("DM58") == true) && methodname.Contains("seq_DM500x") && HardwareRsrc.Hierarchy.Length != 1)
                    {
                        if (!pinMapsGroup.Contains(Rsrc.ToString()))
                        {
                            if (!amapPinMaps.Contains(Rsrc.ToString()))
                            {
                                amapPinMaps.Add(Rsrc.ToString());
                            }
                        }
                    }
                }
            }
            foreach (string pinmap in amapPinMaps)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = pinmap;
                _cond.Description = "Specifies the device pin alias/name.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.String;
                _library.Add(pinmap, _cond);
            }
            return _library;
        }
    }


    public class TMUStopPinAlias : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("TMUStopPinAlias"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public TMUStopPinAlias() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "TMUStopPinAlias"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> pinmaplibrary = new Dictionary<string, string>();
            return pinmaplibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            List<string> amapPinMaps = new List<string>();
            List<string> pinMapsGroup = new List<string>();
            string amapfiledirectory = string.Empty;
            if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName)))
            {
                amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName);
            }
            else if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", flowName, flowName)))
            {
                amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", flowName, flowName);
            }
            if (amapfiledirectory != null || amapfiledirectory != string.Empty)
            {
                ResourceManager RsrcManagerSPG = new ResourceManager(amapfiledirectory);
                ResourceManager RsrcManager = new ResourceManager(amapfiledirectory, 0, 0);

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
                    if ((HardwareRsrc.Hierarchy[0].StartsWith("DM58") == true) && methodname.Contains("seq_DM500x") && HardwareRsrc.Hierarchy.Length != 1)
                    {
                        if (!pinMapsGroup.Contains(Rsrc.ToString()))
                        {
                            if (!amapPinMaps.Contains(Rsrc.ToString()))
                            {
                                amapPinMaps.Add(Rsrc.ToString());
                            }
                        }
                    }
                }
            }
            foreach (string pinmap in amapPinMaps)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = pinmap;
                _cond.Description = "Specifies the device pin alias/name.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.String;
                _library.Add(pinmap, _cond);
            }
            return _library;
        }
    }

    public class VectorSetName : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("VectorSetName"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public VectorSetName() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "VectorSetName"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> vectorfilelibrary = new Dictionary<string, string>();
            return vectorfilelibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            DirectoryInfo pbinDirectoryInfo = new DirectoryInfo(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\Vector\\", flowName));
            FileInfo[] files = pbinDirectoryInfo.GetFiles("*.pbin");

            foreach (FileInfo vectorfile in files)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = ".pbin";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = Path.GetFileNameWithoutExtension(vectorfile.FullName);
                _cond.Description = "Specifies the vector set name set during vector load/ DPINVecLoad.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.String;
                _library.Add(Path.GetFileName(vectorfile.FullName), _cond);
            }
            return _library;
        }
    }

    public class PELevelSet : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("PELevelSet"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public PELevelSet() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "PELevelSet"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> plevellibrary = new Dictionary<string, string>();
            return plevellibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            DirectoryInfo plevelDirectoryInfo = new DirectoryInfo(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\PLevel\\", flowName));
            FileInfo[] files = plevelDirectoryInfo.GetFiles("*.plevel");

            foreach (FileInfo plevelfile in files)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = ".plevel";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = Path.GetFileNameWithoutExtension(plevelfile.FullName);
                _cond.Description = "Specifies the PE level setting identifier.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.String;
                _library.Add(Path.GetFileName(plevelfile.FullName), _cond);
            }
            return _library;
        }
    }

    public class PTimingFileName : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("PTimingFileName"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public PTimingFileName() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "PTimingFileName"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            DirectoryInfo ptimingDirectoryInfo = new DirectoryInfo(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\Vector\\", flowName));
            FileInfo[] files = ptimingDirectoryInfo.GetFiles("*.ptiming");

            foreach (FileInfo ptimingfile in files)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = ".ptiming";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = Path.GetFileNameWithoutExtension(ptimingfile.FullName);
                _cond.Description = "Specifies the PTiming filename to be use to configure period and edges timing.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.String;
                _library.Add(Path.GetFileName(ptimingfile.FullName), _cond);
            }
            return _library;
        }
    }

    public class TimingSetNumber : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("TimingSetNumber"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public TimingSetNumber() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "TimingSetNumber"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            DirectoryInfo ptimingDirectoryInfo = new DirectoryInfo(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\Vector\\", flowName));
            FileInfo[] files = ptimingDirectoryInfo.GetFiles("*.ptiming");

            foreach (FileInfo ptimingfile in files)
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(ptimingfile.FullName);
                XmlNodeList tsetNodes = xmlDoc.SelectNodes("/twtiming/Timingsets/Timingset");
                foreach (XmlNode tsetNode in tsetNodes)
                {
                    FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                    _cond.Unit = "TS";
                    _cond.Prefix = UnitPrefix.None;
                    _cond.Value = tsetNode.Attributes["Number"].Value;
                    _cond.Description = "Specifies the timing set number to be used that corresponding to that in PTiming level file (.ptiming).";
                    _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                    _library.Add(Path.GetFileName(ptimingfile.FullName) + " : Name=\"" + tsetNode.Attributes["Name"].Value + "\" Number=\"" + tsetNode.Attributes["Number"].Value + "\" Period=\"" + tsetNode.Attributes["Period"].Value + "\"", _cond);
                }
            }
            return _library;
        }
    }

    public class SignalGroupAlias : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("SignalGroupAlias"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public SignalGroupAlias() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "SignalGroupAlias"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> pingrouplibrary = new Dictionary<string, string>();
            return pingrouplibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            List<string> pinMapsGroup = new List<string>();
            if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName)))
            {
                ResourceManager RsrcManagerSPGAMAP = new ResourceManager(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName));

                //Filter the pin group alias from the pin maps 
                if (RsrcManagerSPGAMAP.PinGroups != null)
                {
                    for (int iPinGroup = 0; iPinGroup < RsrcManagerSPGAMAP.PinGroups.Count; iPinGroup++)
                    {
                        pinMapsGroup.Add(RsrcManagerSPGAMAP.PinGroups[iPinGroup].Name);
                        FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                        _cond.Unit = "";
                        _cond.Prefix = UnitPrefix.None;
                        _cond.Value = RsrcManagerSPGAMAP.PinGroups[iPinGroup].Name;
                        _cond.Description = "Specifies the signal pin group name used to cast the pin members grouped in AMAP resource mapping file.";
                        _cond.DataType = Aemulus.Tech.Flow.DataType.String;
                        _library.Add(RsrcManagerSPGAMAP.PinGroups[iPinGroup].Name, _cond);
                    }
                }
            }
            if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", flowName, flowName)))
            {
                ResourceManager RsrcManagerSPG = new ResourceManager(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + flowName + "\\" + flowName + ".amap");
                if (RsrcManagerSPG.PinGroups != null)
                {
                    for (int iPinGroup = 0; iPinGroup < RsrcManagerSPG.PinGroups.Count; iPinGroup++)
                    {
                        if (!pinMapsGroup.Contains(RsrcManagerSPG.PinGroups[iPinGroup].Name))
                        {
                            FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                            _cond.Unit = "";
                            _cond.Prefix = UnitPrefix.None;
                            _cond.Value = RsrcManagerSPG.PinGroups[iPinGroup].Name;
                            _cond.Description = "Specifies the signal pin group name used to cast the pin members grouped in AMAP resource mapping file.";
                            _cond.DataType = Aemulus.Tech.Flow.DataType.String;
                            _library.Add(RsrcManagerSPG.PinGroups[iPinGroup].Name, _cond);
                        }
                    }
                }
            }
            return _library;
        }
    }

    public class HRAMStrMode : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("HRAMStrMode"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public HRAMStrMode() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "HRAMStrMode"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> int10library = new Dictionary<string, string>();
            return int10library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for(int hrammode = 0; hrammode <= 1; hrammode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = hrammode.ToString();
                _cond.Description = "Specifies the HRAM store mode when HRAM is full, 0: Stores the last 4096 data. 1: Stores the first 4096 data. Default set as 0.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if(hrammode == 0) _library.Add("Mode 0: Overwrite when HRAM Full", _cond);
                else if (hrammode == 1) _library.Add("Mode 1: Halt when HRAM Full", _cond);
            }
            return _library;
        }
    }

    public class HRAMStrOption : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("HRAMStrOption"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public HRAMStrOption() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "HRAMStrOption"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> HRAMStrOptionlibrary = new Dictionary<string, string>();
            return HRAMStrOptionlibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            //Specifies the HRAM store option; 0: Str Opcode; 1: Every pattern line; 2: Pattern line with comparison failure; 3: Pattern lines from vector line vector count or vector line and beyond. 4: Pattern lines from vector count vector count or vector line and beyond.
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int hrammode = 0; hrammode <= 4; hrammode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = hrammode.ToString();
                _cond.Description = "Specifies the HRAM store option, 0: Str Opcode; 1: Every pattern line; 2: Pattern line with comparison failure; 3: Pattern lines from vector line vector count or vector line and beyond. 4: Pattern lines from vector count vector count or vector line and beyond.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (hrammode == 0) _library.Add("Mode 0: Vector with Opcode \"str\" Only", _cond);
                else if (hrammode == 1) _library.Add("Mode 1: Every Pattern Vector", _cond);
                else if (hrammode == 2) _library.Add("Mode 2: Failed Vector Only", _cond);
                else if (hrammode == 3) _library.Add("Mode 3: Start with Pattern Vector", _cond);
                else if (hrammode == 4) _library.Add("Mode 4: Start with Pattern Cycle", _cond);
            }
            return _library;
        }
    }

    public class PEOutputTransient : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("PEOutputTransient"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public PEOutputTransient() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "PEOutputTransient"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            //Specifies the PE output transient to configures the PE slew rate. Range from 0(slowest) ~ option ~ 4(fastest). Default set as 4 (Fastest).
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int transient = 0; transient <= 4; transient++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = transient.ToString();
                _cond.Description = "Specifies the PMU output transient in range of 0 to 4 wheere 0(slowest) ~= option ~= 4(fastest).";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if(transient == 0) _library.Add("Mode " + transient.ToString() + " (Slowest)", _cond);
                else if (transient == 4) _library.Add("Mode " + transient.ToString() + " (Fastest)", _cond);
                else _library.Add("Mode " + transient.ToString(), _cond);
            }
            return _library;
        }
    }

    public class TMUStartCompareSelect : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("TMUStartCompareSelect"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public TMUStartCompareSelect() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "TMUStartCompareSelect"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        //Specifies the compare signal selection as the START signal. 0: COMPARE_LOW signal of the selected pin will be used as the START signal.  1:  COMPARE_HIGH signal of the selected pin will be used as the START signal.
        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int select = 0; select <= 1; select++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = select.ToString();
                _cond.Description = "Specifies the compare signal selection as the START signal. 0: COMPARE_LOW signal of the selected pin will be used as the START signal.  1:  COMPARE_HIGH signal of the selected pin will be used as the START signal.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (select == 0) _library.Add("Compare Low as START Signal", _cond);
                else if (select == 1) _library.Add("Compare High as START Signal", _cond);
            }
            return _library;
        }
    }

    public class TMUStartSlope : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("TMUStartSlope"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public TMUStartSlope() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "TMUStartSlope"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        //Specifies the slope for START signal; 0: Positive edge.  1: Negative edge.
        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

            for (int select = 0; select <= 1; select++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = select.ToString();
                _cond.Description = "Specifies the slope for START signal, 0: Positive edge.  1: Negative edge.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (select == 0) _library.Add("Postive Edge as START Compare Slope", _cond);
                else if (select == 1) _library.Add("Negative Edge as START Compare Slope", _cond);
            }
            return _library;
        }
    }

    public class TMUStopCompareSelect : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("TMUStopCompareSelect"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public TMUStopCompareSelect() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "TMUStopCompareSelect"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        //Specifies the compare signal selection as the STOP signal. 0: COMPARE_LOW signal of the selected pin will be used as the STOP signal.  1:  COMPARE_HIGH signal of the selected pin will be used as the STOP signal.
        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int select = 0; select <= 1; select++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = select.ToString();
                _cond.Description = "Specifies the compare signal selection as the STOP signal. 0: COMPARE_LOW signal of the selected pin will be used as the STOP signal.  1:  COMPARE_HIGH signal of the selected pin will be used as the STOP signal.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (select == 0) _library.Add("Compare Low as STOP Signal", _cond);
                else if (select == 1) _library.Add("Compare High as STOP Signal", _cond);
            }
            return _library;
        }
    }

    public class TMUStopSlope : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("TMUStopSlope"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public TMUStopSlope() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "TMUStopSlope"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        //Specifies the slope for STOP signal, 0: Positive edge.  1: Negative edge.
        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

            for (int select = 0; select <= 1; select++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = select.ToString();
                _cond.Description = "Specifies the slope for STOP signal, 0: Positive edge.  1: Negative edge.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (select == 0) _library.Add("Postive Edge as STOP Compare Slope", _cond);
                else if (select == 1) _library.Add("Negative Edge as STOP Compare Slope", _cond);
            }
            return _library;
        }
    }

    public class CaptureWaveformSet : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("CaptureWaveformSet"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public CaptureWaveformSet() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "CaptureWaveformSet"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int capsetnum = 0; capsetnum <= 8191; capsetnum++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "WFSet";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = capsetnum.ToString();
                _cond.Description = "Specify the capture waveform set that have to execute with opcode selcap together in the vector file that its operand to transfer the content from the Capture Waveform Buffer into Capture Waveform Memory Space.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                _library.Add("Capture Waveform Set " + capsetnum.ToString(), _cond);
            }
            return _library;
        }
    }

    public class CaptureEngineChannel : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("CaptureEngineChannel"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public CaptureEngineChannel() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "CaptureEngineChannel"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> pinmaplibrary = new Dictionary<string, string>();
            return pinmaplibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            List<string> amapPinMaps = new List<string>();
            List<string> pinMapsGroup = new List<string>();
            string amapfiledirectory = string.Empty;
            if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName)))
            {
                amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName);
            }
            else if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", flowName, flowName)))
            {
                amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", flowName, flowName);
            }
            if (amapfiledirectory != null || amapfiledirectory != string.Empty)
            {
                ResourceManager RsrcManagerSPG = new ResourceManager(amapfiledirectory);
                ResourceManager RsrcManager = new ResourceManager(amapfiledirectory, 0, 0);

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
                    if ((HardwareRsrc.Hierarchy[0].StartsWith("DM58") == true && methodname.Contains("seq_DM500x")) && HardwareRsrc.Hierarchy.Length != 1)
                    {
                        if (!pinMapsGroup.Contains(Rsrc.ToString()))
                        {
                            if (!amapPinMaps.Contains(Rsrc.ToString()))
                            {
                                amapPinMaps.Add(Rsrc.ToString());
                            }
                        }
                    }
                }
            }
            foreach (string pinmap in amapPinMaps)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = pinmap;
                _cond.Description = "Specifies the capture channel alias assign in a vector file to support single pattern burst per daughter card (DC).";
                _cond.DataType = Aemulus.Tech.Flow.DataType.String;
                _library.Add(pinmap, _cond);
            }
            return _library;
        }
    }

    public class CaptureWaveformMode : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("CaptureWaveformMode"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public CaptureWaveformMode() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "CaptureWaveformMode"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int capmode = 0; capmode <= 7; capmode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = capmode.ToString();
                _cond.Description = "Specifies the memory depths options for Capture Waveform Memory Buffer: 4K[0]; 8K [1]; 12K[2]; 16K[3]; 32K[4]; 64K[5]; 128K[6]; 256K[7]; 512K[8]";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                _library.Add("Mode " + capmode.ToString() + ": " + Math.Pow(2, (capmode + 2)).ToString() + "K Capture Waveform Memory Buffer", _cond);
            }
            return _library;
        }
    }

    public class SourceEngineChannel : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("SourceEngineChannel"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public SourceEngineChannel() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "SourceEngineChannel"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> pinmaplibrary = new Dictionary<string, string>();
            return pinmaplibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            List<string> amapPinMaps = new List<string>();
            List<string> pinMapsGroup = new List<string>();
            string amapfiledirectory = string.Empty;
            if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName)))
            {
                amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName);
            }
            else if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", flowName, flowName)))
            {
                amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", flowName, flowName);
            }
            if (amapfiledirectory != null || amapfiledirectory != string.Empty)
            {
                ResourceManager RsrcManagerSPG = new ResourceManager(amapfiledirectory);
                ResourceManager RsrcManager = new ResourceManager(amapfiledirectory, 0, 0);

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
                    if ((HardwareRsrc.Hierarchy[0].StartsWith("DM58") == true && methodname.Contains("seq_DM500x")) && HardwareRsrc.Hierarchy.Length != 1)
                    {
                        if (!pinMapsGroup.Contains(Rsrc.ToString()))
                        {
                            if (!amapPinMaps.Contains(Rsrc.ToString()))
                            {
                                amapPinMaps.Add(Rsrc.ToString());
                            }
                        }
                    }
                }
            }
            foreach (string pinmap in amapPinMaps)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = pinmap;
                _cond.Description = "Specifies the source engine channel alias assign in a pattern file.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.String;
                _library.Add(pinmap, _cond);
            }
            return _library;
        }
    }

    public class SourceWaveformMode : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("SourceWaveformMode"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public SourceWaveformMode() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "SourceWaveformMode"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int capmode = 0; capmode <= 7; capmode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = capmode.ToString();
                _cond.Description = "Specifies the memory depths options for Source Waveform Memory Buffer: 4K[0]; 8K [1]; 12K[2]; 16K[3]; 32K[4]; 64K[5]; 128K[6]; 256K[7]; 512K[8]";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                _library.Add("Mode " + capmode.ToString() + ": " + Math.Pow(2, (capmode + 2)).ToString() + "K Source Waveform Memory Buffer", _cond);
            }
            return _library;
        }
    }

    public class SourceWaveformSet : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("SourceWaveformSet"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public SourceWaveformSet() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "SourceWaveformSet"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int sourcesetnum = 0; sourcesetnum <= 8191; sourcesetnum++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "SWSET";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = sourcesetnum.ToString();
                _cond.Description = "Specifies the Source Waveform Set to be loaded into the Source Waveform FIFO with opcode selsou SOURCE_WAVEx. 0 ~= waveform_set ~= 8191. Support single source waveform index per control flow item only.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                _library.Add("Source Waveform Set " + sourcesetnum.ToString(), _cond);
            }
            return _library;
        }
    }

    public class ForceResultBySite : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            _enabled = true;
        }

        public ForceResultBySite() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Name; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "ForceResultBySite"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            int totaluutoffset = 32;
            if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.trcp", flowName, flowName)))
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.trcp", flowName, flowName));
                XmlNodeList uutoffsets = xmlDoc.SelectNodes("/trcp/recipe/sitecollection/site/uutoffsets/offset");
                totaluutoffset = uutoffsets.Count;
            }
            for (int testsite = 0; testsite < totaluutoffset; testsite++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = "0";
                _cond.Description = "Specifies the offline force result by site rule, 0 = Fail, 1 = Pass";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                _library.Add("ForceResultBySite" + testsite.ToString(), _cond);
            }
            return _library;
        }
    }

    public class PinMaps : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            _enabled = true;
        }

        public PinMaps() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Name; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "PinMaps"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> pinmaplibrary = new Dictionary<string, string>();
            return pinmaplibrary;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            List<string> amapPinMaps = new List<string>();
            List<string> pinMapsGroup = new List<string>();
            string amapfiledirectory = string.Empty;
            if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName)))
            {
                amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\AMAP\\{1}_DpeDps_DC.amap", flowName, flowName);
            }
            else if (File.Exists(@"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", flowName, flowName)))
            {
                amapfiledirectory = @"C:\Aemulus\techFlow3\Projects\TestRecipes\SampleProfile\" + string.Format("{0}\\{1}.amap", flowName, flowName);
            }
            if (amapfiledirectory != null || amapfiledirectory != string.Empty)
            {
                ResourceManager RsrcManagerSPG = new ResourceManager(amapfiledirectory);
                ResourceManager RsrcManager = new ResourceManager(amapfiledirectory, 0, 0);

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
                    if (((HardwareRsrc.Hierarchy[0].StartsWith("DM58") == true && methodname.Contains("seq_DM500x")) ||
                       (HardwareRsrc.Hierarchy[0].StartsWith("AM57") == true) && methodname.Contains("seq_AM500x")) && HardwareRsrc.Hierarchy.Length != 1)
                    {
                        if (!pinMapsGroup.Contains(Rsrc.ToString()))
                        {
                            if (!amapPinMaps.Contains(Rsrc.ToString()))
                            {
                                amapPinMaps.Add(Rsrc.ToString());
                            }
                        }
                    }
                }
            }

            if (methodname.Contains("seq_AM500xDPSFVMIControl") || methodname.Contains("seq_AM500xDPSFVMIVoltageLevelCurrentLimitControl"))
            {
                foreach (string pinmap in amapPinMaps)
                {
                    FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                    _cond.Unit = "V";
                    _cond.Prefix = UnitPrefix.None;
                    _cond.Value = (double)0.0;
                    _cond.Description = "Specifies the voltage level in volts (V). The voltage level range will be updated automatically based on the voltage level.";
                    _cond.DataType = Aemulus.Tech.Flow.DataType.Double;
                    _library.Add(pinmap, _cond);
                }
            }
            else if (methodname.Contains("seq_AM500xConfigureVoltageLimitRangeControl"))
            {
                foreach (string pinmap in amapPinMaps)
                {
                    FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                    _cond.Unit = "V";
                    _cond.Prefix = UnitPrefix.None;
                    _cond.Value = (double)2.0;
                    _cond.Description = "Specifies the pin alias of each DUT’s power pin assigned in AMAP resource file used to configures the clamp voltage; unit in Volts or current limit, unit in Amps.";
                    _cond.DataType = Aemulus.Tech.Flow.DataType.Double;
                    _library.Add(pinmap, _cond);
                }
            }
            else if (methodname.Contains("seq_AM500xDPSFIMVControl") || methodname.Contains("seq_AM500xDPSFIMVCurrentLevelVoltageLimitControl"))
            {
                foreach (string pinmap in amapPinMaps)
                {
                    FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                    _cond.Unit = "A";
                    _cond.Prefix = UnitPrefix.Milli;
                    _cond.Value = (double)0.0;
                    _cond.Description = "Specifies the drive current in amps (A). The current level range will be updated automatically based on the current level.";
                    _cond.DataType = Aemulus.Tech.Flow.DataType.Double;
                    _library.Add(pinmap, _cond);
                }
            }
            else if (methodname.Contains("seq_AM500xConfigureCurrentLimitRangeControl"))
            {
                foreach (string pinmap in amapPinMaps)
                {
                    FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                    _cond.Unit = "A";
                    _cond.Prefix = UnitPrefix.Milli;
                    _cond.Value = (double)200;
                    _cond.Description = "Specifies the pin alias of each DUT’s power pin assigned in AMAP resource file used to configures the clamp voltage; unit in Volts or current limit, unit in Amps.";
                    _cond.DataType = Aemulus.Tech.Flow.DataType.Double;
                    _library.Add(pinmap, _cond);
                }
            }
            else if (methodname.Contains("seq_AM500xConfigureOutputSwitchControl"))
            {
                foreach (string pinmap in amapPinMaps)
                {
                    FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                    _cond.Unit = "";
                    _cond.Prefix = UnitPrefix.None;
                    _cond.Value = (Int32)0;
                    _cond.Description = "Specifies the pin alias of each DUT’s power pin assigned in AMAP resource file that used to configures the SMU output switch status. Mode0(AEMDCPWR_SWITCH_OFF), Mode1(AEMDCPWR_SWITCH_ON), Mode2(AEMDCPWR_SWITCH_ON_WITH_SERIES_RESISTOR)";
                    _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                    _library.Add(pinmap, _cond);
                }
            }
            else if (methodname.Contains("seq_AM500xConfigureOutputSwitchControl"))
            {
                foreach (string pinmap in amapPinMaps)
                {
                    FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                    _cond.Unit = "";
                    _cond.Prefix = UnitPrefix.None;
                    _cond.Value = (Int32)0;
                    _cond.Description = "Specifies the pin alias of each DUT’s power pin assigned in AMAP resource file that used to configures the SMU output switch status. Mode0(AEMDCPWR_SWITCH_OFF), Mode1(AEMDCPWR_SWITCH_ON), Mode2(AEMDCPWR_SWITCH_ON_WITH_SERIES_RESISTOR)";
                    _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                    _library.Add(pinmap, _cond);
                }
            }
            else if (methodname.Contains("seq_DM500xPMUForceIClampVControl"))
            {
                foreach (string pinmap in amapPinMaps)
                {
                    FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                    _cond.Unit = "A";
                    _cond.Prefix = UnitPrefix.Milli;
                    _cond.Value = (double)10;
                    _cond.Description = "Specifies the force voltage value (Drive current, DICV (PMU.FI)) for specified pin.";
                    _cond.DataType = Aemulus.Tech.Flow.DataType.Double;
                    _library.Add(pinmap, _cond);
                }
            }
            else if (methodname.Contains("seq_DM500xPMUForceVClampIControl"))
            {
                foreach (string pinmap in amapPinMaps)
                {
                    FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                    _cond.Unit = "V";
                    _cond.Prefix = UnitPrefix.None;
                    _cond.Value = (double)2;
                    _cond.Description = "Specifies the force voltage value (Drive voltage, DVCI (PMU.FV)) for specified pin.";
                    _cond.DataType = Aemulus.Tech.Flow.DataType.Double;
                    _library.Add(pinmap, _cond);
                }
            }
            else if (methodname.Contains("seq_DM500xDIODrivePinControl"))
            {
                foreach (string pinmap in amapPinMaps)
                {
                    FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                    _cond.Unit = "Logic";
                    _cond.Prefix = UnitPrefix.None;
                    _cond.Value = (Int32)1;
                    _cond.Description = "Specifies the logic state, 0(logic low), 1(logic high) of the specified pin to be acted upon.";
                    _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                    _library.Add(pinmap, _cond);
                }
            }
            else if (methodname.Contains("seq_DM500xClockGenerator_1_Control") || methodname.Contains("seq_DM500xClockGenerator_2_Control") ||
                methodname.Contains("seq_DM500xClockGenerator_3_Control") || methodname.Contains("seq_DM500xClockGenerator_4_Control"))
            {
                foreach (string pinmap in amapPinMaps)
                {
                    FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                    _cond.Unit = "Hz";
                    _cond.Prefix = UnitPrefix.Mega;
                    _cond.Value = (double)24;
                    _cond.Description = "Specifies the mapped digital pin alias in AMAP resource file. Drive Clock Signal for specified pin with frequency range of 1 ~= frequency ~= 400Mhz.";
                    _cond.DataType = Aemulus.Tech.Flow.DataType.Double;
                    _library.Add(pinmap, _cond);
                }
            }
            else if (methodname.Contains("R0SamplingEdge0") || methodname.Contains("R1SamplingEdge1") || methodname.Contains("D0DirectionalEdge0") || methodname.Contains("D3DirectionalEdge1") || methodname.Contains("D3DirectionalEdge1") ||
                methodname.Contains("D1DataEdge0") || methodname.Contains("D2DataEdge1") || methodname.Contains("D1D2DataEdges") || methodname.Contains("D4D5DataEdges") || methodname.Contains("D4DataEdge2") ||
                methodname.Contains("D5DataEdge3") || methodname.Contains("InputChannelCompare"))
            {
                foreach (string pinmap in amapPinMaps)
                {
                    FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                    _cond.Unit = "S";
                    _cond.Prefix = UnitPrefix.Nano;
                    _cond.Value = (double)0.0;
                    _cond.Description = "Specifies the timing for the mapped digital pin alias in AMAP resource file.";
                    _cond.DataType = Aemulus.Tech.Flow.DataType.Double;
                    _library.Add(pinmap, _cond);
                }
            }

            return _library;
        }
    }

    public class OtpWrite : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            _enabled = true;
        }

        public OtpWrite() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Name; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "OtpWrite"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
            _cond.Unit = "";
            _cond.Prefix = UnitPrefix.None;
            _cond.Value = (bool)false;
            _cond.Description = "ENG ONLY! True to enable OTP write in ENG mode, False to bypass Otp write feature in ENG mode";
            _cond.DataType = Aemulus.Tech.Flow.DataType.Boolean;
            _library.Add("OtpWriteEnable", _cond);
            return _library;
        }
    }

    public class MathLibraryType : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("Math"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public MathLibraryType() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }

        public string Name { get { return "Math"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            if (methodname.Contains("seq_MathLibrary"))
            {
                foreach (int i in Enum.GetValues(typeof(MathLibrary)))
                {
                    FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                    _cond.Unit = "Mode";
                    _cond.Prefix = UnitPrefix.None;
                    _cond.Value = i;
                    _cond.Description = "Specifies the math operation type.";
                    _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                    _library.Add(string.Format("{0} {1}", i, Enum.GetName(typeof(MathLibrary), i)), _cond);

                }
            }
            return _library;
        }
    }

    #endregion
    #region "App-wide variables"

    public class Debug : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("debug"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public Debug() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.AppWideVariable; } }

        public string Name { get { return "debug"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> debug = new Dictionary<string, string>();
            return debug;
        }

        //Set 1 to activate debug mode and enable Tracer and File Logger to log all the actions in core control and test libraries, 0 to disable debug mode. Default set as 0 in production mode. 
        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for(int mode = 0; mode <= 1; mode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "Set 1 to activate debug mode and enable Tracer and File Logger to log all the actions in core control and test libraries, 0 to disable debug mode. Default set as 0 in production mode.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if(mode == 0) _library.Add("Disable Debug Mode", _cond);
                else if (mode == 1) _library.Add("Activate Debug Mode", _cond);
            }
            return _library;
        }
    }

    public class VIMonitor : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("VIMonitor"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public VIMonitor() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.AppWideVariable; } }

        public string Name { get { return "VIMonitor"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> VIMonitor = new Dictionary<string, string>();
            return VIMonitor;
        }

        //Setting: [1] - Enable the VI Monitor to display the raw measured VI data, [0] - disable. Supported for AM500x Dps and DM500x PMU modules.
        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int mode = 0; mode <= 1; mode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "VIMonitor/ RTDataScope Setting: [1] - Enable the VI Monitor to display the raw measured VI data, [0] - disable. Supported for AM500x Dps and DM500x PMU modules.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (mode == 0) _library.Add("Disable VI Monitor", _cond);
                else if (mode == 1) _library.Add("Activate VI Monitor", _cond);
            }
            return _library;
        }
    }

    public class MultiMapVector : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("MultiMapVector"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public MultiMapVector() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.AppWideVariable; } }

        public string Name { get { return "MultiMapVector"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> MultiMapVector = new Dictionary<string, string>();
            return MultiMapVector;
        }

        //Setting: [1] - Enable the vector load in multi-resource mapping, else [0] - disable.
        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int mode = 0; mode <= 1; mode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "MultiMapVector Setting: [1] - Enable the vector load in multi-resource mapping, else [0] - disable.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (mode == 0) _library.Add("Disable DPE Multi-map Vector Mode (Armour Full Pin Halfsites Pattern)", _cond);
                else if (mode == 1) _library.Add("Activate DPE Multi-map Vector Mode (Armour Full Pin Halfsites Pattern)", _cond);
            }
            return _library;
        }
    }

    public class calibration : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("Calibration"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public calibration() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.AppWideVariable; } }

        public string Name { get { return "Calibration"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> calibration = new Dictionary<string, string>();
            return calibration;
        }

        //Set 1 to enable self calibration/ current & voltage nulling in open condition in Load Phase, 0 to disable.
        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int mode = 0; mode <= 1; mode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "[Aemulus Internal] Set 1 to enable self-calibration/ current & voltage nulling in open condition in Load Phase, 0 to disable.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (mode == 0) _library.Add("Disable Calibration", _cond);
                else if (mode == 1) _library.Add("Activate Calibration", _cond);
            }
            return _library;
        }
    }

    public class PowerLineFrequency : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("PowerLineFrequency"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public PowerLineFrequency() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.AppWideVariable; } }

        public string Name { get { return "PowerLineFrequency"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> PowerLineFrequency = new Dictionary<string, string>();
            return PowerLineFrequency;
        }

        //Power line frequency for NPLC. 0 = 50Hz; 1 = 60Hz.
        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int mode = 0; mode <= 1; mode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "Power line frequency for NPLC. 0 = 50Hz; 1 = 60Hz.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (mode == 0) _library.Add("50 Hz", _cond);
                else if (mode == 1) _library.Add("60 Hz", _cond);
            }
            return _library;
        }
    }

    public class SamplingTimeMode : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("SamplingTimeMode"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public SamplingTimeMode() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.AppWideVariable; } }

        public string Name { get { return "SamplingTimeMode"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        //Power line frequency for NPLC. 0 = 50Hz; 1 = 60Hz.
        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int mode = 0; mode <= 1; mode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "Mode";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "0 - In Seconds; 1 - In Number of Power Line Cycle (NPLC)";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (mode == 0) _library.Add("Sampling time unit in Second (s)", _cond);
                else if (mode == 1) _library.Add("Sampling time unit in Number of Power Line Cycle (NPLC)", _cond);
            }
            return _library;
        }
    }

    public class RunAllTest : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("RunAllTest"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public RunAllTest() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.AppWideVariable; } }

        public string Name { get { return "RunAllTest"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> library = new Dictionary<string, string>();
            return library;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int mode = 0; mode <= 1; mode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "0- Enable Run All Test in Engineering mode with branching to next Test Item if Pass or Fail, else 1 - Disable Run All Test feature which using default test flow in Test Recipe";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (mode == 0) _library.Add("Disable RunAllTest (Use Recipe Test Flow)", _cond);
                else if (mode == 1) _library.Add("Activate RunAllTest (Goto Next Test Item)", _cond);
            }
            return _library;
        }
    }

    #endregion
    #region "Customer App wide variable"

    public class EnableArmour1 : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("EnableArmour1"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public EnableArmour1() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.AppWideVariable; } }

        public string Name { get { return "EnableArmour1"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> EnableArmour1 = new Dictionary<string, string>();
            return EnableArmour1;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int mode = 0; mode <= 1; mode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "[Customer Engineering Result View Setting] ON[1]- Enable Armour Board 1, OFF[0]- Disable Armour Board 1. Default in ON mode.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (mode == 0) _library.Add("Disable Armour1", _cond);
                else if (mode == 1) _library.Add("Activate Armour1", _cond);
            }
            return _library;
        }
    }

    public class EnableArmour2 : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("EnableArmour2"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public EnableArmour2() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.AppWideVariable; } }

        public string Name { get { return "EnableArmour2"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> EnableArmour1 = new Dictionary<string, string>();
            return EnableArmour1;
        }

        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int mode = 0; mode <= 1; mode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "[Customer Engineering Result View Setting] ON[1]- Enable Armour Board 2, OFF[0]- Disable Armour Board 2. Default in ON mode.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (mode == 0) _library.Add("Disable Armour2", _cond);
                else if (mode == 1) _library.Add("Activate Armour2", _cond);
            }
            return _library;
        }
    }


    public class IsSecondHalfSite : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("IsSecondHalfSite"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public IsSecondHalfSite() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.AppWideVariable; } }

        public string Name { get { return "IsSecondHalfSite"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> IsSecondHalfSite = new Dictionary<string, string>();
            return IsSecondHalfSite;
        }

        //[Customer Revotronix Engineering Result View Setting] ON[1]- Enable Test group 2/ SecondHalfSite, OFF[0]- Disable Test Group 2/ SecondHalfSite.
        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int mode = 0; mode <= 1; mode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "[Customer Revotronix Engineering Result View Setting] ON[1]- Enable Test group 2/ SecondHalfSite, OFF[0]- Disable Test Group 2/ SecondHalfSite.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (mode == 0) _library.Add("Disable SecondHalfSite", _cond);
                else if (mode == 1) _library.Add("Activate SecondHalfSite", _cond);
            }
            return _library;
        }
    }

    public class IsFirstHalfSite : IValidationCustomField
    {
        private Guid _guid;
        private bool _enabled = true;

        public void OnRowInitialize(string name)
        {
            if (name.Equals("IsFirstHalfSite"))
            {
                _enabled = true;
            }
            else
            {
                _enabled = false;
            }
        }

        public IsFirstHalfSite() { _guid = Guid.NewGuid(); }

        public ValidationDataType DataType { get { return ValidationDataType.Value; } }

        public bool Enabled { get { return _enabled; } set { _enabled = true; } }

        public Guid GUID { get { return _guid; } }

        public ValidationItemType ItemType { get { return ValidationItemType.AppWideVariable; } }

        public string Name { get { return "IsFirstHalfSite"; } }

        public bool UseNameAutoFill { get { return true; } }

        public Dictionary<string, string> GetValues(string FlowName)
        {
            Dictionary<string, string> IsFirstHalfSite = new Dictionary<string, string>();
            return IsFirstHalfSite;
        }

        //[Customer Revotronix Engineering Result View Setting] ON[1]- Enable Test group 1/ FirstHalfSite, OFF[0]- Disable Test Group 1/ FirstHalfSite.
        public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
        {
            Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
            for (int mode = 0; mode <= 1; mode++)
            {
                FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
                _cond.Unit = "";
                _cond.Prefix = UnitPrefix.None;
                _cond.Value = mode.ToString();
                _cond.Description = "[Customer Revotronix Engineering Result View Setting] ON[1]- Enable Test group 1/ FirstHalfSite, OFF[0]- Disable Test Group 1/ FirstHalfSite.";
                _cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
                if (mode == 0) _library.Add("Disable FirstHalfSite", _cond);
                else if (mode == 1) _library.Add("Activate FirstHalfSite", _cond);
            }
            return _library;
        }
    }

	#endregion
	#region "Test Condition Custom Fields"

	//public class MeasureMode : IValidationCustomField
	//{
	//	private Guid _guid;
	//	private bool _enabled = true;

	//	public void OnRowInitialize(string name)
	//	{
	//		_enabled = name.Equals("MeasureMode");
	//	}

	//	public MeasureMode() { _guid = Guid.NewGuid(); }

	//	public ValidationDataType DataType { get { return ValidationDataType.Value; } }
	//	public bool Enabled { get { return _enabled; } set { _enabled = true; } }
	//	public Guid GUID { get { return _guid; } }
	//	public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
	//	public string Name { get { return "MeasureMode"; } }
	//	public bool UseNameAutoFill { get { return true; } }

	//	public Dictionary<string, string> GetValues(string FlowName)
	//	{
	//		return new Dictionary<string, string>();
	//	}

	//	public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
	//	{
	//		// Defined in ref.xlsx DMCase: 0: DVCI, 1: DICV
	//		Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

	//		FlowValidationCustomProperty condDVCI = new FlowValidationCustomProperty
	//		{
	//			Unit = "Mode",
	//			Prefix = UnitPrefix.None,
	//			Value = 0,
	//			Description = "Drive Voltage Measure Current (DVCI)",
	//			DataType = Aemulus.Tech.Flow.DataType.Int32
	//		};
	//		_library.Add("0: DVCI", condDVCI);

	//		FlowValidationCustomProperty condDICV = new FlowValidationCustomProperty
	//		{
	//			Unit = "Mode",
	//			Prefix = UnitPrefix.None,
	//			Value = 1,
	//			Description = "Drive Current Measure Voltage (DICV)",
	//			DataType = Aemulus.Tech.Flow.DataType.Int32
	//		};
	//		_library.Add("1: DICV", condDICV);

	//		return _library;
	//	}
	//}

	//public class SenseMode : IValidationCustomField
	//{
	//	private Guid _guid;
	//	private bool _enabled = true;

	//	public void OnRowInitialize(string name)
	//	{
	//		_enabled = name.Equals("SenseMode");
	//	}

	//	public SenseMode() { _guid = Guid.NewGuid(); }

	//	public ValidationDataType DataType { get { return ValidationDataType.Value; } }
	//	public bool Enabled { get { return _enabled; } set { _enabled = true; } }
	//	public Guid GUID { get { return _guid; } }
	//	public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
	//	public string Name { get { return "SenseMode"; } }
	//	public bool UseNameAutoFill { get { return true; } }

	//	public Dictionary<string, string> GetValues(string FlowName)
	//	{
	//		return new Dictionary<string, string>();
	//	}

	//	public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
	//	{
	//		// Defined in ref.xlsx DMCase: 0: Local, 1: Remote
	//		Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

	//		FlowValidationCustomProperty condLocal = new FlowValidationCustomProperty
	//		{
	//			Unit = "Mode",
	//			Prefix = UnitPrefix.None,
	//			Value = 0,
	//			Description = "Local Sense Mode",
	//			DataType = Aemulus.Tech.Flow.DataType.Int32
	//		};
	//		_library.Add("0: Local", condLocal);

	//		FlowValidationCustomProperty condRemote = new FlowValidationCustomProperty
	//		{
	//			Unit = "Mode",
	//			Prefix = UnitPrefix.None,
	//			Value = 1,
	//			Description = "Remote Sense Mode",
	//			DataType = Aemulus.Tech.Flow.DataType.Int32
	//		};
	//		_library.Add("1: Remote", condRemote);

	//		return _library;
	//	}
	//}

	public class PinLogic : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("PinLogic");
		}

		public PinLogic() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "PinLogic"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			// Defined in ref.xlsx IOMCase & CMCase: 0 or 1
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condLow = new FlowValidationCustomProperty
			{
				Unit = "Logic",
				Prefix = UnitPrefix.None,
				Value = 0,
				Description = "Logic Low",
				DataType = Aemulus.Tech.Flow.DataType.Int32
			};
			_library.Add("0: Logic Low", condLow);

			FlowValidationCustomProperty condHigh = new FlowValidationCustomProperty
			{
				Unit = "Logic",
				Prefix = UnitPrefix.None,
				Value = 1,
				Description = "Logic High",
				DataType = Aemulus.Tech.Flow.DataType.Int32
			};
			_library.Add("1: Logic High", condHigh);

			return _library;
		}
	}
	
	//public class PinDirection : IValidationCustomField
	//{
	//	private Guid _guid;
	//	private bool _enabled = true;

	//	public void OnRowInitialize(string name)
	//	{
	//		_enabled = name.Equals("PinDirection");
	//	}

	//	public PinDirection() { _guid = Guid.NewGuid(); }

	//	public ValidationDataType DataType { get { return ValidationDataType.Value; } }
	//	public bool Enabled { get { return _enabled; } set { _enabled = true; } }
	//	public Guid GUID { get { return _guid; } }
	//	public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
	//	public string Name { get { return "PinDirection"; } }
	//	public bool UseNameAutoFill { get { return true; } }

	//	public Dictionary<string, string> GetValues(string FlowName)
	//	{
	//		return new Dictionary<string, string>();
	//	}

	//	public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
	//	{
	//		// Defined in AMB7600SR Test Library Configuration File User Manual_v1.0.xlsx
	//		Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

	//		FlowValidationCustomProperty condInput = new FlowValidationCustomProperty
	//		{
	//			Unit = "Dir",
	//			Prefix = UnitPrefix.None,
	//			Value = 0,
	//			Description = "Set Pin as Input",
	//			DataType = Aemulus.Tech.Flow.DataType.Int32
	//		};
	//		_library.Add("0: Input", condInput);

	//		FlowValidationCustomProperty condOutput = new FlowValidationCustomProperty
	//		{
	//			Unit = "Dir",
	//			Prefix = UnitPrefix.None,
	//			Value = 1,
	//			Description = "Set Pin as Output",
	//			DataType = Aemulus.Tech.Flow.DataType.Int32
	//		};
	//		_library.Add("1: Output", condOutput);

	//		return _library;
	//	}
	//}

	public class TriggerEnable : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("TriggerEnable");
		}

		public TriggerEnable() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "TriggerEnable"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			// Defined in AMB7600SR Test Library Configuration File User Manual_v1.0.xlsx (CMCase)
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condDisable = new FlowValidationCustomProperty
			{
				Unit = "State",
				Prefix = UnitPrefix.None,
				Value = 0,
				Description = "Disable Trigger",
				DataType = Aemulus.Tech.Flow.DataType.Int32
			};
			_library.Add("0: Disable", condDisable);

			FlowValidationCustomProperty condEnable = new FlowValidationCustomProperty
			{
				Unit = "State",
				Prefix = UnitPrefix.None,
				Value = 1,
				Description = "Enable Trigger",
				DataType = Aemulus.Tech.Flow.DataType.Int32
			};
			_library.Add("1: Enable", condEnable);

			return _library;
		}
	}

	public class TriggerDirection : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("TriggerDirection");
		}

		public TriggerDirection() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "TriggerDirection"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			// Defined in AMB7600SR Test Library Configuration File User Manual_v1.0.xlsx (CMCase)
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condInput = new FlowValidationCustomProperty
			{
				Unit = "Dir",
				Prefix = UnitPrefix.None,
				Value = 0,
				Description = "Trigger Input",
				DataType = Aemulus.Tech.Flow.DataType.Int32
			};
			_library.Add("0: Input", condInput);

			FlowValidationCustomProperty condOutput = new FlowValidationCustomProperty
			{
				Unit = "Dir",
				Prefix = UnitPrefix.None,
				Value = 1,
				Description = "Trigger Output",
				DataType = Aemulus.Tech.Flow.DataType.Int32
			};
			_library.Add("1: Output", condOutput);

			return _library;
		}
	}

	public class SourceChannel : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("SourceChannel");
		}

		public SourceChannel() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "SourceChannel"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			// Defined in AMB7600SR Test Library Configuration File User Manual_v1.0.xlsx (RFCase)
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			// Note: In a full integration, you would read this dynamically from the AMAP using ResourceManager 
			// similar to the AMB5600 PinAlias logic. Hardcoded examples provided below based on the manual.
			string[] rfChannels = { "RF1", "RF2", "RF3", "RF4" };

			foreach (string channel in rfChannels)
			{
				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = channel,
					Description = "Specifies the RF source channel alias.",
					DataType = Aemulus.Tech.Flow.DataType.String
				};
				_library.Add(channel, _cond);
			}
			return _library;
		}
	}

	public class PinAlias : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			// Support Multiple CondSet Index as requested in the excel (e.g., PinAlias, PinAlias_1)
			_enabled = name.StartsWith("PinAlias");
		}

		public PinAlias() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "PinAlias"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			// Placeholder: Implement the Aemulus ResourceManager logic here to parse AMB7600 AMAP files
			// using Aemulus.Hardware.ResourceManager to populate the exact pin names.
			string[] amapPins = { "VDD", "SCLK", "DIO1", "DIO2" }; // Derived from your Excel samples

			foreach (string pin in amapPins)
			{
				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = pin,
					Description = "Specifies the mapped pin alias/name in the AMAP resource file.",
					DataType = Aemulus.Tech.Flow.DataType.String
				};
				_library.Add(pin, _cond);
			}
			return _library;
		}
	}
	public class PortAlias : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			// Accommodating multiple condsets as requested
			_enabled = name.StartsWith("PortAlias");
		}

		public PortAlias() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "PortAlias"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			// Populating based on IOMCase (Port1~Port4)
			string[] ports = { "Port1", "Port2", "Port3", "Port4" };

			foreach (string port in ports)
			{
				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = port,
					Description = "Specifies the Port Alias.",
					DataType = Aemulus.Tech.Flow.DataType.String
				};
				_library.Add(port, _cond);
			}
			return _library;
		}
	}

	public class ModuleAlias : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("ModuleAlias");
		}

		public ModuleAlias() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "ModuleAlias"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			// Populated from CMCase and IOMCase specifics
			string[] modules = { "CM401e", "IOM421" };

			foreach (string mod in modules)
			{
				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = mod,
					Description = "Specifies the Module Alias mapping.",
					DataType = Aemulus.Tech.Flow.DataType.String
				};
				_library.Add(mod, _cond);
			}
			return _library;
		}
	}

	public class InputBoardLossItem : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("InputBoardLossItem");
		}

		public InputBoardLossItem() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "InputBoardLossItem"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			// Derived from RFCase (e.g., MB1_IN)
			string[] items = { "MB1_IN", "MB2_IN", "MB3_IN", "MB4_IN" };

			foreach (string item in items)
			{
				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = item,
					Description = "Specifies the Input Board Loss Item (Optional).",
					DataType = Aemulus.Tech.Flow.DataType.String
				};
				_library.Add(item, _cond);
			}
			return _library;
		}
	}

	public class TriggerBus : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("TriggerBus");
		}

		public TriggerBus() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "TriggerBus"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			// Standard PXI trigger buses usually range from PXI_Trig0 to PXI_Trig7
			for (int i = 0; i <= 7; i++)
			{
				string busName = $"PXI_Trig{i}";
				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = busName,
					Description = $"Specifies PXI Trigger Bus {i}",
					DataType = Aemulus.Tech.Flow.DataType.String
				};
				_library.Add(busName, _cond);
			}
			return _library;
		}
	}
	#endregion
	#region "DCCase Specific Custom Fields"

	public class PinMeasure : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.StartsWith("PinMeasure");
		}

		public PinMeasure() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "PinMeasure"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			// Hardcoded for example; ideally pulled via ResourceManager like PinAlias
			string[] amapPins = { "VDD", "SCLK", "DIO1", "DIO2" };

			foreach (string pin in amapPins)
			{
				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
				_cond.Unit = "";
				_cond.Prefix = UnitPrefix.None;
				_cond.Value = pin;
				_cond.Description = "Specifies the mapped pin alias/name to measure.";
				_cond.DataType = Aemulus.Tech.Flow.DataType.String;
				_library.Add(pin, _cond);
			}
			return _library;
		}
	}

	public class PinOn : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("PinOn");
		}

		public PinOn() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "PinOn"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condOff = new FlowValidationCustomProperty();
			condOff.Unit = "State";
			condOff.Prefix = UnitPrefix.None;
			condOff.Value = 0;
			condOff.Description = "Set Pin Off";
			condOff.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("0: Off", condOff);

			FlowValidationCustomProperty condOn = new FlowValidationCustomProperty();
			condOn.Unit = "State";
			condOn.Prefix = UnitPrefix.None;
			condOn.Value = 1;
			condOn.Description = "Set Pin On";
			condOn.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("1: On", condOn);

			return _library;
		}
	}

	public class TrigMode : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("TrigMode") || name.Equals("TriggerMode") || name.Equals("EdgeSetting");
		}

		public TrigMode() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "TrigMode"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			for (int i = 0; i <= 3; i++)
			{
				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty();
				_cond.Unit = "Mode";
				_cond.Prefix = UnitPrefix.None;
				_cond.Value = i;
				_cond.Description = $"Trigger Mode/Edge Setting {i}";
				_cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
				_library.Add($"Mode {i}", _cond);
			}
			return _library;
		}
	}

	public class Mode : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("Mode");
		}

		public Mode() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "Mode"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condV = new FlowValidationCustomProperty();
			condV.Unit = "Mode";
			condV.Prefix = UnitPrefix.None;
			condV.Value = 0;
			condV.Description = "Compare Voltage";
			condV.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("0: Compare V", condV);

			FlowValidationCustomProperty condI = new FlowValidationCustomProperty();
			condI.Unit = "Mode";
			condI.Prefix = UnitPrefix.None;
			condI.Value = 1;
			condI.Description = "Compare Current";
			condI.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("1: Compare I", condI);

			return _library;
		}
	}

	#endregion
	#region "DMCase Specific Custom Fields"

	public class MeasureMode : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("MeasureMode");
		}

		public MeasureMode() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "MeasureMode"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condDVCI = new FlowValidationCustomProperty();
			condDVCI.Unit = "Mode";
			condDVCI.Prefix = UnitPrefix.None;
			condDVCI.Value = 0;
			condDVCI.Description = "0: Drive Voltage Measure Current (DVCI)";
			condDVCI.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("0: DVCI", condDVCI);

			FlowValidationCustomProperty condDICV = new FlowValidationCustomProperty();
			condDICV.Unit = "Mode";
			condDICV.Prefix = UnitPrefix.None;
			condDICV.Value = 1;
			condDICV.Description = "1: Drive Current Measure Voltage (DICV)";
			condDICV.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("1: DICV", condDICV);

			return _library;
		}
	}

	public class SenseMode : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("SenseMode");
		}

		public SenseMode() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "SenseMode"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condLocal = new FlowValidationCustomProperty();
			condLocal.Unit = "Mode";
			condLocal.Prefix = UnitPrefix.None;
			condLocal.Value = 0;
			condLocal.Description = "0: Local Sense";
			condLocal.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("0: Local", condLocal);

			FlowValidationCustomProperty condRemote = new FlowValidationCustomProperty();
			condRemote.Unit = "Mode";
			condRemote.Prefix = UnitPrefix.None;
			condRemote.Value = 1;
			condRemote.Description = "1: Remote Sense";
			condRemote.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("1: Remote", condRemote);

			return _library;
		}
	}

	public class PinDirection : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("PinDirection");
		}

		public PinDirection() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "PinDirection"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condInput = new FlowValidationCustomProperty();
			condInput.Unit = "Dir";
			condInput.Prefix = UnitPrefix.None;
			condInput.Value = 0;
			condInput.Description = "0: Input";
			condInput.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("0: Input", condInput);

			FlowValidationCustomProperty condOutput = new FlowValidationCustomProperty();
			condOutput.Unit = "Dir";
			condOutput.Prefix = UnitPrefix.None;
			condOutput.Value = 1;
			condOutput.Description = "1: Output";
			condOutput.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("1: Output", condOutput);

			return _library;
		}
	}

	public class PinStatusSelect : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("PinStatusSelect");
		}

		public PinStatusSelect() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "PinStatusSelect"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condHigh = new FlowValidationCustomProperty();
			condHigh.Unit = "State";
			condHigh.Prefix = UnitPrefix.None;
			condHigh.Value = 0;
			condHigh.Description = "0: Trigger during logic high";
			condHigh.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("0: Trigger High", condHigh);

			FlowValidationCustomProperty condLow = new FlowValidationCustomProperty();
			condLow.Unit = "State";
			condLow.Prefix = UnitPrefix.None;
			condLow.Value = 1;
			condLow.Description = "1: Trigger during logic low";
			condLow.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("1: Trigger Low", condLow);

			return _library;
		}
	}

	public class BooleanToggleField : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			// Reusing this class for multiple boolean fields from DMCase
			_enabled = name.Equals("InputTermEnable") ||
					   name.Equals("HVEnable") ||
					   name.Equals("ActiveLoadEnable") ||
					   name.Equals("DifferentialComparatorEnable") ||
					   name.Equals("SweepOperation");
		}

		public BooleanToggleField() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "BooleanToggleField"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condFalse = new FlowValidationCustomProperty();
			condFalse.Unit = "";
			condFalse.Prefix = UnitPrefix.None;
			condFalse.Value = false;
			condFalse.Description = "Set to False";
			condFalse.DataType = Aemulus.Tech.Flow.DataType.Boolean;
			_library.Add("False", condFalse);

			FlowValidationCustomProperty condTrue = new FlowValidationCustomProperty();
			condTrue.Unit = "";
			condTrue.Prefix = UnitPrefix.None;
			condTrue.Value = true;
			condTrue.Description = "Set to True";
			condTrue.DataType = Aemulus.Tech.Flow.DataType.Boolean;
			_library.Add("True", condTrue);

			return _library;
		}
	}

	public class Logic : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("Logic");
		}

		public Logic() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "Logic"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condLow = new FlowValidationCustomProperty();
			condLow.Unit = "Logic";
			condLow.Prefix = UnitPrefix.None;
			condLow.Value = 0;
			condLow.Description = "Logic Low (0)";
			condLow.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("0: Low", condLow);

			FlowValidationCustomProperty condHigh = new FlowValidationCustomProperty();
			condHigh.Unit = "Logic";
			condHigh.Prefix = UnitPrefix.None;
			condHigh.Value = 1;
			condHigh.Description = "Logic High (1)";
			condHigh.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("1: High", condHigh);

			return _library;
		}
	}

	#endregion
	#region "IOMCase & CMCase Specific Custom Fields"

	public class ModuleVioMode : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("ModuleVioMode");
		}

		public ModuleVioMode() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "ModuleVioMode"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty cond33 = new FlowValidationCustomProperty();
			cond33.Unit = "Mode";
			cond33.Prefix = UnitPrefix.None;
			cond33.Value = 0;
			cond33.Description = "0: 3.3V";
			cond33.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("0: 3.3V", cond33);

			FlowValidationCustomProperty cond50 = new FlowValidationCustomProperty();
			cond50.Unit = "Mode";
			cond50.Prefix = UnitPrefix.None;
			cond50.Value = 1;
			cond50.Description = "1: 5V";
			cond50.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("1: 5V", cond50);

			FlowValidationCustomProperty condExt = new FlowValidationCustomProperty();
			condExt.Unit = "Mode";
			condExt.Prefix = UnitPrefix.None;
			condExt.Value = 2;
			condExt.Description = "2: External Input";
			condExt.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("2: External Input", condExt);

			return _library;
		}
	}

	public class PortDirection : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("PortDirection");
		}

		public PortDirection() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "PortDirection"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condInput = new FlowValidationCustomProperty();
			condInput.Unit = "Dir";
			condInput.Prefix = UnitPrefix.None;
			condInput.Value = 0;
			condInput.Description = "0: Input";
			condInput.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("0: Input", condInput);

			FlowValidationCustomProperty condOutput = new FlowValidationCustomProperty();
			condOutput.Unit = "Dir";
			condOutput.Prefix = UnitPrefix.None;
			condOutput.Value = 1;
			condOutput.Description = "1: Output";
			condOutput.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("1: Output", condOutput);

			return _library;
		}
	}

	// Overriding the previous TriggerBus to match CMCase PXES2780 specifications (AB or BC)
	public class TriggerBusCM : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("TriggerBus");
		}

		public TriggerBusCM() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "TriggerBus"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condAB = new FlowValidationCustomProperty();
			condAB.Unit = "";
			condAB.Prefix = UnitPrefix.None;
			condAB.Value = "AB";
			condAB.Description = "Trigger Bus AB";
			condAB.DataType = Aemulus.Tech.Flow.DataType.String;
			_library.Add("AB", condAB);

			FlowValidationCustomProperty condBC = new FlowValidationCustomProperty();
			condBC.Unit = "";
			condBC.Prefix = UnitPrefix.None;
			condBC.Value = "BC";
			condBC.Description = "Trigger Bus BC";
			condBC.DataType = Aemulus.Tech.Flow.DataType.String;
			_library.Add("BC", condBC);

			return _library;
		}
	}

	#endregion
	#region "RFCase Specific Custom Fields"

	public class PlayBackMode : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("PlayBackMode");
		}

		public PlayBackMode() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "PlayBackMode"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condSingle = new FlowValidationCustomProperty();
			condSingle.Unit = "Mode"; condSingle.Prefix = UnitPrefix.None; condSingle.Value = 0;
			condSingle.Description = "0: Single"; condSingle.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("0: Single", condSingle);

			FlowValidationCustomProperty condCont = new FlowValidationCustomProperty();
			condCont.Unit = "Mode"; condCont.Prefix = UnitPrefix.None; condCont.Value = 1;
			condCont.Description = "1: Continuous"; condCont.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("1: Continuous", condCont);

			return _library;
		}
	}

	public class TrigPolarity : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("TrigPolarity");
		}

		public TrigPolarity() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "TrigPolarity"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			FlowValidationCustomProperty condPos = new FlowValidationCustomProperty();
			condPos.Unit = "Polarity"; condPos.Prefix = UnitPrefix.None; condPos.Value = 0;
			condPos.Description = "0: Positive"; condPos.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("0: Positive", condPos);

			FlowValidationCustomProperty condNeg = new FlowValidationCustomProperty();
			condNeg.Unit = "Polarity"; condNeg.Prefix = UnitPrefix.None; condNeg.Value = 1;
			condNeg.Description = "1: Negative"; condNeg.DataType = Aemulus.Tech.Flow.DataType.Int32;
			_library.Add("1: Negative", condNeg);

			return _library;
		}
	}

	public class FilterOption : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("FilterOption");
		}

		public FilterOption() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "FilterOption"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			string[] opts = { "HPF1", "HPF2", "HPF3", "BYPASS" };
			for (int i = 0; i < opts.Length; i++)
			{
				FlowValidationCustomProperty cond = new FlowValidationCustomProperty();
				cond.Unit = "Option"; cond.Prefix = UnitPrefix.None; cond.Value = i;
				cond.Description = $"{i}: {opts[i]}"; cond.DataType = Aemulus.Tech.Flow.DataType.Int32;
				_library.Add($"{i}: {opts[i]}", cond);
			}
			return _library;
		}
	}

	public class SelectTxRxPath : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("SelectTxPath") || name.Equals("SelectRxPath");
		}

		public SelectTxRxPath() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "SelectTxRxPath"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			string[] paths = { "TX1", "TX2", "RX1", "RX2" };
			foreach (string path in paths)
			{
				FlowValidationCustomProperty cond = new FlowValidationCustomProperty();
				cond.Unit = ""; cond.Prefix = UnitPrefix.None; cond.Value = path;
				cond.Description = $"Specifies Path {path}"; cond.DataType = Aemulus.Tech.Flow.DataType.String;
				_library.Add(path, cond);
			}
			return _library;
		}
	}

	public class OutputBoardLossItem : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.StartsWith("OutputBoardLossItem") || name.StartsWith("BoardLossItem");
		}

		public OutputBoardLossItem() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "OutputBoardLossItem"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			string[] items = { "MB1_OUT", "MB2_OUT", "MB3_OUT", "MB4_OUT", "HB_TRX2", "HB_OUT2" };

			foreach (string item in items)
			{
				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = item,
					Description = "Specifies the Output Board Loss Item.",
					DataType = Aemulus.Tech.Flow.DataType.String
				};
				_library.Add(item, _cond);
			}
			return _library;
		}
	}

	public class ResultDisplay : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("ResultDisplay");
		}

		public ResultDisplay() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "ResultDisplay"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			string[] options = { "Measure", "S11_Re", "S11_Im", "S21_Re", "S21_Im" };
			foreach (string opt in options)
			{
				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = opt,
					Description = "Specifies the Result Display key.",
					DataType = Aemulus.Tech.Flow.DataType.String
				};
				_library.Add(opt, _cond);
			}
			return _library;
		}
	}

	public class WolferMeasureMode : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.Equals("MeasureMode");
		}

		public WolferMeasureMode() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "MeasureMode"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			string[] modes = { "Bypass", "Fall", "Rise" };
			foreach (string mode in modes)
			{
				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = mode,
					Description = "Specifies the Wolfer Measure Mode.",
					DataType = Aemulus.Tech.Flow.DataType.String
				};
				_library.Add(mode, _cond);
			}
			return _library;
		}
	}
	#endregion
}

//[20230417]    [LKL]   [Added new SourceWaveformSet, SourceEngineChannel, SourceWaveformMode class]
//[20230417]    [LKL]   [Added Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname) to add the new condition based on FlowValidationCustomProperty class]
//[20042022]    [JS]    [Added App-Wide Variables Condition]
//[27052022]    [JS]    [Added in Test option(CIS capture) and SMUAcquireArrayType]
