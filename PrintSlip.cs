using PackingApplication.Constants;
using PackingApplication.Helper;
using PackingApplication.Models.CommonEntities;
using PackingApplication.Models.RequestEntities;
using PackingApplication.Models.ResponseEntities;
using PackingApplication.Services;
using PdfiumViewer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;

namespace PackingApplication
{
    public partial class PrintSlip : Form
    {
        private static Logger Log = Logger.GetLogger();
        private bool isFormReady = false;
        string packingType;
        MasterService _masterService = new MasterService();
        bool suppressEvents = false;
        private System.Windows.Forms.Label lblLoading;
        PackingService _packingService = new PackingService();
        CommonMethod _cmethod = new CommonMethod();
        GetProductionListForPrint getBoxListRequest = new GetProductionListForPrint();
        List<ProductionResponse> packingList = new List<ProductionResponse>();
        ProductionPrintSlipRequest slipRequest = new ProductionPrintSlipRequest();
        string reportServer = ConfigurationManager.AppSettings["reportServer"];
        string reportPath = ConfigurationManager.AppSettings["reportPath"];
        string UserName = ConfigurationManager.AppSettings["UserName"];
        string Password = ConfigurationManager.AppSettings["Password"];
        string Domain = ConfigurationManager.AppSettings["Domain"];
        private int finYearId = 0;
        ProductionResponse startBox = new ProductionResponse();
        public PrintSlip()
        {
            Log.writeMessage("PrintSlip - Start : " + DateTime.Now);

            InitializeComponent();
            ApplyFonts();
            finYearId = SessionManager.FinYearId;

            // Set allowed range
            dateTimePicker1.MinDate = SessionManager.StartDate;
            dateTimePicker1.MaxDate = SessionManager.EndDate;

            dateTimePicker2.MinDate = SessionManager.StartDate;
            dateTimePicker2.MaxDate = SessionManager.EndDate;

            lblLoading = CommonMethod.InitializeLoadingLabel(this);

            _cmethod.SetButtonBorderRadius(this.findbtn, 8);
            _cmethod.SetButtonBorderRadius(this.cancelbtn, 8);
            _cmethod.SetButtonBorderRadius(this.selectbtn, 8);
            _cmethod.SetButtonBorderRadius(this.unselectbtn, 8);
            _cmethod.SetButtonBorderRadius(this.printbtn, 8);
            _cmethod.SetButtonBorderRadius(this.previewbtn, 8);

            Log.writeMessage("PrintSlip - End : " + DateTime.Now);
        }

        private void PrintSlipForm_Load(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip PrintSlipForm_Load - Start : " + DateTime.Now);

            LoadDropdowns();

            dateTimePicker1.Value = DateTimeHelper.GetDateTime();
            dateTimePicker2.Value = DateTimeHelper.GetDateTime();
            getBoxListRequest.StartDate = dateTimePicker1.Value.ToShortDateString();
            getBoxListRequest.EndDate = dateTimePicker2.Value.ToShortDateString();

            isFormReady = true;

            Log.writeMessage("PrintSlip PrintSlipForm_Load - Start : " + DateTime.Now);
        }

        private void LoadDropdowns()
        {
            Log.writeMessage("PrintSlip LoadDropdowns - Start : " + DateTime.Now);

            var deptList = new List<SubDepartmentResponse>();
            deptList.Insert(0, new SubDepartmentResponse { SubDepartmentId = 0, SubDepartmentName = "Select SubDept" });
            DeptList.DataSource = deptList;
            DeptList.DisplayMember = "SubDepartmentName";
            DeptList.ValueMember = "SubDepartmentId";
            DeptList.SelectedIndex = 0;

            var packingTypeList = new List<string>();
            packingTypeList = getPackingTypeList().Result;
            PackingTypeList.DataSource = packingTypeList;
            PackingTypeList.SelectedIndex = 0;
            PackingTypeList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            PackingTypeList.AutoCompleteSource = AutoCompleteSource.ListItems;

            var sboxList = new List<ProductionResponse>();
            sboxList.Insert(0, new ProductionResponse { ProductionId = 0, BoxNoFmtd = "Select Start Box" });
            StartBoxList.DataSource = sboxList;
            StartBoxList.DisplayMember = "BoxNoFmtd";
            StartBoxList.ValueMember = "ProductionId";
            StartBoxList.SelectedIndex = 0;

            var eboxList = new List<ProductionResponse>();
            eboxList.Insert(0, new ProductionResponse { ProductionId = 0, BoxNoFmtd = "Select End Box" });
            EndBoxList.DataSource = eboxList;
            EndBoxList.DisplayMember = "BoxNoFmtd";
            EndBoxList.ValueMember = "ProductionId";
            EndBoxList.SelectedIndex = 0;

            Log.writeMessage("PrintSlip LoadDropdowns - End : " + DateTime.Now);
        }

        public void SetPackingType()
        {
            packingType = SessionManager.MenuName.Replace("Packing", "").Trim();

            int index = PackingTypeList.Items.IndexOf(packingType);

            if (index >= 0)
            {
                PackingTypeList.SelectedIndex = index;
                getBoxListRequest.PackingType = packingType;
            }
        }

        private void ApplyFonts()
        {
            Log.writeMessage("PrintSlip ApplyFonts - Start : " + DateTime.Now);

            this.department.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.packingtype.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.startbox.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.endbox.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.startdate.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.enddate.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.dateTimePicker1.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.dateTimePicker2.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.DeptList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.PackingTypeList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.StartBoxList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.EndBoxList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.prcompany.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.prowner.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.prdate.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.pruser.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.prhindi.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.prwtps.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.prqrcode.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.prtwist.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.findbtn.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.cancelbtn.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.unselectbtn.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.selectbtn.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.printbtn.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.Font = FontManager.GetFont(9F, FontStyle.Bold);

            Log.writeMessage("POY ApplyFonts - End : " + DateTime.Now);
        }

        private async Task<List<string>> getPackingTypeList()
        {
            Log.writeMessage("PrintSlip getPackingTypeList - Start : " + DateTime.Now);

            var getPackingType = new List<string>
            {
                "Select Packing Type",
                "POY",
                "DTY",
                "BCF",
                "CablingHeatSet",
                "Chips"
            };

            Log.writeMessage("PrintSlip getPackingTypeList - End : " + DateTime.Now);

            return getPackingType;
        }

        private void PackingTypeList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("PrintSlip PackingTypeList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                PackingTypeList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                PackingTypeList.DroppedDown = false;
            }

            Log.writeMessage("PrintSlip PackingTypeList_KeyDown - End : " + DateTime.Now);
        }

        private void ComboBox_Leave(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip ComboBox_Leave - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cmb = sender as System.Windows.Forms.ComboBox;
            string typedText = cmb.Text.Trim();

            if (string.IsNullOrEmpty(typedText))
            {
                cmb.SelectedIndex = -1;
                return;
            }
            int index = cmb.FindStringExact(typedText);

            if (index >= 0)
            {
                cmb.SelectedIndex = index;
            }
            else
            {
                // Optionally clear or handle custom entry
                cmb.SelectedIndex = 0;
            }

            Log.writeMessage("PrintSlip ComboBox_Leave - End : " + DateTime.Now);
        }

        private void PackingTypeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip PackingTypeList_SelectedIndexChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (PackingTypeList.SelectedValue != null)
            {
                var PackingType = PackingTypeList.SelectedValue.ToString();
                packingType = PackingTypeList.SelectedValue.ToString();
                getBoxListRequest.PackingType = packingType == "POY" ? "POY" : packingType == "DTY" ? "DTY" : packingType == "BCF" ? "BCF" : packingType == "CablingHeatSet" ? "CHS" : "CHIPS";
                prtwist.Enabled = (getBoxListRequest.PackingType == "DTY" || getBoxListRequest.PackingType == "CHIPS") ? true : false;
                prtwist.Checked = (getBoxListRequest.PackingType == "DTY" || getBoxListRequest.PackingType == "CHIPS") ? true : false;
                var deptList = new List<SubDepartmentResponse>();
                deptList.Insert(0, new SubDepartmentResponse { SubDepartmentId = 0, SubDepartmentName = "Select SubDept" });
                DeptList.DataSource = deptList;
                DeptList.DisplayMember = "SubDepartmentName";
                DeptList.ValueMember = "SubDepartmentId";
                DeptList.SelectedIndex = 0;
                getBoxListRequest.SubDeptId = 0;
                DeptList.SelectedValue = 0;
            }

            Log.writeMessage("PrintSlip PackingTypeList_SelectedIndexChanged - End : " + DateTime.Now);
        }

        private async void DeptList_SelectedIndexChanged(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip DeptList_SelectedIndexChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (suppressEvents) return;

            if (DeptList.SelectedIndex <= 0)
            {
                getBoxListRequest.SubDeptId = 0;
                return;
            }
            suppressEvents = true;
            lblLoading.Visible = true;
            try
            {
                if (DeptList.SelectedValue != null)
                {
                    SubDepartmentResponse selectedDepartment = (SubDepartmentResponse)DeptList.SelectedItem;
                    getBoxListRequest.SubDeptId = selectedDepartment.SubDepartmentId;
                }
            }
            finally
            {
                lblLoading.Visible = false;
                suppressEvents = false;
            }

            Log.writeMessage("PrintSlip DeptList_SelectedIndexChanged - Start : " + DateTime.Now);
        }

        private void DeptList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip DeptList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= DeptList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;
                getBoxListRequest.SubDeptId = 0;

                cb.TextUpdate += DeptList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                //DeptList.Items.Clear();
                packingType = packingType == "CablingHeatSet" ? "CHS" : packingType;
                var deptList = _masterService.GetDepartmentList(packingType, typedText, null).Result.OrderBy(x => x.SubDepartmentName).ToList();

                deptList.Insert(0, new SubDepartmentResponse { SubDepartmentId = 0, SubDepartmentName = "Select SubDept" });

                DeptList.BeginUpdate();
                DeptList.DataSource = null;
                DeptList.DisplayMember = "SubDepartmentName";
                DeptList.ValueMember = "SubDepartmentId";
                DeptList.DataSource = deptList;
                DeptList.EndUpdate();

                DeptList.TextUpdate -= DeptList_TextUpdate;
                DeptList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                DeptList.SelectionLength = typedText.Length;
                DeptList.SelectedIndex = -1;
                DeptList.Text = typedText;
                DeptList.SelectionStart = cursorPosition;
                DeptList.TextUpdate += DeptList_TextUpdate;

            }
            Log.writeMessage("PrintSlip DeptList_TextUpdate - End : " + DateTime.Now);
        }

        private void DeptList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("PrintSlip DeptList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                DeptList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                DeptList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                DeptList.DataSource = null;
                packingType = packingType == "CablingHeatSet" ? "CHS" : packingType;
                //selectedPackingType = pakingType == "POY" ? "SpinningLot" : pakingType == "DTY" ? "TexturisingLot" : pakingType == "BCF" ? "BCFLot" : "ChipsLot";
                var deptList = _masterService.GetDepartmentList(packingType, "", null).Result.Where(x => x.PackingType.ToUpper() == packingType.ToUpper()).OrderBy(x => x.SubDepartmentName).ToList();
                deptList.Insert(0, new SubDepartmentResponse { SubDepartmentId = 0, SubDepartmentName = "Select SubDepartment" });
                DeptList.DataSource = deptList;
                DeptList.DisplayMember = "SubDepartmentName";
                DeptList.ValueMember = "SubDepartmentId";
                DeptList.SelectedIndex = 0;
                DeptList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("PrintSlip DeptList_KeyDown - End : " + DateTime.Now);
        }

        private void StartBoxList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("PrintSlip StartBoxList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                StartBoxList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                StartBoxList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                GetProductionList getListRequest = new GetProductionList();
                getListRequest.PackingType = getBoxListRequest.PackingType;
                getListRequest.MachineId = 0;
                getListRequest.SubDeptId = getBoxListRequest.SubDeptId;
                getListRequest.SubString = null;
                getListRequest.FinYearId = finYearId;
                getListRequest.BoxPrefix = null;

                StartBoxList.DataSource = null;
                var srboxnoList = _packingService.getAllBoxNoByPackingType(getListRequest).Result;
                srboxnoList.Insert(0, new ProductionResponse { ProductionId = 0, BoxNoFmtd = "Select BoxNo" });
                StartBoxList.DataSource = srboxnoList;
                StartBoxList.DisplayMember = "BoxNoFmtd";
                StartBoxList.ValueMember = "ProductionId";
                StartBoxList.SelectedIndex = 0;
                StartBoxList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("PrintSlip StartBoxList_KeyDown - End : " + DateTime.Now);
        }

        private async void StartBoxList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip StartBoxList_SelectionChangeCommitted - Start : " + DateTime.Now);

            if (!isFormReady) return; // skip during load

            //if (suppressEvents) return;     //Prevent recursive refresh

            if (StartBoxList.Items.Count == 0) return;

            if (StartBoxList.SelectedIndex <= 0)
            {
                return;
            }
            //suppressEvents = true;          //Freeze dependent dropdown events
            lblLoading.Visible = true;
            try
            {
                if (StartBoxList.SelectedValue != null)
                {
                    ProductionResponse selectedBoxNo = (ProductionResponse)StartBoxList.SelectedItem;
                    startBox = selectedBoxNo;
                    long selectedProductionId = selectedBoxNo.ProductionId;
                    if (selectedProductionId > 0)
                    {
                        getBoxListRequest.StartBoxNoId = selectedProductionId;

                        EndBoxList.DataSource = null;
                        EndBoxList.Items.Clear();
                        EndBoxList.Items.Add(selectedBoxNo.BoxNoFmtd);
                        EndBoxList.SelectedItem = selectedBoxNo.BoxNoFmtd;

                        getBoxListRequest.EndBoxNoId = selectedProductionId;
                    }
                }
            }
            finally
            {
                lblLoading.Visible = false;
                //suppressEvents = false;             //Allow events again
            }

            Log.writeMessage("PrintSlip StartBoxList_SelectionChangeCommitted - End : " + DateTime.Now);
        }

        private void StartBoxList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip StartBoxList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= StartBoxList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;
                getBoxListRequest.StartBoxNoId = 0;

                cb.TextUpdate += StartBoxList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                //DeptList.Items.Clear();
                GetProductionList getListRequest = new GetProductionList();
                getListRequest.PackingType = getBoxListRequest.PackingType;
                getListRequest.MachineId = 0;
                getListRequest.SubDeptId = getBoxListRequest.SubDeptId;
                getListRequest.SubString = typedText;
                getListRequest.FinYearId = finYearId;
                getListRequest.BoxPrefix = null;

                var srboxnoList = _packingService.getAllBoxNoByPackingType(getListRequest).Result;

                srboxnoList.Insert(0, new ProductionResponse { ProductionId = 0, BoxNoFmtd = "Select BoxNo" });

                StartBoxList.BeginUpdate();
                StartBoxList.DataSource = null;
                StartBoxList.DisplayMember = "BoxNoFmtd";
                StartBoxList.ValueMember = "ProductionId";
                StartBoxList.DataSource = srboxnoList;
                StartBoxList.EndUpdate();

                StartBoxList.TextUpdate -= StartBoxList_TextUpdate;
                StartBoxList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                StartBoxList.SelectionLength = typedText.Length;
                StartBoxList.SelectedIndex = -1;
                StartBoxList.Text = typedText;
                StartBoxList.SelectionStart = cursorPosition;
                StartBoxList.TextUpdate += StartBoxList_TextUpdate;

            }
            Log.writeMessage("PrintSlip StartBoxList_TextUpdate - End : " + DateTime.Now);
        }

        private void EndBoxList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("PrintSlip EndBoxList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                EndBoxList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                EndBoxList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                GetProductionList getListRequest = new GetProductionList();
                getListRequest.PackingType = getBoxListRequest.PackingType;
                getListRequest.MachineId = 0;
                getListRequest.SubDeptId = getBoxListRequest.SubDeptId;
                getListRequest.SubString = null;
                getListRequest.FinYearId = finYearId;
                getListRequest.BoxPrefix = startBox.BoxPrefix;
                getListRequest.StartBoxNoId = getBoxListRequest.StartBoxNoId;

                EndBoxList.DataSource = null;
                var srboxnoList = _packingService.getAllBoxNoByPackingType(getListRequest).Result;
                srboxnoList.Insert(0, new ProductionResponse { ProductionId = 0, BoxNoFmtd = "Select BoxNo" });
                EndBoxList.DataSource = srboxnoList;
                EndBoxList.DisplayMember = "BoxNoFmtd";
                EndBoxList.ValueMember = "ProductionId";
                EndBoxList.SelectedIndex = 0;
                EndBoxList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("PrintSlip EndBoxList_KeyDown - End : " + DateTime.Now);
        }

        private async void EndBoxList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip EndBoxList_SelectionChangeCommitted - Start : " + DateTime.Now);

            if (!isFormReady) return; // skip during load

            //if (suppressEvents) return;     //Prevent recursive refresh

            if (EndBoxList.Items.Count == 0) return;

            if (EndBoxList.SelectedIndex <= 0)
            {
                return;
            }
            //suppressEvents = true;          //Freeze dependent dropdown events
            lblLoading.Visible = true;
            try
            {
                if (EndBoxList.SelectedValue != null)
                {
                    ProductionResponse selectedBoxNo = (ProductionResponse)EndBoxList.SelectedItem;
                    long selectedProductionId = selectedBoxNo.ProductionId;
                    if (selectedProductionId > 0)
                    {
                        getBoxListRequest.EndBoxNoId = selectedProductionId;
                    }
                }
            }
            finally
            {
                lblLoading.Visible = false;
                //suppressEvents = false;             //Allow events again
            }

            Log.writeMessage("PrintSlip EndBoxList_SelectionChangeCommitted - End : " + DateTime.Now);
        }

        private void EndBoxList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip EndBoxList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= EndBoxList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;
                getBoxListRequest.EndBoxNoId = 0;

                cb.TextUpdate += EndBoxList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                //DeptList.Items.Clear();
                GetProductionList getListRequest = new GetProductionList();
                getListRequest.PackingType = getBoxListRequest.PackingType;
                getListRequest.MachineId = 0;
                getListRequest.SubDeptId = getBoxListRequest.SubDeptId;
                getListRequest.SubString = typedText;
                getListRequest.FinYearId = finYearId;
                getListRequest.BoxPrefix = startBox.BoxPrefix;
                getListRequest.StartBoxNoId = getBoxListRequest.StartBoxNoId;

                var srboxnoList = _packingService.getAllBoxNoByPackingType(getListRequest).Result;

                srboxnoList.Insert(0, new ProductionResponse { ProductionId = 0, BoxNoFmtd = "Select BoxNo" });

                EndBoxList.BeginUpdate();
                EndBoxList.DataSource = null;
                EndBoxList.DisplayMember = "BoxNoFmtd";
                EndBoxList.ValueMember = "ProductionId";
                EndBoxList.DataSource = srboxnoList;
                EndBoxList.EndUpdate();

                EndBoxList.TextUpdate -= EndBoxList_TextUpdate;
                EndBoxList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                EndBoxList.SelectionLength = typedText.Length;
                EndBoxList.SelectedIndex = -1;
                EndBoxList.Text = typedText;
                EndBoxList.SelectionStart = cursorPosition;
                EndBoxList.TextUpdate += EndBoxList_TextUpdate;

            }
            Log.writeMessage("PrintSlip EndBoxList_TextUpdate - End : " + DateTime.Now);
        }

        private void StartDate_DropDownClosed(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip StartDate_DropDownClosed - Start : " + DateTime.Now);

            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            DateTime selectedDate = dateTimePicker1.Value.Date;
            getBoxListRequest.StartDate = selectedDate.ToString("dd-MM-yyyy");
            dateTimePicker2.MinDate = selectedDate;
            Log.writeMessage("PrintSlip StartDate_DropDownClosed - End : " + DateTime.Now);
        }

        private void StartDate_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("PrintSlip StartDate_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back)
            {
                dateTimePicker1.Format = DateTimePickerFormat.Custom;
                dateTimePicker1.CustomFormat = " ";
                getBoxListRequest.StartDate = null;
            }

            Log.writeMessage("PrintSlip StartDate_KeyDown - End : " + DateTime.Now);
        }

        private void StartDate_ValueChanged(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip StartDate_ValueChanged - Start : " + DateTime.Now);
            getBoxListRequest.StartDate = dateTimePicker1.Value.ToString("dd-MM-yyyy");
            Log.writeMessage("PrintSlip StartDate_ValueChanged - End : " + DateTime.Now);
        }

        private void EndDate_DropDownClosed(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip EndDate_DropDownClosed - Start : " + DateTime.Now);

            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = "dd/MM/yyyy";
            DateTime selectedDate = dateTimePicker1.Value.Date;
            getBoxListRequest.EndDate = selectedDate.ToString("dd-MM-yyyy");

            Log.writeMessage("PrintSlip EndDate_DropDownClosed - End : " + DateTime.Now);
        }

        private void EndDate_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("PrintSlip EndDate_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back)
            {
                dateTimePicker2.Format = DateTimePickerFormat.Custom;
                dateTimePicker2.CustomFormat = " ";
                getBoxListRequest.EndDate = null;
            }

            Log.writeMessage("PrintSlip EndDate_KeyDown - End : " + DateTime.Now);
        }

        private void EndDate_ValueChanged(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip EndDate_ValueChanged - Start : " + DateTime.Now);
            getBoxListRequest.EndDate = dateTimePicker2.Value.ToString("dd-MM-yyyy");
            Log.writeMessage("PrintSlip EndDate_ValueChanged - End : " + DateTime.Now);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip btnSearch_Click - Start : " + DateTime.Now);

            if (getBoxListRequest.SubDeptId == 0 && getBoxListRequest.PackingType == null)
            {
                MessageBox.Show("Please select at least any one option.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            getProductionList();

            Log.writeMessage("PrintSlip btnSearch_Click - End : " + DateTime.Now);
        }

        private void getProductionList()
        {
            Log.writeMessage("PrintSlip getProductionList - Start : " + DateTime.Now);

            getBoxListRequest.FinYearId = finYearId;

            packingList = _packingService.getAllBoxesForPrint(getBoxListRequest).Result;

            if (packingList.Count > 0)
            {

                dataGridView1.Focus();
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.Columns.Clear();

                // Define columns
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "BoxNoFmtd", DataPropertyName = "BoxNoFmtd", HeaderText = "Box No", SortMode = DataGridViewColumnSortMode.Automatic });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "ProductionDate",
                    DataPropertyName = "ProductionDate",
                    HeaderText = "Packing Date",
                    SortMode = DataGridViewColumnSortMode.Automatic,
                    ValueType = typeof(DateTime),
                    Width = 90,
                    DefaultCellStyle = { Format = "dd/MM/yyyy", Font = FontManager.GetFont(8F, FontStyle.Regular), Alignment = DataGridViewContentAlignment.MiddleLeft }
                });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Spools", DataPropertyName = "Spools", HeaderText = "Cops", SortMode = DataGridViewColumnSortMode.Automatic });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "NetWt", DataPropertyName = "NetWt", HeaderText = "Quantity", SortMode = DataGridViewColumnSortMode.Automatic });
                dataGridView1.Columns.Add(new DataGridViewCheckBoxColumn
                {
                    Name = "Print",
                    HeaderText = "Print",
                    ValueType = typeof(bool),
                    TrueValue = true,
                    FalseValue = false,
                    Width = 60,
                    ReadOnly = false
                });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "ProductionId",
                    DataPropertyName = "ProductionId",
                    Visible = false
                });

                dataGridView1.Columns["BoxNoFmtd"].DefaultCellStyle.Font = FontManager.GetFont(8F, FontStyle.Regular);
                dataGridView1.Columns["ProductionDate"].DefaultCellStyle.Font = FontManager.GetFont(8F, FontStyle.Regular);
                dataGridView1.Columns["Spools"].DefaultCellStyle.Font = FontManager.GetFont(8F, FontStyle.Regular);
                dataGridView1.Columns["NetWt"].DefaultCellStyle.Font = FontManager.GetFont(8F, FontStyle.Regular);
                dataGridView1.Columns["Print"].DefaultCellStyle.Font = FontManager.GetFont(8F, FontStyle.Regular);

                dataGridView1.Columns["BoxNoFmtd"].Width = 130;
                dataGridView1.Columns["ProductionDate"].Width = 90;
                dataGridView1.Columns["Spools"].Width = 60;
                dataGridView1.Columns["NetWt"].Width = 60;

                ListtoDataTableConverter converter = new ListtoDataTableConverter();
                DataTable dt = converter.ToDataTable(packingList);
                dataGridView1.DataSource = dt;

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    row.Cells["Print"].Value = false;
                }

                dataGridView1.CurrentCellDirtyStateChanged += dataGridView1_CurrentCellDirtyStateChanged;
                dataGridView1.CellContentClick += dataGridView1_CellContentClick;
                dataGridView1.KeyDown += dataGridView1_KeyDown;
            }
            else
            {
                dataGridView1.DataSource = null;
                MessageBox.Show("Data not found", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            Log.writeMessage("PrintSlip getProductionList - End : " + DateTime.Now);
        }

        private void dataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellDirty)
            {
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Log.writeMessage("PrintSlip dataGridView1_CellContentClick - Start : " + DateTime.Now);

            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "Print")
            {
                DataGridViewCheckBoxCell chk =
           (DataGridViewCheckBoxCell)dataGridView1.Rows[e.RowIndex].Cells["Print"];

                bool currentValue = chk.Value != null &&
                                    Convert.ToBoolean(chk.Value);

                chk.Value = !currentValue;

                string boxNo = dataGridView1.Rows[e.RowIndex]
                                .Cells["BoxNoFmtd"]
                                .Value
                                .ToString();

                //MessageBox.Show("Box No : " + boxNo +
                //                "\nChecked : " + (!currentValue));
            }

            Log.writeMessage("PrintSlip dataGridView1_CellContentClick - End : " + DateTime.Now);
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("PrintSlip dataGridView1_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.Enter)
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int rowIndex = dataGridView1.CurrentCell.RowIndex;

                    DataGridViewCheckBoxCell chk =
                        (DataGridViewCheckBoxCell)dataGridView1.Rows[rowIndex]
                        .Cells["Print"];

                    bool currentValue = chk.Value != null &&
                                        Convert.ToBoolean(chk.Value);

                    chk.Value = !currentValue;

                    dataGridView1.RefreshEdit();

                    // Prevent next row movement
                    e.Handled = true;
                }
            }
            Log.writeMessage("PrintSlip dataGridView1_KeyDown - End : " + DateTime.Now);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip btnCancel_Click - Start : " + DateTime.Now);

            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";

            dateTimePicker2.Value = DateTime.Now;
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = "dd/MM/yyyy";

            DeptList.DataSource = null;
            DeptList.Items.Clear();
            DeptList.Items.Add("Select SubDept");
            DeptList.SelectedItem = "Select SubDept";
            DeptList.SelectedIndex = 0;

            StartBoxList.DataSource = null;
            StartBoxList.Items.Clear();
            StartBoxList.Items.Add("Select Box");
            StartBoxList.SelectedItem = "Select Box";
            StartBoxList.SelectedIndex = 0;

            EndBoxList.DataSource = null;
            EndBoxList.Items.Clear();
            EndBoxList.Items.Add("Select Box");
            EndBoxList.SelectedItem = "Select Box";
            EndBoxList.SelectedIndex = 0;

            PackingTypeList.SelectedIndex = 0;
            packingtype = null;

            getBoxListRequest = new GetProductionListForPrint();
            dataGridView1.DataSource = null;

            PackingTypeList.Focus();

            Log.writeMessage("PrintSlip btnCancel_Click - End : " + DateTime.Now);
        }

        private void btnUnselectAll_Click(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip btnUnselectAll_Click - Start : " + DateTime.Now);

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells["Print"].Value = false;
            }

            dataGridView1.RefreshEdit();

            Log.writeMessage("PrintSlip btnUnselectAll_Click - End : " + DateTime.Now);
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip btnSelectAll_Click - Start : " + DateTime.Now);

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells["Print"].Value = true;
            }

            dataGridView1.RefreshEdit();

            Log.writeMessage("PrintSlip btnSelectAll_Click - End : " + DateTime.Now);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip btnPrint_Click - Start : " + DateTime.Now);

            List<long> selectedProductionIds = new List<long>();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool isChecked = row.Cells["Print"].Value != null &&
                                 Convert.ToBoolean(row.Cells["Print"].Value);

                if (isChecked)
                {
                    long productionsId = Convert.ToInt64(
                        row.Cells["ProductionId"].Value
                    );

                    selectedProductionIds.Add(productionsId);
                }
            }

            if (selectedProductionIds.Count == 0)
            {
                MessageBox.Show("Please select at least one box.");
                return;
            }

            UpdatePrintingOptionsRequest optionsRequest = new UpdatePrintingOptionsRequest
            {
                ProductionId = string.Join(",", selectedProductionIds),
                PrintCompany = prcompany.Checked,
                PrintOwner = prowner.Checked,
                PrintDate = prdate.Checked,
                PrintUser = pruser.Checked,
                PrintHindiWords = prhindi.Checked,
                PrintQRCode = prqrcode.Checked,
                PrintWTPS = prwtps.Checked,
                PrintTwist = prtwist.Checked,
            };
            int response = _packingService.UpdatePrintingOptions(optionsRequest);

            //string ids = string.Join(",", selectedProductionIds);
            //foreach (var item in selectedProductionIds)
            //{
                slipRequest.ProductionId = "," + optionsRequest.ProductionId + ",";
                //call ssrs report to print
                string reportpathlink = reportPath + "/" + packingType;
                string format = "PDF";

                //set params
                string productionId = slipRequest.ProductionId;
                string url = $"{reportServer}?{reportpathlink}&rs:Format={format}" + $"&ProductionId={productionId}";

                try
                {
                    using (WebClient client = new WebClient())
                    {
                        client.Credentials = new System.Net.NetworkCredential(UserName, Password, Domain);

                        byte[] bytes = client.DownloadData(url);

                        using (MemoryStream ms = new MemoryStream(bytes))
                        using (var pdfDoc = PdfiumViewer.PdfDocument.Load(ms))
                        using (var printDoc = pdfDoc.CreatePrintDocument())
                        {
                            var printerSettings = new PrinterSettings()
                            {
                                // PrinterName = "YourPrinterName",
                                Copies = (packingType == "BCF" || packingType == "CablingHeatSet" ? (short)2 : (short)1)
                            };

                            printDoc.PrinterSettings = printerSettings;

                            // Silent print - no print popup
                            printDoc.PrintController = new StandardPrintController();

                            if (packingType == "BCF" || packingType == "CablingHeatSet")
                            {
                                // 4 inch x 6 inch paper
                                printDoc.DefaultPageSettings.PaperSize = new PaperSize("Label4x6", 400, 600);
                            }
                            else
                            {
                                // 4 inch x 4 inch paper
                                printDoc.DefaultPageSettings.PaperSize = new PaperSize("Label4x4", 400, 400);
                            }

                            printDoc.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
                            printDoc.OriginAtMargins = false;
                            printerSettings.DefaultPageSettings.Landscape = true;
                            printDoc.DefaultPageSettings.Landscape = true;

                            printDoc.Print();

                            int slipId = _packingService.AddPrintSlip(slipRequest);
                        }
                    }
                }
                catch (InvalidPrinterException ex)
                {
                    MessageBox.Show("Printer is not available.\n" + ex.Message);
                }
                catch (Win32Exception ex)
                {
                    MessageBox.Show("Printing failed.\n" + ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unexpected printing error.\n" + ex.Message);
                }
            //}

            Log.writeMessage("PrintSlip btnPrint_Click - End : " + DateTime.Now);
        }

        private void prcompany_CheckedChanged(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip prcompany_CheckedChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (prcompany.Checked)
            {
                prowner.Checked = false;
                prcompany.Focus();       // keep focus on the current one
            }

            Log.writeMessage("PrintSlip prcompany_CheckedChanged - End : " + DateTime.Now);
        }

        private void prowner_CheckedChanged(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip prowner_CheckedChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (prowner.Checked)
            {
                prcompany.Checked = false;
                prowner.Focus();           // keep focus
            }

            Log.writeMessage("PrintSlip prowner_CheckedChanged - End : " + DateTime.Now);
        }

        private void checkBox1_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("PrintSlip checkBox1_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.Enter)
            {
                System.Windows.Forms.CheckBox cb = sender as System.Windows.Forms.CheckBox;
                if (cb != null)
                {
                    cb.Checked = !cb.Checked; // toggle the checkbox
                    e.Handled = true;          // prevent beep
                }
            }
            else
            {
                // For Tab (and other keys), don't mark as handled
                e.Handled = false;
            }

            Log.writeMessage("PrintSlip checkBox1_KeyDown - End : " + DateTime.Now);
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            Log.writeMessage("PrintSlip btnPreview_Click - Start : " + DateTime.Now);

            List<long> selectedProductionIds = new List<long>();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool isChecked = row.Cells["Print"].Value != null &&
                                 Convert.ToBoolean(row.Cells["Print"].Value);

                if (isChecked)
                {
                    long productionsId = Convert.ToInt64(
                        row.Cells["ProductionId"].Value
                    );

                    selectedProductionIds.Add(productionsId);
                }
            }

            if (selectedProductionIds.Count == 0)
            {
                MessageBox.Show("Please select at least one box.");
                return;
            }
            List<byte[]> pdfFiles = new List<byte[]>();

            //foreach (var item in selectedProductionIds)
            //{
                slipRequest.ProductionId = "," + string.Join(",", selectedProductionIds) + ",";
                //call ssrs report to print
                string reportpathlink = reportPath + "/" + packingType;
                string format = "PDF";

                //set params
                string productionId = "," + string.Join(",", selectedProductionIds) + ",";
                string url = $"{reportServer}?{reportpathlink}&rs:Format={format}" + $"&ProductionId={productionId}";

                try
                {
                    using (WebClient client = new WebClient())
                    {
                        client.Credentials = new System.Net.NetworkCredential(UserName, Password, Domain);

                        byte[] bytes = client.DownloadData(url);
                        pdfFiles.Add(bytes);

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Exception\n" + ex.Message);
                }
            //}

            using (PdfSharpCore.Pdf.PdfDocument mergedPdf = new PdfSharpCore.Pdf.PdfDocument())
            {
                foreach (byte[] pdfBytes in pdfFiles)
                {
                    using (MemoryStream ms = new MemoryStream(pdfBytes))
                    {
                        PdfSharpCore.Pdf.PdfDocument inputPdf = PdfReader.Open(
                            ms,
                            PdfDocumentOpenMode.Import);

                        for (int i = 0; i < inputPdf.PageCount; i++)
                        {
                            mergedPdf.AddPage(inputPdf.Pages[i]);
                        }
                    }
                }

                string downloadsPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "Downloads");

                string filePath = Path.Combine(downloadsPath,$"{packingType}_Slips.pdf");

                mergedPdf.Save(filePath);
            }

            Log.writeMessage("PrintSlip btnPreview_Click - End : " + DateTime.Now);
        }
    }
}
