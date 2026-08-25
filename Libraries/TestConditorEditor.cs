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

	#region "Test Condition Custom Fields"
	public class MethodName : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = name.StartsWith("MethodName");
		}

		public MethodName() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "MethodName"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			// Retrieve all methods from our centralized registry
			List<string> allMethods = MethodNameRegistry.GetAllValidMethods();

			foreach (string method in allMethods)
			{
				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = method,
					Description = "AMB7600 Test Library Method",
					DataType = Aemulus.Tech.Flow.DataType.String
				};

				// Use the method string as both the UI display key and the underlying value
				_library.Add(method, _cond);
			}

			return _library;
		}
	}

	public class PinAlias : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name) { _enabled = name.StartsWith("PinAlias"); }
		public PinAlias() { _guid = Guid.NewGuid(); }
		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "PinAlias"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
			List<string> amapMaps = new List<string>();
			string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;

			if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
			{
				try
				{
					Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);

					foreach (string rsrcAlias in RsrcManager.MapNames)
					{
						Aemulus.Hardware.Resource hwRsrc = RsrcManager.ResolveResource(rsrcAlias)[0];

						// Filter: Only include if Type is "Pin"
						if (hwRsrc.Type == "Pin")
						{
							if (!amapMaps.Contains(rsrcAlias)) amapMaps.Add(rsrcAlias);
						}
					}
				}
				catch (Exception ex) { MessageBox.Show("Error parsing AMAP: " + ex.Message, "AMAP Parsing Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			}

			foreach (string alias in amapMaps)
			{
				_library.Add(alias, new FlowValidationCustomProperty { Value = alias, Description = "Pin Resource", DataType = Aemulus.Tech.Flow.DataType.String });
			}
			return _library;
		}
	}

	public class ModuleAlias : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name) { _enabled = name.StartsWith("ModuleAlias"); }
		public ModuleAlias() { _guid = Guid.NewGuid(); }
		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "ModuleAlias"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
			List<string> amapMaps = new List<string>();
			string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;

			if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
			{
				try
				{
					Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);

					foreach (string rsrcAlias in RsrcManager.MapNames)
					{
						Aemulus.Hardware.Resource hwRsrc = RsrcManager.ResolveResource(rsrcAlias)[0];

						// Filter: Include if Type is NOT "Pin"
						if (hwRsrc.Type != "Pin")
						{
							if (!amapMaps.Contains(rsrcAlias)) amapMaps.Add(rsrcAlias);
						}
					}
				}
				catch (Exception ex) { MessageBox.Show("Error parsing AMAP: " + ex.Message, "AMAP Parsing Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			}

			foreach (string alias in amapMaps)
			{
				_library.Add(alias, new FlowValidationCustomProperty { Value = alias, Description = "Module Resource", DataType = Aemulus.Tech.Flow.DataType.String });
			}
			return _library;
		}
	}

	public class TrigSource : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			// Covers TrigSource, TrigSource_1, etc.
			_enabled = name.Equals("TrigSource");
		}

		public TrigSource() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "TrigSource"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			// Map exact integer values to their descriptions from the specification table
			Dictionary<int, string> trigSources = new Dictionary<int, string>
			{
				{ 0, "Tri-state the trigger source" },
				{ 1, "PXI backplane trigger line 0" },
				{ 2, "PXI backplane trigger line 1" },
				{ 3, "PXI backplane trigger line 2" },
				{ 4, "PXI backplane trigger line 3" },
				{ 5, "PXI backplane trigger line 4" },
				{ 6, "PXI backplane trigger line 5" },
				{ 7, "PXI backplane trigger line 6" },
				{ 8, "PXI backplane trigger line 7" },
				{ 9, "PXI backplane PXI_LBL6 signal" },
				{ 10, "PXI backplane PXI_LBR6 signal" },
				{ 11, "PXI backplane star trigger line" },
				{ 12, "PXI backplane differential start trigger PXIE_DSTARA" },
				{ 13, "PXI backplane differential start trigger PXIE_DSTARB" },
				{ 14, "PXI backplane differential start trigger PXIE_DSTARC" },
				{ 19, "Software trigger signal 0" },
				{ 20, "Software trigger signal 1" },
				{ 21, "Software trigger signal 2" },
				{ 22, "Software trigger signal 3" },
				{ 23, "External trigger port" }
			};

			foreach (KeyValuePair<int, string> source in trigSources)
			{
				string displayKey = string.Format("{0}: {1}", source.Key, source.Value);

				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = source.Key, // Saves the integer value to the grid
					Description = source.Value,
					DataType = Aemulus.Tech.Flow.DataType.Int32
				};
				_library.Add(displayKey, _cond);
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
			List<string> amapMaps = new List<string>();
			string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;

			if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
			{
				try
				{
					Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);

					foreach (string rsrcAlias in RsrcManager.MapNames)
					{
						Aemulus.Hardware.Resource hwRsrc = RsrcManager.ResolveResource(rsrcAlias)[0];

						// Filter: Only include if Type is "Pin"
						if (hwRsrc.Type == "Pin")
						{
							if (!amapMaps.Contains(rsrcAlias)) amapMaps.Add(rsrcAlias);
						}
					}
				}
				catch (Exception ex) { MessageBox.Show("Error parsing AMAP: " + ex.Message, "AMAP Parsing Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			}

			foreach (string alias in amapMaps)
			{
				_library.Add(alias, new FlowValidationCustomProperty { Value = alias, Description = "Pin Resource", DataType = Aemulus.Tech.Flow.DataType.String });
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
			// Covers TrigMode, TrigMode_1, etc.
			_enabled = name.Equals("TrigMode");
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

			// Map exact integer values to their descriptions from the specification table
			Dictionary<int, string> trigModes = new Dictionary<int, string>
			{
				{ 0, "Channel will be triggered when rising edge is detected. This is the default mode" },
				{ 1, "Channel will be triggered when falling edge is detected" },
				{ 2, "Channel will be triggered when trigger signal is below a TTL logic level" },
				{ 3, "Channel will be triggered when trigger signal exceeds logic level high" }
			};

			foreach (KeyValuePair<int, string> mode in trigModes)
			{
				string displayKey = string.Format("{0}: {1}", mode.Key, mode.Value.Split('.')[0]); // Trims description for the dropdown key slightly

				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = mode.Key, // Saves the integer value to the grid
					Description = mode.Value,
					DataType = Aemulus.Tech.Flow.DataType.Int32
				};
				_library.Add(displayKey, _cond);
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

	public class Select : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			// Strictly match "Select" as requested
			_enabled = name.Equals("Select");
		}

		public Select() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "Select"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			// Map exact integer values to their descriptions from the specification table
			Dictionary<int, string> selectOptions = new Dictionary<int, string>
			{
				{ 0, "Software trigger signal 0" },
				{ 1, "Software trigger signal 1" },
				{ 2, "Software trigger signal 2" },
				{ 3, "Software trigger signal 3" }
			};

			foreach (KeyValuePair<int, string> option in selectOptions)
			{
				string displayKey = string.Format("{0}: {1}", option.Key, option.Value);

				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = option.Key, // Saves the integer value to the grid
					Description = option.Value,
					DataType = Aemulus.Tech.Flow.DataType.Int32
				};
				_library.Add(displayKey, _cond);
			}

			return _library;
		}
	}

	public class TriggerMode : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			// Strictly match "TriggerMode"
			_enabled = name.Equals("TriggerMode");
		}

		public TriggerMode() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "TriggerMode"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			// Map exact integer values to their descriptions from the specification table
			Dictionary<int, string> triggerModes = new Dictionary<int, string>
			{
				{ 0, "No trigger action" },
				{ 1, "Generate trigger output when source action is completed" },
				{ 2, "Generate trigger output when measure action is completed" },
				{ 3, "Generate trigger output when compliance hit" },
				{ 4, "Generate trigger output when compliance hit exits" },
				{ 5, "Generate trigger output when during source action" }
			};

			foreach (KeyValuePair<int, string> mode in triggerModes)
			{
				string displayKey = string.Format("{0}: {1}", mode.Key, mode.Value);

				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = mode.Key, // Saves the integer value to the grid
					Description = mode.Value,
					DataType = Aemulus.Tech.Flow.DataType.Int32
				};
				_library.Add(displayKey, _cond);
			}

			return _library;
		}
	}

	public class ResultKey : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			// Covers ResultKey, ResultKey_a, ResultKey_b, etc.
			_enabled = name.StartsWith("ResultKey");
		}

		public ResultKey() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "ResultKey"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
			List<string> availableKeys = new List<string>();

			// Iterate through the global site object to find all TestParameters and TestSteps
			if (FT_TestConditionManager.__site__ != null && FT_TestConditionManager.__site__.Flow != null)
			{
				foreach (AFlowItem flowItem in FT_TestConditionManager.__site__.Flow.FlowItems)
				{
					if (flowItem is TestItem)
					{
						TestItem ti = flowItem as TestItem;

						// Gather all TestParameter names with TestItem prefix
						if (ti.TestParameters != null)
						{
							foreach (var tp in ti.TestParameters)
							{
								if (tp != null)
								{
									string combinedName = ti.Name + "_" + tp.Name;
									if (!availableKeys.Contains(combinedName))
									{
										availableKeys.Add(combinedName);
									}
								}
							}
						}
					}
				}
			}

			// Populate the dropdown with the uniquely combined names
			foreach (string key in availableKeys)
			{
				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = key,
					Description = "Test Parameter or Test Step Reference",
					DataType = Aemulus.Tech.Flow.DataType.String
				};
				_library.Add(key, _cond);
			}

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

	public class InputTerminal : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			// Strictly match "InputTerminal"
			_enabled = name.Equals("InputTerminal");
		}

		public InputTerminal() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "InputTerminal"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			// Map exact integer values to their descriptions from the specification table
			Dictionary<int, string> terminalOptions = new Dictionary<int, string>
			{
				{ 0, "No Connect" },
				{ 1, "PXI backplane trigger line 0" },
				{ 2, "PXI backplane trigger line 1" },
				{ 3, "PXI backplane trigger line 2" },
				{ 4, "PXI backplane trigger line 3" },
				{ 5, "PXI backplane trigger line 4" },
				{ 6, "PXI backplane trigger line 5" },
				{ 7, "PXI backplane trigger line 6" },
				{ 8, "PXI backplane trigger line 7" },
				{ 11, "PXI star" },
				{ 12, "PXIE DStar A" },
				{ 13, "PXIE DStar B" },
				{ 19, "Software trigger signal" },
				{ 20, "Software trigger signal 2" },
				{ 23, "External trigger in 0" },
				{ 24, "External trigger in 1" },
				{ 25, "External trigger out 0" },
				{ 26, "External trigger out 1" },
				{ 27, "MIPI trigger out 0" },
				{ 28, "MIPI trigger out 1" }
			};

			foreach (KeyValuePair<int, string> option in terminalOptions)
			{
				string displayKey = string.Format("{0}: {1}", option.Key, option.Value);

				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = option.Key, // Saves the integer value to the grid
					Description = option.Value,
					DataType = Aemulus.Tech.Flow.DataType.Int32
				};
				_library.Add(displayKey, _cond);
			}

			return _library;
		}
	}

	public class OutputTerminal : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			// Strictly match "OutputTerminal"
			_enabled = name.Equals("OutputTerminal");
		}

		public OutputTerminal() { _guid = Guid.NewGuid(); }

		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "OutputTerminal"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName)
		{
			return new Dictionary<string, string>();
		}

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();

			// Map exact integer values to their descriptions from the specification table
			Dictionary<int, string> terminalOptions = new Dictionary<int, string>
			{
				{ 0, "No Connect" },
				{ 1, "PXI backplane trigger line 0" },
				{ 2, "PXI backplane trigger line 1" },
				{ 3, "PXI backplane trigger line 2" },
				{ 4, "PXI backplane trigger line 3" },
				{ 5, "PXI backplane trigger line 4" },
				{ 6, "PXI backplane trigger line 5" },
				{ 7, "PXI backplane trigger line 6" },
				{ 8, "PXI backplane trigger line 7" },
				{ 11, "PXI star" },
				{ 12, "PXIE DStar A" },
				{ 13, "PXIE DStar B" },
				{ 19, "Software trigger signal" },
				{ 20, "Software trigger signal 2" },
				{ 23, "External trigger in 0" },
				{ 24, "External trigger in 1" },
				{ 25, "External trigger out 0" },
				{ 26, "External trigger out 1" },
				{ 27, "MIPI trigger out 0" },
				{ 28, "MIPI trigger out 1" }
			};

			foreach (KeyValuePair<int, string> option in terminalOptions)
			{
				string displayKey = string.Format("{0}: {1}", option.Key, option.Value);

				FlowValidationCustomProperty _cond = new FlowValidationCustomProperty
				{
					Unit = "",
					Prefix = UnitPrefix.None,
					Value = option.Key, // Saves the integer value to the grid
					Description = option.Value,
					DataType = Aemulus.Tech.Flow.DataType.Int32
				};
				_library.Add(displayKey, _cond);
			}

			return _library;
		}
	}
	#endregion

	#region "IOMCase & CMCase Specific Custom Fields"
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
	
	public class TriggerEnable_TriggerDirection : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name)
		{
			_enabled = (name.Equals("TriggerEnable") || name.Equals("TriggerDirection"));
		}

		public TriggerEnable_TriggerDirection() { _guid = Guid.NewGuid(); }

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
				Unit = "",
				Prefix = UnitPrefix.None,
				Value = 0,
				Description = "Disable Trigger",
				DataType = Aemulus.Tech.Flow.DataType.Int32
			};
			_library.Add("0: Disable", condDisable);

			FlowValidationCustomProperty condEnable = new FlowValidationCustomProperty
			{
				Unit = "",
				Prefix = UnitPrefix.None,
				Value = 1,
				Description = "Enable Trigger",
				DataType = Aemulus.Tech.Flow.DataType.Int32
			};
			_library.Add("1: Enable", condEnable);

			return _library;
		}
	}
	#endregion

	#region "RFCase Specific Custom Fields"
	public class SourceChannel : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name) { _enabled = name.StartsWith("SourceChannel"); } 
		public SourceChannel() { _guid = Guid.NewGuid(); }
		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "SourceChannel"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
			List<string> amapMaps = new List<string>();
			string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;

			if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
			{
				try
				{
					Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);

					foreach (string rsrcAlias in RsrcManager.MapNames)
					{
						Aemulus.Hardware.Resource hwRsrc = RsrcManager.ResolveResource(rsrcAlias)[0];

						// Filter: Only include if Type is "CH"
						if (hwRsrc.Type == "CH")
						{
							if (!amapMaps.Contains(rsrcAlias)) amapMaps.Add(rsrcAlias);
						}
					}
				}
				catch (Exception ex) { MessageBox.Show("Error parsing AMAP: " + ex.Message, "AMAP Parsing Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			}

			foreach (string alias in amapMaps)
			{
				_library.Add(alias, new FlowValidationCustomProperty { Value = alias, Description = "Channel Resource", DataType = Aemulus.Tech.Flow.DataType.String });
			}
			return _library;
		}
	}

	public class MeasureChannel : IValidationCustomField 
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name) { _enabled = name.StartsWith("MeasureChannel"); } 
		public MeasureChannel() { _guid = Guid.NewGuid(); }
		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "MeasureChannel"; } } 
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
			List<string> amapMaps = new List<string>();
			string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;

			if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
			{
				try
				{
					Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);

					foreach (string rsrcAlias in RsrcManager.MapNames)
					{
						Aemulus.Hardware.Resource hwRsrc = RsrcManager.ResolveResource(rsrcAlias)[0];

						// Filter: Only include if Type is "CH"
						if (hwRsrc.Type == "CH")
						{
							if (!amapMaps.Contains(rsrcAlias)) amapMaps.Add(rsrcAlias);
						}
					}
				}
				catch (Exception ex) { MessageBox.Show("Error parsing AMAP: " + ex.Message, "AMAP Parsing Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			}

			foreach (string alias in amapMaps)
			{
				_library.Add(alias, new FlowValidationCustomProperty { Value = alias, Description = "Channel Resource", DataType = Aemulus.Tech.Flow.DataType.String });
			}
			return _library;
		}
	}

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

	public class ModuleAliasVSG : IValidationCustomField
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name) { _enabled = name.StartsWith("ModuleAliasVSG"); }
		public ModuleAliasVSG() { _guid = Guid.NewGuid(); }
		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "ModuleAliasVSG"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
			List<string> amapMaps = new List<string>();
			string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;

			if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
			{
				try
				{
					Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);

					foreach (string rsrcAlias in RsrcManager.MapNames)
					{
						Aemulus.Hardware.Resource hwRsrc = RsrcManager.ResolveResource(rsrcAlias)[0];
						
						if (hwRsrc.Type == "VSG")
						{
							if (!amapMaps.Contains(rsrcAlias)) amapMaps.Add(rsrcAlias);
						}
					}
				}
				catch (Exception ex) { MessageBox.Show("Error parsing AMAP: " + ex.Message, "AMAP Parsing Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			}

			foreach (string alias in amapMaps)
			{
				_library.Add(alias, new FlowValidationCustomProperty { Value = alias, Description = "VSG Resource", DataType = Aemulus.Tech.Flow.DataType.String });
			}
			return _library;
		}
	}

	public class ModuleAliasVSA : IValidationCustomField 
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name) { _enabled = name.Equals("ModuleAliasVSA"); }
		public ModuleAliasVSA() { _guid = Guid.NewGuid(); }
		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "ModuleAliasVSA"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
			List<string> amapMaps = new List<string>();
			string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;

			if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
			{
				try
				{
					Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);

					foreach (string rsrcAlias in RsrcManager.MapNames)
					{
						Aemulus.Hardware.Resource hwRsrc = RsrcManager.ResolveResource(rsrcAlias)[0];
						
						if (hwRsrc.Type == "VSA")
						{
							if (!amapMaps.Contains(rsrcAlias)) amapMaps.Add(rsrcAlias);
						}
					}
				}
				catch (Exception ex) { MessageBox.Show("Error parsing AMAP: " + ex.Message, "AMAP Parsing Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			}

			foreach (string alias in amapMaps)
			{
				_library.Add(alias, new FlowValidationCustomProperty { Value = alias, Description = "VSA Resource", DataType = Aemulus.Tech.Flow.DataType.String });
			}
			return _library;
		}
	}

	public class DmModuleAlias : IValidationCustomField 
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name) { _enabled = name.Equals("DmModuleAlias"); }
		public DmModuleAlias() { _guid = Guid.NewGuid(); }
		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "DmModuleAlias"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
			List<string> amapMaps = new List<string>();
			string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;

			if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
			{
				try
				{
					Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);

					foreach (string rsrcAlias in RsrcManager.MapNames)
					{
						Aemulus.Hardware.Resource hwRsrc = RsrcManager.ResolveResource(rsrcAlias)[0];

						// Filter: Include if Type starts with "DM"
						if (hwRsrc.Type != null && hwRsrc.Type.StartsWith("DM"))
						{
							if (!amapMaps.Contains(rsrcAlias)) amapMaps.Add(rsrcAlias);
						}
					}
				}
				catch (Exception ex) { MessageBox.Show("Error parsing AMAP: " + ex.Message, "AMAP Parsing Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			}

			foreach (string alias in amapMaps)
			{
				_library.Add(alias, new FlowValidationCustomProperty { Value = alias, Description = "DM Module Resource", DataType = Aemulus.Tech.Flow.DataType.String });
			}
			return _library;
		}
	}

	public class ModuleAliasDM : IValidationCustomField 
	{
		private Guid _guid;
		private bool _enabled = true;

		public void OnRowInitialize(string name) { _enabled = name.Equals("ModuleAliasDM"); }
		public ModuleAliasDM() { _guid = Guid.NewGuid(); }
		public ValidationDataType DataType { get { return ValidationDataType.Value; } }
		public bool Enabled { get { return _enabled; } set { _enabled = true; } }
		public Guid GUID { get { return _guid; } }
		public ValidationItemType ItemType { get { return ValidationItemType.Condition; } }
		public string Name { get { return "ModuleAliasDM"; } }
		public bool UseNameAutoFill { get { return true; } }

		public Dictionary<string, string> GetValues(string FlowName) { return new Dictionary<string, string>(); }

		public Dictionary<string, FlowValidationCustomProperty> GetCustomFieldValues(string flowName, FlowValidationCustomProperty condition, string methodname)
		{
			Dictionary<string, FlowValidationCustomProperty> _library = new Dictionary<string, FlowValidationCustomProperty>();
			List<string> amapMaps = new List<string>();
			string amapfiledirectory = FT_TestConditionManager.GlobalAmapFilePath;

			if (!string.IsNullOrEmpty(amapfiledirectory) && File.Exists(amapfiledirectory))
			{
				try
				{
					Aemulus.Hardware.ResourceManager RsrcManager = new Aemulus.Hardware.ResourceManager(amapfiledirectory, 0, 0);

					foreach (string rsrcAlias in RsrcManager.MapNames)
					{
						Aemulus.Hardware.Resource hwRsrc = RsrcManager.ResolveResource(rsrcAlias)[0];

						// Filter: Include if Type starts with "DM"
						if (hwRsrc.Type != null && hwRsrc.Type.StartsWith("DM"))
						{
							if (!amapMaps.Contains(rsrcAlias)) amapMaps.Add(rsrcAlias);
						}
					}
				}
				catch (Exception ex) { MessageBox.Show("Error parsing AMAP: " + ex.Message, "AMAP Parsing Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			}

			foreach (string alias in amapMaps)
			{
				_library.Add(alias, new FlowValidationCustomProperty { Value = alias, Description = "DM Module Resource", DataType = Aemulus.Tech.Flow.DataType.String });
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

/*
 * [2026-08-25][Zhi Kean, v1.0.0.0]
 * Initial release for RF test library REV2P0, mirrored from 5600 Validator v1.0.3.1
 * 
 */
