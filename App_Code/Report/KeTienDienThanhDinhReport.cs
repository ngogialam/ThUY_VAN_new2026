using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

/// <summary>
/// Summary description for KeTienDienThanhDinhReport
/// </summary>
public class KeTienDienThanhDinhReport : DevExpress.XtraReports.UI.XtraReport
{
    private XRTableCell lblDiaChi;
    private XRTableRow xrTableRow1;
    private XRTableCell lblStt;
    private XRTableCell lblMaKh;
    private XRTableCell lblCotDienSo;
    private XRTableCell lblSlDongHo;
    private XRTableCell lblTenKh;
    private XRTableCell lblChiSoMoi;
    private DetailBand Detail;
    private XRTable xrTable1;
    private BottomMarginBand BottomMargin;
    private PageHeaderBand PageHeader;
    private TopMarginBand TopMargin;
    private XRLabel xrLabel3;
    private XRLabel lblTitle;
    private XRTable xrTable3;
    private XRTableRow xrTableRow3;
    private XRTableCell xrTableCell1;
    private XRTableCell xr3_1;
    private XRTableCell xr3_2;
    private XRTableCell xr3_3;

    private XRTableCell xrTableCell2;
    private XRTableCell xrTableCell4;
    private XRTableCell xrTableCell17;
    private XRTableCell xrTableCell21;
    private XRTableCell lblDienNangTT;
    private XRLabel lblKyTramBA;
    private XRTableRow xrTableRow2;
    private XRTableCell xrTableCell5;
    private XRTableCell xr2_1;
    private XRTableCell xr2_2;
    private XRTableCell xr2_3;

    private XRTableCell xrTableCell6;
    private XRTableCell xrTableCell8;
    private XRTableCell xrTableCell12;
    private XRTableCell xrTableCell13;
    private XRTableCell xrTableCell14;
    private ReportFooterBand ReportFooter;
    private XRLabel lblDonViBanDien;
    private XRLabel lblNgayIn;
    private XRTableCell xrTableCell16;
    private XRTableCell xrTableCell20;
    private XRTableCell xrTableCell22;
    private XRTableCell xrTableCell24;
    private XRTableCell xrTableCell25;
    private XRTableCell xrTableCell26;
    private XRTableCell xrTableCell27;
    private XRTableCell xrTableCell33;
    private XRTableCell lblSh1;
    private XRTableCell lblSh2;
    private XRTableCell lblSh3;
    private XRTableCell lblSh4;
    private XRTableCell lblSh5;
    private XRTableCell lblSh6;
    private XRTableCell lblTongCong;
    private XRLabel xrLabel2;
    private XRLabel xrLabel1;
    private XRLabel xrLabel4;
    private XRTableCell lblTenTramBA;
    private XRTableCell xrTableCell3;
    private XRTableCell xrTableCell18;
    private XRTableCell xrTableCell10;
    private XRTableCell xrTableCell7;
    private XRTableCell lblCong;
    private XRTableCell lblVAT;
    private XRTableCell xrTableCell19;
    private XRTableCell xrTableCell28;
    private XRTableCell xrTableCell23;
    private XRTableCell e;
    private XRTableCell lblChiSoCu;
    private XRTableCell lblSoHo;
    private XRTableCell xrTableCell9;
    private XRTableCell xrTableCell29;
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    public KeTienDienThanhDinhReport()
    {
        InitializeComponent();
        //
        // TODO: Add constructor logic here
        //
    }

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        string resourceFileName = "KeTienDienThanhDinhReport.resx";
        this.lblDiaChi = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
        this.lblStt = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblMaKh = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblCotDienSo = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblSlDongHo = new DevExpress.XtraReports.UI.XRTableCell();

        this.lblTenKh = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblTenTramBA = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblSoHo = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblChiSoCu = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblChiSoMoi = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblDienNangTT = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblSh1 = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblSh2 = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblSh3 = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblSh4 = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblSh5 = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblSh6 = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblCong = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblVAT = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblTongCong = new DevExpress.XtraReports.UI.XRTableCell();
        this.Detail = new DevExpress.XtraReports.UI.DetailBand();
        this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
        this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
        this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
        this.xrLabel4 = new DevExpress.XtraReports.UI.XRLabel();
        this.lblNgayIn = new DevExpress.XtraReports.UI.XRLabel();
        this.lblDonViBanDien = new DevExpress.XtraReports.UI.XRLabel();
        this.lblKyTramBA = new DevExpress.XtraReports.UI.XRLabel();
        this.xrTable3 = new DevExpress.XtraReports.UI.XRTable();
        this.xrTableRow3 = new DevExpress.XtraReports.UI.XRTableRow();
        this.xrTableCell1 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xr3_1 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xr3_2 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xr3_3 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell2 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell4 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell3 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell9 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell18 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell10 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell17 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell21 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell19 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell28 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell27 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableRow2 = new DevExpress.XtraReports.UI.XRTableRow();
        this.xrTableCell5 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xr2_1 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xr2_2 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xr2_3 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell6 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell8 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell7 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell29 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell16 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell20 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell22 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell24 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell12 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell25 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell13 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell26 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell14 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell23 = new DevExpress.XtraReports.UI.XRTableCell();
        this.e = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell33 = new DevExpress.XtraReports.UI.XRTableCell();
        this.lblTitle = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
        this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
        this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
        this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
        ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
        // 
        // lblDiaChi
        // 
        this.lblDiaChi.Font = new System.Drawing.Font("Times New Roman", 9.75F);
        this.lblDiaChi.Name = "lblDiaChi";
        this.lblDiaChi.StylePriority.UseFont = false;
        this.lblDiaChi.StylePriority.UseTextAlignment = false;
        this.lblDiaChi.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;

        // 
        // xrTableRow1
        // 
        this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.lblStt,
            this.lblMaKh,
            this.lblTenKh,
            this.lblDiaChi,
            this.lblCotDienSo,
            this.lblSlDongHo,
            this.lblTenTramBA,
            this.lblSoHo,
            this.lblChiSoCu,
            this.lblChiSoMoi,
            this.lblDienNangTT,
            this.lblSh1,
            this.lblSh2,
            this.lblSh3,
            this.lblSh4,
            this.lblSh5,
            this.lblSh6,
            this.lblCong,
            this.lblVAT,
            this.lblTongCong});
        this.xrTableRow1.Name = "xrTableRow1";
        this.xrTableRow1.Weight = 0.8D;
        // 
        // lblStt
        // 
        this.lblStt.Font = new System.Drawing.Font("Times New Roman", 9.75F);
        this.lblStt.Name = "lblStt";
        this.lblStt.StylePriority.UseFont = false;

        // 
        // lblTenKh
        // 
        this.lblTenKh.Font = new System.Drawing.Font("Times New Roman", 12F);
        this.lblTenKh.Name = "lblTenKh";
        this.lblTenKh.StylePriority.UseFont = false;
        this.lblTenKh.StylePriority.UseTextAlignment = false;
        this.lblTenKh.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;

        this.lblStt.Weight = 1;
        this.lblMaKh.Weight = 2;
        this.lblTenKh.Weight = 4;
        this.lblDiaChi.Weight = 4;
        this.lblCotDienSo.Weight = 2;

        this.lblSlDongHo.Weight = 2;
        this.lblTenTramBA.Weight = 3;
        this.lblSoHo.Weight = 1;
        this.lblChiSoCu.Weight = 2;
        this.lblChiSoMoi.Weight = 2;

        this.lblDienNangTT.Weight = 2;
        this.lblSh1.Weight = 2;
        this.lblSh2.Weight = 2;
        this.lblSh3.Weight = 2;
        this.lblSh4.Weight = 2;

        this.lblSh5.Weight = 2;
        this.lblSh6.Weight = 2;
        this.lblCong.Weight = 2;
        this.lblVAT.Weight = 2;
        this.lblTongCong.Weight = 2;

        this.lblMaKh.Font = new System.Drawing.Font("Times New Roman", 12F);
        this.lblMaKh.Name = "lblMaKh";
        this.lblMaKh.StylePriority.UseFont = false;
        this.lblMaKh.StylePriority.UseTextAlignment = false;
        this.lblMaKh.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;


        this.lblCotDienSo.Font = new System.Drawing.Font("Times New Roman", 12F);
        this.lblCotDienSo.Name = "lblCotDienSo";
        this.lblCotDienSo.StylePriority.UseFont = false;
        this.lblCotDienSo.StylePriority.UseTextAlignment = false;
        this.lblCotDienSo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;


        this.lblSlDongHo.Font = new System.Drawing.Font("Times New Roman", 12F);
        this.lblSlDongHo.Name = "lblSlDongHo";
        this.lblSlDongHo.StylePriority.UseFont = false;
        this.lblSlDongHo.StylePriority.UseTextAlignment = false;
        this.lblSlDongHo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;


        // 
        // lblTenTramBA
        // 
        this.lblTenTramBA.Name = "lblTenTramBA";

        // 
        // lblSoHo
        // 
        this.lblSoHo.Name = "lblSoHo";

        // 
        // lblChiSoCu
        // 
        this.lblChiSoCu.Font = new System.Drawing.Font("Times New Roman", 9.75F);
        this.lblChiSoCu.Name = "lblChiSoCu";
        this.lblChiSoCu.StylePriority.UseFont = false;
        this.lblChiSoCu.StylePriority.UseTextAlignment = false;
        this.lblChiSoCu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;

        // 
        // lblChiSoMoi
        // 
        this.lblChiSoMoi.Font = new System.Drawing.Font("Times New Roman", 9.75F);
        this.lblChiSoMoi.Name = "lblChiSoMoi";
        this.lblChiSoMoi.StylePriority.UseFont = false;
        this.lblChiSoMoi.StylePriority.UseTextAlignment = false;
        this.lblChiSoMoi.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;

        // 
        // lblDienNangTT
        // 
        this.lblDienNangTT.Font = new System.Drawing.Font("Times New Roman", 9.75F);
        this.lblDienNangTT.Name = "lblDienNangTT";
        this.lblDienNangTT.StylePriority.UseFont = false;
        this.lblDienNangTT.StylePriority.UseTextAlignment = false;
        this.lblDienNangTT.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;

        // 
        // lblSh1
        // 
        this.lblSh1.Font = new System.Drawing.Font("Times New Roman", 9.75F);
        this.lblSh1.Name = "lblSh1";
        this.lblSh1.StylePriority.UseFont = false;
        this.lblSh1.StylePriority.UseTextAlignment = false;
        this.lblSh1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;

        // 
        // lblSh2
        // 
        this.lblSh2.Font = new System.Drawing.Font("Times New Roman", 9.75F);
        this.lblSh2.Name = "lblSh2";
        this.lblSh2.StylePriority.UseFont = false;
        this.lblSh2.StylePriority.UseTextAlignment = false;
        this.lblSh2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;

        // 
        // lblSh3
        // 
        this.lblSh3.Font = new System.Drawing.Font("Times New Roman", 9.75F);
        this.lblSh3.Name = "lblSh3";
        this.lblSh3.StylePriority.UseFont = false;
        this.lblSh3.StylePriority.UseTextAlignment = false;
        this.lblSh3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;

        // 
        // lblSh4
        // 
        this.lblSh4.Font = new System.Drawing.Font("Times New Roman", 9.75F);
        this.lblSh4.Name = "lblSh4";
        this.lblSh4.StylePriority.UseFont = false;
        this.lblSh4.StylePriority.UseTextAlignment = false;
        this.lblSh4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;

        // 
        // lblSh5
        // 
        this.lblSh5.Font = new System.Drawing.Font("Times New Roman", 9.75F);
        this.lblSh5.Name = "lblSh5";
        this.lblSh5.StylePriority.UseFont = false;
        this.lblSh5.StylePriority.UseTextAlignment = false;
        this.lblSh5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;

        // 
        // lblSh6
        // 
        this.lblSh6.Font = new System.Drawing.Font("Times New Roman", 9.75F);
        this.lblSh6.Name = "lblSh6";
        this.lblSh6.StylePriority.UseFont = false;
        this.lblSh6.StylePriority.UseTextAlignment = false;
        this.lblSh6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;

        // 
        // lblCong
        // 
        this.lblCong.Name = "lblCong";

        // 
        // lblVAT
        // 
        this.lblVAT.Name = "lblVAT";

        // 
        // lblTongCong
        // 
        this.lblTongCong.Font = new System.Drawing.Font("Times New Roman", 9.75F);
        this.lblTongCong.Name = "lblTongCong";
        this.lblTongCong.StylePriority.UseFont = false;

        // 
        // Detail
        // 
        this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable1});
        this.Detail.HeightF = 20F;
        this.Detail.Name = "Detail";
        this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
        this.Detail.Scripts.OnBeforePrint = "Detail_BeforePrint";
        this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
        // 
        // xrTable1
        // 
        this.xrTable1.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTable1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(6.357829E-05F, 0F);
        this.xrTable1.Name = "xrTable1";
        this.xrTable1.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
        this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow1});
        this.xrTable1.SizeF = new System.Drawing.SizeF(1153F, 20F);
        this.xrTable1.StylePriority.UseBorders = false;
        this.xrTable1.StylePriority.UseFont = false;
        this.xrTable1.StylePriority.UsePadding = false;
        this.xrTable1.StylePriority.UseTextAlignment = false;
        this.xrTable1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // BottomMargin
        // 
        this.BottomMargin.HeightF = 27F;
        this.BottomMargin.Name = "BottomMargin";
        this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
        this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
        // 
        // PageHeader
        // 
        this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel4,
            this.lblNgayIn,
            this.lblDonViBanDien,
            this.lblKyTramBA,
            this.xrTable3,
            this.lblTitle,
            this.xrLabel3});
        this.PageHeader.HeightF = 218.4148F;
        this.PageHeader.Name = "PageHeader";
        // 
        // xrLabel4
        // 
        this.xrLabel4.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
        this.xrLabel4.LocationFloat = new DevExpress.Utils.PointFloat(218.569F, 68.99999F);
        this.xrLabel4.Multiline = true;
        this.xrLabel4.Name = "xrLabel4";
        this.xrLabel4.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel4.SizeF = new System.Drawing.SizeF(661.822F, 23F);
        this.xrLabel4.StylePriority.UseFont = false;
        this.xrLabel4.StylePriority.UseTextAlignment = false;
        this.xrLabel4.Text = "ĐỐI TƯỢNG LÀ CÁC HỘ SỬ DỤNG BÌNH THƯỜNG\r\n";
        this.xrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
        // 
        // lblNgayIn
        // 
        this.lblNgayIn.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold);
        this.lblNgayIn.LocationFloat = new DevExpress.Utils.PointFloat(37.23927F, 98.19072F);
        this.lblNgayIn.Name = "lblNgayIn";
        this.lblNgayIn.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.lblNgayIn.SizeF = new System.Drawing.SizeF(181.3298F, 23F);
        this.lblNgayIn.StylePriority.UseFont = false;
        this.lblNgayIn.StylePriority.UseTextAlignment = false;
        this.lblNgayIn.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
        // 
        // lblDonViBanDien
        // 
        this.lblDonViBanDien.Font = new System.Drawing.Font("Times New Roman", 13F, System.Drawing.FontStyle.Bold);
        this.lblDonViBanDien.LocationFloat = new DevExpress.Utils.PointFloat(6.357829E-05F, 23F);
        this.lblDonViBanDien.Multiline = true;
        this.lblDonViBanDien.Name = "lblDonViBanDien";
        this.lblDonViBanDien.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.lblDonViBanDien.SizeF = new System.Drawing.SizeF(479.8293F, 23F);
        this.lblDonViBanDien.StylePriority.UseFont = false;
        this.lblDonViBanDien.StylePriority.UseTextAlignment = false;
        this.lblDonViBanDien.Text = "\r\n";
        this.lblDonViBanDien.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
        // 
        // lblKyTramBA
        // 
        this.lblKyTramBA.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold);
        this.lblKyTramBA.LocationFloat = new DevExpress.Utils.PointFloat(930.3913F, 98.19072F);
        this.lblKyTramBA.Name = "lblKyTramBA";
        this.lblKyTramBA.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.lblKyTramBA.SizeF = new System.Drawing.SizeF(166.2567F, 23F);
        this.lblKyTramBA.StylePriority.UseFont = false;
        this.lblKyTramBA.StylePriority.UseTextAlignment = false;
        this.lblKyTramBA.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
        // 
        // xrTable3
        // 
        this.xrTable3.AnchorVertical = DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom;
        this.xrTable3.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)));
        this.xrTable3.LocationFloat = new DevExpress.Utils.PointFloat(0F, 138.4148F);
        this.xrTable3.Name = "xrTable3";
        this.xrTable3.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow3,
            this.xrTableRow2});
        this.xrTable3.SizeF = new System.Drawing.SizeF(1153F, 80F);
        this.xrTable3.StylePriority.UseBorders = false;
        this.xrTable3.StylePriority.UseTextAlignment = false;
        this.xrTable3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrTableRow3
        // 
        this.xrTableRow3.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell1,
            this.xr3_1,
            this.xrTableCell2,
            this.xrTableCell4,
            this.xr3_2,
            this.xr3_3,
            this.xrTableCell3,
            this.xrTableCell9,
            this.xrTableCell18,
            this.xrTableCell10,
            this.xrTableCell17,
            this.xrTableCell21,
            this.xrTableCell19,
            this.xrTableCell28,
            this.xrTableCell27});
        this.xrTableRow3.Name = "xrTableRow3";
        this.xrTableRow3.Weight = 0.66666666666666674D;
        // 
        // xrTableCell1
        // 

        this.xrTableCell1.Weight = 1;
        this.xr3_1.Weight = 2;
        this.xrTableCell2.Weight = 4;
        this.xrTableCell4.Weight = 4;


        this.xr3_2.Weight = 2;
        this.xr3_3.Weight = 2;
        this.xrTableCell3.Weight = 3;
        this.xrTableCell9.Weight =1;
        this.xrTableCell18.Weight = 2;
        this.xrTableCell10.Weight = 2;

        this.xrTableCell17.Weight = 2;
        this.xrTableCell21.Weight = 12;
        this.xrTableCell19.Weight = 2;
        this.xrTableCell28.Weight = 2;
        this.xrTableCell27.Weight = 2;

        this.xrTableCell1.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)));
        this.xrTableCell1.CanGrow = false;
        this.xrTableCell1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTableCell1.Multiline = true;
        this.xrTableCell1.Name = "xrTableCell1";
        this.xrTableCell1.StylePriority.UseBorders = false;
        this.xrTableCell1.StylePriority.UseFont = false;
        this.xrTableCell1.StylePriority.UseTextAlignment = false;
        this.xrTableCell1.Text = "TT\r\n";
        this.xrTableCell1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
     
        // 
        // xrTableCell2
        // 
        this.xrTableCell2.CanGrow = false;
        this.xrTableCell2.Font = new System.Drawing.Font("Times New Roman", 13F, System.Drawing.FontStyle.Bold);
        this.xrTableCell2.Name = "xrTableCell2";
        this.xrTableCell2.StylePriority.UseFont = false;
        this.xrTableCell2.StylePriority.UseTextAlignment = false;
        this.xrTableCell2.Text = "Họ và tên";
        this.xrTableCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
    
        // 
        // xrTableCell4
        // 
        this.xrTableCell4.CanGrow = false;
        this.xrTableCell4.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTableCell4.Name = "xrTableCell4";
        this.xrTableCell4.StylePriority.UseFont = false;
        this.xrTableCell4.StylePriority.UseTextAlignment = false;
        this.xrTableCell4.Text = "Địa chỉ";
        this.xrTableCell4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
     
        // 
        this.xr3_1.CanGrow = false;
        this.xr3_1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xr3_1.Name = "xr3_1";
        this.xr3_1.StylePriority.UseFont = false;
        this.xr3_1.StylePriority.UseTextAlignment = false;
        this.xr3_1.Text = "Mã KH";
        this.xr3_1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;

        this.xr3_2.CanGrow = false;
        this.xr3_2.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xr3_2.Name = "xr3_2";
        this.xr3_2.StylePriority.UseFont = false;
        this.xr3_2.StylePriority.UseTextAlignment = false;
        this.xr3_2.Text = "Cột điện số";
        this.xr3_2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;

        this.xr3_3.CanGrow = false;
        this.xr3_3.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xr3_3.Name = "xr3_3";
        this.xr3_3.StylePriority.UseFont = false;
        this.xr3_3.StylePriority.UseTextAlignment = false;
        this.xr3_3.Text = "Số công tơ";
        this.xr3_3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // 
        this.xrTableCell3.CanGrow = false;
        this.xrTableCell3.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTableCell3.Name = "xrTableCell3";
        this.xrTableCell3.StylePriority.UseFont = false;
        this.xrTableCell3.StylePriority.UseTextAlignment = false;
        this.xrTableCell3.Text = "Trạm";
        this.xrTableCell3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
     
        // 
        // xrTableCell9
        // 
        this.xrTableCell9.CanGrow = false;
        this.xrTableCell9.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTableCell9.Multiline = true;
        this.xrTableCell9.Name = "xrTableCell9";
        this.xrTableCell9.StylePriority.UseFont = false;
        this.xrTableCell9.Text = "Số \r\nhộ";
     
        // 
        // xrTableCell18
        // 
        this.xrTableCell18.CanGrow = false;
        this.xrTableCell18.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTableCell18.Multiline = true;
        this.xrTableCell18.Name = "xrTableCell18";
        this.xrTableCell18.StylePriority.UseFont = false;
        this.xrTableCell18.StylePriority.UseTextAlignment = false;
        this.xrTableCell18.Text = "Đầu kì\r\nKwh";
        this.xrTableCell18.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
    
        // 
        // xrTableCell10
        // 
        this.xrTableCell10.CanGrow = false;
        this.xrTableCell10.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTableCell10.Multiline = true;
        this.xrTableCell10.Name = "xrTableCell10";
        this.xrTableCell10.StylePriority.UseFont = false;
        this.xrTableCell10.StylePriority.UseTextAlignment = false;
        this.xrTableCell10.Text = "Cuối kì\r\nKwh\r\n";
        this.xrTableCell10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;

        // 
        // xrTableCell17
        // 
        this.xrTableCell17.CanGrow = false;
        this.xrTableCell17.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTableCell17.Multiline = true;
        this.xrTableCell17.Name = "xrTableCell17";
        this.xrTableCell17.StylePriority.UseFont = false;
        this.xrTableCell17.StylePriority.UseTextAlignment = false;
        this.xrTableCell17.Text = "S/dụng\r\nKwh\r\n";
        this.xrTableCell17.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;

        // 
        // xrTableCell21
        // 
        this.xrTableCell21.CanGrow = false;
        this.xrTableCell21.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTableCell21.Multiline = true;
        this.xrTableCell21.Name = "xrTableCell21";
        this.xrTableCell21.StylePriority.UseFont = false;
        this.xrTableCell21.StylePriority.UseTextAlignment = false;
        this.xrTableCell21.Text = "Thành tiền từng mức giá bậc thang\r\n";

        // 
        // xrTableCell19
        // 
        this.xrTableCell19.CanGrow = false;
        this.xrTableCell19.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTableCell19.Multiline = true;
        this.xrTableCell19.Name = "xrTableCell19";
        this.xrTableCell19.StylePriority.UseFont = false;
        this.xrTableCell19.StylePriority.UseTextAlignment = false;
        this.xrTableCell19.Text = "Cộng\r\n";
        this.xrTableCell19.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
 
        // 
        // xrTableCell28
        // 
        this.xrTableCell28.CanGrow = false;
        this.xrTableCell28.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTableCell28.Multiline = true;
        this.xrTableCell28.Name = "xrTableCell28";
        this.xrTableCell28.StylePriority.UseFont = false;
        this.xrTableCell28.StylePriority.UseTextAlignment = false;
        this.xrTableCell28.Text = "VAT 10%\r\n";
        this.xrTableCell28.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;

        // 
        // xrTableCell27
        // 
        this.xrTableCell27.CanGrow = false;
        this.xrTableCell27.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTableCell27.Multiline = true;
        this.xrTableCell27.Name = "xrTableCell27";
        this.xrTableCell27.StylePriority.UseFont = false;
        this.xrTableCell27.StylePriority.UseTextAlignment = false;
        this.xrTableCell27.Text = "Thành tiền\r\n";
        this.xrTableCell27.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;

        // 
        // xrTableRow2
        // 
        this.xrTableRow2.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell5,
            this.xr2_1,
            this.xrTableCell6,
            this.xrTableCell8,
            this.xr2_2,
            this.xr2_3,
            this.xrTableCell7,
            this.xrTableCell29,
            this.xrTableCell16,
            this.xrTableCell20,
            this.xrTableCell22,
            this.xrTableCell24,
            this.xrTableCell12,
            this.xrTableCell25,
            this.xrTableCell13,
            this.xrTableCell26,
            this.xrTableCell14,
            this.xrTableCell23,
            this.e,
            this.xrTableCell33});
        this.xrTableRow2.Name = "xrTableRow2";
        this.xrTableRow2.Weight = 0.66666666666666674D;

        this.xrTableCell5.Weight = 1;
        this.xr2_1.Weight = 2;
        this.xrTableCell6.Weight = 4;
        this.xrTableCell8.Weight = 4;
        this.xr2_2.Weight = 2;
        this.xr2_3.Weight = 2;
        this.xrTableCell7.Weight = 3;
        this.xrTableCell29.Weight = 1;
        this.xrTableCell16.Weight = 2;
        this.xrTableCell20.Weight = 2;
        this.xrTableCell22.Weight = 2;
        this.xrTableCell24.Weight = 2;
        this.xrTableCell12.Weight = 2;
        this.xrTableCell25.Weight = 2;
        this.xrTableCell13.Weight = 2;
        this.xrTableCell26.Weight = 2;
        this.xrTableCell14.Weight = 2;
        this.xrTableCell23.Weight = 2;
        this.e.Weight = 2;
        this.xrTableCell33.Weight = 2;

        // 
        // xrTableCell5
        // 
        this.xr2_1.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xr2_1.CanGrow = false;
        this.xr2_1.Multiline = true;
        this.xr2_1.Name = "xr2_1";
        this.xr2_1.StylePriority.UseBorders = false;

        this.xr2_2.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
 | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xr2_2.CanGrow = false;
        this.xr2_2.Multiline = true;
        this.xr2_2.Name = "xr2_2";
        this.xr2_2.StylePriority.UseBorders = false;

        this.xr2_3.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
 | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xr2_3.CanGrow = false;
        this.xr2_3.Multiline = true;
        this.xr2_3.Name = "xr2_3s";
        this.xr2_3.StylePriority.UseBorders = false;

        this.xrTableCell5.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
 | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell5.CanGrow = false;
        this.xrTableCell5.Multiline = true;
        this.xrTableCell5.Name = "xrTableCell5";
        this.xrTableCell5.StylePriority.UseBorders = false;

        // 
        // xrTableCell6
        // 
        this.xrTableCell6.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell6.CanGrow = false;
        this.xrTableCell6.Name = "xrTableCell6";
        this.xrTableCell6.StylePriority.UseBorders = false;
      
        // 
        // xrTableCell8
        // 
        this.xrTableCell8.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell8.CanGrow = false;
        this.xrTableCell8.Name = "xrTableCell8";
        this.xrTableCell8.StylePriority.UseBorders = false;
   
        // 
        // xrTableCell7
        // 
        this.xrTableCell7.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell7.CanGrow = false;
        this.xrTableCell7.Name = "xrTableCell7";
        this.xrTableCell7.StylePriority.UseBorders = false;

        // 
        // xrTableCell29
        // 
        this.xrTableCell29.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell29.CanGrow = false;
        this.xrTableCell29.Name = "xrTableCell29";
        this.xrTableCell29.StylePriority.UseBorders = false;
     
        // 
        // xrTableCell16
        // 
        this.xrTableCell16.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell16.CanGrow = false;
        this.xrTableCell16.Multiline = true;
        this.xrTableCell16.Name = "xrTableCell16";
        this.xrTableCell16.StylePriority.UseBorders = false;
        this.xrTableCell16.StylePriority.UseTextAlignment = false;
        this.xrTableCell16.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
     
        // 
        // xrTableCell20
        // 
        this.xrTableCell20.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell20.CanGrow = false;
        this.xrTableCell20.Name = "xrTableCell20";
        this.xrTableCell20.StylePriority.UseBorders = false;
        this.xrTableCell20.StylePriority.UseTextAlignment = false;
        this.xrTableCell20.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
    
        // xrTableCell22
        // 
        this.xrTableCell22.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell22.CanGrow = false;
        this.xrTableCell22.Multiline = true;
        this.xrTableCell22.Name = "xrTableCell22";
        this.xrTableCell22.StylePriority.UseBorders = false;
        this.xrTableCell22.StylePriority.UseTextAlignment = false;
        this.xrTableCell22.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
  
        // 
        // xrTableCell24
        // 
        this.xrTableCell24.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell24.CanGrow = false;
        this.xrTableCell24.Multiline = true;
        this.xrTableCell24.Name = "xrTableCell24";
        this.xrTableCell24.StylePriority.UseBorders = false;
        this.xrTableCell24.StylePriority.UseTextAlignment = false;
        this.xrTableCell24.Text = "Bậc 2\r\n";
        this.xrTableCell24.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
     
        // 
        // xrTableCell12
        // 
        this.xrTableCell12.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell12.CanGrow = false;
        this.xrTableCell12.Multiline = true;
        this.xrTableCell12.Name = "xrTableCell12";
        this.xrTableCell12.StylePriority.UseBorders = false;
        this.xrTableCell12.StylePriority.UseTextAlignment = false;
        this.xrTableCell12.Text = "Bậc 2\r\n";
        this.xrTableCell12.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
      
        // 
        // xrTableCell25
        // 
        this.xrTableCell25.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell25.CanGrow = false;
        this.xrTableCell25.Name = "xrTableCell25";
        this.xrTableCell25.StylePriority.UseBorders = false;
        this.xrTableCell25.StylePriority.UseTextAlignment = false;
        this.xrTableCell25.Text = "Bậc 4";
        this.xrTableCell25.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
     
        // 
        // xrTableCell13
        // 
        this.xrTableCell13.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell13.CanGrow = false;
        this.xrTableCell13.Name = "xrTableCell13";
        this.xrTableCell13.StylePriority.UseBorders = false;
        this.xrTableCell13.StylePriority.UseTextAlignment = false;
        this.xrTableCell13.Text = "Bậc 5";
        this.xrTableCell13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
      
        // 
        // xrTableCell26
        // 
        this.xrTableCell26.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell26.CanGrow = false;
        this.xrTableCell26.Name = "xrTableCell26";
        this.xrTableCell26.StylePriority.UseBorders = false;
        this.xrTableCell26.StylePriority.UseTextAlignment = false;
        this.xrTableCell26.Text = "Bậc 6";
        this.xrTableCell26.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
       
        // 
        // xrTableCell14
        // 
        this.xrTableCell14.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell14.CanGrow = false;
        this.xrTableCell14.Multiline = true;
        this.xrTableCell14.Name = "xrTableCell14";
        this.xrTableCell14.StylePriority.UseBorders = false;
        this.xrTableCell14.StylePriority.UseTextAlignment = false;
        this.xrTableCell14.Text = "Bậc 7\r\n";
        this.xrTableCell14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
       
        // 
        // xrTableCell23
        // 
        this.xrTableCell23.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell23.CanGrow = false;
        this.xrTableCell23.Name = "xrTableCell23";
        this.xrTableCell23.StylePriority.UseBorders = false;
        
        // 
        // e
        // 
        this.e.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.e.CanGrow = false;
        this.e.Name = "e";
        this.e.StylePriority.UseBorders = false;
      
        // 
        // xrTableCell33
        // 
        this.xrTableCell33.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell33.CanGrow = false;
        this.xrTableCell33.Name = "xrTableCell33";
        this.xrTableCell33.StylePriority.UseBorders = false;

        // 
        // lblTitle
        // 
        this.lblTitle.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold);
        this.lblTitle.LocationFloat = new DevExpress.Utils.PointFloat(218.5689F, 46F);
        this.lblTitle.Multiline = true;
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.lblTitle.SizeF = new System.Drawing.SizeF(661.8222F, 23F);
        this.lblTitle.StylePriority.UseFont = false;
        this.lblTitle.StylePriority.UseTextAlignment = false;
        this.lblTitle.Text = "BẢNG KÊ TIỀN ĐIỆN SINH HOẠT\r\n";
        this.lblTitle.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
        // 
        // xrLabel3
        // 
        this.xrLabel3.Font = new System.Drawing.Font("Times New Roman", 13F, System.Drawing.FontStyle.Bold);
        this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(6.357829E-05F, 0F);
        this.xrLabel3.Name = "xrLabel3";
        this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel3.SizeF = new System.Drawing.SizeF(479.8294F, 23F);
        this.xrLabel3.StylePriority.UseFont = false;
        this.xrLabel3.StylePriority.UseTextAlignment = false;
        this.xrLabel3.Text = "ĐƠN VỊ QUẢN LÝ BÁN ĐIỆN";
        this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
        // 
        // TopMargin
        // 
        this.TopMargin.HeightF = 27F;
        this.TopMargin.Name = "TopMargin";
        this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
        this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
        // 
        // ReportFooter
        // 
        this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel1,
            this.xrLabel2});
        this.ReportFooter.Name = "ReportFooter";
        // 
        // xrLabel1
        // 
        this.xrLabel1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
        this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(730.3912F, 14.83339F);
        this.xrLabel1.Name = "xrLabel1";
        this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel1.SizeF = new System.Drawing.SizeF(422.6088F, 23F);
        this.xrLabel1.StylePriority.UseFont = false;
        this.xrLabel1.StylePriority.UseTextAlignment = false;
        this.xrLabel1.Text = "CTHĐQT - GIÁM ĐỐC";
        this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
        // 
        // xrLabel2
        // 
        this.xrLabel2.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
        this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(6.357829E-05F, 14.83339F);
        this.xrLabel2.Name = "xrLabel2";
        this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel2.SizeF = new System.Drawing.SizeF(363.168F, 23F);
        this.xrLabel2.StylePriority.UseFont = false;
        this.xrLabel2.StylePriority.UseTextAlignment = false;
        this.xrLabel2.Text = "Người lập biểu";
        this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
        // 
        // KeTienDienThanhDinhReport
        // 
        this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.PageHeader,
            this.ReportFooter});
        this.Landscape = true;
        this.Margins = new System.Drawing.Printing.Margins(15, 1, 27, 27);
        this.PageHeight = 827;
        this.PageWidth = 1169;
        this.PaperKind = System.Drawing.Printing.PaperKind.A4;
        this.Version = "12.1";
        ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

    }

    #endregion

    public void AddBindings(string kyTramBA, string thangNam, string ngayIn, string tenDonViBanDien)
    {
        lblKyTramBA.Text = kyTramBA.Trim();
        lblTitle.Text = "BẢNG KÊ TIỀN ĐIỆN SINH HOẠT " + thangNam.Trim();
        lblNgayIn.Text = ngayIn.Trim();
        lblDonViBanDien.Text = tenDonViBanDien.Trim();
        lblStt.DataBindings.Add("Text", DataSource, "stt");
        lblMaKh.DataBindings.Add("Text", DataSource, "ma_kh");
        lblTenKh.DataBindings.Add("Text", DataSource, "ten_kh");
        lblDiaChi.DataBindings.Add("Text", DataSource, "dia_chi");
        lblSlDongHo.DataBindings.Add("Text", DataSource, "sl_dong_ho");
        lblCotDienSo.DataBindings.Add("Text", DataSource, "cot_dien_so");
        lblTenTramBA.DataBindings.Add("Text", DataSource, "ten_tram_bien_ap");
        lblSoHo.DataBindings.Add("Text", DataSource, "so_ho", "{0:#,# ;(#,#);0}");
        lblChiSoCu.DataBindings.Add("Text", DataSource, "chi_so_cu", "{0:#,# ;(#,#);0}");
        lblChiSoMoi.DataBindings.Add("Text", DataSource, "chi_so_moi", "{0:#,# ;(#,#);0}");
        lblDienNangTT.DataBindings.Add("Text", DataSource, "dien_nang_tt", "{0:#,# ;(#,#);0}");
        lblSh1.DataBindings.Add("Text", DataSource, "sh1", "{0:#,# ;(#,#);0}");
        lblSh2.DataBindings.Add("Text", DataSource, "sh2", "{0:#,# ;(#,#);0}");
        lblSh3.DataBindings.Add("Text", DataSource, "sh3", "{0:#,# ;(#,#);0}");
        lblSh4.DataBindings.Add("Text", DataSource, "sh4", "{0:#,# ;(#,#);0}");
        lblSh5.DataBindings.Add("Text", DataSource, "sh5", "{0:#,# ;(#,#);0}");
        lblSh6.DataBindings.Add("Text", DataSource, "sh6", "{0:#,# ;(#,#);0}");
        lblCong.DataBindings.Add("Text", DataSource, "tong_tien_truoc_thue", "{0:#,# ;(#,#);0}");
        lblVAT.DataBindings.Add("Text", DataSource, "thue_gtgt", "{0:#,# ;(#,#);0}");
        lblTongCong.DataBindings.Add("Text", DataSource, "tong_tien_sau_thue", "{0:#,# ;(#,#);0}");
    }
}
