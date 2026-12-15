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
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PackingApplication
{
    public partial class ModifyBCFPackingForm : Form
    {
        private static Logger Log = Logger.GetLogger();

        MasterService _masterService = new MasterService();
        ProductionService _productionService = new ProductionService();
        PackingService _packingService = new PackingService();
        SaleService _saleService = new SaleService();
        private long _productionId;
        private int width = 0;
        CommonMethod _cmethod = new CommonMethod();
        bool sidebarExpand = false;
        private bool showSidebarBorder = true;
        List<LotsDetailsResponse> lotsDetailsList = new List<LotsDetailsResponse>();
        LotsResponse lotResponse = new LotsResponse();
        WeighingScaleReader wtReader = new WeighingScaleReader();
        string comPort;
        long selectedSOId = 0;
        decimal totalSOQty = 0;
        decimal totalWTQty = 0;
        decimal totalProdQty = 0;
        decimal totalWTProdQty = 0;
        int selectLotId = 0;
        decimal balanceQty = 0;
        decimal balanceWTQty = 0;
        string selectedSONumber = "";
        string selectedWT = "";
        private System.Windows.Forms.Label lblLoading;
        ProductionResponse productionResponse = new ProductionResponse();
        private ProductionRequest productionRequest = new ProductionRequest();
        private bool isFormReady = false;
        string itemBoxCategory = ConfigurationManager.AppSettings["ItemBoxCategory"];
        string itemCopsCategory = ConfigurationManager.AppSettings["ItemCopsCategory"];
        string itemPalletCategory = ConfigurationManager.AppSettings["ItemPalletCategory"];
        List<MachineResponse> o_machinesResponse = new List<MachineResponse>();
        List<DepartmentResponse> o_departmentResponses = new List<DepartmentResponse>();
        TransactionTypePrefixRequest prefixRequest = new TransactionTypePrefixRequest();
        decimal startWeight = 0;
        decimal endWeight = 0;
        bool suppressEvents = false;
        int selectedDeptId = 0;
        int selectedSubDeptId = 0;
        int selectedMachineid = 0;
        short selectedItemTypeid = 0;
        short selectedMainItemTypeid = 0;
        List<ProductionResponse> packingList = new List<ProductionResponse>();
        int selectedSrDeptId = 0;
        int selectedSrMachineId = 0;
        string selectedSrBoxNo = null;
        string selectedSrProductionDate = null;
        ProductionPrintSlipRequest slipRequest = new ProductionPrintSlipRequest();
        string reportServer = ConfigurationManager.AppSettings["reportServer"];
        string reportPath = ConfigurationManager.AppSettings["reportPath"];
        string UserName = ConfigurationManager.AppSettings["UserName"];
        string Password = ConfigurationManager.AppSettings["Password"];
        string Domain = ConfigurationManager.AppSettings["Domain"];
        string BCFPacking = ConfigurationManager.AppSettings["BCFPacking"];
        string CablingPacking = ConfigurationManager.AppSettings["CablingPacking"];
        string BCFLot = ConfigurationManager.AppSettings["BCFLot"];
        private Panel _editingPanel = null;
        private int currentPage = 1;
        private int totalPages = 0;
        private int pageSize = 10;
        private int finYearId = 0;
        public ModifyBCFPackingForm()
        {
            Log.writeMessage("BCF ModifyBCFPackingForm - Start : " + DateTime.Now);

            InitializeComponent();
            ApplyFonts();

            //this.Shown += ModifyBCFPackingForm_Shown;
            this.AutoScroll = true;
            finYearId = SessionManager.FinYearId;
            lblLoading = CommonMethod.InitializeLoadingLabel(this);

            _cmethod.SetButtonBorderRadius(this.addqty, 8);
            _cmethod.SetButtonBorderRadius(this.submit, 8);
            _cmethod.SetButtonBorderRadius(this.cancelbtn, 8);
            _cmethod.SetButtonBorderRadius(this.saveprint, 8);
            _cmethod.SetButtonBorderRadius(this.findbtn, 8);
            _cmethod.SetButtonBorderRadius(this.closepopupbtn, 8);
            _cmethod.SetButtonBorderRadius(this.searchbtn, 8);
            _cmethod.SetButtonBorderRadius(this.closelistbtn, 8);

            width = flowLayoutPanel1.ClientSize.Width;
            rowMaterial.AutoGenerateColumns = false;
            windinggrid.AutoGenerateColumns = false;
            qualityqty.AutoGenerateColumns = false;

            Log.writeMessage("BCF ModifyBCFPackingForm - End : " + DateTime.Now);
        }

        private void ModifyBCFPackingForm_Load(object sender, EventArgs e)
        {
            Log.writeMessage("BCF ModifyBCFPackingForm - Start : " + DateTime.Now);

            AddHeader();

            LoadDropdowns();

            copyno.Text = "2";
            spoolno.Text = "0";
            //spoolwt.Text = "0";
            //palletwtno.Text = "0.000";
            grosswtno.Text = "0.000";
            tarewt.Text = "0.000";
            netwt.Text = "0.000";
            wtpercop.Text = "0.000";
            copsstock.Text = "0";
            boxpalletstock.Text = "0";
            //copsitemwt.Text = "0";
            //boxpalletitemwt.Text = "0";
            //frdenier.Text = "0";
            //updenier.Text = "0";
            //deniervalue.Text = "0";
            //partyn.Text = "";
            //partyshade.Text = "";
            isFormReady = true;
            dateTimePicker2.Value = DateTime.Now;
            selectedSrProductionDate = dateTimePicker2.Value.ToString("dd-MM-yyyy");
            saveprint.Enabled = false;
            submit.Enabled = false;
            //RefreshLastBoxDetails();

            prcompany.FlatStyle = FlatStyle.System;
            //srlinenoradiobtn.FlatStyle = FlatStyle.System;
            //srdeptradiobtn.FlatStyle = FlatStyle.System;
            //srboxnoradiobtn.FlatStyle = FlatStyle.System;
            //srproddateradiobtn.FlatStyle = FlatStyle.System;
            //closepopupbtn.FlatStyle = FlatStyle.System;
            //SrLineNoList.Enabled = SrDeptList.Enabled = SrBoxNoList.Enabled = dateTimePicker2.Enabled = false;
            this.tableLayoutPanel4.SetColumnSpan(this.panel11, 2);
            this.tableLayoutPanel4.SetColumnSpan(this.panel12, 2);
            this.tableLayoutPanel4.SetColumnSpan(this.panel40, 2);
            this.tableLayoutPanel4.SetColumnSpan(this.panel59, 2);
            this.tableLayoutPanel4.SetColumnSpan(this.panel17, 3);
            this.tableLayoutPanel4.SetColumnSpan(this.panel30, 3);
            this.tableLayoutPanel6.SetColumnSpan(this.panel29, 2);
            this.tableLayoutPanel4.SetColumnSpan(this.panel8, 2);
            this.tableLayoutPanel4.SetColumnSpan(this.panel9, 2);
            this.tableLayoutPanel4.SetColumnSpan(this.panel16, 3);
            this.grosswtno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
            this.palletwtno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
            this.spoolno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);

            Log.writeMessage("BCF ModifyBCFPackingForm - Start : " + DateTime.Now);
        }

        private void LoadDropdowns()
        {
            Log.writeMessage("BCF LoadDropdowns - Start : " + DateTime.Now);

            var machineList = new List<MachineResponse>();
            machineList.Insert(0, new MachineResponse { MachineId = 0, MachineName = "Select Line No." });
            LineNoList.DataSource = machineList;
            LineNoList.DisplayMember = "MachineName";
            LineNoList.ValueMember = "MachineId";
            LineNoList.SelectedIndex = 0;

            var deptList = new List<SubDepartmentResponse>();
            deptList.Insert(0, new SubDepartmentResponse { SubDepartmentId = 0, SubDepartmentName = "Select Dept" });
            DeptList.DataSource = deptList;
            DeptList.DisplayMember = "SubDepartmentName";
            DeptList.ValueMember = "SubDepartmentId";
            DeptList.SelectedIndex = 0;

            var packsizeList = new List<PackSizeResponse>();
            packsizeList.Insert(0, new PackSizeResponse { PackSizeId = 0, PackSizeName = "Select Pack Size" });
            PackSizeList.DataSource = packsizeList;
            PackSizeList.DisplayMember = "PackSizeName";
            PackSizeList.ValueMember = "PackSizeId";
            PackSizeList.SelectedIndex = 0;

            var getSaleOrder = new List<LotSaleOrderDetailsResponse>();
            getSaleOrder.Insert(0, new LotSaleOrderDetailsResponse { SaleOrderItemsId = 0, ItemName = "Select Sale Order Item" });
            SaleOrderList.DataSource = getSaleOrder;
            SaleOrderList.DisplayMember = "ItemName";
            SaleOrderList.ValueMember = "SaleOrderItemsId";
            SaleOrderList.SelectedIndex = 0;

            var windingtypeList = new List<WindingTypeResponse>();
            windingtypeList.Insert(0, new WindingTypeResponse { WindingTypeId = 0, WindingTypeName = "Select Winding Type" });
            WindingTypeList.DataSource = windingtypeList;
            WindingTypeList.DisplayMember = "WindingTypeName";
            WindingTypeList.ValueMember = "WindingTypeId";
            WindingTypeList.SelectedIndex = 0;

            var qualityList = new List<QualityResponse>();
            qualityList.Insert(0, new QualityResponse { QualityId = 0, Name = "Select Quality" });
            QualityList.DataSource = qualityList;
            QualityList.DisplayMember = "Name";
            QualityList.ValueMember = "QualityId";
            QualityList.SelectedIndex = 0;

            var mergenoList = new List<LotsResponse>();
            mergenoList.Insert(0, new LotsResponse { LotId = 0, LotNoFrmt = "Select MergeNo" });
            MergeNoList.DataSource = mergenoList;
            MergeNoList.DisplayMember = "LotNoFrmt";
            MergeNoList.ValueMember = "LotId";
            MergeNoList.SelectedIndex = 0;

            var copsitemList = new List<ItemResponse>();
            copsitemList.Insert(0, new ItemResponse { ItemId = 0, Name = "Select Cops Item" });
            CopsItemList.DataSource = copsitemList;
            CopsItemList.DisplayMember = "Name";
            CopsItemList.ValueMember = "ItemId";
            CopsItemList.SelectedIndex = 0;

            var boxitemList = new List<ItemResponse>();
            boxitemList.Insert(0, new ItemResponse { ItemId = 0, Name = "Select Box/Pallet" });
            BoxItemList.DataSource = boxitemList;
            BoxItemList.DisplayMember = "Name";
            BoxItemList.ValueMember = "ItemId";
            BoxItemList.SelectedIndex = 0;

            var ownerList = new List<BusinessPartnerResponse>();
            ownerList.Insert(0, new BusinessPartnerResponse { BusinessPartnerId = 0, LegalName = "Select Owner" });
            OwnerList.DataSource = ownerList;
            OwnerList.DisplayMember = "LegalName";
            OwnerList.ValueMember = "BusinessPartnerId";
            OwnerList.SelectedIndex = 0;

            var comportList = new List<string>();
            comportList = getComPortList().Result;
            ComPortList.DataSource = comportList;
            ComPortList.SelectedIndex = 0;
            ComPortList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            ComPortList.AutoCompleteSource = AutoCompleteSource.ListItems;

            var weightingList = new List<WeighingItem>();
            weightingList = getWeighingList().Result;
            WeighingList.DataSource = weightingList;
            WeighingList.DisplayMember = "Name";
            WeighingList.ValueMember = "Id";
            WeighingList.SelectedIndex = 0;
            WeighingList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            WeighingList.AutoCompleteSource = AutoCompleteSource.ListItems;

            var palletitemList = new List<ItemResponse>();
            palletitemList.Insert(0, new ItemResponse { ItemId = 0, Name = "Select Box/Pallet" });
            PalletTypeList.DataSource = palletitemList;
            PalletTypeList.DisplayMember = "Name";
            PalletTypeList.ValueMember = "ItemId";
            PalletTypeList.SelectedIndex = 0;

            _cmethod.SetReadOnlyBlue(LineNoList, true, false);
            _cmethod.SetReadOnlyBlue(DeptList, true, false);
            _cmethod.SetReadOnlyBlue(PackSizeList, true, false);
            _cmethod.SetReadOnlyBlue(SaleOrderList, true, false);
            _cmethod.SetReadOnlyBlue(WindingTypeList, true, false);
            _cmethod.SetReadOnlyBlue(QualityList, true, false);
            _cmethod.SetReadOnlyBlue(MergeNoList, true, false);
            _cmethod.SetReadOnlyBlue(CopsItemList, true, false);
            _cmethod.SetReadOnlyBlue(BoxItemList, true, false);
            _cmethod.SetReadOnlyBlue(OwnerList, true, false);
            _cmethod.SetReadOnlyBlue(ComPortList, true, false);
            _cmethod.SetReadOnlyBlue(WeighingList, true, false);
            _cmethod.SetReadOnlyBlue(PalletTypeList, true, false);
            _cmethod.SetReadOnlyBlue(remarks, true, false);
            _cmethod.SetReadOnlyBlue(remarks, true, false);
            _cmethod.SetReadOnlyBlue(prcompany, true, false);
            _cmethod.SetReadOnlyBlue(prowner, true, false);
            _cmethod.SetReadOnlyBlue(prdate, true, false);
            _cmethod.SetReadOnlyBlue(pruser, true, false);
            _cmethod.SetReadOnlyBlue(prwtps, true, false);
            _cmethod.SetReadOnlyBlue(prqrcode, true, false);
            _cmethod.SetReadOnlyBlue(spoolno, true, false);
            _cmethod.SetReadOnlyBlue(palletwtno, true, false);
            _cmethod.SetReadOnlyBlue(grosswtno, true, false);
            _cmethod.SetReadOnlyBlue(netwt, true, false);
            _cmethod.SetReadOnlyBlue(copyno, true, false);

            LoadSearchDropdowns();

            Log.writeMessage("BCF LoadDropdowns - End : " + DateTime.Now);
        }

        private void LoadSearchDropdowns()
        {
            Log.writeMessage("BCF LoadSearchDropdowns - Start : " + DateTime.Now);

            var srmachineList = new List<MachineResponse>();
            srmachineList.Insert(0, new MachineResponse { MachineId = 0, MachineName = "Select Line No." });
            SrLineNoList.DataSource = srmachineList;
            SrLineNoList.DisplayMember = "MachineName";
            SrLineNoList.ValueMember = "MachineId";
            SrLineNoList.SelectedIndex = 0;

            var srdeptList = new List<SubDepartmentResponse>();
            srdeptList.Insert(0, new SubDepartmentResponse { SubDepartmentId = 0, SubDepartmentName = "Select SubDept" });
            SrDeptList.DataSource = srdeptList;
            SrDeptList.DisplayMember = "SubDepartmentName";
            SrDeptList.ValueMember = "SubDepartmentId";
            SrDeptList.SelectedIndex = 0;

            var srboxnoList = new List<ProductionResponse>();
            srboxnoList.Insert(0, new ProductionResponse { ProductionId = 0, BoxNo = "Select BoxNo" });
            SrBoxNoList.DataSource = srboxnoList;
            SrBoxNoList.DisplayMember = "BoxNo";
            SrBoxNoList.ValueMember = "ProductionId";
            SrBoxNoList.SelectedIndex = 0;

            Log.writeMessage("BCF LoadSearchDropdowns - End : " + DateTime.Now);
        }

        private void ApplyFonts()
        {
            Log.writeMessage("BCF ApplyFonts - Start : " + DateTime.Now);

            this.lineno.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.department.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.mergeno.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.lastboxno.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.lastbox.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.item.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.shade.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.shadecode.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.boxno.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.packingdate.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.dateTimePicker1.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.quality.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.saleorderno.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.packsize.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.frdenier.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.updenier.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.windingtype.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.comport.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.copssize.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.copweight.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.copstock.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.copsitemwt.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.boxpalletitemwt.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.boxtype.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.boxweight.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.copsstock.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.boxstock.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.boxpalletstock.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.productiontype.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.remark.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.remarks.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.scalemodel.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.LineNoList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.DeptList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.MergeNoList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.itemname.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.shadename.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.shadecd.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.ponumber.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.yarn.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.pono.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.yarncode.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.QualityList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.PackSizeList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.WindingTypeList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.ComPortList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.WeighingList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.CopsItemList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.BoxItemList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.SaleOrderList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.prcompany.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.prowner.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.prdate.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.pruser.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.prwtps.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.prqrcode.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.label1.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.copyno.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.wtpercop.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.label5.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.netwt.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.label4.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.tarewt.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.label3.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.grosswtno.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.label2.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.palletwtno.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.palletwt.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.spoolwt.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.spoolno.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.spool.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.prodtype.Font = FontManager.GetFont(8F, FontStyle.Regular);
            //this.palletdetails.Font = FontManager.GetFont(9F, FontStyle.Bold);
            this.label6.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.PalletTypeList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.pquantity.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.qnty.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.addqty.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.flowLayoutPanel1.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.submit.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.saveprint.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.Printinglbl.Font = FontManager.GetFont(9F, FontStyle.Bold);
            this.wgroupbox.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.netwttxtbox.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.netweight.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.grosswttxtbox.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.grossweight.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.copstxtbox.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.tarewghttxtbox.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.tareweight.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.cops.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.gradewiseprodn.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.totalprodbalqty.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.saleordrqty.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.Lastboxlbl.Font = FontManager.GetFont(9F, FontStyle.Bold);
            this.deniervalue.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.denier.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.machineboxheader.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.Machinelbl.Font = FontManager.GetFont(9F, FontStyle.Bold);
            this.grosswterror.Font = FontManager.GetFont(7F, FontStyle.Regular);
            this.palletwterror.Font = FontManager.GetFont(7F, FontStyle.Regular);
            this.spoolwterror.Font = FontManager.GetFont(7F, FontStyle.Regular);
            this.spoolnoerror.Font = FontManager.GetFont(7F, FontStyle.Regular);
            this.Weighboxlbl.Font = FontManager.GetFont(9F, FontStyle.Bold);
            this.Packagingboxlbl.Font = FontManager.GetFont(9F, FontStyle.Bold);
            this.cancelbtn.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.boxnoerror.Font = FontManager.GetFont(7F, FontStyle.Regular);
            this.windingerror.Font = FontManager.GetFont(7F, FontStyle.Regular);
            this.packsizeerror.Font = FontManager.GetFont(7F, FontStyle.Regular);
            this.soerror.Font = FontManager.GetFont(7F, FontStyle.Regular);
            this.qualityerror.Font = FontManager.GetFont(7F, FontStyle.Regular);
            this.mergenoerror.Font = FontManager.GetFont(7F, FontStyle.Regular);
            this.copynoerror.Font = FontManager.GetFont(7F, FontStyle.Regular);
            this.linenoerror.Font = FontManager.GetFont(7F, FontStyle.Regular);
            this.grdsoqty.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.prodnbalqty.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.rowMaterialBox.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.fromdenier.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.uptodenier.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.Font = FontManager.GetFont(9F, FontStyle.Bold);
            this.bppartyname.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.partyshade.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.partyshd.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.partyn.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.salelotvalue.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.salelot.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.owner.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.OwnerList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.fromwt.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.frwt.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.uptowt.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.upwt.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.boxnofrmt.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.boxno.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.findbtn.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.closepopupbtn.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.searchbtn.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.srlineno.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.SrLineNoList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.srdept.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.SrDeptList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.srboxno.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.SrBoxNoList.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.srproddate.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.dateTimePicker2.Font = FontManager.GetFont(8F, FontStyle.Regular);
            this.closelistbtn.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.prevbtn.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.nextbtn.Font = FontManager.GetFont(8F, FontStyle.Bold);
            this.lblPageInfo.Font = FontManager.GetFont(8F, FontStyle.Regular);

            Log.writeMessage("BCF ApplyFonts - End : " + DateTime.Now);
        }

        //private async void ModifyBCFPackingForm_Shown(object sender, EventArgs e)
        //{
        //    try
        //    {

        //        var machineTask = _masterService.GetMachineList("BCFLot", "");
        //        var packsizeTask = _masterService.GetPackSizeList("");
        //        var copsitemTask = _masterService.GetItemList(itemCopsCategoryId, "");
        //        var boxitemTask = _masterService.GetItemList(itemBoxCategoryId, "");
        //        var palletitemTask = _masterService.GetItemList(itemPalletCategoryId, "");
        //        var deptTask = _masterService.GetDepartmentList("");
        //        var ownerTask = _masterService.GetOwnerList("");

        //        // 2. Wait for all to complete
        //        await Task.WhenAll(machineTask, packsizeTask, copsitemTask, boxitemTask, palletitemTask, deptTask, ownerTask);

        //        // 3. Get the results
        //        var machineList = machineTask.Result;
        //        var packsizeList = packsizeTask.Result;
        //        var copsitemList = copsitemTask.Result;
        //        var boxitemList = boxitemTask.Result;
        //        var palletitemList = palletitemTask.Result;
        //        var deptList = deptTask.Result;
        //        var ownerList = ownerTask.Result;

        //        //machine
        //        o_machinesResponse = machineList;
        //        machineList.Insert(0, new MachineResponse { MachineId = 0, MachineName = "Select Line No." });
        //        LineNoList.DataSource = machineList;
        //        LineNoList.DisplayMember = "MachineName";
        //        LineNoList.ValueMember = "MachineId";
        //        LineNoList.SelectedIndex = 0;
        //        LineNoList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        //        LineNoList.AutoCompleteSource = AutoCompleteSource.ListItems;

        //        //packsize
        //        packsizeList.Insert(0, new PackSizeResponse { PackSizeId = 0, PackSizeName = "Select Pack Size" });
        //        PackSizeList.DataSource = packsizeList;
        //        PackSizeList.DisplayMember = "PackSizeName";
        //        PackSizeList.ValueMember = "PackSizeId";
        //        PackSizeList.SelectedIndex = 0;
        //        PackSizeList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        //        PackSizeList.AutoCompleteSource = AutoCompleteSource.ListItems;

        //        var comportList = await Task.Run(() => getComPortList());
        //        //comport
        //        ComPortList.DataSource = comportList;
        //        ComPortList.SelectedIndex = 0;
        //        ComPortList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        //        ComPortList.AutoCompleteSource = AutoCompleteSource.ListItems;

        //        var weightingList = await Task.Run(() => getWeighingList());
        //        //weighting
        //        WeighingList.DataSource = weightingList;
        //        WeighingList.DisplayMember = "Name";
        //        WeighingList.ValueMember = "Id";
        //        WeighingList.SelectedIndex = 0;
        //        WeighingList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        //        WeighingList.AutoCompleteSource = AutoCompleteSource.ListItems;

        //        //copsitem
        //        copsitemList.Insert(0, new ItemResponse { ItemId = 0, Name = "Select Cops Item" });
        //        CopsItemList.DataSource = copsitemList;
        //        CopsItemList.DisplayMember = "Name";
        //        CopsItemList.ValueMember = "ItemId";
        //        CopsItemList.SelectedIndex = 0;
        //        CopsItemList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        //        CopsItemList.AutoCompleteSource = AutoCompleteSource.ListItems;

        //        //boxitem
        //        boxitemList.Insert(0, new ItemResponse { ItemId = 0, Name = "Select Box/Pallet" });
        //        BoxItemList.DataSource = boxitemList;
        //        BoxItemList.DisplayMember = "Name";
        //        BoxItemList.ValueMember = "ItemId";
        //        BoxItemList.SelectedIndex = 0;
        //        BoxItemList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        //        BoxItemList.AutoCompleteSource = AutoCompleteSource.ListItems;

        //        //palletitem
        //        palletitemList.Insert(0, new ItemResponse { ItemId = 0, Name = "Select Box/Pallet" });
        //        PalletTypeList.DataSource = palletitemList;
        //        PalletTypeList.DisplayMember = "Name";
        //        PalletTypeList.ValueMember = "ItemId";
        //        PalletTypeList.SelectedIndex = 0;
        //        PalletTypeList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        //        PalletTypeList.AutoCompleteSource = AutoCompleteSource.ListItems;

        //        o_departmentResponses = deptList;
        //        deptList.Insert(0, new DepartmentResponse { DepartmentId = 0, DepartmentName = "Select Dept" });
        //        DeptList.DataSource = deptList;
        //        DeptList.DisplayMember = "DepartmentName";
        //        DeptList.ValueMember = "DepartmentId";
        //        DeptList.SelectedIndex = 0;
        //        DeptList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        //        DeptList.AutoCompleteSource = AutoCompleteSource.ListItems;

        //        ownerList.Insert(0, new BusinessPartnerResponse { BusinessPartnerId = 0, LegalName = "Select Owner" });
        //        OwnerList.DataSource = ownerList;
        //        OwnerList.DisplayMember = "LegalName";
        //        OwnerList.ValueMember = "BusinessPartnerId";
        //        OwnerList.SelectedIndex = 0;
        //        OwnerList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        //        OwnerList.AutoCompleteSource = AutoCompleteSource.ListItems;

        //        RefreshLastBoxDetails();

        //        isFormReady = true;
        //    }
        //    finally
        //    {
        //        lblLoading.Visible = false;
        //    }
        //}

        private async Task LoadProductionDetailsAsync(ProductionResponse prodResponse)
        {
            Log.writeMessage("BCF LoadProductionDetailsAsync - Start : " + DateTime.Now);

            if (prodResponse != null)
            {
                productionResponse = prodResponse;

                submit.Text = "Update";
                saveprint.Text = "Update && Print";
                submit.Enabled = productionResponse.IsDisabled ? false : true;
                saveprint.Enabled = productionResponse.IsDisabled ? false : true;
                findbtn.Enabled = false;
                cancelbtn.Enabled = true;

                MergeNoList.DataSource = null;
                MergeNoList.Items.Clear();
                MergeNoList.Items.Add("Select MergeNo");
                MergeNoList.Items.Add(productionResponse.LotNo);
                MergeNoList.SelectedItem = productionResponse.LotNo;
                productionRequest.LotId = productionResponse.LotId;
                selectLotId = productionResponse.LotId;

                SaleOrderList.DataSource = null;
                SaleOrderList.Items.Clear();
                SaleOrderList.Items.Add("Select Sale Order Item");
                var salesOrderNumber = "";
                salesOrderNumber = productionResponse.SalesOrderNumber + "--" + productionResponse.SOItemName + "--" + productionResponse.ShadeName + "--" + productionResponse.SOQuantity;
                SaleOrderList.Items.Add(salesOrderNumber);
                SaleOrderList.SelectedItem = salesOrderNumber;
                selectedSONumber = productionResponse.SalesOrderNumber;
                productionRequest.SaleOrderItemsId = productionResponse.SaleOrderItemsId;
                selectedSOId = productionResponse.SaleOrderItemsId;
                SaleOrderList.Enabled = productionResponse.SaleOrderListEnabled;

                QualityList.DataSource = null;
                QualityList.Items.Clear();
                QualityList.Items.Add("Select Quality");
                QualityList.Items.Add(productionResponse.QualityName);
                QualityList.SelectedItem = productionResponse.QualityName;
                productionRequest.QualityId = productionResponse.QualityId;
                //QualityList.Enabled = productionResponse.QualityListEnabled;

                WindingTypeList.DataSource = null;
                WindingTypeList.Items.Clear();
                WindingTypeList.Items.Add("Select Winding Type");
                WindingTypeList.Items.Add(productionResponse.WindingTypeName);
                WindingTypeList.SelectedItem = productionResponse.WindingTypeName;
                productionRequest.WindingTypeId = productionResponse.WindingTypeId;
                selectedWT = productionResponse.WindingTypeName;
                WindingTypeList.Enabled = productionResponse.WindingTypeListEnabled;

                PackSizeList.DataSource = null;
                PackSizeList.Items.Clear();
                PackSizeList.Items.Add("Select Pack Size");
                PackSizeList.Items.Add(productionResponse.PackSizeName);
                PackSizeList.SelectedItem = productionResponse.PackSizeName;
                productionRequest.PackSizeId = productionResponse.PackSizeId;

                CopsItemList.DataSource = null;
                CopsItemList.Items.Clear();
                CopsItemList.Items.Add("Select Cops Item");
                CopsItemList.Items.Add(productionResponse.SpoolItemName);
                CopsItemList.SelectedItem = productionResponse.SpoolItemName;
                productionRequest.SpoolItemId = productionResponse.SpoolItemId;

                BoxItemList.DataSource = null;
                BoxItemList.Items.Clear();
                BoxItemList.Items.Add("Select Box/Pallet");
                BoxItemList.Items.Add(productionResponse.BoxItemName);
                BoxItemList.SelectedItem = productionResponse.BoxItemName;
                productionRequest.BoxItemId = productionResponse.BoxItemId;

                OwnerList.DataSource = null;
                OwnerList.Items.Clear();
                OwnerList.Items.Add("Select Owner");
                OwnerList.SelectedItem = "Select Owner";
                if (!string.IsNullOrEmpty(productionResponse.OwnerName))
                {
                    OwnerList.Items.Add(productionResponse.OwnerName);
                    OwnerList.SelectedItem = productionResponse.OwnerName;
                    productionRequest.OwnerId = productionResponse.OwnerId;
                }

                prodtype.Text = productionResponse.ProductionType;
                productionRequest.ProdTypeId = productionResponse.ProdTypeId;
                remarks.Text = productionResponse.Remarks;
                productionRequest.Remarks = productionResponse.Remarks;
                prcompany.Checked = productionResponse.PrintCompany;
                productionRequest.PrintCompany = productionResponse.PrintCompany;
                prowner.Checked = productionResponse.PrintOwner;
                productionRequest.PrintOwner = productionResponse.PrintOwner;
                prdate.Checked = productionResponse.PrintDate;
                productionRequest.PrintDate = productionResponse.PrintDate;
                pruser.Checked = productionResponse.PrintUser;
                productionRequest.PrintUser = productionResponse.PrintUser;
                productionRequest.PrintHindiWords = productionResponse.PrintHindiWords;
                prwtps.Checked = productionResponse.PrintWTPS;
                productionRequest.PrintWTPS = productionResponse.PrintWTPS;
                prqrcode.Checked = productionResponse.PrintQRCode;
                productionRequest.PrintQRCode = productionResponse.PrintQRCode;
                productionRequest.PrintTwist = productionResponse.PrintTwist;
                boxnofrmt.Text = (!string.IsNullOrEmpty(productionResponse.BoxNoFmtd)) ? productionResponse.BoxNoFmtd : "";
                dateTimePicker1.Text = productionResponse.ProductionDate.ToString();
                dateTimePicker1.Value = productionResponse.ProductionDate;
                lotsDetailsList = new List<LotsDetailsResponse>();
                if (productionResponse.LotsDetailsResponse.Count > 0)
                {
                    rowMaterial.Columns.Clear();
                    rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "PrevLotType", DataPropertyName = "PrevLotType", HeaderText = "Prev.LotType" });
                    rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "PrevLotNo", DataPropertyName = "PrevLotNo", HeaderText = "Prev.LotNo" });
                    rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "PrevLotItemName", DataPropertyName = "PrevLotItemName", HeaderText = "Prev.LotItem" });
                    rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "PrevLotShadeName", DataPropertyName = "PrevLotShadeName", HeaderText = "Prev.LotShade" });
                    rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "PrevLotQuality", DataPropertyName = "PrevLotQuality", HeaderText = "Quality" });
                    rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductionPerc", DataPropertyName = "ProductionPerc", HeaderText = "Production %" });
                    rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "EffectiveFrom", DataPropertyName = "EffectiveFrom", HeaderText = "EffectiveFrom", Width = 150, DefaultCellStyle = { Format = "dd-MM-yyyy hh:mm tt" } });
                    rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "EffectiveUpto", DataPropertyName = "EffectiveUpto", HeaderText = "EffectiveUpto", Width = 150, DefaultCellStyle = { Format = "dd-MM-yyyy hh:mm tt" } });
                    rowMaterial.DataSource = productionResponse.LotsDetailsResponse;
                    lotsDetailsList = productionResponse.LotsDetailsResponse;
                }
                itemname.Text = (!string.IsNullOrEmpty(productionResponse.ItemName)) ? productionResponse.ItemName : "";
                shadename.Text = (!string.IsNullOrEmpty(productionResponse.ShadeName)) ? productionResponse.ShadeName : "";
                shadecd.Text = (!string.IsNullOrEmpty(productionResponse.ShadeCode)) ? productionResponse.ShadeCode : "";
                ponumber.Text = (!string.IsNullOrEmpty(productionResponse.PONo)) ? productionResponse.PONo.ToString() : "";
                yarn.Text = (!string.IsNullOrEmpty(productionResponse.Yarncode)) ? productionResponse.Yarncode.ToString() : "";
                deniervalue.Text = productionResponse.Denier.ToString();
                salelotvalue.Text = (!string.IsNullOrEmpty(productionResponse.SaleLot)) ? productionResponse.SaleLot.ToString() : "";
                productionRequest.SaleLot = productionResponse.SaleLot;
                frdenier.Text = productionResponse.FromDenier.ToString();
                updenier.Text = productionResponse.UpToDenier.ToString();
                startWeight = productionResponse.StartWeight;
                endWeight = productionResponse.EndWeight;
                frwt.Text = productionResponse.StartWeight.ToString();
                upwt.Text = productionResponse.EndWeight.ToString();
                copsitemwt.Text = productionResponse.CopsItemWeight.ToString();
                boxpalletitemwt.Text = productionResponse.BoxItemWeight.ToString();
                //palletwtno.Text = productionResponse.BoxItemWeight.ToString();
                totalSOQty = productionResponse.SOQuantity;
                totalWTQty = productionResponse.WindingQuantity;
                grdsoqty.Text = totalSOQty.ToString("F2");
                totalProdQty = productionResponse.ProducedQuantity;
                RefreshGradewiseGrid();
                RefreshWindingGrid();
                productionRequest.ItemId = productionResponse.ItemId;
                productionRequest.ShadeId = productionResponse.ShadeId;
                productionRequest.TwistId = productionResponse.TwistId;
                productionRequest.ContainerTypeId = productionResponse.ContainerTypeId;
                if (productionResponse.PalletDetailsResponse.Count > 0)
                {
                    if (productionResponse?.PalletDetailsResponse != null && productionResponse.PalletDetailsResponse.Any())
                    {
                        this.BeginInvoke((Action)(() =>
                        BindPalletDetails(productionResponse.PalletDetailsResponse)
                        ));
                    }
                }

                LineNoList.DataSource = null;
                LineNoList.Items.Clear();
                LineNoList.Items.Add("Select Line No.");
                LineNoList.Items.Add(productionResponse.MachineName);
                LineNoList.SelectedItem = productionResponse.MachineName;
                productionRequest.MachineId = productionResponse.MachineId;
                productionRequest.PackingType = productionResponse.PackingType;
                selectedMachineid = productionResponse.MachineId;

                DeptList.DataSource = null;
                DeptList.Items.Clear();
                DeptList.Items.Add("Select Dept");
                DeptList.Items.Add(productionResponse.SubDepartmentName);
                DeptList.SelectedItem = productionResponse.SubDepartmentName;
                productionRequest.SubDepartmentId = productionResponse.SubDepartmentId;
                selectedSubDeptId = productionResponse.SubDepartmentId;

                palletwtno.Text = productionResponse.EmptyBoxPalletWt.ToString();
                productionRequest.EmptyBoxPalletWt = productionResponse.EmptyBoxPalletWt;
                grosswtno.Text = productionResponse.GrossWt.ToString();
                productionRequest.GrossWt = productionResponse.GrossWt;
                tarewt.Text = productionResponse.TareWt.ToString();
                productionRequest.TareWt = productionResponse.TareWt;
                netwt.Text = productionResponse.NetWt.ToString();
                productionRequest.NetWt = productionResponse.NetWt;
                selectedMainItemTypeid = productionResponse.MainItemTypeId;
                selectedItemTypeid = productionResponse.ItemTypeId;
                spoolno.Text = productionResponse.Spools.ToString();
                productionRequest.Spools = productionResponse.Spools;
                spoolwt.Text = productionResponse.SpoolsWt.ToString();
                productionRequest.SpoolsWt = productionResponse.SpoolsWt;
                AdjustNameByCharCount();

                _cmethod.SetReadOnlyBlue(LineNoList, false, false);
                _cmethod.SetReadOnlyBlue(DeptList, false, false);
                _cmethod.SetReadOnlyBlue(PackSizeList, false, false);
                _cmethod.SetReadOnlyBlue(SaleOrderList, false, false);
                _cmethod.SetReadOnlyBlue(WindingTypeList, false, false);
                _cmethod.SetReadOnlyBlue(QualityList, false, false);
                _cmethod.SetReadOnlyBlue(MergeNoList, false, false);
                _cmethod.SetReadOnlyBlue(CopsItemList, false, false);
                _cmethod.SetReadOnlyBlue(BoxItemList, false, false);
                _cmethod.SetReadOnlyBlue(OwnerList, false, false);
                _cmethod.SetReadOnlyBlue(ComPortList, false, false);
                _cmethod.SetReadOnlyBlue(WeighingList, false, false);
                _cmethod.SetReadOnlyBlue(PalletTypeList, false, false);
                _cmethod.SetReadOnlyBlue(remarks, false, false);
                _cmethod.SetReadOnlyBlue(remarks, false, false);
                _cmethod.SetReadOnlyBlue(prcompany, false, false);
                _cmethod.SetReadOnlyBlue(prowner, false, false);
                _cmethod.SetReadOnlyBlue(prdate, false, false);
                _cmethod.SetReadOnlyBlue(pruser, false, false);
                _cmethod.SetReadOnlyBlue(prwtps, false, false);
                _cmethod.SetReadOnlyBlue(prqrcode, false, false);
                _cmethod.SetReadOnlyBlue(spoolno, false, false);
                _cmethod.SetReadOnlyBlue(palletwtno, false, false);
                _cmethod.SetReadOnlyBlue(grosswtno, false, false);
                _cmethod.SetReadOnlyBlue(netwt, false, false);
                _cmethod.SetReadOnlyBlue(copyno, false, false);
            }

            Log.writeMessage("BCF LoadProductionDetailsAsync - End : " + DateTime.Now);
        }

        private void BindPalletDetails(List<ProductionPalletDetailsResponse> palletDetailsResponse)
        {
            Log.writeMessage("BCF BindPalletDetails - Start : " + DateTime.Now);

            flowLayoutPanel1.Controls.Clear();
            rowCount = 0;
            headerAdded = false;

            // add header first
            AddHeader();

            foreach (var palletDetail in palletDetailsResponse)
            {
                var palletItemList = _masterService.GetItemList(itemPalletCategory, "").Result;
                var selectedItem = palletItemList.FirstOrDefault(x => x.ItemId == palletDetail.PalletId);

                if (selectedItem == null)
                {
                    selectedItem = new ItemResponse { ItemId = palletDetail.PalletId, Name = $"Pallet {palletDetail.PalletId}" };
                }

                rowCount++;

                Panel rowPanel = new Panel();
                rowPanel.Size = new Size(width, 25);
                rowPanel.BorderStyle = BorderStyle.None;

                rowPanel.Paint += (s, pe) =>
                {
                    using (Pen pen = new Pen(Color.FromArgb(230, 230, 230), 1)) // thickness = 1
                    {
                        // dashed border example: pen.DashStyle = DashStyle.Dash;
                        pe.Graphics.DrawLine(
                            pen,
                            0, rowPanel.Height - 1,
                            rowPanel.Width, rowPanel.Height - 1
                        );
                    }
                };

                // SrNo
                System.Windows.Forms.Label lblSrNo = new System.Windows.Forms.Label() { Text = rowCount.ToString(), Width = 20, Location = new System.Drawing.Point(2, 0), Font = FontManager.GetFont(7F, FontStyle.Regular) };

                // Item Name
                System.Windows.Forms.Label lblItem = new System.Windows.Forms.Label() { Name = "lblItemName", Text = selectedItem.Name, AutoSize = false, Width = 240, MaximumSize = new Size(280, 240), Location = new System.Drawing.Point(40, 2), Font = FontManager.GetFont(7F, FontStyle.Regular), Tag = selectedItem.ItemId, TextAlign = ContentAlignment.TopLeft };
                lblItem.Height = TextRenderer.MeasureText(lblItem.Text, lblItem.Font, new Size(lblItem.Width, int.MaxValue), TextFormatFlags.WordBreak).Height;
                // Qty
                System.Windows.Forms.Label lblQty = new System.Windows.Forms.Label() { Text = palletDetail.Quantity.ToString(), Width = 50, Location = new System.Drawing.Point(310, 0), Font = FontManager.GetFont(7F, FontStyle.Regular) };
                // Edit Button
                System.Windows.Forms.Button btnEdit = new System.Windows.Forms.Button()
                {
                    Text = "",
                    Size = new Size(20, 20),
                    Location = new System.Drawing.Point(360, 0),
                    Font = FontManager.GetFont(7F, FontStyle.Regular),
                    BackColor = Color.FromArgb(230, 240, 255),
                    ForeColor = Color.FromArgb(51, 133, 255),
                    Tag = new Tuple<ItemResponse, System.Windows.Forms.Label>(selectedItem, lblQty),
                    FlatStyle = FlatStyle.Flat,
                    Image = _cmethod.ResizeImage(Properties.Resources.icons8_edit_48, 16, 16), // your image
                    ImageAlign = ContentAlignment.MiddleCenter,
                };
                btnEdit.UseVisualStyleBackColor = false;
                btnEdit.FlatAppearance.BorderColor = Color.FromArgb(51, 133, 255);
                btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(210, 230, 255);
                btnEdit.FlatAppearance.MouseDownBackColor = Color.FromArgb(180, 210, 255);
                btnEdit.FlatAppearance.BorderSize = 0;
                btnEdit.TabIndex = 4;
                btnEdit.TabStop = true;
                btnEdit.Cursor = Cursors.Hand;
                btnEdit.Paint += (s, f) =>
                {
                    var rect = new Rectangle(0, 0, btnEdit.Width - 1, btnEdit.Height - 1);

                    using (GraphicsPath path = _cmethod.GetRoundedRect(rect, 4)) // radius = 4
                    using (Pen borderPen = new Pen(btnEdit.FlatAppearance.BorderColor, btnEdit.FlatAppearance.BorderSize))
                    using (SolidBrush brush = new SolidBrush(btnEdit.BackColor))
                    {
                        f.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                        f.Graphics.FillPath(brush, path);

                        f.Graphics.DrawPath(borderPen, path);

                        if (btnEdit.Image != null)
                        {
                            int imgX = (btnEdit.Width - btnEdit.Image.Width) / 2;
                            int imgY = (btnEdit.Height - btnEdit.Image.Height) / 2;
                            f.Graphics.DrawImage(btnEdit.Image, imgX, imgY);
                        }

                        if (btnEdit.Focused)
                        {
                            ControlPaint.DrawFocusRectangle(f.Graphics, rect);
                        }

                        //TextRenderer.DrawText(
                        //    f.Graphics,
                        //    btnEdit.Text,
                        //    btnEdit.Font,
                        //    rect,
                        //    btnEdit.ForeColor,
                        //    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                        //);
                    }
                };
                btnEdit.Click += editPallet_Click;

                // Delete Button
                System.Windows.Forms.Button btnDelete = new System.Windows.Forms.Button()
                {
                    Name = "btnRemove",
                    Text = "",
                    Size = new Size(20, 20),
                    Location = new System.Drawing.Point(390, 0),
                    Font = FontManager.GetFont(7F, FontStyle.Regular),
                    BackColor = Color.FromArgb(255, 230, 230),
                    ForeColor = Color.FromArgb(255, 51, 51),
                    Tag = rowPanel,
                    FlatStyle = FlatStyle.Flat,
                    Image = _cmethod.ResizeImage(Properties.Resources.icons8_trash_24, 16, 16), // your image
                    ImageAlign = ContentAlignment.MiddleCenter,
                };
                btnDelete.FlatAppearance.BorderColor = Color.FromArgb(255, 51, 51);
                btnDelete.FlatAppearance.BorderSize = 1;
                btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 204, 204);
                btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 230, 230);
                btnDelete.FlatAppearance.BorderSize = 0;
                btnDelete.TabIndex = 5;
                btnDelete.TabStop = true;
                btnDelete.Cursor = Cursors.Hand;
                btnDelete.Paint += (s, f) =>
                {
                    var button = (System.Windows.Forms.Button)s;
                    var rect = new Rectangle(0, 0, button.Width - 1, button.Height - 1);

                    // button color change for enabled/disabled
                    Color backColor = button.Enabled ? button.BackColor : Color.LightGray;
                    Color borderColor = button.Enabled ? button.FlatAppearance.BorderColor : Color.Gray;
                    Color foreColor = button.Enabled ? button.ForeColor : Color.DarkGray;

                    using (GraphicsPath path = _cmethod.GetRoundedRect(rect, 4))
                    using (Pen borderPen = new Pen(borderColor, button.FlatAppearance.BorderSize))
                    using (SolidBrush brush = new SolidBrush(backColor))
                    {
                        f.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        f.Graphics.FillPath(brush, path);
                        f.Graphics.DrawPath(borderPen, path);

                        if (btnDelete.Image != null)
                        {
                            int imgX = (btnDelete.Width - btnDelete.Image.Width) / 2;
                            int imgY = (btnDelete.Height - btnDelete.Image.Height) / 2;
                            f.Graphics.DrawImage(btnDelete.Image, imgX, imgY);
                        }

                        if (btnDelete.Focused)
                        {
                            ControlPaint.DrawFocusRectangle(f.Graphics, rect);
                        }

                        //TextRenderer.DrawText(
                        //    f.Graphics,
                        //    button.Text,
                        //    button.Font,
                        //    rect,
                        //    foreColor,
                        //    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                        //);
                    }
                };
                // Remove Row
                btnDelete.Click += (s, args) =>
                {
                    flowLayoutPanel1.Controls.Remove(rowPanel);
                    ReorderSrNo();
                };

                rowPanel.Controls.Add(lblSrNo);
                rowPanel.Controls.Add(lblItem);
                rowPanel.Controls.Add(lblQty);
                rowPanel.Controls.Add(btnEdit);
                rowPanel.Controls.Add(btnDelete);
                rowPanel.Tag = new Tuple<ItemResponse, System.Windows.Forms.Label>(selectedItem, lblQty);
                //if itemname is larger then increase the rowPanel height and change its location point
                if (lblItem.Height > 20)
                {
                    int rowHeight = Math.Max(lblItem.Height + 2, 30);
                    rowPanel.Size = new Size(width, rowHeight);
                    int newY = (rowPanel.Height - lblItem.Height) / 2;
                    lblItem.Location = new System.Drawing.Point(lblItem.Location.X, newY);
                    lblSrNo.Location = new System.Drawing.Point(2, 2);
                }
                flowLayoutPanel1.Controls.Add(rowPanel);
            }

            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.WrapContents = false;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Margin = Padding.Empty;
            flowLayoutPanel1.Padding = new Padding(0);

            Log.writeMessage("BCF BindPalletDetails - End : " + DateTime.Now);
        }

        private async void LineNoList_SelectedIndexChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF LineNoList_SelectedIndexChanged - Start : " + DateTime.Now);

            if (!isFormReady) return; // skip during load

            if (suppressEvents) return;     //Prevent recursive refresh

            if (LineNoList.Items.Count == 0) return;

            if (LineNoList.SelectedIndex <= 0)
            {
                selectedMachineid = 0;
                return;
            }
            suppressEvents = true;          //Freeze dependent dropdown events
            lblLoading.Visible = true;
            try
            {
                if (LineNoList.SelectedValue != null)
                {
                    MachineResponse selectedMachine = (MachineResponse)LineNoList.SelectedItem;
                    int selectedMachineId = selectedMachine.MachineId;
                    if (selectedMachineId > 0)
                    {
                        productionRequest.MachineId = selectedMachineId;
                        productionRequest.PackingType = selectedMachine.PackingType;
                        if (selectedMachine != null)
                        {
                            var deptTask = _masterService.GetDepartmentList(BCFPacking, selectedMachine.SubDepartmentName,null).Result;
                            deptTask.Insert(0, new SubDepartmentResponse { SubDepartmentId = 0, SubDepartmentName = "Select Dept" });
                            DeptList.SelectedIndexChanged -= DeptList_SelectedIndexChanged;
                            DeptList.DataSource = deptTask;
                            DeptList.SelectedValue = selectedMachine.SubDepartmentId;
                            selectedSubDeptId = selectedMachine.SubDepartmentId;
                            selectedDeptId = selectedMachine.DepartmentId;
                            productionRequest.SubDepartmentId = selectedSubDeptId;
                            //var filteredDepts = o_departmentResponses.Where(m => m.DepartmentId == selectedMachine.DepartmentId).ToList();
                            //filteredDepts.Insert(0, new DepartmentResponse { DepartmentId = 0, DepartmentName = "Select Dept" });
                            //DeptList.DataSource = filteredDepts;
                            DeptList.DisplayMember = "SubDepartmentName";
                            DeptList.ValueMember = "SubDepartmentId";
                            if (DeptList.Items.Count > 1)
                            {
                                DeptList.SelectedIndex = 1;
                            }
                            DeptList_SelectedIndexChanged(DeptList, EventArgs.Empty);
                        }

                        MergeNoList.DataSource = null;
                        MergeNoList.Items.Clear();
                        MergeNoList.Items.Add("Select MergeNo");
                        MergeNoList.SelectedItem = "Select MergeNo";

                        ResetDependentDropdownValues();

                        //var getLots = _productionService.getLotList(selectedMachineId, "").Result;
                        //getLots.Insert(0, new LotsResponse { LotId = 0, LotNoFrmt = "Select MergeNo" });
                        //MergeNoList.DataSource = getLots;
                        //MergeNoList.DisplayMember = "LotNoFrmt";
                        //MergeNoList.ValueMember = "LotId";
                        //MergeNoList.SelectedIndex = 0;
                        //MergeNoList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        //MergeNoList.AutoCompleteSource = AutoCompleteSource.ListItems;

                        //if (_productionId > 0 && productionResponse != null)
                        //{
                        //    if (selectedMachineId == productionResponse.MachineId)
                        //    {
                        //        MergeNoList.SelectedValue = productionResponse.LotId;
                        //        DeptList.SelectedValue = productionResponse.DepartmentId;
                        //    }
                        //}
                    }
                }
            }
            finally
            {
                lblLoading.Visible = false;
                suppressEvents = false;             //Allow events again
            }

            Log.writeMessage("BCF LineNoList_SelectedIndexChanged - End : " + DateTime.Now);
        }

        private void LinoNoList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF LinoNoList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= LinoNoList_TextUpdate;

                cb.SelectedIndex = 0;   // "Select Line No."
                cb.Text = string.Empty;
                cb.DroppedDown = false;
                selectedMachineid = 0;

                cb.TextUpdate += LinoNoList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                //LineNoList.Items.Clear();

                List<MachineResponse> machineList = new List<MachineResponse>();
                if (selectedSubDeptId == 0)
                {
                    machineList = _masterService.GetMachineList(BCFLot, typedText).Result.OrderBy(x => x.MachineName).ToList();

                    machineList.Insert(0, new MachineResponse { MachineId = 0, MachineName = "Select Line No." });
                }
                else
                {
                    machineList = _masterService.GetMachineBySubDepartmentIdAndLotType(selectedSubDeptId, BCFLot).Result.OrderBy(x => x.MachineName).ToList();

                    machineList.Insert(0, new MachineResponse { MachineId = 0, MachineName = "Select Line No." });
                }

                LineNoList.BeginUpdate();
                LineNoList.DataSource = null;
                LineNoList.DisplayMember = "MachineName";
                LineNoList.ValueMember = "MachineId";
                LineNoList.DataSource = machineList;
                LineNoList.EndUpdate();

                LineNoList.TextUpdate -= LinoNoList_TextUpdate;
                LineNoList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                LineNoList.SelectionLength = typedText.Length;
                LineNoList.SelectedIndex = -1;
                LineNoList.Text = typedText;
                LineNoList.SelectionStart = cursorPosition;
                LineNoList.TextUpdate += LinoNoList_TextUpdate;
            }

            Log.writeMessage("BCF LinoNoList_TextUpdate - End : " + DateTime.Now);
        }

        private async void MergeNoList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Log.writeMessage("BCF MergeNoList_SelectionChangeCommitted - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (suppressEvents) return;

            if (MergeNoList.Items.Count == 0) return;

            if (MergeNoList.SelectedIndex < 0)
            {
                ResetLotValues();
                return;
            }
            suppressEvents = true;
            lblLoading.Visible = true;
            try
            {
                if (MergeNoList.SelectedValue != null)
                {
                    LotsResponse selectedLot = (LotsResponse)MergeNoList.SelectedItem;
                    int selectedLotId = selectedLot.LotId;
                    if (selectedLotId < 0) { ResetLotValues(); return; }
                    if (selectedLotId > 0)
                    {
                        ResetDependentDropdownValues();
                        productionRequest.LotId = selectedLot.LotId;
                        if (selectedMachineid == 0)
                        {
                            MergeNoList.DataSource = null;
                            MergeNoList.Items.Clear();
                            MergeNoList.Items.Add("Select MergeNo");
                            MergeNoList.Items.Add(selectedLot.LotNoFrmt);
                            MergeNoList.SelectedItem = selectedLot.LotNoFrmt;
                            productionRequest.LotId = selectedLot.LotId;
                            selectLotId = selectedLot.LotId;

                            LineNoList.DataSource = null;
                            LineNoList.Items.Clear();
                            LineNoList.Items.Add("Select Line No.");
                            LineNoList.Items.Add(selectedLot.MachineName);
                            LineNoList.SelectedItem = selectedLot.MachineName;
                            productionRequest.MachineId = selectedLot.MachineId;
                            productionRequest.PackingType = selectedLot.PackingType;
                            selectedMachineid = selectedLot.MachineId;
                        }
                        if (selectedSubDeptId == 0)
                        {
                            DeptList.DataSource = null;
                            DeptList.Items.Clear();
                            DeptList.Items.Add("Select Dept");
                            DeptList.Items.Add(selectedLot.SubDepartmentName);
                            DeptList.SelectedItem = selectedLot.SubDepartmentName;
                            productionRequest.SubDepartmentId = selectedLot.SubDepartmentId;
                            selectedSubDeptId = selectedLot.SubDepartmentId;
                            selectedDeptId = selectedLot.DepartmentId;
                        }
                        selectLotId = selectedLotId;
                        lotResponse = _productionService.getLotById(selectedLotId).Result;
                        if (lotResponse != null)
                        {
                            itemname.Text = (!string.IsNullOrEmpty(lotResponse.ItemName)) ? lotResponse.ItemName : "";
                            shadename.Text = (!string.IsNullOrEmpty(lotResponse.ShadeName)) ? lotResponse.ShadeName : "";
                            AdjustNameByCharCount();
                            shadecd.Text = (!string.IsNullOrEmpty(lotResponse.ShadeCode)) ? lotResponse.ShadeCode : "";
                            deniervalue.Text = lotResponse.Denier.ToString();
                            salelotvalue.Text = (!string.IsNullOrEmpty(lotResponse.SaleLot)) ? lotResponse.SaleLot.ToString() : null;
                            productionRequest.SaleLot = (!string.IsNullOrEmpty(lotResponse.SaleLot)) ? lotResponse.SaleLot : null;
                            ponumber.Text = (!string.IsNullOrEmpty(lotResponse.PONo)) ? lotResponse.PONo : "";
                            yarn.Text = (!string.IsNullOrEmpty(lotResponse.Yarncode)) ? lotResponse.Yarncode : "";
                            productionRequest.MachineId = lotResponse.MachineId;
                            productionRequest.PackingType = lotResponse.PackingType;
                            productionRequest.ItemId = lotResponse.ItemId;
                            productionRequest.ShadeId = lotResponse.ShadeId;
                            LineNoList.SelectedValue = lotResponse.MachineId;
                            selectedItemTypeid = lotResponse.ItemTypeId;
                            selectedMainItemTypeid = lotResponse.MainItemTypeId;

                            //if (lotResponse.ItemId > 0)
                            //{
                            //    var itemResponse = _masterService.GetItemById(lotResponse.ItemId).Result;
                            //    if (itemResponse != null)
                            //    {
                            //        selectedItemTypeid = itemResponse.ItemTypeId;
                                    var qualityList = _masterService.GetQualityListByItemTypeId(selectedItemTypeid).Result.OrderBy(x => x.Name).ToList();
                                    qualityList.Insert(0, new QualityResponse { QualityId = 0, Name = "Select Quality" });
                                    QualityList.DataSource = qualityList;
                                    QualityList.DisplayMember = "Name";
                                    QualityList.ValueMember = "QualityId";
                                    //QualityList.SelectedIndex = 0;
                                    //QualityList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                                    //QualityList.AutoCompleteSource = AutoCompleteSource.ListItems;
                                    //QualityList.DropDownStyle = ComboBoxStyle.DropDown;
                                    if (QualityList.Items.Count > 1)
                                    {
                                        QualityList.SelectedIndex = 1;
                                        //QualityList.Enabled = false;
                                    }
                                    else if (QualityList.Items.Count > 0) // fallback to first item if only one exists
                                    {
                                        QualityList.SelectedIndex = 0;
                                    }
                                    else
                                    {
                                        QualityList.SelectedIndex = -1; // no selection possible
                                    }
                                    if (QualityList.SelectedIndex >= 0)
                                    {
                                        int firstQualityId = Convert.ToInt32(QualityList.SelectedValue);
                                        productionRequest.QualityId = firstQualityId;
                                    }
                            //    }
                            //}
                        }

                        var getWindingType = new List<WindingTypeResponse>();
                        getWindingType = _productionService.getWinderTypeList(selectedLotId, "").Result;
                        getWindingType.Insert(0, new WindingTypeResponse { WindingTypeId = 0, WindingTypeName = "Select Winding Type" });
                        if (getWindingType.Count <= 1)
                        {
                            getWindingType = _masterService.GetWindingTypeList("").Result;
                            getWindingType.Insert(0, new WindingTypeResponse { WindingTypeId = 0, WindingTypeName = "Select Winding Type" });

                        }
                        WindingTypeList.DataSource = getWindingType;
                        WindingTypeList.DisplayMember = "WindingTypeName";
                        WindingTypeList.ValueMember = "WindingTypeId";
                        if (WindingTypeList.Items.Count > 2)
                        {
                            WindingTypeList.SelectedIndex = 0;
                        }
                        else if (WindingTypeList.Items.Count > 1)
                        {
                            WindingTypeList.SelectedIndex = 1;
                            WindingTypeList.Enabled = false;
                        }
                        else if (WindingTypeList.Items.Count > 0) // fallback to first item if only one exists
                        {
                            WindingTypeList.SelectedIndex = 0;
                        }
                        else
                        {
                            WindingTypeList.SelectedIndex = -1; // no selection possible
                        }
                        if (WindingTypeList.SelectedIndex >= 0)
                        {
                            int firstWTId = Convert.ToInt32(WindingTypeList.SelectedValue);
                            productionRequest.WindingTypeId = firstWTId;
                        }
                        //WindingTypeList.SelectedIndex = 0;
                        //WindingTypeList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        //WindingTypeList.AutoCompleteSource = AutoCompleteSource.ListItems;

                        var getSaleOrder = _productionService.getSaleOrderList(selectedLotId, "").Result.OrderBy(x => x.ItemName).ToList();
                        getSaleOrder.Insert(0, new LotSaleOrderDetailsResponse { SaleOrderItemsId = 0, ItemName = "Select Sale Order Item" });
                        SaleOrderList.DataSource = getSaleOrder;
                        SaleOrderList.DisplayMember = "ItemName";
                        SaleOrderList.ValueMember = "SaleOrderItemsId";
                        //SaleOrderList.SelectedIndex = 0;
                        //SaleOrderList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        //SaleOrderList.AutoCompleteSource = AutoCompleteSource.ListItems;
                        if (SaleOrderList.Items.Count == 2)
                        {
                            SaleOrderList.SelectedIndex = 1;   // Select the single record
                            SaleOrderList.Enabled = false;     // Disable user selection
                            SaleOrderList_SelectedIndexChanged(SaleOrderList, EventArgs.Empty);
                        }
                        else
                        {
                            SaleOrderList.Enabled = true;      // Allow user selection
                            SaleOrderList.SelectedIndex = 0;  // Optional: no default selection
                        }
                        SaleOrderList_SelectedIndexChanged(SaleOrderList, EventArgs.Empty);
                        lotsDetailsList = new List<LotsDetailsResponse>();
                        productionRequest.ProductionDate = dateTimePicker1.Value;
                        lotsDetailsList = _productionService.getLotsDetailsByLotsIdAndProductionDate(selectedLotId, productionRequest.ProductionDate).Result;
                        if (lotsDetailsList.Count > 0)
                        {
                            rowMaterial.Columns.Clear();
                            rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "PrevLotType", DataPropertyName = "PrevLotType", HeaderText = "Prev.LotType" });
                            rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "PrevLotNo", DataPropertyName = "PrevLotNo", HeaderText = "Prev.LotNo" });
                            rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "PrevLotItemName", DataPropertyName = "PrevLotItemName", HeaderText = "Prev.LotItem" });
                            rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "PrevLotShadeName", DataPropertyName = "PrevLotShadeName", HeaderText = "Prev.LotShade" });
                            rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "PrevLotQuality", DataPropertyName = "PrevLotQuality", HeaderText = "Quality" });
                            rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductionPerc", DataPropertyName = "ProductionPerc", HeaderText = "Production %" });
                            rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "EffectiveFrom", DataPropertyName = "EffectiveFrom", HeaderText = "EffectiveFrom", Width = 150, DefaultCellStyle = { Format = "dd-MM-yyyy hh:mm tt" } });
                            rowMaterial.Columns.Add(new DataGridViewTextBoxColumn { Name = "EffectiveUpto", DataPropertyName = "EffectiveUpto", HeaderText = "EffectiveUpto", Width = 150, DefaultCellStyle = { Format = "dd-MM-yyyy hh:mm tt" } });
                            rowMaterial.DataSource = lotsDetailsList;
                        }

                        //if (_productionId > 0 && productionResponse != null)
                        //{
                        //    if (selectLotId == productionResponse.LotId)
                        //    {
                        //        SaleOrderList.SelectedValue = productionResponse.SaleOrderItemsId;
                        //    }
                        //}
                    }

                }
            }
            finally
            {
                lblLoading.Visible = false;
                suppressEvents = false;
            }

            Log.writeMessage("BCF MergeNoList_SelectionChangeCommitted - End : " + DateTime.Now);
        }

        private void MergeNoList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF MergeNoList_TextUpdate - Start : " + DateTime.Now);

            if (suppressEvents) return;

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= MergeNoList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;
                ResetLotValues();

                cb.TextUpdate += MergeNoList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                suppressEvents = true;

                //MergeNoList.Items.Clear();

                List<LotsResponse> mergenoList = new List<LotsResponse>();
                if (selectedMachineid > 0)
                {
                    mergenoList = _productionService.getLotList(selectedMachineid, typedText).Result.OrderBy(x => x.LotNoFrmt).ToList();

                    mergenoList.Insert(0, new LotsResponse { LotId = 0, LotNoFrmt = "Select MergeNo" });
                }
                else
                {
                    mergenoList = _productionService.getLotsByLotType(BCFLot, typedText).Result.OrderBy(x => x.LotNoFrmt).ToList();

                    mergenoList.Insert(0, new LotsResponse { LotId = 0, LotNoFrmt = "Select MergeNo" });
                }

                MergeNoList.BeginUpdate();
                MergeNoList.DataSource = null;
                MergeNoList.DisplayMember = "LotNoFrmt";
                MergeNoList.ValueMember = "LotId";
                MergeNoList.DataSource = mergenoList;
                MergeNoList.EndUpdate();

                MergeNoList.TextUpdate -= MergeNoList_TextUpdate;
                MergeNoList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                MergeNoList.SelectionLength = typedText.Length;
                MergeNoList.SelectedIndex = -1;
                MergeNoList.Text = typedText;
                MergeNoList.SelectionStart = cursorPosition;
                MergeNoList.TextUpdate += MergeNoList_TextUpdate;

                suppressEvents = false;
            }

            Log.writeMessage("BCF MergeNoList_TextUpdate - End : " + DateTime.Now);
        }

        private void ResetLotValues()
        {
            Log.writeMessage("BCF ResetLotValues - Start : " + DateTime.Now);

            itemname.Text = "";
            shadename.Text = "";
            shadecd.Text = "";
            deniervalue.Text = "";
            salelotvalue.Text = "";
            partyn.Text = "";
            partyshade.Text = "";
            frdenier.Text = "";
            updenier.Text = "";
            startWeight = 0;
            endWeight = 0;
            frwt.Text = "";
            upwt.Text = "";
            ponumber.Text = "";
            yarn.Text = "";
            lotResponse = new LotsResponse();
            lotsDetailsList = new List<LotsDetailsResponse>();
            ResetDependentDropdownValues();
            rowMaterial.Columns.Clear();
            windinggrid.Columns.Clear();
            qualityqty.Columns.Clear();
            totalProdQty = 0;
            totalWTProdQty = 0;
            prodnbalqty.Text = "";
            selectedSOId = 0;
            totalSOQty = 0;
            totalWTQty = 0;
            grdsoqty.Text = "";
            balanceQty = 0;
            balanceWTQty = 0;
            selectLotId = 0;
            selectedSONumber = "";
            selectedWT = "";
            selectedItemTypeid = 0;
            //flowLayoutPanel1.Controls.Clear();
            //rowCount = 0;
            //AddHeader();

            Log.writeMessage("BCF ResetLotValues - End : " + DateTime.Now);
        }

        private async void PackSizeList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Log.writeMessage("BCF PackSizeList_SelectionChangeCommitted - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (PackSizeList.SelectedIndex <= 0)
            {
                frdenier.Text = "0";
                updenier.Text = "0";
                frwt.Text = "0";
                upwt.Text = "0";
                return;
            }

            lblLoading.Visible = true;
            try
            {
                if (PackSizeList.SelectedValue != null)
                {
                    PackSizeResponse selectedPacksize = (PackSizeResponse)PackSizeList.SelectedItem;
                    int selectedPacksizeId = selectedPacksize.PackSizeId;

                    productionRequest.PackSizeId = selectedPacksizeId;
                    if (selectedPacksizeId > 0)
                    {
                        var packsize = _masterService.GetPackSizeById(selectedPacksizeId).Result;
                        frdenier.Text = packsize.FromDenier.ToString();
                        updenier.Text = packsize.UpToDenier.ToString();
                        startWeight = packsize.StartWeight;
                        endWeight = packsize.EndWeight;
                        frwt.Text = packsize.StartWeight.ToString();
                        upwt.Text = packsize.EndWeight.ToString();
                        if (packsize.QualityId > 0)
                        {
                            List<QualityResponse> qualityList = new List<QualityResponse>();
                            qualityList.Insert(0, new QualityResponse { QualityId = 0, Name = "Select Quality" });
                            qualityList.Insert(1, new QualityResponse { QualityId = packsize.QualityId, Name = packsize.Quality });
                            QualityList.DataSource = qualityList;
                            QualityList.DisplayMember = "Name";
                            QualityList.ValueMember = "QualityId";

                            if (QualityList.Items.Count > 1)
                            {
                                QualityList.SelectedIndex = 1;
                                //QualityList.Enabled = false;
                            }
                            else if (QualityList.Items.Count > 0) // fallback to first item if only one exists
                            {
                                QualityList.SelectedIndex = 0;
                            }
                            else
                            {
                                QualityList.SelectedIndex = -1; // no selection possible
                            }
                            if (QualityList.SelectedIndex >= 0)
                            {
                                int firstQualityId = Convert.ToInt32(QualityList.SelectedValue);
                                productionRequest.QualityId = firstQualityId;
                            }
                        }
                        //else
                        //{
                        //    QualityList.Enabled = true;
                        //    List<QualityResponse> qualityList = new List<QualityResponse>();
                        //    qualityList.Insert(0, new QualityResponse { QualityId = 0, Name = "Select Quality" });
                        //    QualityList.DataSource = qualityList;
                        //    QualityList.DisplayMember = "Name";
                        //    QualityList.ValueMember = "QualityId";
                        //}
                    }
                }
            }
            finally
            {
                lblLoading.Visible = false;
            }

            Log.writeMessage("BCF PackSizeList_SelectionChangeCommitted - End : " + DateTime.Now);
        }

        private void PackSizeList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF PackSizeList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= PackSizeList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;
                frdenier.Text = "0";
                updenier.Text = "0";
                frwt.Text = "0";
                upwt.Text = "0";

                cb.TextUpdate += PackSizeList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                //PackSizeList.Items.Clear();

                var packsizeList = _masterService.GetPackSizeList(selectedMainItemTypeid, typedText).Result.OrderBy(x => x.PackSizeName).ToList();

                packsizeList.Insert(0, new PackSizeResponse { PackSizeId = 0, PackSizeName = "Select Pack Size" });

                PackSizeList.BeginUpdate();
                PackSizeList.DataSource = null;
                PackSizeList.DisplayMember = "PackSizeName";
                PackSizeList.ValueMember = "PackSizeId";
                PackSizeList.DataSource = packsizeList;
                PackSizeList.EndUpdate();

                PackSizeList.TextUpdate -= PackSizeList_TextUpdate;
                PackSizeList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                PackSizeList.SelectionLength = typedText.Length;
                PackSizeList.SelectedIndex = -1;
                PackSizeList.Text = typedText;
                PackSizeList.SelectionStart = cursorPosition;
                PackSizeList.TextUpdate += PackSizeList_TextUpdate;

            }

            Log.writeMessage("BCF PackSizeList_TextUpdate - End : " + DateTime.Now);
        }

        private void QualityList_SelectedIndexChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF QualityList_SelectedIndexChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            lblLoading.Visible = true;

            try
            {

                if (QualityList.SelectedValue != null)
                {
                    QualityResponse selectedQuality = (QualityResponse)QualityList.SelectedItem;
                    int selectedQualityId = selectedQuality.QualityId;

                    productionRequest.QualityId = selectedQualityId;
                }
            }
            finally
            {
                lblLoading.Visible = false;
            }

            Log.writeMessage("BCF QualityList_SelectedIndexChanged - End : " + DateTime.Now);
        }

        private void QualityList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF QualityList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= QualityList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;

                cb.TextUpdate += QualityList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                suppressEvents = true;

                //QualityList.Items.Clear();

                var qualityList = _masterService.GetQualityListByItemTypeId(selectedItemTypeid).Result.OrderBy(x => x.Name).ToList();
                qualityList.Insert(0, new QualityResponse { QualityId = 0, Name = "Select Quality" });

                QualityList.BeginUpdate();
                QualityList.DataSource = null;
                QualityList.DisplayMember = "Name";
                QualityList.ValueMember = "QualityId";
                QualityList.DataSource = qualityList;
                QualityList.EndUpdate();

                QualityList.TextUpdate -= QualityList_TextUpdate;
                QualityList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                QualityList.SelectionLength = typedText.Length;
                QualityList.SelectedIndex = -1;
                QualityList.Text = typedText;
                QualityList.SelectionStart = cursorPosition;
                QualityList.TextUpdate += QualityList_TextUpdate;

                suppressEvents = false;
            }

            Log.writeMessage("BCF QualityList_TextUpdate - End : " + DateTime.Now);
        }

        private void WindingTypeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF WindingTypeList_SelectedIndexChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            lblLoading.Visible = true;
            try
            {
                if (WindingTypeList.SelectedValue != null)
                {
                    WindingTypeResponse selectedWindingType = (WindingTypeResponse)WindingTypeList.SelectedItem;
                    int selectedWindingTypeId = selectedWindingType.WindingTypeId;

                    if (selectedWindingTypeId > 0)
                    {
                        totalWTQty = 0;
                        productionRequest.WindingTypeId = selectedWindingTypeId;
                        totalWTQty = selectedWindingType.Quantity;
                        selectedWT = selectedWindingType.WindingTypeName;
                        RefreshWindingGrid();
                    }
                }
            }
            finally
            {
                lblLoading.Visible = false;
            }

            Log.writeMessage("BCF WindingTypeList_SelectedIndexChanged - End : " + DateTime.Now);
        }

        private void WindingTypeList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF WindingTypeList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= WindingTypeList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;

                cb.TextUpdate += WindingTypeList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                suppressEvents = true;

                //WindingTypeList.Items.Clear();

                var getWindingType = new List<WindingTypeResponse>();
                getWindingType = _productionService.getWinderTypeList(selectLotId, typedText).Result.OrderBy(x => x.WindingTypeName).ToList();
                getWindingType.Insert(0, new WindingTypeResponse { WindingTypeId = 0, WindingTypeName = "Select Winding Type" });
                if (getWindingType.Count <= 1)
                {
                    getWindingType = _masterService.GetWindingTypeList(typedText).Result.OrderBy(x => x.WindingTypeName).ToList();
                    getWindingType.Insert(0, new WindingTypeResponse { WindingTypeId = 0, WindingTypeName = "Select Winding Type" });

                }

                WindingTypeList.BeginUpdate();
                WindingTypeList.DataSource = null;
                WindingTypeList.DisplayMember = "WindingTypeName";
                WindingTypeList.ValueMember = "WindingTypeId";
                WindingTypeList.DataSource = getWindingType;
                WindingTypeList.EndUpdate();

                WindingTypeList.TextUpdate -= WindingTypeList_TextUpdate;
                WindingTypeList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                WindingTypeList.SelectionLength = typedText.Length;
                WindingTypeList.SelectedIndex = -1;
                WindingTypeList.Text = typedText;
                WindingTypeList.SelectionStart = cursorPosition;
                WindingTypeList.TextUpdate += WindingTypeList_TextUpdate;

                suppressEvents = false;
            }

            Log.writeMessage("BCF WindingTypeList_TextUpdate - End : " + DateTime.Now);
        }

        private async void SaleOrderList_SelectedIndexChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF SaleOrderList_SelectedIndexChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            lblLoading.Visible = true;
            try
            {
                if (SaleOrderList.SelectedValue != null)
                {
                    LotSaleOrderDetailsResponse selectedSaleOrder = (LotSaleOrderDetailsResponse)SaleOrderList.SelectedItem;
                    long selectedSaleOrderId = selectedSaleOrder.SaleOrderItemsId;
                    string soNumber = selectedSaleOrder.SaleOrderNumber;
                    productionRequest.SaleOrderItemsId = selectedSaleOrderId;
                    if (selectedSaleOrderId > 0)
                    {
                        selectedSOId = selectedSaleOrderId;
                        selectedSONumber = selectedSaleOrder.SaleOrderNumber;
                        totalSOQty = 0;
                        grdsoqty.Text = "0";
                        var saleOrderItemResponse = _saleService.getSaleOrderItemById(selectedSaleOrderId).Result;
                        if (saleOrderItemResponse != null)
                        {
                            productionRequest.ContainerTypeId = saleOrderItemResponse.ContainerTypeId;
                            partyn.Text = saleOrderItemResponse.ItemDescription;
                            partyshade.Text = saleOrderItemResponse.ShadeNameDescription + "-" + saleOrderItemResponse.ShadeCodeDescription;
                        }

                        totalSOQty = selectedSaleOrder.Quantity;
                        grdsoqty.Text = totalSOQty.ToString("F2");

                        RefreshGradewiseGrid();
                    }
                }
            }
            finally
            {
                lblLoading.Visible = false;
            }

            Log.writeMessage("BCF SaleOrderList_SelectedIndexChanged - End : " + DateTime.Now);
        }

        private void SaleOrderList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF SaleOrderList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= SaleOrderList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;

                cb.TextUpdate += SaleOrderList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                suppressEvents = true;

                //SaleOrderList.Items.Clear();

                var getSaleOrder = _productionService.getSaleOrderList(selectLotId, typedText).Result.OrderBy(x => x.ItemName).ToList();
                getSaleOrder.Insert(0, new LotSaleOrderDetailsResponse { SaleOrderItemsId = 0, ItemName = "Select Sale Order Item" });

                SaleOrderList.BeginUpdate();
                SaleOrderList.DataSource = null;
                SaleOrderList.DisplayMember = "ItemName";
                SaleOrderList.ValueMember = "SaleOrderItemsId";
                SaleOrderList.DataSource = getSaleOrder;
                SaleOrderList.EndUpdate();

                SaleOrderList.TextUpdate -= SaleOrderList_TextUpdate;
                SaleOrderList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                SaleOrderList.SelectionLength = typedText.Length;
                SaleOrderList.SelectedIndex = -1;
                SaleOrderList.Text = typedText;
                SaleOrderList.SelectionStart = cursorPosition;
                SaleOrderList.TextUpdate += SaleOrderList_TextUpdate;

                suppressEvents = false;
            }

            Log.writeMessage("BCF SaleOrderList_TextUpdate - End : " + DateTime.Now);
        }

        private async void RefreshWindingGrid()
        {
            Log.writeMessage("BCF RefreshWindingGrid - Start : " + DateTime.Now);

            if (productionRequest.WindingTypeId != 0)
            {
                //int selectedWindingTypeId = productionRequest.WindingTypeId;
                if (productionRequest.WindingTypeId > 0)
                {
                    if (totalWTQty > 0)
                    {
                        var getProductionByWindingType = _packingService.getAllByWindingTypeandLotId(productionRequest.WindingTypeId, selectLotId).Result;
                        //List<WindingTypeGridResponse> windinggridList = new List<WindingTypeGridResponse>();

                        //foreach (var winding in getProductionByWindingType)
                        //{
                        //    var existing = windinggridList.FirstOrDefault(x => x.WindingTypeId == winding.WindingTypeId);

                        //    if (existing == null)
                        //    {
                        //        WindingTypeGridResponse grid = new WindingTypeGridResponse();
                        //        grid.WindingTypeId = winding.WindingTypeId;
                        //        grid.SaleOrderItemsId = winding.SaleOrderItemsId;
                        //        grid.WindingTypeName = winding.WindingTypeName;
                        //        grid.WindingQty = totalWTQty;
                        //        grid.NetWt = winding.NetWt;

                        //        windinggridList.Add(grid);
                        //    }
                        //    else
                        //    {
                        //        existing.NetWt += winding.NetWt;
                        //    }
                        //}

                        windinggrid.Columns.Clear();
                        windinggrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "WindingTypeName", DataPropertyName = "WindingTypeName", HeaderText = "WT" });
                        windinggrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "TotalWTQty", DataPropertyName = "WindingQty", HeaderText = "WT Qty" });
                        windinggrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductionQty", DataPropertyName = "NetWt", HeaderText = "Prod Qty" });
                        windinggrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "BalanceQty", DataPropertyName = "BalanceQty", HeaderText = "Bal Qty" });
                        windinggrid.DataSource = getProductionByWindingType;

                        totalWTProdQty = 0;
                        foreach (var proditem in getProductionByWindingType)
                        {
                            totalWTProdQty += proditem.NetWt;
                        }
                        balanceWTQty = (totalWTQty - totalWTProdQty);
                    }
                }
            }

            Log.writeMessage("BCF RefreshWindingGrid - End : " + DateTime.Now);
        }

        private async void RefreshGradewiseGrid()
        {
            Log.writeMessage("BCF RefreshGradewiseGrid - Start : " + DateTime.Now);

            if (productionRequest.QualityId != 0)
            {
                prodnbalqty.Text = "";
                balanceQty = 0;
                //int selectedQualityId = Convert.ToInt32(QualityList.SelectedValue.ToString());
                var getProductionByQuality = _packingService.getAllByLotIdandSaleOrderItemIdandPackingType(selectLotId, selectedSOId).Result;
                //List<QualityGridResponse> gridList = new List<QualityGridResponse>();
                //foreach (var quality in getProductionByQuality)
                //{
                //    var existing = gridList.FirstOrDefault(x => x.QualityId == quality.QualityId && x.SaleOrderItemsId == quality.SaleOrderItemsId);

                //    if (existing == null)
                //    {
                //        QualityGridResponse grid = new QualityGridResponse();
                //        grid.QualityId = quality.QualityId;
                //        grid.SaleOrderItemsId = quality.SaleOrderItemsId;
                //        grid.QualityName = quality.QualityName;
                //        grid.SaleOrderQty = totalSOQty;
                //        grid.NetWt = quality.NetWt;

                //        gridList.Add(grid);
                //    }
                //    else
                //    {
                //        existing.NetWt += quality.NetWt;
                //    }
                //}
                qualityqty.Columns.Clear();
                qualityqty.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quality", DataPropertyName = "QualityName", HeaderText = "Quality" });
                qualityqty.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductionQty", DataPropertyName = "NetWt", HeaderText = "Prod Qty" });
                qualityqty.DataSource = getProductionByQuality;

                totalProdQty = 0;
                foreach (var proditem in getProductionByQuality)
                {
                    totalProdQty += proditem.NetWt;
                }
                balanceQty = (totalSOQty - totalProdQty);
                if (balanceQty <= 0)
                {
                    prodnbalqty.Text = "0";
                }
                else
                {
                    prodnbalqty.Text = balanceQty.ToString("F2");
                }
            }

            Log.writeMessage("BCF RefreshGradewiseGrid - End : " + DateTime.Now);
        }

        //private async void RefreshLastBoxDetails()
        //{
        //    Log.writeMessage("BCF RefreshLastBoxDetails - Start : " + DateTime.Now);

        //    var getLastBox = _packingService.getLastBoxDetails("BCF", 0).Result;

        //    //lastboxdetails
        //    if (getLastBox.ProductionId > 0)
        //    {
        //        _productionId = getLastBox.ProductionId;
        //        await LoadProductionDetailsAsync(getLastBox);

        //        this.copstxtbox.Text = getLastBox.Spools.ToString();
        //        this.tarewghttxtbox.Text = getLastBox.TareWt.ToString();
        //        this.grosswttxtbox.Text = getLastBox.GrossWt.ToString();
        //        this.netwttxtbox.Text = getLastBox.NetWt.ToString();
        //        this.lastbox.Text = getLastBox.LastBox.ToString();
        //    }

        //    Log.writeMessage("BCF RefreshLastBoxDetails - End : " + DateTime.Now);
        //}

        private void ComPortList_SelectedIndexChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF ComPortList_SelectedIndexChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (ComPortList.SelectedValue != null)
            {
                var ComPort = ComPortList.SelectedValue.ToString();
                comPort = ComPortList.SelectedValue.ToString();
            }

            Log.writeMessage("BCF ComPortList_SelectedIndexChanged - End : " + DateTime.Now);
        }

        private void WeighingList_SelectedIndexChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF WeighingList_SelectedIndexChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (WeighingList.SelectedValue != null)
            {
                WeighingItem selectedWeighingScale = (WeighingItem)WeighingList.SelectedItem;
                int selectedScaleId = selectedWeighingScale.Id;

                if (selectedScaleId >= 0 && !string.IsNullOrEmpty(comPort))
                {
                    var readWeight = wtReader.ReadWeight(comPort, selectedScaleId);
                    if (readWeight != null && (!string.IsNullOrEmpty(readWeight)))
                    {
                        grosswtno.Text = readWeight.ToString();
                        grosswtno.ReadOnly = true;
                        grosswtno.BackColor = System.Drawing.SystemColors.ButtonHighlight;
                    }
                }
            }

            Log.writeMessage("BCF WeighingList_SelectedIndexChanged - End : " + DateTime.Now);
        }

        private async void CopsItemList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Log.writeMessage("BCF CopsItemList_SelectionChangeCommitted - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (CopsItemList.SelectedIndex <= 0)
            {
                copsitemwt.Text = "0";
                spoolwt.Text = "0";
                return;
            }

            lblLoading.Visible = true;
            try
            {
                if (CopsItemList.SelectedValue != null)
                {
                    ItemResponse selectedCopsItem = (ItemResponse)CopsItemList.SelectedItem;
                    int selectedItemId = selectedCopsItem.ItemId;

                    if (selectedItemId > 0)
                    {
                        productionRequest.SpoolItemId = selectedItemId;

                        var itemResponse = _masterService.GetItemById(selectedItemId).Result;
                        if (itemResponse != null)
                        {
                            copsitemwt.Text = itemResponse.Weight.ToString();
                            SpoolNo_TextChanged(sender, e);
                        }
                    }
                }
            }
            finally
            {
                lblLoading.Visible = false;
            }

            Log.writeMessage("BCF CopsItemList_SelectionChangeCommitted - End : " + DateTime.Now);
        }

        private void CopsItemList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF CopsItemList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= CopsItemList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;
                copsitemwt.Text = "0";
                spoolwt.Text = "0";

                cb.TextUpdate += CopsItemList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                //CopsItemList.Items.Clear();

                var copsitemList = _masterService.GetItemList(itemCopsCategory, typedText).Result.OrderBy(x => x.Name).ToList();

                copsitemList.Insert(0, new ItemResponse { ItemId = 0, Name = "Select Cops Item" });

                CopsItemList.BeginUpdate();
                CopsItemList.DataSource = null;
                CopsItemList.DisplayMember = "Name";
                CopsItemList.ValueMember = "ItemId";
                CopsItemList.DataSource = copsitemList;
                CopsItemList.EndUpdate();

                CopsItemList.TextUpdate -= CopsItemList_TextUpdate;
                CopsItemList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                CopsItemList.SelectionLength = typedText.Length;
                CopsItemList.SelectedIndex = -1;
                CopsItemList.Text = typedText;
                CopsItemList.SelectionStart = cursorPosition;
                CopsItemList.TextUpdate += CopsItemList_TextUpdate;

            }
            Log.writeMessage("BCF CopsItemList_TextUpdate - End : " + DateTime.Now);
        }

        private async void BoxItemList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Log.writeMessage("BCF BoxItemList_SelectionChangeCommitted - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (BoxItemList.SelectedIndex <= 0)
            {
                boxpalletitemwt.Text = "0";
                palletwtno.Text = "0";
                return;
            }

            lblLoading.Visible = true;
            try
            {
                if (BoxItemList.SelectedValue != null)
                {
                    ItemResponse selectedBoxItem = (ItemResponse)BoxItemList.SelectedItem;
                    int selectedBoxItemId = selectedBoxItem.ItemId;

                    if (selectedBoxItemId > 0)
                    {
                        productionRequest.BoxItemId = selectedBoxItemId;
                        var itemResponse = _masterService.GetItemById(selectedBoxItemId).Result;
                        if (itemResponse != null)
                        {
                            boxpalletitemwt.Text = itemResponse.Weight.ToString();
                            palletwtno.Text = itemResponse.Weight.ToString();
                        }
                    }
                }
            }
            finally
            {
                lblLoading.Visible = false;
            }

            Log.writeMessage("BCF BoxItemList_SelectionChangeCommitted - End : " + DateTime.Now);
        }

        private void BoxItemList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF BoxItemList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= BoxItemList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;
                boxpalletitemwt.Text = "0";
                palletwtno.Text = "0";

                cb.TextUpdate += BoxItemList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                //BoxItemList.Items.Clear();

                var boxitemList = _masterService.GetItemList(itemBoxCategory, typedText).Result.OrderBy(x => x.Name).ToList();

                boxitemList.Insert(0, new ItemResponse { ItemId = 0, Name = "Select Box/Pallet" });

                BoxItemList.BeginUpdate();
                BoxItemList.DataSource = null;
                BoxItemList.DisplayMember = "Name";
                BoxItemList.ValueMember = "ItemId";
                BoxItemList.DataSource = boxitemList;
                BoxItemList.EndUpdate();

                BoxItemList.TextUpdate -= BoxItemList_TextUpdate;
                BoxItemList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                BoxItemList.SelectionLength = typedText.Length;
                BoxItemList.SelectedIndex = -1;
                BoxItemList.Text = typedText;
                BoxItemList.SelectionStart = cursorPosition;
                BoxItemList.TextUpdate += BoxItemList_TextUpdate;

            }
            Log.writeMessage("BCF BoxItemList_TextUpdate - End : " + DateTime.Now);
        }

        private async void DeptList_SelectedIndexChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF DeptList_SelectedIndexChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (suppressEvents) return;

            if (DeptList.SelectedIndex <= 0)
            {
                selectedSubDeptId = 0;
                selectedDeptId = 0;
                return;
            }
            suppressEvents = true;
            lblLoading.Visible = true;
            try
            {
                if (DeptList.SelectedValue != null)
                {
                    SubDepartmentResponse selectedDepartment = (SubDepartmentResponse)DeptList.SelectedItem;
                    int selectedDepartmentId = selectedDepartment.SubDepartmentId;

                    //if (selectedDepartment != null && productionRequest.MachineId == 0)
                    //{
                    //    var machineList = _masterService.GetMachineByDepartmentIdAndLotType(selectedDepartmentId, "BCFLot").Result;

                    //    machineList.Insert(0, new MachineResponse { MachineId = 0, MachineName = "Select Line No." });
                    //    LineNoList.DataSource = machineList;
                    //}

                    if (selectedMachineid > 0 && selectedSubDeptId == selectedDepartmentId)
                    {

                    }
                    else
                    {
                        LineNoList.DataSource = null;
                        LineNoList.Items.Clear();
                        LineNoList.Items.Add("Select Line No.");
                        LineNoList.SelectedItem = "Select Line No.";
                    }

                    productionRequest.SubDepartmentId = selectedDepartmentId;
                    selectedSubDeptId = selectedDepartmentId;
                    selectedDeptId = selectedDepartment.DepartmentId;

                    MergeNoList.DataSource = null;
                    MergeNoList.Items.Clear();
                    MergeNoList.Items.Add("Select MergeNo");
                    MergeNoList.SelectedItem = "Select MergeNo";

                    ResetLotValues();
                    ResetDependentDropdownValues();
                }
            }
            finally
            {
                lblLoading.Visible = false;
                suppressEvents = false;
            }

            Log.writeMessage("BCF DeptList_SelectedIndexChanged - Start : " + DateTime.Now);
        }

        private void DeptList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF DeptList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= DeptList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;
                selectedSubDeptId = 0;
                selectedDeptId = 0;

                cb.TextUpdate += DeptList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                //DeptList.Items.Clear();

                var deptList = _masterService.GetDepartmentList(BCFPacking, typedText, null).Result.OrderBy(x => x.SubDepartmentName).ToList();

                deptList.Insert(0, new SubDepartmentResponse { SubDepartmentId = 0, SubDepartmentName = "Select Dept" });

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
            Log.writeMessage("BCF DeptList_TextUpdate - End : " + DateTime.Now);
        }

        private async void OwnerList_SelectedIndexChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF OwnerList_SelectedIndexChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (OwnerList.SelectedIndex <= 0)
            {
                return;
            }
            if (OwnerList.SelectedIndex > 0)
            {
            }
            lblLoading.Visible = true;
            try
            {
                if (OwnerList.SelectedValue != null)
                {

                    BusinessPartnerResponse selectedOwner = (BusinessPartnerResponse)OwnerList.SelectedItem;
                    int selectedOwnerId = selectedOwner.BusinessPartnerId;

                    productionRequest.OwnerId = selectedOwnerId;
                }
            }
            finally
            {
                lblLoading.Visible = false;
            }

            Log.writeMessage("BCF OwnerList_SelectedIndexChanged - End : " + DateTime.Now);
        }

        private void OwnerList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF OwnerList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= OwnerList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;

                cb.TextUpdate += OwnerList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                //OwnerList.Items.Clear();

                var ownerList = _masterService.GetOwnerList(typedText).Result.OrderBy(x => x.LegalName).ToList();

                ownerList.Insert(0, new BusinessPartnerResponse { BusinessPartnerId = 0, LegalName = "Select Owner" });

                OwnerList.BeginUpdate();
                OwnerList.DataSource = null;
                OwnerList.DisplayMember = "LegalName";
                OwnerList.ValueMember = "BusinessPartnerId";
                OwnerList.DataSource = ownerList;
                OwnerList.EndUpdate();

                OwnerList.TextUpdate -= OwnerList_TextUpdate;
                OwnerList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                OwnerList.SelectionLength = typedText.Length;
                OwnerList.SelectedIndex = -1;
                OwnerList.Text = typedText;
                OwnerList.SelectionStart = cursorPosition;
                OwnerList.TextUpdate += OwnerList_TextUpdate;

            }
            Log.writeMessage("BCF OwnerList_TextUpdate - End : " + DateTime.Now);
        }

        private void PalletTypeList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF PalletTypeList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= PalletTypeList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;

                cb.TextUpdate += PalletTypeList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                var palletitemList = _masterService.GetItemList(itemPalletCategory, typedText).Result.OrderBy(x => x.Name).ToList();

                palletitemList.Insert(0, new ItemResponse { ItemId = 0, Name = "Select Box/Pallet" });

                PalletTypeList.BeginUpdate();
                PalletTypeList.DataSource = null;
                PalletTypeList.DisplayMember = "Name";
                PalletTypeList.ValueMember = "ItemId";
                PalletTypeList.DataSource = palletitemList;
                PalletTypeList.EndUpdate();

                PalletTypeList.TextUpdate -= PalletTypeList_TextUpdate;
                PalletTypeList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                PalletTypeList.SelectionLength = typedText.Length;
                PalletTypeList.SelectedIndex = -1;
                PalletTypeList.Text = typedText;
                PalletTypeList.SelectionStart = cursorPosition;
                PalletTypeList.TextUpdate += PalletTypeList_TextUpdate;

            }
            Log.writeMessage("BCF PalletTypeList_TextUpdate - End : " + DateTime.Now);
        }

        private async Task<List<string>> getComPortList()
        {
            Log.writeMessage("BCF getComPortList - Start : " + DateTime.Now);

            var getComPortType = new List<string>
            {
                "Select Com Port",
                "COM1",
                "COM2",
                "COM3",
                "COM4"
            };

            Log.writeMessage("BCF getComPortList - End : " + DateTime.Now);

            return getComPortType;
        }

        private async Task<List<WeighingItem>> getWeighingList()
        {
            Log.writeMessage("BCF getWeighingList - Start : " + DateTime.Now);

            var getWeighingScale = new List<WeighingItem>
            {
                new WeighingItem { Id = -1, Name = "Select Weigh Scale" },
                new WeighingItem { Id = 0, Name = "Old" },
                new WeighingItem { Id = 1, Name = "Unique" },
                new WeighingItem { Id = 2, Name = "JISL (9600)" },
                new WeighingItem { Id = 3, Name = "JISL (2400)" }
            };

            Log.writeMessage("BCF getWeighingList - End : " + DateTime.Now);

            return getWeighingScale;
        }

        private int rowCount = 0; // Keeps track of SrNo
        private bool headerAdded = false; // To ensure header is added only once
        private int currentY = 35; // Start below header height
        private void addqty_Click(object sender, EventArgs e)
        {
            Log.writeMessage("BCF addqty_Click - Start : " + DateTime.Now);

            // Validate item
            var selectedItem = PalletTypeList.SelectedItem as ItemResponse;
            if (selectedItem == null || selectedItem.ItemId == 0)
            {
                MessageBox.Show("Please select an item.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                PalletTypeList.Focus();
                return;
            }

            // Validate quantity
            if (string.IsNullOrEmpty(qnty.Text))
            {
                MessageBox.Show("Please enter quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                qnty.Focus();
                return;
            }
            if (!int.TryParse(qnty.Text, out int quty) || quty < 0)
            {
                MessageBox.Show("Please enter a valid number for quantity.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                qnty.Focus();
                return;
            }

            // Check range
            if (quty < 0)
            {
                MessageBox.Show("Quantity cannot be negative.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                qnty.Focus();
                return;
            }
            else if (quty > int.MaxValue)
            {
                MessageBox.Show("Quantity cannot exceed 2,147,483,647.", "Limit Exceeded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                qnty.Text = int.MaxValue.ToString();
                qnty.Focus();
                return;
            }
            int qty = Convert.ToInt32(qnty.Text);

            // Update record
            if (addqty.Text == "Update" && _editingPanel != null)
            {
                // Prevent duplicate item (except current row)
                bool duplicate = flowLayoutPanel1.Controls
                    .OfType<Panel>()
                    .Skip(1)
                    .Any(p =>
                        p != _editingPanel &&
                        p.Tag is Tuple<ItemResponse, System.Windows.Forms.Label> t &&
                        t.Item1.ItemId == selectedItem.ItemId);

                if (duplicate)
                {
                    MessageBox.Show("Item already added.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    PalletTypeList.Focus();
                    return;
                }

                // Get existing qty label
                var oldTag = (Tuple<ItemResponse, System.Windows.Forms.Label>)_editingPanel.Tag;
                System.Windows.Forms.Label qtyLabel = oldTag.Item2;

                // REPLACE tuple (Tuple is immutable)
                _editingPanel.Tag = new Tuple<ItemResponse, System.Windows.Forms.Label>(selectedItem, qtyLabel);

                // Update UI
                qtyLabel.Text = qty.ToString();

                // Update item name label
                var lblItem = _editingPanel.Controls
                                .OfType<System.Windows.Forms.Label>()
                                .FirstOrDefault(l => l.Name == "lblItemName");

                if (lblItem != null)
                {
                    lblItem.Text = selectedItem.Name;
                    lblItem.AutoSize = false;
                    lblItem.Width = 240;
                    lblItem.MaximumSize = new Size(280, 240);
                    lblItem.Location = new System.Drawing.Point(40, 1);
                    lblItem.Font = FontManager.GetFont(7F, FontStyle.Regular);
                    lblItem.Tag = selectedItem.ItemId;
                    lblItem.TextAlign = ContentAlignment.TopLeft;
                    lblItem.Height = TextRenderer.MeasureText(lblItem.Text, lblItem.Font, new Size(lblItem.Width, int.MaxValue), TextFormatFlags.WordBreak).Height;
                }

                var btnRemove = _editingPanel.Controls
                                .OfType<System.Windows.Forms.Button>()
                                .FirstOrDefault(b => b.Name == "btnRemove");

                if (btnRemove != null)
                    btnRemove.Enabled = true;

                //if itemname is larger then increase the rowPanel height and change its location point
                if (lblItem.Height > 20)
                {
                    int rowHeight = Math.Max(lblItem.Height + 2, 30);
                    _editingPanel.Size = new Size(width, rowHeight);
                    int newY = (_editingPanel.Height - lblItem.Height) / 2;
                    lblItem.Location = new System.Drawing.Point(lblItem.Location.X, newY);
                }

                // Reset UI
                addqty.Text = "Add";
                qnty.Clear();
                PalletTypeList.SelectedIndex = 0;
                PalletTypeList.Enabled = true;
                _editingPanel = null;

                Log.writeMessage("POY addqty_Click - End (Update)");
                return;
            }

            if (selectedItem.ItemId > 0)
            {
                // Check duplicate value
                //bool alreadyExists = flowLayoutPanel1.Controls
                //    .OfType<Panel>().Skip(1) // Skip header
                //    .Any(ctrl => {
                //        if (ctrl.Tag is Tuple<ItemResponse, int> tagData)
                //        {
                //            return tagData.Item1.ItemId == selectedItem.ItemId && tagData.Item2 == qty;
                //        }
                //        return false;
                //    });

                bool alreadyExists = flowLayoutPanel1.Controls
                                    .OfType<Panel>().Skip(1)
                                    .Any(p =>
                                            p.Tag is Tuple<ItemResponse, System.Windows.Forms.Label> t &&
                                            t.Item1.ItemId == selectedItem.ItemId);

                if (alreadyExists)
                {
                    MessageBox.Show("Item already added.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    PalletTypeList.Focus();
                    return;
                }

                //var existingPanel = flowLayoutPanel1.Controls
                //    .OfType<Panel>()
                //    .Skip(1) // Skip header
                //    .FirstOrDefault(ctrl =>
                //        ctrl.Tag is Tuple<ItemResponse, int> tag &&
                //        tag.Item1.ItemId == selectedItem.ItemId);

                //if (existingPanel != null)
                //{
                //    var tag = (Tuple<ItemResponse, System.Windows.Forms.Label>)existingPanel.Tag;
                //    tag.Item2.Text = qty.ToString();
                //    //MessageBox.Show("Item quantity updated.");
                //    foreach (var control in existingPanel.Controls.OfType<System.Windows.Forms.Button>())
                //    {
                //        if (control.Text == "Remove")
                //        {
                //            control.Enabled = true;
                //        }
                //    }

                //    addqty.Text = "Add"; // reset button text back to Add
                //    qnty.Text = "";
                //    PalletTypeList.SelectedIndex = 0;
                //    PalletTypeList.Enabled = true;
                //    return;
                //}

                if (!alreadyExists)
                {
                    rowCount++;

                    Panel rowPanel = new Panel();
                    rowPanel.Size = new Size(width, 25);
                    rowPanel.BorderStyle = BorderStyle.None;

                    rowPanel.Paint += (s, pe) =>
                    {
                        using (Pen pen = new Pen(Color.FromArgb(230, 230, 230), 1)) // thickness = 1
                        {
                            // dashed border example: pen.DashStyle = DashStyle.Dash;
                            pe.Graphics.DrawLine(
                                pen,
                                0, rowPanel.Height - 1,
                                rowPanel.Width, rowPanel.Height - 1
                            );
                        }
                    };

                    // SrNo
                    System.Windows.Forms.Label lblSrNo = new System.Windows.Forms.Label() { Text = rowCount.ToString(), Width = 20, Location = new System.Drawing.Point(2, 0), Font = FontManager.GetFont(7F, FontStyle.Regular) };

                    // Item Name
                    System.Windows.Forms.Label lblItem = new System.Windows.Forms.Label() { Name = "lblItemName", Text = selectedItem.Name, AutoSize = false, Width = 240, MaximumSize = new Size(280, 240), Location = new System.Drawing.Point(40, 2), Font = FontManager.GetFont(7F, FontStyle.Regular), Tag = selectedItem.ItemId, TextAlign = ContentAlignment.TopLeft };
                    lblItem.Height = TextRenderer.MeasureText(lblItem.Text, lblItem.Font, new Size(lblItem.Width, int.MaxValue), TextFormatFlags.WordBreak).Height;
                    // Qty
                    System.Windows.Forms.Label lblQty = new System.Windows.Forms.Label() { Text = qty.ToString(), Width = 50, Location = new System.Drawing.Point(310, 0), Font = FontManager.GetFont(7F, FontStyle.Regular) };

                    // Edit Button
                    System.Windows.Forms.Button btnEdit = new System.Windows.Forms.Button()
                    {
                        Text = "",
                        Size = new Size(20, 20),
                        Location = new System.Drawing.Point(360, 0),
                        Font = FontManager.GetFont(7F, FontStyle.Regular),
                        BackColor = Color.FromArgb(230, 240, 255),
                        ForeColor = Color.FromArgb(51, 133, 255),
                        Tag = new Tuple<ItemResponse, System.Windows.Forms.Label>(selectedItem, lblQty),
                        FlatStyle = FlatStyle.Flat,
                        Image = _cmethod.ResizeImage(Properties.Resources.icons8_edit_48, 16, 16), // your image
                        ImageAlign = ContentAlignment.MiddleCenter,
                    };
                    btnEdit.FlatAppearance.BorderColor = Color.FromArgb(51, 133, 255);
                    btnEdit.FlatAppearance.BorderSize = 1;
                    btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(210, 230, 255);
                    btnEdit.FlatAppearance.MouseDownBackColor = Color.FromArgb(180, 210, 255);
                    btnEdit.FlatAppearance.BorderSize = 0;
                    btnEdit.TabIndex = 4;
                    btnEdit.TabStop = true;
                    btnEdit.Cursor = Cursors.Hand;
                    btnEdit.Paint += (s, f) =>
                    {
                        var rect = new Rectangle(0, 0, btnEdit.Width - 1, btnEdit.Height - 1);

                        using (GraphicsPath path = _cmethod.GetRoundedRect(rect, 4)) // radius = 4
                        using (Pen borderPen = new Pen(btnEdit.FlatAppearance.BorderColor, btnEdit.FlatAppearance.BorderSize))
                        using (SolidBrush brush = new SolidBrush(btnEdit.BackColor))
                        {
                            f.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                            f.Graphics.FillPath(brush, path);

                            f.Graphics.DrawPath(borderPen, path);

                            if (btnEdit.Image != null)
                            {
                                int imgX = (btnEdit.Width - btnEdit.Image.Width) / 2;
                                int imgY = (btnEdit.Height - btnEdit.Image.Height) / 2;
                                f.Graphics.DrawImage(btnEdit.Image, imgX, imgY);
                            }

                            if (btnEdit.Focused)
                            {
                                ControlPaint.DrawFocusRectangle(f.Graphics, rect);
                            }

                            //TextRenderer.DrawText(
                            //    f.Graphics,
                            //    btnEdit.Text,
                            //    btnEdit.Font,
                            //    rect,
                            //    btnEdit.ForeColor,
                            //    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                            //);
                        }
                    };
                    btnEdit.Click += editPallet_Click;

                    // Delete Button
                    System.Windows.Forms.Button btnDelete = new System.Windows.Forms.Button()
                    {
                        Name = "btnRemove",
                        Text = "",
                        Size = new Size(20, 20),
                        Location = new System.Drawing.Point(390, 0),
                        Font = FontManager.GetFont(7F, FontStyle.Regular),
                        BackColor = Color.FromArgb(255, 230, 230),
                        ForeColor = Color.FromArgb(255, 51, 51),
                        Tag = rowPanel,
                        FlatStyle = FlatStyle.Flat,
                        Image = _cmethod.ResizeImage(Properties.Resources.icons8_trash_24, 16, 16), // your image
                        ImageAlign = ContentAlignment.MiddleCenter,
                    };
                    btnDelete.FlatAppearance.BorderColor = Color.FromArgb(255, 51, 51);
                    btnDelete.FlatAppearance.BorderSize = 1;
                    btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 204, 204);
                    btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 230, 230);
                    btnDelete.FlatAppearance.BorderSize = 0;
                    btnDelete.TabIndex = 5;
                    btnDelete.TabStop = true;
                    btnDelete.Cursor = Cursors.Hand;
                    btnDelete.Paint += (s, f) =>
                    {
                        var button = (System.Windows.Forms.Button)s;
                        var rect = new Rectangle(0, 0, button.Width - 1, button.Height - 1);

                        // button color change for enabled/disabled
                        Color backColor = button.Enabled ? button.BackColor : Color.LightGray;
                        Color borderColor = button.Enabled ? button.FlatAppearance.BorderColor : Color.Gray;
                        Color foreColor = button.Enabled ? button.ForeColor : Color.DarkGray;

                        using (GraphicsPath path = _cmethod.GetRoundedRect(rect, 4))
                        using (Pen borderPen = new Pen(borderColor, button.FlatAppearance.BorderSize))
                        using (SolidBrush brush = new SolidBrush(backColor))
                        {
                            f.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                            f.Graphics.FillPath(brush, path);
                            f.Graphics.DrawPath(borderPen, path);

                            if (btnDelete.Image != null)
                            {
                                int imgX = (btnDelete.Width - btnDelete.Image.Width) / 2;
                                int imgY = (btnDelete.Height - btnDelete.Image.Height) / 2;
                                f.Graphics.DrawImage(btnDelete.Image, imgX, imgY);
                            }

                            if (btnDelete.Focused)
                            {
                                ControlPaint.DrawFocusRectangle(f.Graphics, rect);
                            }

                            //TextRenderer.DrawText(
                            //    f.Graphics,
                            //    button.Text,
                            //    button.Font,
                            //    rect,
                            //    foreColor,
                            //    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                            //);
                        }
                    };
                    // Remove Row
                    btnDelete.Click += (s, args) =>
                    {
                        flowLayoutPanel1.Controls.Remove(rowPanel);
                        ReorderSrNo();
                    };

                    rowPanel.Controls.Add(lblSrNo);
                    rowPanel.Controls.Add(lblItem);
                    rowPanel.Controls.Add(lblQty);
                    rowPanel.Controls.Add(btnEdit);
                    rowPanel.Controls.Add(btnDelete);
                    rowPanel.Tag = new Tuple<ItemResponse, System.Windows.Forms.Label>(selectedItem, lblQty);
                    //if itemname is larger then increase the rowPanel height and change its location point
                    if (lblItem.Height > 20)
                    {
                        int rowHeight = Math.Max(lblItem.Height + 2, 30);
                        rowPanel.Size = new Size(width, rowHeight);
                        int newY = (rowPanel.Height - lblItem.Height) / 2;
                        lblItem.Location = new System.Drawing.Point(lblItem.Location.X, newY);
                        lblSrNo.Location = new System.Drawing.Point(2, 2);
                    }

                    flowLayoutPanel1.Controls.Add(rowPanel);
                    flowLayoutPanel1.AutoScroll = true;
                    flowLayoutPanel1.WrapContents = false;
                    flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
                    addqty.Text = "Add";

                    qnty.Text = "";
                    PalletTypeList.SelectedIndex = 0;
                    PalletTypeList.Enabled = true;
                    PalletTypeList.Focus();
                }
                else
                {
                    MessageBox.Show("Item already added.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    PalletTypeList.Focus();
                }
            }
            else
            {
                MessageBox.Show("Please select an item.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                PalletTypeList.Focus();
            }

            Log.writeMessage("BCF addqty_Click - End : " + DateTime.Now);
        }

        private void ReorderSrNo()
        {
            Log.writeMessage("BCF ReorderSrNo - Start : " + DateTime.Now);

            int srNo = 1;
            int y = 35;

            foreach (Panel row in flowLayoutPanel1.Controls.OfType<Panel>().Skip(1))
            {
                row.Location = new System.Drawing.Point(0, y);
                var lbl = row.Controls.OfType<System.Windows.Forms.Label>().FirstOrDefault();
                if (lbl != null)
                    lbl.Text = srNo.ToString();

                y += row.Height;
                srNo++;
            }

            currentY = y; // Reset currentY for next added row
            rowCount = srNo - 1;
            PalletTypeList.Focus();

            Log.writeMessage("BCF ReorderSrNo - End : " + DateTime.Now);
        }

        private void AddHeader()
        {
            Log.writeMessage("BCF AddHeader - Start : " + DateTime.Now);

            Panel headerPanel = new Panel();
            headerPanel.Size = new Size(flowLayoutPanel1.ClientSize.Width, 20);
            headerPanel.BackColor = Color.Transparent;
            //headerPanel.Paint += (s, pe) =>
            //{
            //    using (Pen pen = new Pen(Color.FromArgb(230, 230, 230), 1)) 
            //    {
            //        pe.Graphics.DrawLine(
            //            pen,
            //            0, headerPanel.Height - 1,
            //            headerPanel.Width, headerPanel.Height - 1
            //        );
            //    }
            //};

            headerPanel.Controls.Add(new System.Windows.Forms.Label() { Text = "SrNo", Width = 20, Location = new System.Drawing.Point(2, 2), Font = FontManager.GetFont(7F, FontStyle.Bold) });
            headerPanel.Controls.Add(new System.Windows.Forms.Label() { Text = "Item Name", Width = 240, Location = new System.Drawing.Point(40, 2), Font = FontManager.GetFont(7F, FontStyle.Bold) });
            headerPanel.Controls.Add(new System.Windows.Forms.Label() { Text = "Qty", Width = 50, Location = new System.Drawing.Point(310, 2), Font = FontManager.GetFont(7F, FontStyle.Bold) });
            headerPanel.Controls.Add(new System.Windows.Forms.Label() { Text = "Action", Width = 120, Location = new System.Drawing.Point(360, 2), Font = FontManager.GetFont(7F, FontStyle.Bold) });

            //headerPanel.Padding = new Padding(0);
            //headerPanel.Margin = Padding.Empty;
            flowLayoutPanel1.Controls.Add(headerPanel);
            headerAdded = true;

            Log.writeMessage("BCF AddHeader - End : " + DateTime.Now);
        }

        private void editPallet_Click(object sender, EventArgs e)
        {
            Log.writeMessage("BCF editPallet_Click - Start : " + DateTime.Now);

            var btn = sender as System.Windows.Forms.Button;
            if (btn == null) return;

            Panel rowPanel = btn.Parent as Panel;
            if (rowPanel == null) return;

            _editingPanel = rowPanel;

            // Disable remove button ONLY for this row
            var btnRemove = rowPanel.Controls
                .OfType<System.Windows.Forms.Button>()
                .FirstOrDefault(b => b.Name == "btnRemove");

            if (btnRemove != null)
                btnRemove.Enabled = false;

            var tag = rowPanel.Tag as Tuple<ItemResponse, System.Windows.Forms.Label>;
            var selectedItem = tag.Item1;

            PalletTypeList.DataSource = null;
            PalletTypeList.Items.Clear();
            PalletTypeList.Items.Add(new ItemResponse { ItemId = 0, Name = "Select Box/Pallet" });
            PalletTypeList.Items.Add(selectedItem);
            PalletTypeList.DisplayMember = "Name";
            PalletTypeList.ValueMember = "ItemId";
            PalletTypeList.SelectedItem = PalletTypeList.Items.Cast<ItemResponse>().FirstOrDefault(i => i.ItemId == selectedItem.ItemId);
            qnty.Text = tag.Item2.Text;

            addqty.Text = "Update";
            PalletTypeList.Enabled = true;
            PalletTypeList.Focus();
            Log.writeMessage("BCF editPallet_Click - End : " + DateTime.Now);
        }

        private void SpoolWeight_TextChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF SpoolWeight_TextChanged - Start : " + DateTime.Now);

            if (string.IsNullOrWhiteSpace(spoolwt.Text))
            {
                CalculateTareWeight();
            }
            else
            {
                CalculateTareWeight();
            }

            Log.writeMessage("BCF SpoolWeight_TextChanged - End : " + DateTime.Now);
        }

        private void PalletWeight_TextChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF PalletWeight_TextChanged - Start : " + DateTime.Now);

            if (string.IsNullOrWhiteSpace(palletwtno.Text))
            {
                CalculateTareWeight();
            }
            else
            {
                CalculateTareWeight();
            }

            Log.writeMessage("BCF PalletWeight_TextChanged - End : " + DateTime.Now);
        }

        private void CalculateTareWeight()
        {
            Log.writeMessage("BCF CalculateTareWeight - Start : " + DateTime.Now);

            decimal num1 = 0, num2 = 0;

            decimal.TryParse(spoolwt.Text, out num1);
            decimal.TryParse(palletwtno.Text, out num2);

            tarewt.Text = (num1 + num2).ToString("F3");
            if (!string.IsNullOrWhiteSpace(grosswtno.Text) && !string.IsNullOrWhiteSpace(tarewt.Text))
            {
                decimal gross, tare;
                if (decimal.TryParse(grosswtno.Text, out gross) && decimal.TryParse(tarewt.Text, out tare))
                {
                    if (gross >= tare)
                    {
                        CalculateNetWeight();
                        grosswterror.Visible = false;
                    }
                }
            }

            Log.writeMessage("BCF CalculateTareWeight - End : " + DateTime.Now);
        }

        private void GrossWeight_Validating(object sender, CancelEventArgs e)
        {
            Log.writeMessage("BCF GrossWeight_Validating - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (string.IsNullOrWhiteSpace(grosswtno.Text))
            {
                MessageBox.Show("Please enter gross weight", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
                return;
            }
            else
            {
                soerror.Visible = false;
                if (!string.IsNullOrWhiteSpace(tarewt.Text))
                {
                    decimal gross, tare;
                    if (decimal.TryParse(grosswtno.Text, out gross) && decimal.TryParse(tarewt.Text, out tare))
                    {
                        if (gross >= tare)
                        {
                            CalculateNetWeight();
                        }
                    }
                }
            }

            Log.writeMessage("BCF GrossWeight_Validating - End : " + DateTime.Now);
        }

        private void CalculateNetWeight()
        {
            Log.writeMessage("BCF CalculateNetWeight - Start : " + DateTime.Now);

            decimal num1 = 0, num2 = 0;

            decimal.TryParse(grosswtno.Text, out num1);
            decimal.TryParse(tarewt.Text, out num2);
            if (num1 > num2)
            {
                netwt.Text = (num1 - num2).ToString("F3");
                CalculateWeightPerCop();
            }

            Log.writeMessage("BCF CalculateNetWeight - End : " + DateTime.Now);
        }

        private void NetWeight_TextChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF NetWeight_TextChanged - Start : " + DateTime.Now);

            CalculateWeightPerCop();

            Log.writeMessage("BCF NetWeight_TextChanged - End : " + DateTime.Now);
        }

        private void SpoolNo_TextChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF SpoolNo_TextChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (string.IsNullOrWhiteSpace(copsitemwt.Text))
            {
                spoolwt.Text = "0";
                return;
            }
            else
            {
                decimal spoolnum = 0, copswt = 0;
                decimal.TryParse(spoolno.Text, out spoolnum);
                decimal.TryParse(copsitemwt.Text, out copswt);
                if (spoolnum > 0)
                {
                    spoolwt.Text = (spoolnum * copswt).ToString();
                    CalculateWeightPerCop();
                    CalculateTareWeight();
                    spoolnoerror.Text = "";
                    spoolnoerror.Visible = false;
                }
            }

            Log.writeMessage("BCF SpoolNo_TextChanged - End : " + DateTime.Now);
        }

        private void CalculateWeightPerCop()
        {
            Log.writeMessage("BCF CalculateWeightPerCop - Start : " + DateTime.Now);

            decimal num1 = 0, num2 = 0;

            decimal.TryParse(netwt.Text, out num1);
            decimal.TryParse(spoolno.Text, out num2);
            if (num1 > 0 && num2 > 0)
            {
                wtpercop.Text = (num1 / num2).ToString("F3");
            }

            Log.writeMessage("BCF CalculateWeightPerCop - End : " + DateTime.Now);
        }

        private void CopyNos_TextChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF CopyNos_TextChanged - Start : " + DateTime.Now);

            if (string.IsNullOrWhiteSpace(copyno.Text))
            {
                copynoerror.Visible = true;
            }
            else
            {
                copynoerror.Text = "";
                copynoerror.Visible = false;
            }

            Log.writeMessage("BCF CopyNos_TextChanged - End : " + DateTime.Now);
        }

        private async void submit_Click(object sender, EventArgs e)
        {
            Log.writeMessage("BCF submit_Click - Start : " + DateTime.Now);

            submitForm(false);

            Log.writeMessage("BCF submit_Click - End : " + DateTime.Now);
        }

        private async void saveprint_Click(object sender, EventArgs e)
        {
            Log.writeMessage("BCF saveprint_Click - Start : " + DateTime.Now);

            submitForm(true);

            Log.writeMessage("BCF saveprint_Click - End : " + DateTime.Now);
        }

        public async void submitForm(bool isPrint)
        {
            Log.writeMessage("BCF submitForm - Start : " + DateTime.Now);

            if (ValidateForm())
            {
                productionRequest.OwnerId = this.OwnerList.SelectedIndex <= 0 ? 0 : productionRequest.OwnerId;
                productionRequest.PackingType = BCFPacking;
                productionRequest.Remarks = remarks.Text.Trim();
                productionRequest.Spools = Convert.ToInt32(spoolno.Text.Trim());
                productionRequest.SpoolsWt = Convert.ToDecimal(spoolwt.Text.Trim());
                productionRequest.EmptyBoxPalletWt = Convert.ToDecimal(palletwtno.Text.Trim());
                productionRequest.GrossWt = Convert.ToDecimal(grosswtno.Text.Trim());
                productionRequest.NoOfCopies = Convert.ToInt32(copyno.Text.Trim());
                productionRequest.TareWt = Convert.ToDecimal(tarewt.Text.Trim());
                productionRequest.NetWt = Convert.ToDecimal(netwt.Text.Trim());
                productionRequest.ProductionDate = dateTimePicker1.Value;
                productionRequest.ProdTypeId = productionResponse.ProdTypeId;

                productionRequest.PrintCompany = prcompany.Checked;
                productionRequest.PrintOwner = prowner.Checked;
                productionRequest.PrintDate = prdate.Checked;
                productionRequest.PrintUser = pruser.Checked;
                productionRequest.PrintQRCode = prqrcode.Checked;
                productionRequest.PrintWTPS = prwtps.Checked;

                productionRequest.PalletDetailsRequest = new List<ProductionPalletDetailsRequest>();
                foreach (Control ctrl in flowLayoutPanel1.Controls)
                {
                    ProductionPalletDetailsRequest pallet = new ProductionPalletDetailsRequest();
                    if (ctrl is Panel panel && panel.Tag is Tuple<ItemResponse, System.Windows.Forms.Label> tagData)
                    {
                        pallet.PalletId = tagData.Item1.ItemId;
                        pallet.Quantity = Convert.ToInt32(tagData.Item2.Text);
                        productionRequest.PalletDetailsRequest.Add(pallet);
                    }

                }
                productionRequest.ConsumptionDetailsRequest = new List<ProductionConsumptionDetailsRequest>();
                foreach (var lot in lotsDetailsList)
                {
                    ProductionConsumptionDetailsRequest consumptionDetailsRequest = new ProductionConsumptionDetailsRequest();
                    consumptionDetailsRequest.Extruder = lot.Extruder;
                    consumptionDetailsRequest.InputPerc = lot.InputPerc;
                    consumptionDetailsRequest.GainLossPerc = lot.GainLossPerc;
                    consumptionDetailsRequest.ProductionPerc = lot.ProductionPerc;
                    consumptionDetailsRequest.ProductionLotId = lot.LotId;
                    consumptionDetailsRequest.InputLotId = lot.LotId;
                    consumptionDetailsRequest.InputItemId = lot.PrevLotItemId;
                    consumptionDetailsRequest.InputQualityId = lot.PrevLotQualityId;
                    consumptionDetailsRequest.PropWeight = consumptionDetailsRequest.ProductionPerc * productionRequest.NetWt;
                    productionRequest.ConsumptionDetailsRequest.Add(consumptionDetailsRequest);
                }

                ProductionResponse result = SubmitPacking(productionRequest, isPrint);
            }

            Log.writeMessage("BCF submitForm - End : " + DateTime.Now);
        }

        public ProductionResponse SubmitPacking(ProductionRequest productionRequest, bool isPrint)
        {
            Log.writeMessage("BCF SubmitPacking - Start : " + DateTime.Now);

            ProductionResponse result = new ProductionResponse();
            result = _packingService.AddUpdatePOYPacking(_productionId, productionRequest);
            if (result != null && result.ProductionId > 0)
            {
                slipRequest.ProductionId = result.ProductionId;
                //submit.Enabled = true;
                //saveprint.Enabled = true;
                RefreshWindingGrid();
                RefreshGradewiseGrid();
                //RefreshLastBoxDetails();
                ShowCustomMessage(result.BoxNoFmtd);
                findbtn.Enabled = true;
                submit.Enabled = false;
                saveprint.Enabled = false;
                if (isPrint)
                {
                    Log.writeMessage("BCF Print - Start : " + DateTime.Now);
                    //call ssrs report to print
                    string reportpathlink = reportPath + "/BCF";
                    string format = "PDF";

                    //set params
                    string productionId = result.ProductionId.ToString();
                    string url = $"{reportServer}?{reportpathlink}&rs:Format={format}" + $"&ProductionId={productionId}&StartDate:null=true&EndDate:null=true";

                    try
                    {
                        using (WebClient client = new WebClient())
                        {
                            client.Credentials = new System.Net.NetworkCredential(UserName, Password, Domain);

                            byte[] bytes = client.DownloadData(url);

                            using (MemoryStream ms = new MemoryStream(bytes))
                            using (var pdfDoc = PdfDocument.Load(ms))
                            using (var printDoc = pdfDoc.CreatePrintDocument())
                            {
                                var printerSettings = new PrinterSettings()
                                {
                                    // PrinterName = "YourPrinterName",
                                    Copies = Convert.ToByte(productionRequest.NoOfCopies)
                                };

                                printDoc.PrinterSettings = printerSettings;

                                // Silent print - no print popup
                                printDoc.PrintController = new StandardPrintController();

                                // 4 inch x 6 inch paper
                                printDoc.DefaultPageSettings.PaperSize = new PaperSize("Label4x6", 400, 600);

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
                }
                Log.writeMessage("BCF Print - End : " + DateTime.Now);
                ResetForm(this);
            }
            else
            {
                submit.Enabled = true;
                saveprint.Enabled = true;
                //MessageBox.Show("Something went wrong.",
                //    "Error",
                //    MessageBoxButtons.OK,
                //    MessageBoxIcon.Error);
            }

            Log.writeMessage("BCF SubmitPacking - End : " + DateTime.Now);

            return result;
        }

        private bool ValidateForm()
        {
            Log.writeMessage("BCF ValidateForm - Start : " + DateTime.Now);

            bool isValid = true;

            if (LineNoList.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a line no", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }
            if (string.IsNullOrWhiteSpace(copyno.Text))
            {
                MessageBox.Show("Please enter no of copies", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }

            if (MergeNoList.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select merge no", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }

            if (QualityList.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select quality", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }

            if (SaleOrderList.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select sale order", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }

            if (PackSizeList.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select pack size", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }

            if (WindingTypeList.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select winding type", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }

            if (BoxItemList.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select box item", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }

            if (CopsItemList.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select cops item", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(spoolno.Text) || Convert.ToInt32(spoolno.Text) == 0)
            {
                MessageBox.Show("Please enter spool no", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(spoolwt.Text) || Convert.ToDecimal(spoolwt.Text) == 0)
            {
                MessageBox.Show("Please enter spool wt", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(palletwtno.Text) || Convert.ToDecimal(palletwtno.Text) == 0)
            {
                MessageBox.Show("Please enter pallet wt", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(grosswtno.Text) || Convert.ToDecimal(grosswtno.Text) == 0)
            {
                MessageBox.Show("Please enter gross wt", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }

            //if (flowLayoutPanel1.Controls.Count == 1)
            //{
            //    MessageBox.Show("Please add atleast one record in Pallet details", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    isValid = false;
            //}
            decimal spoolnum = 0;
            decimal.TryParse(spoolno.Text, out spoolnum);
            if (spoolnum == 0)
            {
                MessageBox.Show("Spool no > 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;

            }
            decimal gross, tare, net;
            decimal.TryParse(grosswtno.Text, out gross);
            decimal.TryParse(tarewt.Text, out tare);
            decimal.TryParse(netwt.Text, out net);
            if (gross < tare)
            {
                MessageBox.Show("Gross Wt > Tare Wt", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                netwt.Text = "0";
                wtpercop.Text = "0";
                isValid = false;
            }
            decimal whtpercop = 0;
            decimal.TryParse(wtpercop.Text, out whtpercop);
            if (whtpercop >= startWeight && whtpercop <= endWeight)
            {
                //isValid = true;
            }
            else
            {
                MessageBox.Show("Weight Per Cops is out of range.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }
            balanceQty = (totalSOQty - totalProdQty);
            if (balanceQty <= 0)
            {
                DialogResult qtyresult = MessageBox.Show(balanceQty + " Quantity remaining for Sale Order: " + selectedSONumber + ". Do you still want to submit?", "Confirm Submit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (qtyresult == DialogResult.Yes)
                {
                    //isValid = true;
                }
                else
                {
                    isValid = false;
                }
            }
            decimal newBalanceQty;
            if (balanceQty < 0)
            {
                newBalanceQty = -(Math.Abs(balanceQty) - net);
            }
            else
            {
                newBalanceQty = balanceQty - net;
            }
            if (newBalanceQty < 0)
            {
                DialogResult prodbalresult = MessageBox.Show(newBalanceQty + " Sale Order Production Balance Qty remaining. Do you still want to submit?", "Confirm Submit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (prodbalresult == DialogResult.Yes)
                {
                    //isValid = true;
                }
                else
                {
                    isValid = false;
                }
            }
            if (totalWTQty > 0)
            {
                balanceWTQty = (totalWTQty - totalWTProdQty);
                if (balanceWTQty <= 0)
                {
                    DialogResult qtyresult = MessageBox.Show(balanceWTQty + " Quantity remaining for Winding Type: " + selectedWT + ". Do you still want to submit?", "Confirm Submit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (qtyresult == DialogResult.Yes)
                    {
                        //isValid = true;
                    }
                    else
                    {
                        isValid = false;
                    }
                }
                decimal newBalanceWTQty;
                if (balanceWTQty < 0)
                {
                    newBalanceWTQty = -(Math.Abs(balanceWTQty) - net);
                }
                else
                {
                    newBalanceWTQty = balanceWTQty - net;
                }
                if (newBalanceWTQty < 0)
                {
                    DialogResult prodbalresult = MessageBox.Show(newBalanceWTQty + " Winding Production Balance Qty remaining. Do you still want to submit?", "Confirm Submit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (prodbalresult == DialogResult.Yes)
                    {
                        //isValid = true;
                    }
                    else
                    {
                        isValid = false;
                    }
                }
            }

            Log.writeMessage("BCF ValidateForm - End : " + DateTime.Now);

            return isValid;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Log.writeMessage("BCF btnCancel_Click - Start : " + DateTime.Now);

            ResetForm(this);
            submit.Enabled = false;
            saveprint.Enabled = false;
            findbtn.Enabled = true;

            Log.writeMessage("BCF btnCancel_Click - End : " + DateTime.Now);
        }

        private void qualityqty_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF qualityqty_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRectangleBorder((Control)sender, e, Color.LightGray, 2);

            Log.writeMessage("BCF qualityqty_Paint - End : " + DateTime.Now);
        }

        private void windinggrid_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF windinggrid_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRectangleBorder((Control)sender, e, Color.LightGray, 2);

            Log.writeMessage("BCF windinggrid_Paint - End : " + DateTime.Now);
        }

        private void ordertable_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF ordertable_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedBorder((Control)sender, e, 12, Color.FromArgb(102, 163, 255), 1);

            Log.writeMessage("BCF ordertable_Paint - End : " + DateTime.Now);
        }

        private void packagingtable_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF packagingtable_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedBorder((Control)sender, e, 12, Color.FromArgb(102, 163, 255), 1);

            Log.writeMessage("BCF packagingtable_Paint - End : " + DateTime.Now);
        }

        private void weightable_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF weightable_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedBorder((Control)sender, e, 12, Color.FromArgb(102, 163, 255), 1);

            Log.writeMessage("BCF weightable_Paint - End : " + DateTime.Now);
        }

        private void reviewtable_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF reviewtable_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedBorder((Control)sender, e, 12, Color.FromArgb(102, 163, 255), 1);

            Log.writeMessage("BCF reviewtable_Paint - End : " + DateTime.Now);
        }

        private void machineboxlayout_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF machineboxlayout_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedBorder((Control)sender, e, 8, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF machineboxlayout_Paint - End : " + DateTime.Now);
        }

        private void machineboxheader_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF machineboxheader_Paint - Start : " + DateTime.Now);

            _cmethod.DrawBottomBorder((Control)sender, e, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF machineboxheader_Paint - End : " + DateTime.Now);
        }

        private void weighboxlayout_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF weighboxlayout_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedBorder((Control)sender, e, 8, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF weighboxlayout_Paint - End : " + DateTime.Now);
        }

        private void weighboxheader_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF weighboxheader_Paint - Start : " + DateTime.Now);

            _cmethod.DrawBottomBorder((Control)sender, e, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF weighboxheader_Paint - End : " + DateTime.Now);
        }

        private void packagingboxlayout_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF packagingboxlayout_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedBorder((Control)sender, e, 8, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF packagingboxlayout_Paint - End : " + DateTime.Now);
        }

        private void packagingboxheader_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF packagingboxheader_Paint - Start : " + DateTime.Now);

            _cmethod.DrawBottomBorder((Control)sender, e, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF packagingboxheader_Paint - End : " + DateTime.Now);
        }

        private void lastboxlayout_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF lastboxlayout_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedBorder((Control)sender, e, 8, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF lastboxlayout_Paint - End : " + DateTime.Now);
        }

        private void lastboxheader_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF lastboxheader_Paint - Start : " + DateTime.Now);

            _cmethod.DrawBottomBorder((Control)sender, e, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF lastboxheader_Paint - End : " + DateTime.Now);
        }

        private void lastbxcopspanel_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF lastbxcopspanel_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedDashedBorder((Control)sender, e, 8, Color.FromArgb(102, 163, 255), 1);

            Log.writeMessage("BCF lastbxcopspanel_Paint - End : " + DateTime.Now);
        }

        private void lastbxtarepanel_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF lastbxtarepanel_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedDashedBorder((Control)sender, e, 8, Color.FromArgb(102, 163, 255), 1);

            Log.writeMessage("BCF lastbxtarepanel_Paint - End : " + DateTime.Now);
        }

        private void lastbxgrosswtpanel_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF lastbxgrosswtpanel_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedDashedBorder((Control)sender, e, 8, Color.FromArgb(102, 163, 255), 1);

            Log.writeMessage("BCF lastbxgrosswtpanel_Paint - End : " + DateTime.Now);
        }

        private void lastbxnetwtpanel_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF lastbxnetwtpanel_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedDashedBorder((Control)sender, e, 8, Color.FromArgb(102, 163, 255), 1);

            Log.writeMessage("BCF lastbxnetwtpanel_Paint - End : " + DateTime.Now);
        }

        private void printingdetailslayout_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF printingdetailslayout_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedBorder((Control)sender, e, 8, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF printingdetailslayout_Paint - End : " + DateTime.Now);
        }

        private void printingdetailsheader_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF printingdetailsheader_Paint - Start : " + DateTime.Now);

            _cmethod.DrawBottomBorder((Control)sender, e, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF printingdetailsheader_Paint - End : " + DateTime.Now);
        }

        private void palletdetailslayout_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF palletdetailslayout_Paint - Start : " + DateTime.Now);

            _cmethod.DrawRoundedBorder((Control)sender, e, 8, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF palletdetailslayout_Paint - End : " + DateTime.Now);
        }

        private void palletdetailsheader_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF palletdetailsheader_Paint - Start : " + DateTime.Now);

            _cmethod.DrawBottomBorder((Control)sender, e, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF palletdetailsheader_Paint - End : " + DateTime.Now);
        }

        private void machineboxheader_Resize(object sender, EventArgs e)
        {
            Log.writeMessage("BCF machineboxheader_Resize - Start : " + DateTime.Now);

            _cmethod.SetTopRoundedRegion(machineboxheader, 8);

            Log.writeMessage("BCF machineboxheader_Resize - End : " + DateTime.Now);
        }

        private void weighboxheader_Resize(object sender, EventArgs e)
        {
            Log.writeMessage("BCF weighboxheader_Resize - Start : " + DateTime.Now);

            _cmethod.SetTopRoundedRegion(weighboxheader, 8);

            Log.writeMessage("BCF weighboxheader_Resize - End : " + DateTime.Now);
        }

        private void packagingboxheader_Resize(object sender, EventArgs e)
        {
            Log.writeMessage("BCF packagingboxheader_Resize - Start : " + DateTime.Now);

            _cmethod.SetTopRoundedRegion(packagingboxheader, 8);

            Log.writeMessage("BCF packagingboxheader_Resize - End : " + DateTime.Now);
        }

        private void lastboxheader_Resize(object sender, EventArgs e)
        {
            Log.writeMessage("BCF lastboxheader_Resize - Start : " + DateTime.Now);

            _cmethod.SetTopRoundedRegion(lastboxheader, 8);

            Log.writeMessage("BCF lastboxheader_Resize - End : " + DateTime.Now);
        }

        private void printingdetailsheader_Resize(object sender, EventArgs e)
        {
            Log.writeMessage("BCF printingdetailsheader_Resize - Start : " + DateTime.Now);

            _cmethod.SetTopRoundedRegion(printingdetailsheader, 8);

            Log.writeMessage("BCF printingdetailsheader_Resize - End : " + DateTime.Now);
        }

        //private void palletdetailsheader_Resize(object sender, EventArgs e)
        //{
        //    Log.writeMessage("BCF palletdetailsheader_Resize - Start : " + DateTime.Now);

        //    _cmethod.SetTopRoundedRegion(palletdetailsheader, 8);

        //    Log.writeMessage("BCF palletdetailsheader_Resize - End : " + DateTime.Now);
        //}

        private void machinetablelayout_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF machinetablelayout_Paint - Start : " + DateTime.Now);

            _cmethod.DrawBottomBorder((Control)sender, e, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF machinetablelayout_Paint - End : " + DateTime.Now);
        }

        private void popuppanel_Paint(object sender, PaintEventArgs e)
        {
            Log.writeMessage("BCF popuppanel_Paint - Start : " + DateTime.Now);

            _cmethod.DrawPanelRoundedBorder((Control)sender, e, 8, Color.FromArgb(191, 191, 191), 1);

            Log.writeMessage("BCF popuppanel_Paint - End : " + DateTime.Now);
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            Log.writeMessage("BCF textBox1_KeyPress - Start : " + DateTime.Now);

            if (sender is System.Windows.Forms.TextBox txt)
            {
                // Allow control keys (backspace, delete, etc.)
                if (char.IsControl(e.KeyChar))
                    return;

                // Allow digits
                if (char.IsDigit(e.KeyChar))
                    return;

                // Allow only one decimal point
                if (e.KeyChar == '.' && !txt.Text.Contains('.'))
                    return;

                // Block everything else
                e.Handled = true;
            }

            Log.writeMessage("BCF textBox1_KeyPress - End : " + DateTime.Now);
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF textBox1_KeyDown - Start : " + DateTime.Now);

            // Select all text when the textbox receives focus via keyboard (Enter key)
            if (e.KeyCode == Keys.Enter)
            {
                ((System.Windows.Forms.TextBox)sender).SelectAll();
            }

            if (e.Control && e.KeyCode == Keys.V) // Ctrl+V paste
            {
                ((System.Windows.Forms.TextBox)sender).SelectAll();
                ((System.Windows.Forms.TextBox)sender).Clear(); // clear existing value before paste
            }

            Log.writeMessage("BCF textBox1_KeyDown - End : " + DateTime.Now);
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            Log.writeMessage("BCF textBox1_Enter - Start : " + DateTime.Now);

            System.Windows.Forms.TextBox tb = sender as System.Windows.Forms.TextBox;

            if (!string.IsNullOrEmpty(tb.Text))
                tb.SelectAll();

            Log.writeMessage("BCF textBox1_Enter - End : " + DateTime.Now);
        }

        private void palletQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            Log.writeMessage("BCF palletQty_KeyPress - Start : " + DateTime.Now);

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Reject the input
            }

            Log.writeMessage("BCF palletQty_KeyPress - End : " + DateTime.Now);
        }

        private void checkBox1_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF checkBox1_KeyDown - Start : " + DateTime.Now);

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

            Log.writeMessage("BCF checkBox1_KeyDown - End : " + DateTime.Now);
        }

        private void LineNoList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF LineNoList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                LineNoList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                LineNoList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                LineNoList.DataSource = null;
                var machineList = _masterService.GetMachineList(BCFLot, "").Result.OrderBy(x => x.MachineName).ToList();
                machineList.Insert(0, new MachineResponse { MachineId = 0, MachineName = "Select Line No." });
                LineNoList.DataSource = machineList;
                LineNoList.DisplayMember = "MachineName";
                LineNoList.ValueMember = "MachineId";
                LineNoList.SelectedIndex = 0;
                LineNoList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("BCF LineNoList_KeyDown - End : " + DateTime.Now);
        }

        private void MergeNoList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF MergeNoList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                MergeNoList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                MergeNoList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                selectedMachineid = 0;      // Make selectedMachineid, selectedSubDeptId so that all mergeno will get in list
                selectedSubDeptId = 0;
                MergeNoList.DataSource = null;
                var mergenoList = _productionService.getLotsByLotType(BCFLot, "").Result.OrderBy(x => x.LotNoFrmt).ToList();
                mergenoList.Insert(0, new LotsResponse { LotId = 0, LotNoFrmt = "Select MergeNo" });
                MergeNoList.DisplayMember = "LotNoFrmt";
                MergeNoList.ValueMember = "LotId";
                MergeNoList.DataSource = mergenoList;
                MergeNoList.SelectedIndex = 0;
                MergeNoList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("BCF MergeNoList_KeyDown - End : " + DateTime.Now);
        }

        private void PackSizeList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF PackSizeList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                PackSizeList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                PackSizeList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                PackSizeList.DataSource = null;
                var packsizeList = _masterService.GetPackSizeList(selectedMainItemTypeid, "").Result.OrderBy(x => x.PackSizeName).ToList();
                packsizeList.Insert(0, new PackSizeResponse { PackSizeId = 0, PackSizeName = "Select Pack Size" });
                PackSizeList.DisplayMember = "PackSizeName";
                PackSizeList.ValueMember = "PackSizeId";
                PackSizeList.DataSource = packsizeList;
                PackSizeList.SelectedIndex = 0;
                PackSizeList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("BCF PackSizeList_KeyDown - End : " + DateTime.Now);
        }

        private void QualityList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF QualityList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                QualityList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                QualityList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                QualityList.DataSource = null;
                var qualityList = _masterService.GetQualityListByItemTypeId(selectedItemTypeid).Result.OrderBy(x => x.Name).ToList();
                qualityList.Insert(0, new QualityResponse { QualityId = 0, Name = "Select Quality" });
                QualityList.DisplayMember = "Name";
                QualityList.ValueMember = "QualityId";
                QualityList.DataSource = qualityList;
                QualityList.SelectedIndex = 0;
                QualityList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("BCF QualityList_KeyDown - End : " + DateTime.Now);
        }

        private void SaleOrderList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF SaleOrderList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                SaleOrderList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                SaleOrderList.DroppedDown = false;
            }

            Log.writeMessage("BCF SaleOrderList_KeyDown - End : " + DateTime.Now);
        }

        private void WindingTypeList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF WindingTypeList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                WindingTypeList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                WindingTypeList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                WindingTypeList.DataSource = null;
                var getWindingType = new List<WindingTypeResponse>();
                getWindingType = _productionService.getWinderTypeList(selectLotId, "").Result.OrderBy(x => x.WindingTypeName).ToList();
                getWindingType.Insert(0, new WindingTypeResponse { WindingTypeId = 0, WindingTypeName = "Select Winding Type" });
                if (getWindingType.Count <= 1)
                {
                    getWindingType = _masterService.GetWindingTypeList("").Result.OrderBy(x => x.WindingTypeName).ToList();
                    getWindingType.Insert(0, new WindingTypeResponse { WindingTypeId = 0, WindingTypeName = "Select Winding Type" });
                }
                WindingTypeList.DisplayMember = "WindingTypeName";
                WindingTypeList.ValueMember = "WindingTypeId";
                WindingTypeList.DataSource = getWindingType;
                WindingTypeList.SelectedIndex = 0;
                if (getWindingType.Count == 2) // 1 real + 1 default
                {
                    WindingTypeList.Enabled = false;
                }
                else
                {
                    WindingTypeList.Enabled = true;
                    WindingTypeList.DroppedDown = true; // Open only when multiple options
                }
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("BCF WindingTypeList_KeyDown - End : " + DateTime.Now);
        }

        private void ComPortList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF ComPortList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                ComPortList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                ComPortList.DroppedDown = false;
            }

            Log.writeMessage("BCF ComPortList_KeyDown - End : " + DateTime.Now);
        }

        private void WeighingList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF WeighingList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                WeighingList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                WeighingList.DroppedDown = false;
            }

            Log.writeMessage("BCF WeighingList_KeyDown - End : " + DateTime.Now);
        }

        private void CopsItemList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF CopsItemList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                CopsItemList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                CopsItemList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                CopsItemList.DataSource = null;
                var copsitemList = _masterService.GetItemList(itemCopsCategory, "").Result.OrderBy(x => x.Name).ToList();
                copsitemList.Insert(0, new ItemResponse { ItemId = 0, Name = "Select Cops Item" });
                CopsItemList.DisplayMember = "Name";
                CopsItemList.ValueMember = "ItemId";
                CopsItemList.DataSource = copsitemList;
                CopsItemList.SelectedIndex = 0;
                CopsItemList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("BCF CopsItemList_KeyDown - End : " + DateTime.Now);
        }

        private void BoxItemList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF BoxItemList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                BoxItemList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                BoxItemList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                BoxItemList.DataSource = null;
                var boxitemList = _masterService.GetItemList(itemBoxCategory, "").Result.OrderBy(x => x.Name).ToList();
                boxitemList.Insert(0, new ItemResponse { ItemId = 0, Name = "Select Box/Pallet" });
                BoxItemList.DisplayMember = "Name";
                BoxItemList.ValueMember = "ItemId";
                BoxItemList.DataSource = boxitemList;
                BoxItemList.SelectedIndex = 0;
                BoxItemList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("BCF BoxItemList_KeyDown - End : " + DateTime.Now);
        }

        private void PalletTypeList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF PalletTypeList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                PalletTypeList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                PalletTypeList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                PalletTypeList.DataSource = null;
                var palletitemList = _masterService.GetItemList(itemPalletCategory, "").Result.OrderBy(x => x.Name).ToList();
                palletitemList.Insert(0, new ItemResponse { ItemId = 0, Name = "Select Box/Pallet" });
                PalletTypeList.DisplayMember = "Name";
                PalletTypeList.ValueMember = "ItemId";
                PalletTypeList.DataSource = palletitemList;
                PalletTypeList.SelectedIndex = 0;
                PalletTypeList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("BCF PalletTypeList_KeyDown - End : " + DateTime.Now);
        }

        private void DeptList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF DeptList_KeyDown - Start : " + DateTime.Now);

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
                var deptList = _masterService.GetDepartmentList(BCFPacking, "", null).Result.OrderBy(x => x.SubDepartmentName).ToList();
                deptList.Insert(0, new SubDepartmentResponse { SubDepartmentId = 0, SubDepartmentName = "Select Dept" });
                DeptList.DisplayMember = "SubDepartmentName";
                DeptList.ValueMember = "SubDepartmentId";
                DeptList.DataSource = deptList;
                DeptList.SelectedIndex = 0;
                DeptList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("BCF DeptList_KeyDown - End : " + DateTime.Now);
        }

        private void OwnerList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF OwnerList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                OwnerList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                OwnerList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                OwnerList.DataSource = null;
                var ownerList = _masterService.GetOwnerList("").Result.OrderBy(x => x.LegalName).ToList();
                ownerList.Insert(0, new BusinessPartnerResponse { BusinessPartnerId = 0, LegalName = "Select Owner" });
                OwnerList.DisplayMember = "LegalName";
                OwnerList.ValueMember = "BusinessPartnerId";
                OwnerList.DataSource = ownerList;
                OwnerList.SelectedIndex = 0;
                OwnerList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("BCF OwnerList_KeyDown - End : " + DateTime.Now);
        }

        private void ResetForm(Control parent)
        {
            Log.writeMessage("BCF ResetForm - Start : " + DateTime.Now);

            lblLoading.Visible = true;
            try
            {
                foreach (Control c in parent.Controls)
                {
                    if (c is System.Windows.Forms.TextBox)
                        ((System.Windows.Forms.TextBox)c).Clear();

                    else if (c is System.Windows.Forms.ComboBox)
                        ((System.Windows.Forms.ComboBox)c).SelectedIndex = 0;

                    else if (c is DateTimePicker)
                        ((DateTimePicker)c).Value = DateTime.Now;
                }
                copyno.Text = "2";
                spoolwt.Text = "0";
                palletwtno.Text = "0";
                grosswtno.Text = "0";
                tarewt.Text = "0";
                netwt.Text = "0";
                wtpercop.Text = "0";
                boxpalletitemwt.Text = "0";
                boxpalletstock.Text = "0";
                copsitemwt.Text = "0";
                boxpalletitemwt.Text = "0";
                frdenier.Text = "0";
                updenier.Text = "0";
                deniervalue.Text = "0";
                partyn.Text = "";
                partyshade.Text = "";
                itemname.Text = "";
                shadename.Text = "";
                shadecd.Text = "";
                prodtype.Text = "";
                ponumber.Text = "";
                yarn.Text = "";
                frwt.Text = "0";
                upwt.Text = "0";
                remarks.Text = "";
                lotResponse = new LotsResponse();
                lotsDetailsList = new List<LotsDetailsResponse>();
                LoadDropdowns();
                rowMaterial.Columns.Clear();
                windinggrid.Columns.Clear();
                qualityqty.Columns.Clear();
                totalProdQty = 0;
                prodnbalqty.Text = "";
                selectedSOId = 0;
                totalSOQty = 0;
                grdsoqty.Text = "";
                balanceQty = 0;
                selectedMachineid = 0;
                selectedItemTypeid = 0;
                selectedSubDeptId = 0;
                selectLotId = 0;
                selectedSOId = 0;
                selectedSONumber = "";
                totalWTQty = 0;
                totalWTProdQty = 0;
                balanceWTQty = 0;
                selectedWT = "";
                flowLayoutPanel1.Controls.Clear();
                rowCount = 0;
                prcompany.Checked = false;
                prowner.Checked = false;
                SaleOrderList.Enabled = true;
                QualityList.Enabled = true;
                spoolno.Text = "0";
                salelotvalue.Text = "";
                lastbox.Text = "";
                boxnofrmt.Text = "";
                copstxtbox.Text = "";
                tarewghttxtbox.Text = "";
                grosswttxtbox.Text = "";
                netwttxtbox.Text = "";
                productionRequest = new ProductionRequest();
                _productionId = 0;
                dateTimePicker2.Value = DateTime.Now;
                selectedSrProductionDate = dateTimePicker2.Value.ToString("dd-MM-yyyy");
                dateTimePicker2.Format = DateTimePickerFormat.Custom;
                dateTimePicker2.CustomFormat = "dd/MM/yyyy";
            }
            finally
            {
                lblLoading.Visible = false;
                isFormReady = true;
                if (Application.OpenForms["AdminAccount"] is AdminAccount parentForm)
                {
                    if (parentForm.MainMenuStrip != null)
                    {
                        parentForm.MainMenuStrip.Focus();
                        bool highlightedFound = false;

                        foreach (ToolStripMenuItem item in parentForm.MainMenuStrip.Items)
                        {
                            if (item.BackColor == Color.FromArgb(230, 240, 255))
                            {
                                item.Select();
                                parentForm.MainMenuStrip.Focus();

                                // select the current active item
                                parentForm.MainMenuStrip.Items[0].Owner.Focus();
                                highlightedFound = true;
                                break;
                            }
                        }

                        if (!highlightedFound && parentForm.MainMenuStrip.Items.Count > 0)
                            ((ToolStripMenuItem)parentForm.MainMenuStrip.Items[0]).Select();
                    }
                }
            }

            Log.writeMessage("BCF ResetForm - End : " + DateTime.Now);
        }

        private void prcompany_CheckedChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF prcompany_CheckedChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (prcompany.Checked)
            {
                prowner.Checked = false;
                prcompany.Focus();       // keep focus on the current one
            }

            Log.writeMessage("BCF prcompany_CheckedChanged - End : " + DateTime.Now);
        }

        private void prowner_CheckedChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF prowner_CheckedChanged - Start : " + DateTime.Now);

            if (!isFormReady) return;

            if (prowner.Checked)
            {
                prcompany.Checked = false;
                prowner.Focus();           // keep focus
            }

            Log.writeMessage("BCF prowner_CheckedChanged - End : " + DateTime.Now);
        }

        private void txtNumeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            Log.writeMessage("BCF txtNumeric_KeyPress - Start : " + DateTime.Now);

            System.Windows.Forms.TextBox txt = sender as System.Windows.Forms.TextBox;

            // Allow control keys (Backspace, Delete, etc.)
            if (char.IsControl(e.KeyChar))
                return;

            // Allow only one decimal point
            if (e.KeyChar == '.' && txt.Text.Contains('.'))
            {
                e.Handled = true;
                return;
            }

            // Allow only digits and one decimal point
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            string newText =
                    txt.Text.Remove(txt.SelectionStart, txt.SelectionLength)
                .Insert(txt.SelectionStart, e.KeyChar.ToString());

            // Check for 3 digits after decimal
            if (newText.Contains('.'))
            {
                int decimalIndex = newText.IndexOf('.');
                int digitsAfterDecimal = newText.Length - decimalIndex - 1;
                if (digitsAfterDecimal > 3)
                {
                    e.Handled = true;
                    return;
                }
            }

            Log.writeMessage("BCF txtNumeric_KeyPress - End : " + DateTime.Now);
        }

        private void Control_EnterKeyMoveNext(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF Control_EnterKeyMoveNext - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                Control current = (Control)sender;

                if (current == grosswtno)
                {
                    saveprint.Focus();
                    saveprint.Paint += _cmethod.Button_Paint;
                }
                else
                {
                    this.SelectNextControl(current, true, true, true, true);
                }
            }

            Log.writeMessage("BCF Control_EnterKeyMoveNext - End : " + DateTime.Now);
        }

        private void spoolNo_Enter(object sender, EventArgs e)
        {
            Log.writeMessage("BCF spoolNo_Enter - Start : " + DateTime.Now);

            // When control gets focus
            if (spoolno.Text == "0")
            {
                spoolno.Clear(); // remove the default value
            }
            else
            {
                ((System.Windows.Forms.TextBox)sender).SelectAll();
            }

            Log.writeMessage("BCF spoolNo_Enter - End : " + DateTime.Now);
        }

        private void spoolNo_Leave(object sender, EventArgs e)
        {
            Log.writeMessage("BCF spoolNo_Leave - Start : " + DateTime.Now);

            // When control loses focus
            if (string.IsNullOrWhiteSpace(spoolno.Text))
            {
                spoolno.Text = "0"; // restore default
            }

            Log.writeMessage("BCF spoolNo_Leave - End : " + DateTime.Now);
        }

        private void ShowCustomMessage(string boxNo)
        {
            Log.writeMessage("BCF ShowCustomMessage - Start : " + DateTime.Now);

            using (Form msgForm = new Form())
            {
                msgForm.Width = 420;
                msgForm.Height = 200;
                msgForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                msgForm.Text = "Success";
                msgForm.StartPosition = FormStartPosition.CenterScreen;
                msgForm.MaximizeBox = false;
                msgForm.MinimizeBox = false;
                msgForm.ShowIcon = false;
                msgForm.ShowInTaskbar = false;
                msgForm.BackColor = Color.White;

                System.Windows.Forms.Label lblMessage = new System.Windows.Forms.Label()
                {
                    AutoSize = false,
                    Text = $"BCF Packing updated successfully for BoxNo {boxNo}.",
                    Font = FontManager.GetFont(12F, FontStyle.Regular),
                    ForeColor = Color.Black,
                    Location = new System.Drawing.Point(85, 40),
                    Size = new Size(300, 60)
                };

                System.Windows.Forms.Button btnOk = new System.Windows.Forms.Button()
                {
                    Text = "OK",
                    DialogResult = DialogResult.OK,
                    Font = FontManager.GetFont(10F, FontStyle.Bold),
                    BackColor = Color.FromArgb(230, 240, 255),
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(80, 32),
                    Location = new System.Drawing.Point(msgForm.Width / 2 - 40, 100),
                    Cursor = Cursors.Hand
                };
                btnOk.FlatAppearance.BorderColor = Color.FromArgb(180, 200, 230);

                msgForm.Controls.Add(lblMessage);
                msgForm.Controls.Add(btnOk);

                msgForm.AcceptButton = btnOk;
                msgForm.ShowDialog(this);
            }

            Log.writeMessage("BCF ShowCustomMessage - End : " + DateTime.Now);
        }

        private void ComboBox_Leave(object sender, EventArgs e)
        {
            Log.writeMessage("BCF ComboBox_Leave - Start : " + DateTime.Now);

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

            Log.writeMessage("BCF ComboBox_Leave - End : " + DateTime.Now);
        }

        private void txtNumeric_Leave(object sender, EventArgs e)
        {
            Log.writeMessage("BCF txtNumeric_Leave - Start : " + DateTime.Now);

            FormatToThreeDecimalPlaces(sender as System.Windows.Forms.TextBox);

            Log.writeMessage("BCF txtNumeric_Leave - End : " + DateTime.Now);
        }

        private void FormatToThreeDecimalPlaces(System.Windows.Forms.TextBox textBox)
        {
            Log.writeMessage("BCF FormatToThreeDecimalPlaces - Start : " + DateTime.Now);

            if (decimal.TryParse(textBox.Text, out decimal value))
                textBox.Text = value.ToString("0.000");
            else
                textBox.Text = "0.000"; // optional fallback

            Log.writeMessage("BCF FormatToThreeDecimalPlaces - End : " + DateTime.Now);
        }

        private void AdjustNameByCharCount()
        {
            Log.writeMessage("AdjustNameByCharCount - Start : " + DateTime.Now);

            int shadeCharCount = shadename.Text.Length;

            if (shadeCharCount > 20)
            {
                // if shadename is large, fits in two lines
                shadename.Location = new System.Drawing.Point(43, -3);
            }
            else
            {
                // if shadename is large, fits in one line
                shadename.Location = new System.Drawing.Point(43, 5);
            }

            int itemCharCount = itemname.Text.Length;
            if (itemCharCount > 30)
            {
                itemname.Location = new System.Drawing.Point(38, -3);
            }
            else
            {
                itemname.Location = new System.Drawing.Point(38, 5);
            }

            int boxnoCharCount = boxnofrmt.Text.Length;
            if (boxnoCharCount > 8)
            {
                boxnofrmt.Location = new System.Drawing.Point(34, -3);
            }
            else
            {
                boxnofrmt.Location = new System.Drawing.Point(34, 5);
            }

            Log.writeMessage("AdjustNameByCharCount - End : " + DateTime.Now);
        }

        private void ResetDependentDropdownValues()
        {
            Log.writeMessage("BCF ResetDependentDropdownValues - Start : " + DateTime.Now);

            SaleOrderList.DataSource = null;
            SaleOrderList.Items.Clear();
            SaleOrderList.Items.Add("Select Sale Order Item");
            SaleOrderList.SelectedItem = "Select Sale Order Item";
            SaleOrderList.Enabled = true;

            QualityList.DataSource = null;
            QualityList.Items.Clear();
            QualityList.Items.Add("Select Quality");
            QualityList.SelectedItem = "Select Quality";
            QualityList.Enabled = true;

            WindingTypeList.DataSource = null;
            WindingTypeList.Items.Clear();
            WindingTypeList.Items.Add("Select Winding Type");
            WindingTypeList.SelectedItem = "Select Winding Type";
            WindingTypeList.Enabled = true;
            windinggrid.Columns.Clear();

            PackSizeList.DataSource = null;
            PackSizeList.Items.Clear();
            PackSizeList.Items.Add("Select Pack Size");
            PackSizeList.SelectedItem = "Select Pack Size";

            frdenier.Text = "";
            updenier.Text = "";
            startWeight = 0;
            endWeight = 0;
            frwt.Text = "";
            upwt.Text = "";

            Log.writeMessage("BCF ResetDependentDropdownValues - End : " + DateTime.Now);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            Log.writeMessage("BCF btnFind_Click - Start : " + DateTime.Now);

            if (datalistpopuppanel.Visible) datalistpopuppanel.Visible = false;
            popuppanel.Visible = true;
            popuppanel.BringToFront();

            // Center popup in form
            popuppanel.Left = (this.ClientSize.Width - popuppanel.Width) / 2;
            popuppanel.Top = (this.ClientSize.Height - popuppanel.Height) / 2;

            SrLineNoList.Focus();

            Log.writeMessage("BCF btnFind_Click - End : " + DateTime.Now);
        }

        private void btnClosePopup_Click(object sender, EventArgs e)
        {
            Log.writeMessage("BCF btnClosePopup_Click - Start : " + DateTime.Now);

            popuppanel.Visible = false;
            dateTimePicker2.Value = DateTime.Now;
            //srlinenoradiobtn.Checked = srdeptradiobtn.Checked = srproddateradiobtn.Checked = srboxnoradiobtn.Checked = false;
            //SrLineNoList.Enabled = SrDeptList.Enabled = SrBoxNoList.Enabled = dateTimePicker2.Enabled = false;
            selectedSrMachineId = 0; selectedSrDeptId = 0; selectedSrBoxNo = null; selectedSrProductionDate = dateTimePicker2.Value.ToString("dd-MM-yyyy");
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = "dd/MM/yyyy";
            LoadSearchDropdowns();
            findbtn.Focus();

            Log.writeMessage("BCF btnClosePopup_Click - End : " + DateTime.Now);
        }

        private void SrLineNoList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF SrLineNoList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= SrLineNoList_TextUpdate;

                cb.SelectedIndex = 0;   // "Select Line No."
                cb.Text = string.Empty;
                cb.DroppedDown = false;
                selectedSrMachineId = 0;

                cb.TextUpdate += SrLineNoList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                List<MachineResponse> machineList = new List<MachineResponse>();
                if (selectedSrDeptId == 0)
                {
                    machineList = _masterService.GetMachineList(BCFLot, typedText).Result.OrderBy(x => x.MachineName).ToList();
                    machineList.Insert(0, new MachineResponse { MachineId = 0, MachineName = "Select Line No." });
                }
                else
                {
                    machineList = _masterService.GetMachineBySubDepartmentIdAndLotType(selectedSrDeptId, "SpinningLot").Result.OrderBy(x => x.MachineName).ToList();
                    machineList.Insert(0, new MachineResponse { MachineId = 0, MachineName = "Select Line No." });
                }

                SrLineNoList.BeginUpdate();
                SrLineNoList.DataSource = null;
                SrLineNoList.DisplayMember = "MachineName";
                SrLineNoList.ValueMember = "MachineId";
                SrLineNoList.DataSource = machineList;
                SrLineNoList.EndUpdate();

                SrLineNoList.TextUpdate -= SrLineNoList_TextUpdate;
                SrLineNoList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                SrLineNoList.SelectionLength = typedText.Length;
                SrLineNoList.SelectedIndex = -1;
                SrLineNoList.Text = typedText;
                SrLineNoList.SelectionStart = cursorPosition;
                SrLineNoList.TextUpdate += SrLineNoList_TextUpdate;
            }

            Log.writeMessage("BCF SrLineNoList_TextUpdate - End : " + DateTime.Now);
        }

        private void SrDeptList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF SrDeptList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= SrDeptList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;
                selectedSrDeptId = 0;

                cb.TextUpdate += SrDeptList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                //DeptList.Items.Clear();

                var deptList = _masterService.GetDepartmentList(BCFPacking, typedText, null).Result.OrderBy(x => x.SubDepartmentName).ToList();

                deptList.Insert(0, new SubDepartmentResponse { SubDepartmentId = 0, SubDepartmentName = "Select Dept" });

                SrDeptList.BeginUpdate();
                SrDeptList.DataSource = null;
                SrDeptList.DisplayMember = "SubDepartmentName";
                SrDeptList.ValueMember = "SubDepartmentId";
                SrDeptList.DataSource = deptList;
                SrDeptList.EndUpdate();

                SrDeptList.TextUpdate -= SrDeptList_TextUpdate;
                SrDeptList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                SrDeptList.SelectionLength = typedText.Length;
                SrDeptList.SelectedIndex = -1;
                SrDeptList.Text = typedText;
                SrDeptList.SelectionStart = cursorPosition;
                SrDeptList.TextUpdate += SrDeptList_TextUpdate;

            }
            Log.writeMessage("BCF SrDeptList_TextUpdate - End : " + DateTime.Now);
        }

        private void SrBoxNoList_TextUpdate(object sender, EventArgs e)
        {
            Log.writeMessage("BCF SrBoxNoList_TextUpdate - Start : " + DateTime.Now);

            System.Windows.Forms.ComboBox cb = (System.Windows.Forms.ComboBox)sender;
            string typedText = cb.Text;

            if (string.IsNullOrWhiteSpace(cb.Text))
            {
                cb.TextUpdate -= SrBoxNoList_TextUpdate;

                cb.SelectedIndex = 0;
                cb.Text = string.Empty;
                cb.DroppedDown = false;
                selectedSrBoxNo = null;

                cb.TextUpdate += SrBoxNoList_TextUpdate;
                return;
            }

            int cursorPosition = cb.SelectionStart;

            if (typedText.Length >= 2)
            {
                //DeptList.Items.Clear();
                GetProductionList getListRequest = new GetProductionList();
                getListRequest.PackingType = BCFPacking;
                getListRequest.MachineId = selectedSrMachineId;
                getListRequest.SubDeptId = selectedSrDeptId;
                getListRequest.SubString = typedText;
                getListRequest.FinYearId = finYearId;

                var srboxnoList = _packingService.getAllBoxNoByPackingType(getListRequest).Result;

                srboxnoList.Insert(0, new ProductionResponse { ProductionId = 0, BoxNoFmtd = "Select BoxNo" });

                SrBoxNoList.BeginUpdate();
                SrBoxNoList.DataSource = null;
                SrBoxNoList.DisplayMember = "BoxNoFmtd";
                SrBoxNoList.ValueMember = "ProductionId";
                SrBoxNoList.DataSource = srboxnoList;
                SrBoxNoList.EndUpdate();

                SrBoxNoList.TextUpdate -= SrBoxNoList_TextUpdate;
                SrBoxNoList.DroppedDown = true;
                Cursor.Current = Cursors.Default;
                SrBoxNoList.SelectionLength = typedText.Length;
                SrBoxNoList.SelectedIndex = -1;
                SrBoxNoList.Text = typedText;
                SrBoxNoList.SelectionStart = cursorPosition;
                SrBoxNoList.TextUpdate += SrBoxNoList_TextUpdate;

            }
            Log.writeMessage("BCF SrBoxNoList_TextUpdate - End : " + DateTime.Now);
        }

        //private void rbLineNo_CheckedChanged(object sender, EventArgs e)
        //{
        //    Log.writeMessage("BCF rbLineNo_CheckedChanged - Start : " + DateTime.Now);

        //    if (!srlinenoradiobtn.Checked)
        //        return;

        //    SrLineNoList.Enabled = srlinenoradiobtn.Checked;
        //    SrDeptList.Enabled = false;
        //    SrBoxNoList.Enabled = false;
        //    dateTimePicker2.Enabled = false;

        //    Log.writeMessage("BCF rbLineNo_CheckedChanged - End : " + DateTime.Now);
        //}

        //private void rbDepartment_CheckedChanged(object sender, EventArgs e)
        //{
        //    Log.writeMessage("BCF rbDepartment_CheckedChanged - Start : " + DateTime.Now);

        //    if (!srdeptradiobtn.Checked)
        //        return;

        //    SrDeptList.Enabled = srdeptradiobtn.Checked;
        //    SrLineNoList.Enabled = false;
        //    SrBoxNoList.Enabled = false;
        //    dateTimePicker2.Enabled = false;

        //    Log.writeMessage("BCF rbDepartment_CheckedChanged - End : " + DateTime.Now);
        //}

        //private void rbBoxNo_CheckedChanged(object sender, EventArgs e)
        //{
        //    Log.writeMessage("BCF rbBoxNo_CheckedChanged - Start : " + DateTime.Now);

        //    if (!srboxnoradiobtn.Checked)
        //        return;

        //    SrBoxNoList.Enabled = srboxnoradiobtn.Checked;
        //    SrLineNoList.Enabled = false;
        //    SrDeptList.Enabled = false;
        //    dateTimePicker2.Enabled = false;

        //    Log.writeMessage("BCF rbBoxNo_CheckedChanged - End : " + DateTime.Now);
        //}

        //private void rbDate_CheckedChanged(object sender, EventArgs e)
        //{
        //    Log.writeMessage("BCF rbDate_CheckedChanged - Start : " + DateTime.Now);

        //    if (!srproddateradiobtn.Checked)
        //        return;

        //    dateTimePicker2.Enabled = srproddateradiobtn.Checked;
        //    SrLineNoList.Enabled = false;
        //    SrDeptList.Enabled = false;
        //    SrBoxNoList.Enabled = false;

        //    Log.writeMessage("BCF rbDate_CheckedChanged - End : " + DateTime.Now);
        //}

        //public List<ProductionResponse> GetPackingList(int machineId, int deptId, string boxNo, string productionDate)
        //{
        //    Log.writeMessage("DTY GetPackingList - Start : " + DateTime.Now);

        //    packingList = _packingService.getProductionDetailsBySelectedParameter("DTYPacking", machineId, deptId, boxNo, productionDate).Result;

        //    Log.writeMessage("DTY GetPackingList - End : " + DateTime.Now);

        //    return packingList;
        //}

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Log.writeMessage("BCF btnSearch_Click - Start : " + DateTime.Now);

            if (selectedSrMachineId == 0 && selectedSrDeptId == 0 && (string.IsNullOrEmpty(selectedSrBoxNo)) && (string.IsNullOrEmpty(selectedSrProductionDate)))
            {
                MessageBox.Show("Please select at least any one option.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            getProductionList(1);

            Log.writeMessage("BCF btnSearch_Click - End : " + DateTime.Now);
        }

        private void getProductionList(int currentPage)
        {
            Log.writeMessage("BCF getProductionList - Start : " + DateTime.Now);

            //int machineid = 0, deptid = 0;
            //string boxnoid = null;
            //string proddt = null;
            //if (srlinenoradiobtn.Checked) { machineid = selectedSrMachineId; }
            //if (srdeptradiobtn.Checked) { deptid = selectedSrDeptId; }
            //if (srboxnoradiobtn.Checked) { boxnoid = selectedSrBoxNo; }
            //if (srproddateradiobtn.Checked) { proddt = selectedSrProductionDate; }

            GetProductionList getListRequest = new GetProductionList();
            getListRequest.PackingType = BCFPacking;
            getListRequest.MachineId = selectedSrMachineId;
            getListRequest.SubDeptId = selectedSrDeptId;
            getListRequest.BoxNo = selectedSrBoxNo;
            getListRequest.ProductionDate = selectedSrProductionDate;
            getListRequest.PageNumber = currentPage;
            getListRequest.PageSize = pageSize;
            getListRequest.FinYearId = finYearId;

            packingList = _packingService.getProductionDetailsBySelectedParameter(getListRequest).Result;

            if (packingList.Count > 0)
            {
                datalistpopuppanel.Visible = true;
                datalistpopuppanel.BringToFront();

                findbtn.Enabled = false;
                cancelbtn.Enabled = false;

                totalPages = (int)Math.Ceiling((double)packingList[0].TotalCount / pageSize);
                lblPageInfo.Text = $"Page {currentPage} of {totalPages}";
                // Center popup in form
                datalistpopuppanel.Left = (this.ClientSize.Width - datalistpopuppanel.Width) / 2;
                datalistpopuppanel.Top = (this.ClientSize.Height - datalistpopuppanel.Height) / 2;

                dataGridView1.Focus();
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.Columns.Clear();

                // Define columns
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "SrNo", HeaderText = "SR. No", SortMode = DataGridViewColumnSortMode.Automatic });
                //dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "PackingType", DataPropertyName = "PackingType", HeaderText = "Packing Type" });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubDepartmentName", DataPropertyName = "SubDepartmentName", HeaderText = "SubDepartment", SortMode = DataGridViewColumnSortMode.Automatic });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "MachineName", DataPropertyName = "MachineName", HeaderText = "Machine", SortMode = DataGridViewColumnSortMode.Automatic });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "LotNo", DataPropertyName = "LotNo", HeaderText = "Lot No", SortMode = DataGridViewColumnSortMode.Automatic });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "BoxNo", DataPropertyName = "BoxNoFmtd", HeaderText = "Box No", SortMode = DataGridViewColumnSortMode.Automatic });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "ProductionDate",
                    DataPropertyName = "ProductionDate",
                    HeaderText = "Production Date",
                    SortMode = DataGridViewColumnSortMode.Automatic,
                    ValueType = typeof(DateTime),
                    DefaultCellStyle = { Format = "dd/MM/yyyy", Font = FontManager.GetFont(8F, FontStyle.Regular), Alignment = DataGridViewContentAlignment.MiddleLeft }
                });
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "SalesOrderNumber", DataPropertyName = "SalesOrderNumber", HeaderText = "Sales Order", SortMode = DataGridViewColumnSortMode.Automatic });

                dataGridView1.Columns["SrNo"].DefaultCellStyle.Font = FontManager.GetFont(8F, FontStyle.Regular);
                dataGridView1.Columns["SubDepartmentName"].DefaultCellStyle.Font = FontManager.GetFont(8F, FontStyle.Regular);
                dataGridView1.Columns["MachineName"].DefaultCellStyle.Font = FontManager.GetFont(8F, FontStyle.Regular);
                dataGridView1.Columns["LotNo"].DefaultCellStyle.Font = FontManager.GetFont(8F, FontStyle.Regular);
                dataGridView1.Columns["BoxNo"].DefaultCellStyle.Font = FontManager.GetFont(8F, FontStyle.Regular);
                dataGridView1.Columns["ProductionDate"].DefaultCellStyle.Font = FontManager.GetFont(8F, FontStyle.Regular);
                dataGridView1.Columns["SalesOrderNumber"].DefaultCellStyle.Font = FontManager.GetFont(8F, FontStyle.Regular);

                dataGridView1.Columns["SrNo"].Width = 50;
                dataGridView1.Columns["SubDepartmentName"].Width = 110;
                dataGridView1.Columns["BoxNo"].Width = 120;

                // Add Edit button column
                DataGridViewImageColumn btn = new DataGridViewImageColumn();
                btn.HeaderText = "Action";
                btn.Name = "Action";
                btn.Image = _cmethod.ResizeImage(Properties.Resources.icons8_edit_48, 20, 20);
                btn.ImageLayout = DataGridViewImageCellLayout.Normal;
                btn.Width = 45;  // column width
                btn.SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridView1.RowTemplate.Height = 40; // row height
                dataGridView1.Columns.Add(btn);

                //dataGridView1.DataSource = packingList;
                ListtoDataTableConverter converter = new ListtoDataTableConverter();
                DataTable dt = converter.ToDataTable(packingList);
                dataGridView1.DataSource = dt;

                dataGridView1.CellContentClick += dataGridView1_CellContentClick;
                dataGridView1.RowPostPaint += dataGridView1_RowPostPaint;

                dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);

                dataGridView1.CellMouseEnter += (s, te) =>
                {
                    if (te.RowIndex >= 0 && te.ColumnIndex >= 0 &&
                        dataGridView1.Columns[te.ColumnIndex].Name == "Action")
                    {
                        dataGridView1.Cursor = Cursors.Hand;
                    }
                    else
                    {
                        dataGridView1.Cursor = Cursors.Default;
                    }
                };

                dataGridView1.CellMouseLeave += (s, te) =>
                {
                    dataGridView1.Cursor = Cursors.Default; // Reset back to default
                };

                LoadSearchDropdowns();
            }
            else
            {
                dataGridView1.DataSource = null;
                MessageBox.Show("Data not found", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            Log.writeMessage("BCF getProductionList - End : " + DateTime.Now);
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            int srNo = (currentPage - 1) * pageSize + e.RowIndex + 1;
            dataGridView1.Rows[e.RowIndex].Cells["SrNo"].Value = srNo;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Log.writeMessage("BCF btnNext_Click - Start : " + DateTime.Now);

            if (currentPage < totalPages)
            {
                currentPage++;
                getProductionList(currentPage);
            }

            Log.writeMessage("BCF btnNext_Click - End : " + DateTime.Now);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            Log.writeMessage("BCF btnPrevious_Click - Start : " + DateTime.Now);

            if (currentPage > 1)
            {
                currentPage--;
                getProductionList(currentPage);
            }

            Log.writeMessage("BCF btnPrevious_Click - End : " + DateTime.Now);
        }

        private void btnFirstPg_Click(object sender, EventArgs e)
        {
            Log.writeMessage("BCF btnFirstPg_Click - Start : " + DateTime.Now);

            if (currentPage <= totalPages)
            {
                currentPage = 1;
                getProductionList(currentPage);
            }

            Log.writeMessage("BCF btnFirstPg_Click - End : " + DateTime.Now);
        }

        private void btnLastPg_Click(object sender, EventArgs e)
        {
            Log.writeMessage("BCF btnLastPg_Click - Start : " + DateTime.Now);

            if (currentPage < totalPages)
            {
                currentPage = totalPages;
                getProductionList(currentPage);
            }

            Log.writeMessage("BCF btnLastPg_Click - End : " + DateTime.Now);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Log.writeMessage("BCF dataGridView1_CellContentClick - Start : " + DateTime.Now);

            if (e.RowIndex >= 0 && e.ColumnIndex == dataGridView1.Columns["Action"].Index)
            {
                EditRow(e.RowIndex);
            }

            Log.writeMessage("BCF dataGridView1_CellContentClick - End : " + DateTime.Now);
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF dataGridView1_KeyDown - Start : " + DateTime.Now);

            if ((e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) &&
                dataGridView1.CurrentCell?.OwningColumn?.Name == "Action")
            {
                EditRow(dataGridView1.CurrentCell.RowIndex);
                e.Handled = true;
            }

            Log.writeMessage("BCF dataGridView1_KeyDown - End : " + DateTime.Now);
        }

        private async void EditRow(int rowIndex)
        {
            Log.writeMessage("BCF EditRow - Start : " + DateTime.Now);

            //if (rowIndex < 0 || rowIndex >= dataGridView1.Rows.Count)
            //    return;

            //var rowObj = dataGridView1.Rows[rowIndex].DataBoundItem as ProductionResponse;
            //if (!rowObj.CanModifyDelete)
            //    return;

            DataRowView drv = dataGridView1.Rows[rowIndex].DataBoundItem as DataRowView;

            if (drv == null) return;

            bool canModifyDelete =
                Convert.ToBoolean(drv["CanModifyDelete"] == DBNull.Value
                    ? false
                    : drv["CanModifyDelete"]);

            if (!canModifyDelete)
                return;

            popuppanel.Visible = false;
            datalistpopuppanel.Visible = false;

            //long productionId = Convert.ToInt32(
            //    ((ProductionResponse)dataGridView1.Rows[rowIndex].DataBoundItem).ProductionId
            //);

            long productionId = Convert.ToInt32(drv["ProductionId"]);

            var getSelectedProductionDetails = _packingService.getLastBoxDetails(BCFPacking, productionId).Result;

            //SelectedProductionDetails
            if (getSelectedProductionDetails.ProductionId > 0)
            {
                _productionId = getSelectedProductionDetails.ProductionId;
                await LoadProductionDetailsAsync(getSelectedProductionDetails);

                this.copstxtbox.Text = getSelectedProductionDetails.LastBoxSpools.ToString();
                this.tarewghttxtbox.Text = getSelectedProductionDetails.LastBoxTareWt.ToString();
                this.grosswttxtbox.Text = getSelectedProductionDetails.LastBoxGrossWt.ToString();
                this.netwttxtbox.Text = getSelectedProductionDetails.LastBoxNetWt.ToString();
                this.lastbox.Text = (!string.IsNullOrEmpty(getSelectedProductionDetails.LastBox) ? getSelectedProductionDetails.LastBox : "");
            }

            Log.writeMessage("BCF EditRow - End : " + DateTime.Now);
        }

        private async void SrLineNoList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Log.writeMessage("BCF SrLineNoList_SelectionChangeCommitted - Start : " + DateTime.Now);

            if (!isFormReady) return; // skip during load

            //if (suppressEvents) return;     //Prevent recursive refresh

            if (SrLineNoList.Items.Count == 0) return;

            if (SrLineNoList.SelectedIndex <= 0)
            {
                return;
            }
            //suppressEvents = true;          //Freeze dependent dropdown events
            lblLoading.Visible = true;
            try
            {
                if (SrLineNoList.SelectedValue != null)
                {
                    MachineResponse selectedMachine = (MachineResponse)SrLineNoList.SelectedItem;
                    int selectedMachineId = selectedMachine.MachineId;
                    if (selectedMachineId > 0)
                    {
                        selectedSrMachineId = selectedMachine.MachineId;

                        if (selectedMachine != null)
                        {
                            var deptTask = _masterService.GetDepartmentList(BCFPacking, selectedMachine.SubDepartmentName, null).Result;
                            deptTask.Insert(0, new SubDepartmentResponse { SubDepartmentId = 0, SubDepartmentName = "Select Dept" });
                            SrDeptList.DataSource = deptTask;
                            SrDeptList.SelectedValue = selectedMachine.SubDepartmentId;
                            selectedSrDeptId = selectedMachine.SubDepartmentId;
                            SrDeptList.DisplayMember = "SubDepartmentName";
                            SrDeptList.ValueMember = "SubDepartmentId";
                            if (SrDeptList.Items.Count > 1)
                            {
                                SrDeptList.SelectedIndex = 1;
                            }
                        }
                    }
                }
            }
            finally
            {
                lblLoading.Visible = false;
                //suppressEvents = false;             //Allow events again
            }

            Log.writeMessage("BCF SrLineNoList_SelectionChangeCommitted - End : " + DateTime.Now);
        }

        private async void SrDeptList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Log.writeMessage("BCF SrDeptList_SelectionChangeCommitted - Start : " + DateTime.Now);

            if (!isFormReady) return; // skip during load

            //if (suppressEvents) return;     //Prevent recursive refresh

            if (SrDeptList.Items.Count == 0) return;

            if (SrDeptList.SelectedIndex <= 0)
            {
                return;
            }
            //suppressEvents = true;          //Freeze dependent dropdown events
            lblLoading.Visible = true;
            try
            {
                if (SrDeptList.SelectedValue != null)
                {
                    SubDepartmentResponse selectedDepartment = (SubDepartmentResponse)SrDeptList.SelectedItem;
                    int selectedDepartmentId = selectedDepartment.SubDepartmentId;
                    if (selectedDepartmentId > 0)
                    {
                        selectedSrDeptId = selectedDepartment.SubDepartmentId;
                    }
                }
            }
            finally
            {
                lblLoading.Visible = false;
                //suppressEvents = false;             //Allow events again
            }

            Log.writeMessage("BCF SrDeptList_SelectionChangeCommitted - End : " + DateTime.Now);
        }

        private async void SrBoxNoList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Log.writeMessage("BCF SrBoxNoList_SelectionChangeCommitted - Start : " + DateTime.Now);

            if (!isFormReady) return; // skip during load

            //if (suppressEvents) return;     //Prevent recursive refresh

            if (SrBoxNoList.Items.Count == 0) return;

            if (SrBoxNoList.SelectedIndex <= 0)
            {
                return;
            }
            //suppressEvents = true;          //Freeze dependent dropdown events
            lblLoading.Visible = true;
            try
            {
                if (SrBoxNoList.SelectedValue != null)
                {
                    ProductionResponse selectedBoxNo = (ProductionResponse)SrBoxNoList.SelectedItem;
                    long selectedProductionId = selectedBoxNo.ProductionId;
                    if (selectedProductionId > 0)
                    {
                        selectedSrBoxNo = selectedBoxNo.BoxNoFmtd;
                    }
                }
            }
            finally
            {
                lblLoading.Visible = false;
                //suppressEvents = false;             //Allow events again
            }

            Log.writeMessage("BCF SrBoxNoList_SelectionChangeCommitted - End : " + DateTime.Now);
        }

        private void SrProdDate_DropDownClosed(object sender, EventArgs e)
        {
            Log.writeMessage("BCF SrProdDate_DropDownClosed - Start : " + DateTime.Now);

            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = "dd/MM/yyyy";
            DateTime selectedDate = dateTimePicker2.Value.Date;
            selectedSrProductionDate = selectedDate.ToString("dd-MM-yyyy");

            Log.writeMessage("BCF SrProdDate_DropDownClosed - End : " + DateTime.Now);
        }

        private void SrProdDate_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF SrProdDate_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back)
            {
                dateTimePicker2.Format = DateTimePickerFormat.Custom;
                dateTimePicker2.CustomFormat = " ";
                selectedSrProductionDate = null;
            }

            Log.writeMessage("BCF SrProdDate_KeyDown - End : " + DateTime.Now);
        }

        private void SrProdDate_ValueChanged(object sender, EventArgs e)
        {
            Log.writeMessage("BCF SrProdDate_ValueChanged - Start : " + DateTime.Now);
            selectedSrProductionDate = dateTimePicker2.Value.ToString("dd-MM-yyyy");
            Log.writeMessage("BCF SrProdDate_ValueChanged - End : " + DateTime.Now);
        }

        private void btnDatalistClosePopup_Click(object sender, EventArgs e)
        {
            Log.writeMessage("BCF btnDatalistClosePopup_Click - Start : " + DateTime.Now);

            datalistpopuppanel.Visible = false;
            findbtn.Enabled = true;
            cancelbtn.Enabled = true;
            dataGridView1.DataSource = null;
            dateTimePicker2.Value = DateTime.Now;
            //srlinenoradiobtn.Checked = srdeptradiobtn.Checked = srproddateradiobtn.Checked = srboxnoradiobtn.Checked = false;
            //SrLineNoList.Enabled = SrDeptList.Enabled = SrBoxNoList.Enabled = dateTimePicker2.Enabled = false;
            selectedSrMachineId = 0; selectedSrDeptId = 0; selectedSrBoxNo = null; selectedSrProductionDate = dateTimePicker2.Value.ToString("dd-MM-yyyy");
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = "dd/MM/yyyy";
            SrLineNoList.Focus();

            Log.writeMessage("BCF btnDatalistClosePopup_Click - End : " + DateTime.Now);
        }

        private void SrLineNoList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF SrLineNoList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                SrLineNoList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                SrLineNoList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                SrLineNoList.DataSource = null;
                var machineList = _masterService.GetMachineList(BCFLot, "").Result.OrderBy(x => x.MachineName).ToList();
                machineList.Insert(0, new MachineResponse { MachineId = 0, MachineName = "Select Line No." });
                SrLineNoList.DataSource = machineList;
                SrLineNoList.DisplayMember = "MachineName";
                SrLineNoList.ValueMember = "MachineId";
                SrLineNoList.SelectedIndex = 0;
                SrLineNoList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("BCF SrLineNoList_KeyDown - End : " + DateTime.Now);
        }

        private void SrDeptList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF SrDeptList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                SrDeptList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                SrDeptList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                SrDeptList.DataSource = null;
                var deptList = _masterService.GetDepartmentList(BCFPacking, "", null).Result.OrderBy(x => x.SubDepartmentName).ToList();
                deptList.Insert(0, new SubDepartmentResponse { SubDepartmentId = 0, SubDepartmentName = "Select Dept" });
                SrDeptList.DisplayMember = "SubDepartmentName";
                SrDeptList.ValueMember = "SubDepartmentId";
                SrDeptList.DataSource = deptList;
                SrDeptList.SelectedIndex = 0;
                SrDeptList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("BCF SrDeptList_KeyDown - End : " + DateTime.Now);
        }

        private void SrBoxNoList_KeyDown(object sender, KeyEventArgs e)
        {
            Log.writeMessage("BCF SrBoxNoList_KeyDown - Start : " + DateTime.Now);

            if (e.KeyCode == Keys.ShiftKey) // Detect Shift key
            {
                SrBoxNoList.DroppedDown = true; // Open the dropdown list
                e.SuppressKeyPress = true;    // Prevent any side effect
            }
            if (e.KeyCode == Keys.Escape)
            {
                SrBoxNoList.DroppedDown = false;
            }
            if (e.KeyCode == Keys.F2) // Detect F2 key
            {
                GetProductionList getListRequest = new GetProductionList();
                getListRequest.PackingType = BCFPacking;
                getListRequest.MachineId = selectedSrMachineId;
                getListRequest.SubDeptId = selectedSrDeptId;
                getListRequest.SubString = null;
                getListRequest.FinYearId = finYearId;

                SrBoxNoList.DataSource = null;
                var srboxnoList = _packingService.getAllBoxNoByPackingType(getListRequest).Result;
                srboxnoList.Insert(0, new ProductionResponse { ProductionId = 0, BoxNoFmtd = "Select BoxNo" });
                SrBoxNoList.DataSource = srboxnoList;
                SrBoxNoList.DisplayMember = "BoxNoFmtd";
                SrBoxNoList.ValueMember = "ProductionId";
                SrBoxNoList.SelectedIndex = 0;
                SrBoxNoList.DroppedDown = true; // Open the dropdown list
                Cursor.Current = Cursors.Default;
                e.SuppressKeyPress = true;    // Prevent any side effect
            }

            Log.writeMessage("BCF SrBoxNoList_KeyDown - End : " + DateTime.Now);
        }

        //private void SrLineNoRadiobtn_KeyDown(object sender, KeyEventArgs e)
        //{
        //    Log.writeMessage("BCF SrLineNoRadiobtn_KeyDown - End : " + DateTime.Now);

        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        RadioButton rb = sender as RadioButton;
        //        rb.Checked = !rb.Checked;   // toggle select / deselect
        //        if (rb.Checked) srdeptradiobtn.Checked = srboxnoradiobtn.Checked = srproddateradiobtn.Checked = false;
        //        e.Handled = true;
        //    }

        //    Log.writeMessage("BCF SrLineNoRadiobtn_KeyDown - End : " + DateTime.Now);
        //}

        //private void SrDeptRadiobtn_KeyDown(object sender, KeyEventArgs e)
        //{
        //    Log.writeMessage("BCF SrDeptRadiobtn_KeyDown - End : " + DateTime.Now);

        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        RadioButton rb = sender as RadioButton;
        //        rb.Checked = !rb.Checked;   // toggle select / deselect
        //        if (rb.Checked) srlinenoradiobtn.Checked = srboxnoradiobtn.Checked = srproddateradiobtn.Checked = false;
        //        e.Handled = true;
        //    }

        //    Log.writeMessage("BCF SrDeptRadiobtn_KeyDown - End : " + DateTime.Now);
        //}

        //private void SrBoxNoRadiobtn_KeyDown(object sender, KeyEventArgs e)
        //{
        //    Log.writeMessage("BCF SrBoxNoRadiobtn_KeyDown - End : " + DateTime.Now);

        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        RadioButton rb = sender as RadioButton;
        //        rb.Checked = !rb.Checked;   // toggle select / deselect
        //        if (rb.Checked) srdeptradiobtn.Checked = srlinenoradiobtn.Checked = srproddateradiobtn.Checked = false;
        //        e.Handled = true;
        //    }

        //    Log.writeMessage("BCF SrBoxNoRadiobtn_KeyDown - End : " + DateTime.Now);
        //}

        //private void SrProdDateRadiobtn_KeyDown(object sender, KeyEventArgs e)
        //{
        //    Log.writeMessage("BCF SrProdDateRadiobtn_KeyDown - End : " + DateTime.Now);

        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        RadioButton rb = sender as RadioButton;
        //        rb.Checked = !rb.Checked;   // toggle select / deselect
        //        if (rb.Checked) srdeptradiobtn.Checked = srlinenoradiobtn.Checked = srboxnoradiobtn.Checked = false;
        //        e.Handled = true;
        //    }

        //    Log.writeMessage("BCF SrProdDateRadiobtn_KeyDown - End : " + DateTime.Now);
        //}

        //private void RadioButton_MouseDown(object sender, MouseEventArgs e)
        //{
        //    Log.writeMessage("BCF RadioButton_MouseDown - End : " + DateTime.Now);

        //    RadioButton rb = sender as RadioButton;
        //    if (rb == null) return;

        //    SelectRadio(rb);

        //    Log.writeMessage("BCF RadioButton_MouseDown - End : " + DateTime.Now);
        //}

        //private void SelectRadio(RadioButton selected)
        //{
        //    Log.writeMessage("BCF SelectRadio - End : " + DateTime.Now);

        //    foreach (Control ctrl in selected.Parent.Controls)
        //    {
        //        if (ctrl is RadioButton rb)
        //        {
        //            rb.Checked = (rb == selected);
        //        }
        //    }

        //    Log.writeMessage("BCF SelectRadio - End : " + DateTime.Now);
        //}
    }
}
