using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using Aemulus.Tech.Flow;

namespace Aemulus.WSH5600.TestConditionValidator.OVT.CP
{
    public partial class VIMonitorTriggerPanel : Form
    {
        public TestConditionValidator _TestConditionValidator;
        public AFlowItem _currentFlowItem;
        public bool isdetectedanyPinMapEnable = false;

        public VIMonitorTriggerPanel(TestConditionValidator _validator)
        {
            InitializeComponent();
            _TestConditionValidator = _validator;
            _currentFlowItem = _validator._conditionObj.CurrentFlowItem;
            this.lblTestItemName.Text = _validator._conditionObj.ParentFullName;

            if (_currentFlowItem != null)
            {
                int subitemindex = 0;
                bool isconfigureSTART = false;
                foreach (AFlowSubItem subFlowItem in _currentFlowItem.SubItems)
                {
                    if (subFlowItem.Data.GetType() == typeof(ControlStep))
                    {
                        AFlowStep _flostep = (AFlowStep)((TestItem)_currentFlowItem).FlowSteps[subFlowItem.Name.ToString()];
                        if (_currentFlowItem.SubItems.GetIndexOf(subFlowItem) != (_currentFlowItem.SubItems.Count - 1))
                        {
                            if (!((ManagedLoader)_flostep.Loader).MethodName.Contains("seq_ChiliHalfPinTestMode") && !((ManagedLoader)_flostep.Loader).MethodName.Contains("seq_ChiliFullPinTestMode") &&
                                !((ManagedLoader)_flostep.Loader).MethodName.Contains("seq_ChiliModeImage") &&
                                !((ManagedLoader)_flostep.Loader).MethodName.Contains("seq_AM500xDPSFIMVControl") && !((ManagedLoader)_flostep.Loader).MethodName.Contains("seq_AM500xDPSFVMIControl") && !isconfigureSTART)
                            {
                                dgvViMonitor.Rows.Add(Properties.Resources.ControlStep, _flostep.DisplayID, true, false);
                                if(_currentFlowItem.SubItems.GetIndexOf(subFlowItem) != -1)
                                    this.dgvViMonitor.Rows[_currentFlowItem.SubItems.GetIndexOf(subFlowItem)].Cells["StartTriggering"].Style.BackColor = Color.Red;
                                else
                                    this.dgvViMonitor.Rows[subitemindex].Cells["StartTriggering"].Style.BackColor = Color.Red;
                                isconfigureSTART = true;
                            }
                            else
                            {
                                dgvViMonitor.Rows.Add(Properties.Resources.ControlStep, _flostep.DisplayID, false, false);
                            }
                        }
                        else
                        {
                            dgvViMonitor.Rows.Add(Properties.Resources.ControlStep, _flostep.DisplayID, false, true);
                            if (_currentFlowItem.SubItems.GetIndexOf(subFlowItem) != -1)
                                this.dgvViMonitor.Rows[_currentFlowItem.SubItems.GetIndexOf(subFlowItem)].Cells["StopTriggering"].Style.BackColor = Color.Red;
                            else
                                this.dgvViMonitor.Rows[subitemindex].Cells["StopTriggering"].Style.BackColor = Color.Red;
                        }
                    }
                    else if (subFlowItem.Data.GetType() == typeof(TestStep))
                    {
                        TestStep _teststep = (TestStep)((TestItem)_currentFlowItem).FlowSteps[subFlowItem.Name.ToString()];
                        if (_currentFlowItem.SubItems.GetIndexOf(subFlowItem) != (_currentFlowItem.SubItems.Count - 1))
                        {
                            if (isconfigureSTART)
                            {
                                dgvViMonitor.Rows.Add(Properties.Resources.TestStep, _teststep.TestParameter.DisplayID, false, false);
                            }
                            else
                            {
                                dgvViMonitor.Rows.Add(Properties.Resources.TestStep, _teststep.TestParameter.DisplayID, true, false);
                                if (_currentFlowItem.SubItems.GetIndexOf(subFlowItem) != -1)
                                    this.dgvViMonitor.Rows[_currentFlowItem.SubItems.GetIndexOf(subFlowItem)].Cells["StartTriggering"].Style.BackColor = Color.Red;
                                else
                                    this.dgvViMonitor.Rows[subitemindex].Cells["StartTriggering"].Style.BackColor = Color.Red;
                            }
                        }
                        else
                        {
                            dgvViMonitor.Rows.Add(Properties.Resources.TestStep, _teststep.TestParameter.DisplayID, false, true);
                            if (_currentFlowItem.SubItems.GetIndexOf(subFlowItem) != -1)
                                this.dgvViMonitor.Rows[_currentFlowItem.SubItems.GetIndexOf(subFlowItem)].Cells["StopTriggering"].Style.BackColor = Color.Red;
                            else
                                this.dgvViMonitor.Rows[subitemindex].Cells["StopTriggering"].Style.BackColor = Color.Red;
                        }
                    }
                    else if (subFlowItem.Data.GetType() == typeof(TestParameter))
                    {
                        TestParameter _tp = (TestParameter)((TestItem)_currentFlowItem).TestParameters[subFlowItem.Name.ToString()];
                        if (_currentFlowItem.SubItems.GetIndexOf(subFlowItem) != (_currentFlowItem.SubItems.Count - 1))
                        {
                            if (isconfigureSTART)
                            {
                                dgvViMonitor.Rows.Add(Properties.Resources.TestParameter, _tp.DisplayID, false, false);
                            }
                            else
                            {
                                dgvViMonitor.Rows.Add(Properties.Resources.TestParameter, _tp.DisplayID, true, false);
                                if (_currentFlowItem.SubItems.GetIndexOf(subFlowItem) != -1)
                                    this.dgvViMonitor.Rows[_currentFlowItem.SubItems.GetIndexOf(subFlowItem)].Cells["StartTriggering"].Style.BackColor = Color.Red;
                                else
                                    this.dgvViMonitor.Rows[subitemindex].Cells["StartTriggering"].Style.BackColor = Color.Red;
                            }
                        }
                        else
                        {
                            dgvViMonitor.Rows.Add(Properties.Resources.TestParameter, _tp.DisplayID, false, true);
                            if (_currentFlowItem.SubItems.GetIndexOf(subFlowItem) != -1)
                                this.dgvViMonitor.Rows[_currentFlowItem.SubItems.GetIndexOf(subFlowItem)].Cells["StopTriggering"].Style.BackColor = Color.Red;
                            else
                                this.dgvViMonitor.Rows[subitemindex].Cells["StopTriggering"].Style.BackColor = Color.Red;
                        }
                    }
                    subitemindex++;
                }
                this.dgvViMonitor.Rows[subitemindex - 1].Cells["StopTriggering"].Value = true;
                this.dgvViMonitor.Rows[subitemindex - 1].Cells["StopTriggering"].Style.BackColor = Color.Red;

                //20230421, LKL added to cater Pattern Cycle/Line Triggering scheme for VI monitor in the RunPatternTestPattern method 
                if (_TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_DM500xRunPatternTestPatternAcquireFailCount") ||
                    _TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_DM500xRunPatternAcquireFailCount") ||
                    _TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_DM500xRunPatternTestPattern") ||
                    _TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_AM500xDM500xRunPatternTestPatternIDDQ") ||
                    _TestConditionValidator._conditionObj.ParentMethodName.Contains("JarvisImage"))
                {
                    numUpDown_Start.Enabled = true;
                    numUpDown_End.Enabled = false;
                    this.cbStartVectorInPattern.Enabled = true;
                    this.cbStopVectorInPattern.Enabled = true;
                    Dictionary<string, string> pinmaplibrary = new Dictionary<string, string>();
                    pinmaplibrary = _TestConditionValidator.GetAMPinValues(_TestConditionValidator._conditionObj.FlowName);
                    foreach (KeyValuePair<string, string> kvp in pinmaplibrary)
                    {
                        dgvpinmap.Rows.Add(kvp.Key, kvp.Value.Split('=')[0], false);
                    }

                    pinmaplibrary = _TestConditionValidator.GetDMPinValues(_TestConditionValidator._conditionObj.FlowName);
                    foreach (KeyValuePair<string, string> kvp in pinmaplibrary)
                    {
                        dgvpinmap.Rows.Add(kvp.Key, kvp.Value.Split('=')[0], false);
                    }
                }
                else
                {
                    dgvpinmap.Enabled = false;
                    numUpDown_Start.Enabled = false;
                    numUpDown_End.Enabled = false;
                    this.cbStartVectorInPattern.Enabled = false;
                    this.cbStopVectorInPattern.Enabled = false;
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentFlowItem != null)
                {
                    XmlWriterSettings settings = new XmlWriterSettings();
                    settings.Indent = true;
                    settings.IndentChars = "\t";
                    XmlWriter config_W = XmlWriter.Create(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + _TestConditionValidator._conditionObj.FlowName + "\\" + _TestConditionValidator._conditionObj.FlowName + "\\RTPlotter\\" + _TestConditionValidator._conditionObj.CurrentFlowItem.DisplayID + "." + _TestConditionValidator._conditionObj.ParentName + ".xml", settings);
                    config_W.WriteStartElement("VIMonitorTriggering");
                    config_W.WriteStartElement("TriggerSTARTMeasure");
                    foreach (DataGridViewRow row in dgvViMonitor.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells["StartTriggering"].Value))
                        {
                            config_W.WriteAttributeString("ID", row.Cells["SubItem"].Value.ToString());
                            break;
                        }
                    }
                    config_W.WriteEndElement();
                    config_W.WriteStartElement("TriggerSTOPMeasure");
                    foreach (DataGridViewRow row in dgvViMonitor.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells["StopTriggering"].Value))
                        {
                            config_W.WriteAttributeString("ID", row.Cells["SubItem"].Value.ToString());
                            break;
                        }
                    }
                    config_W.WriteEndElement();

                    //2023, LKL added to cater pattern trigger
                    if (_TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_DM500xRunPatternTestPatternAcquireFailCount") ||
                        _TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_DM500xRunPatternAcquireFailCount") ||
                        _TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_DM500xRunPatternTestPattern") ||
                        _TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_AM500xDM500xRunPatternTestPatternIDDQ") ||
                         _TestConditionValidator._conditionObj.ParentMethodName.Contains("JarvisImage"))
                    {
                        foreach (DataGridViewRow row in dgvpinmap.Rows)
                        {
                            if (Convert.ToBoolean(row.Cells["Selection"].Value))
                            {
                                this.isdetectedanyPinMapEnable = true;
                                break;
                            }
                        }
                        if (this.isdetectedanyPinMapEnable)
                        {
                            config_W.WriteStartElement("VectorTrigger");
                            foreach (DataGridViewRow row in dgvpinmap.Rows)
                            {
                                if (Convert.ToBoolean(row.Cells["Selection"].Value))
                                {
                                    config_W.WriteStartElement("Resource");
                                    config_W.WriteAttributeString("PinMap", row.Cells["PinMap"].Value.ToString());
                                    config_W.WriteAttributeString("ResourceType", row.Cells["Resource"].Value.ToString());
                                    config_W.WriteAttributeString("StartVectorInPattern", cbStartVectorInPattern.Checked.ToString());
                                    config_W.WriteAttributeString("StartVectorLines", numUpDown_Start.Value.ToString());
                                    config_W.WriteAttributeString("StopVectorInPattern", cbStopVectorInPattern.Checked.ToString());
                                    config_W.WriteAttributeString("StopVectorLines", numUpDown_End.Value.ToString());
                                    config_W.WriteEndElement();
                                }
                            }
                            config_W.WriteEndElement();
                        }
                    }
                    config_W.WriteEndElement();
                    config_W.Flush();
                    config_W.Close();

                    XmlWriter config_W_ti = XmlWriter.Create(@"C:\Aemulus\techFlow3\Projects\VSProjects\SampleProfile\" + _TestConditionValidator._conditionObj.FlowName + "\\" + _TestConditionValidator._conditionObj.FlowName + "\\RTPlotter\\" + _TestConditionValidator._conditionObj.CurrentFlowItem.DisplayID + ".xml", settings);
                    config_W_ti.WriteStartElement("VIMonitorTriggering");
                    config_W_ti.WriteStartElement("TriggerSTARTMeasure");
                    foreach (DataGridViewRow row in dgvViMonitor.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells["StartTriggering"].Value))
                        {
                            config_W_ti.WriteAttributeString("ID", row.Cells["SubItem"].Value.ToString());
                            break;
                        }
                    }
                    config_W_ti.WriteEndElement();
                    config_W_ti.WriteStartElement("TriggerSTOPMeasure");
                    foreach (DataGridViewRow row in dgvViMonitor.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells["StopTriggering"].Value))
                        {
                            config_W_ti.WriteAttributeString("ID", row.Cells["SubItem"].Value.ToString());
                            break;
                        }
                    }
                    config_W_ti.WriteEndElement();

                    //2023, LKL added to cater pattern trigger
                    if (_TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_DM500xRunPatternTestPatternAcquireFailCount") ||
                        _TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_DM500xRunPatternAcquireFailCount") ||
                        _TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_DM500xRunPatternTestPattern") ||
                        _TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_AM500xDM500xRunPatternTestPatternIDDQ") ||
                         _TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_AM500xDM500xRunPatternTestPatternIDDQ") ||
                          _TestConditionValidator._conditionObj.ParentMethodName.Contains("JarvisImage"))
                    {
                        foreach (DataGridViewRow row in dgvpinmap.Rows)
                        {
                            if (Convert.ToBoolean(row.Cells["Selection"].Value))
                            {
                                this.isdetectedanyPinMapEnable = true;
                                break;
                            }
                        }
                        if(!this.isdetectedanyPinMapEnable)
                        {
                            MessageBox.Show("Please select at least a pin map in Pattern Scope Trigger Setup in Run Pattern Test Pattern component!", "VI Monitor Trigger Setup [Error]", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        if (this.isdetectedanyPinMapEnable)
                        {
                            config_W_ti.WriteStartElement("VectorTrigger");
                            foreach (DataGridViewRow row in dgvpinmap.Rows)
                            {
                                if (Convert.ToBoolean(row.Cells["Selection"].Value))
                                {
                                    config_W_ti.WriteStartElement("Resource");
                                    config_W_ti.WriteAttributeString("PinMap", row.Cells["PinMap"].Value.ToString());
                                    config_W_ti.WriteAttributeString("ResourceType", row.Cells["Resource"].Value.ToString());
                                    config_W_ti.WriteAttributeString("StartVectorInPattern", cbStartVectorInPattern.Checked.ToString());
                                    config_W_ti.WriteAttributeString("StartVectorLines", numUpDown_Start.Value.ToString());
                                    config_W_ti.WriteAttributeString("StopVectorInPattern", cbStopVectorInPattern.Checked.ToString());
                                    config_W_ti.WriteAttributeString("StopVectorLines", numUpDown_End.Value.ToString());
                                    config_W_ti.WriteEndElement();
                                }
                            }
                            config_W_ti.WriteEndElement();
                        }
                    }
                    config_W_ti.WriteEndElement();
                    config_W_ti.Flush();
                    config_W_ti.Close();
                    _TestConditionValidator._vimonitorhandler.Remove(_TestConditionValidator._conditionObj.ParentFullName);
                }
            }
            catch(XmlException ex)
            {
                MessageBox.Show("Error occurred when save triggering settings to the setting file for Test Item [" + _TestConditionValidator._conditionObj.ParentFullName + "].\nRun time exception = " + ex.Message.ToString(), "VI Monitor Trigger Setup [Error]", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (_TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_DM500xRunPatternTestPatternAcquireFailCount") ||
                    _TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_DM500xRunPatternAcquireFailCount") ||
                    _TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_DM500xRunPatternTestPattern") ||
                    _TestConditionValidator._conditionObj.ParentMethodName.Contains("seq_AM500xDM500xRunPatternTestPatternIDDQ") ||
                     _TestConditionValidator._conditionObj.ParentMethodName.Contains("JarvisImage"))
            {
                if (this.isdetectedanyPinMapEnable)
                {
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _TestConditionValidator._vimonitorhandler.Remove(_TestConditionValidator._conditionObj.ParentFullName);
            this.Close();
        }

        private void dgvViMonitor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int startstop_index = 0;
            if(e.ColumnIndex == 2)
            {
                for(int j = 0; j < dgvViMonitor.Rows.Count; j++)
                {
                    if(j != e.RowIndex)
                    {
                        this.dgvViMonitor.Rows[j].Cells["StartTriggering"].Value = false;
                        this.dgvViMonitor.Rows[j].Cells["StartTriggering"].Style.BackColor = this.dgvViMonitor.Rows[j].Cells["SubItem"].Style.BackColor;
                    }
                }
                for (int q = 0; q < dgvViMonitor.Rows.Count; q++)
                {
                    if (Convert.ToBoolean(this.dgvViMonitor.Rows[q].Cells["StopTriggering"].Value))
                    {
                        startstop_index = q;
                        break;
                    }
                }
                if (e.RowIndex > startstop_index)
                {
                    this.dgvViMonitor.Rows[e.RowIndex].Cells["StartTriggering"].Value = CheckState.Unchecked;
                    this.dgvViMonitor.Rows[startstop_index].Cells["StartTriggering"].Value = true;
                    this.dgvViMonitor.UpdateCellValue(e.ColumnIndex, e.RowIndex);
                    this.dgvViMonitor.RefreshEdit();
                }
            }
            if (e.ColumnIndex == 3)
            {
                for (int j = 0; j < dgvViMonitor.Rows.Count; j++)
                {
                    if (j != e.RowIndex)
                    {
                        this.dgvViMonitor.Rows[j].Cells["StopTriggering"].Value = false;
                        this.dgvViMonitor.Rows[j].Cells["StopTriggering"].Style.BackColor = this.dgvViMonitor.Rows[j].Cells["SubItem"].Style.BackColor;
                    }
                }
                for (int q = 0; q < dgvViMonitor.Rows.Count; q++)
                {
                    if (Convert.ToBoolean(this.dgvViMonitor.Rows[q].Cells["StartTriggering"].Value))
                    {
                        startstop_index = q;
                        break;
                    }
                }
                if (e.RowIndex < startstop_index)
                {
                    this.dgvViMonitor.Rows[e.RowIndex].Cells["StopTriggering"].Value = CheckState.Unchecked;
                    this.dgvViMonitor.Rows[startstop_index].Cells["StopTriggering"].Value = true;
                    this.dgvViMonitor.UpdateCellValue(e.ColumnIndex, e.RowIndex);
                    this.dgvViMonitor.RefreshEdit();
                }
            }
        }

        private void dgvViMonitor_CellEditEnd(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2)
            {
                if (Convert.ToBoolean(this.dgvViMonitor.Rows[e.RowIndex].Cells["StartTriggering"].Value))
                {
                    this.dgvViMonitor.Rows[e.RowIndex].Cells["StartTriggering"].Style.BackColor = Color.Red;
                }
                else
                {
                    this.dgvViMonitor.Rows[e.RowIndex].Cells["StartTriggering"].Style.BackColor = this.dgvViMonitor.Rows[e.RowIndex].Cells["SubItem"].Style.BackColor;
                }
            }
            if (e.ColumnIndex == 3)
            {
                if (Convert.ToBoolean(this.dgvViMonitor.Rows[e.RowIndex].Cells["StopTriggering"].Value))
                {
                    this.dgvViMonitor.Rows[e.RowIndex].Cells["StopTriggering"].Style.BackColor = Color.Red;
                }
                else
                {
                    this.dgvViMonitor.Rows[e.RowIndex].Cells["StopTriggering"].Style.BackColor = this.dgvViMonitor.Rows[e.RowIndex].Cells["SubItem"].Style.BackColor;
                }
            }
        }

        private void dgvpinmap_CellEditEnd(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2)
            {
                if (Convert.ToBoolean(this.dgvpinmap.Rows[e.RowIndex].Cells["Selection"].Value))
                {
                    this.dgvpinmap.Rows[e.RowIndex].Cells["Selection"].Style.BackColor = Color.Green;
                    foreach (DataGridViewRow row in dgvpinmap.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells["Selection"].Value))
                        {
                            if(row.Cells["Resource"].Value.ToString() != this.dgvpinmap.Rows[e.RowIndex].Cells["Resource"].Value.ToString())
                            {
                                MessageBox.Show("Invalid resource selection.\n\nVI Monitor supported DPS or DPE signal type scope at one time only due to different module sampling interval for both DPS and DPE", "VI Monitor Trigger Setup [Error]", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                this.dgvpinmap.Rows[e.RowIndex].Cells["Selection"].Style.BackColor = this.dgvpinmap.Rows[e.RowIndex].Cells["PinMap"].Style.BackColor;
                                this.dgvpinmap.Rows[e.RowIndex].Cells["Selection"].Value = false;
                            }
                        }
                    }
                }
                else
                {
                    this.dgvpinmap.Rows[e.RowIndex].Cells["Selection"].Style.BackColor = this.dgvpinmap.Rows[e.RowIndex].Cells["PinMap"].Style.BackColor;
                }
            }
        }

        private void cbStartVectorInPattern_CheckedChanged(object sender, EventArgs e)
        {
            if(cbStartVectorInPattern.Checked)
            {
                this.numUpDown_Start.Enabled = true;
            }
            else
            {
                this.numUpDown_Start.Enabled = false;
            }
        }

        private void cbStopVectorInPattern_CheckedChanged(object sender, EventArgs e)
        {
            if(cbStopVectorInPattern.Checked)
            {
                this.numUpDown_End.Enabled = true;
            }
            else
            {
                this.numUpDown_End.Enabled = false;
            }
        }
    }
}
