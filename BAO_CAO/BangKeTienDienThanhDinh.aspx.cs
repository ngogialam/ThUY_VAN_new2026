using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class BangKeTienDienThanhDinh : System.Web.UI.Page
{
    clsBaocao myCus = new clsBaocao();
    clsConnect myCon = new clsConnect();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Session.Remove("KeTienDienTable");
            Session.Remove("KeTienDienTenTramBA");
            Session.Remove("KeTienDienKyTramBA");
            Session.Remove("KeTienDienNgayThang");
            Session.Remove("KeTienDienNgayIn");

            DataTable nam = myCus.get_nam();
            ddlNam.DataSource = nam;
            ddlNam.DataBind();
        }

    }

    protected void XemBC(object sender, EventArgs e)
    {
        txtErr.Text = "";
        string thang = ddlThang.SelectedValue.ToString();

        string nam = ddlNam.SelectedValue.ToString();

        if (thang != "" && nam != "")
        {
            string ky_hd = thang + "/" + nam;
            bindGrid(ky_hd);
            //     bindGrid(tungay1, denngay1, id_dia_ban);

        }
        else
        {
            txtErr.Text = "Bạn phải nhập tháng, năm để tính được kì hóa đơn ";
        }
    }

    void DisplayCurrentPage()
    {
        // Calculate the current page number.
        int currentPage = GridView1.PageIndex + 1;
    }
    protected void GridView1_PageIndexChanged(object sender, EventArgs e)
    {
        DisplayCurrentPage();
    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        // bindGrid(int.Parse(drpDonVi.SelectedValue.ToString()));
    }
    void bindGrid(string ky_hd)
    {
        DataTable tbx = new DataTable();
        DataTable tbxView = new DataTable();
        clsBaocao cslBC = new clsBaocao();
        //string id_doanh_nghiep = Session["IDDoanhNghiep"].ToString();
        string id_doanh_nghiep = myCon.get_iddoanhnghiep(Context.User.Identity.Name.ToString());
        if(ddlLoai.SelectedValue == "00") 
            tbx = cslBC.SELECT_BANG_KE_TIEN_DIEN_THANH_DINH(ky_hd, id_doanh_nghiep, "00"); //Hộ thường
        else
            tbx = cslBC.SELECT_BANG_KE_TIEN_DIEN_THANH_DINH(ky_hd, id_doanh_nghiep, ddlLoai.SelectedValue); //MDK
        DataRow dr;
        tbxView.Columns.Add("stt", typeof(String));
        tbxView.Columns.Add("ma_kh", typeof(String));
        tbxView.Columns.Add("ten_kh", typeof(String));
        tbxView.Columns.Add("dia_chi", typeof(String));
        tbxView.Columns.Add("ten_tram_bien_ap", typeof(String));
        tbxView.Columns.Add("cot_dien_so", typeof(String));
        tbxView.Columns.Add("sl_dong_ho", typeof(String));
        tbxView.Columns.Add("so_ho", typeof(Double));
        tbxView.Columns.Add("chi_so_cu", typeof(Double));
        tbxView.Columns.Add("chi_so_moi", typeof(Double));
        tbxView.Columns.Add("dien_nang_tt", typeof(Double));
        tbxView.Columns.Add("sh1", typeof(Double));
        tbxView.Columns.Add("sh2", typeof(Double));
        tbxView.Columns.Add("sh3", typeof(Double));
        tbxView.Columns.Add("sh4", typeof(Double));
        tbxView.Columns.Add("sh5", typeof(Double));
        tbxView.Columns.Add("sh6", typeof(Double));
        tbxView.Columns.Add("tong_tien_truoc_thue", typeof(Double));
        tbxView.Columns.Add("thue_gtgt", typeof(Double));
        tbxView.Columns.Add("tong_tien_sau_thue", typeof(Double));
        tbxView.Columns.Add("ten_viet_tat", typeof(String));
        dr = tbxView.NewRow();

        double sh1 = 0;
        double sh2 = 0;
        double sh3 = 0;
        double sh4 = 0;
        double sh5 = 0;
        double sh6 = 0;
        double NT = 0;
        double BV = 0;
        double KD = 0;
        double CSCC = 0;
        double BN = 0;
        double HCSN = 0;
        double TH = 0;
        double SX = 0;
        double HH = 0;

        double san_luong_tt = 0;
        double tong_tien = 0;
        double so_ho = 0;
        string ma_kh = "";
        for (int i = 0; i < tbx.Rows.Count; i++)
        {
            ma_kh = tbx.Rows[i]["ma_kh"].ToString().Trim();
            if (ma_kh != "")
            {
                DataRow newRowTong = tbxView.NewRow();
                newRowTong[0] = i + 1;
                newRowTong[1] = tbx.Rows[i]["ma_kh"].ToString();
                newRowTong[2] = tbx.Rows[i]["ten_kh"].ToString();
                newRowTong[3] = tbx.Rows[i]["dia_chi"].ToString();
                newRowTong[4] = tbx.Rows[i]["ten_tram_bien_ap"].ToString();
                newRowTong[5] = tbx.Rows[i]["cot_dien_so"].ToString();
                newRowTong[6] = tbx.Rows[i]["sl_dong_ho"].ToString();
                //newRowTong[4] = tbx.Rows[i]["so_ho"].ToString();
                newRowTong[8] = tbx.Rows[i]["chi_so_cu"].ToString();
                newRowTong[9] = tbx.Rows[i]["chi_so_moi"].ToString();
                newRowTong[10] = tbx.Rows[i]["dien_nang_tt"].ToString();
                newRowTong[17] = tbx.Rows[i]["tong_tien_truoc_thue"].ToString();
                newRowTong[18] = tbx.Rows[i]["thue_gtgt"].ToString();
                newRowTong[19] = tbx.Rows[i]["tong_tien_sau_thue"].ToString();
                newRowTong[20] = tbx.Rows[i]["ten_viet_tat"].ToString();
                if (tbx.Rows[i]["dien_nang_tt"].ToString() == "0")
                {
                    // check xem hộ đó có dùng nhiều công tơ không, nếu dùng nhiều vẫn chỉ tính là 1 hộ
                    string so_cong_to = cslBC.CheckCongTo(tbx.Rows[i]["ma_kh"].ToString());
                    if (so_cong_to == "1")
                        newRowTong[7] = "1";
                    else
                        newRowTong[7] = "0";
                }
                else
                    newRowTong[5] = tbx.Rows[i]["so_ho"].ToString();

                if (ddlLoai.SelectedValue == "00")
                {
                    //=================tinh san luong dien sinh hoat theo tung muc===============
                    string[] muc = new string[] { };
                    muc = cslBC.TINH_BAC_DIEN_SH(double.Parse(tbx.Rows[i]["dien_nang_tt"].ToString()), int.Parse(tbx.Rows[i]["so_ho"].ToString()));
                    newRowTong[11] = muc[0];
                    sh1 = sh1 + double.Parse(muc[0]);
                    newRowTong[12] = muc[1];
                    sh2 = sh2 + double.Parse(muc[1]);
                    newRowTong[13] = muc[2];
                    sh3 = sh3 + double.Parse(muc[2]);
                    newRowTong[14] = muc[3];
                    sh4 = sh4 + double.Parse(muc[3]);
                    newRowTong[15] = muc[4];
                    sh5 = sh5 + double.Parse(muc[4]);
                    newRowTong[16] = muc[5];
                    sh6 = sh6 + double.Parse(muc[5]);
                }
                else //========================tinh san luong dien su dung muc dich khac=====================
                {
                    if (tbx.Rows[i]["ten_viet_tat"].ToString() == "NT")
                    {
                        NT = NT + double.Parse(tbx.Rows[i]["dien_nang_tt"].ToString());
                    }
                    else if (tbx.Rows[i]["ten_viet_tat"].ToString() == "BV")
                    {
                        BV = BV + double.Parse(tbx.Rows[i]["dien_nang_tt"].ToString());
                    }
                    else if (tbx.Rows[i]["ten_viet_tat"].ToString() == "KD")
                    {
                        KD = KD + double.Parse(tbx.Rows[i]["dien_nang_tt"].ToString());
                    }
                    else if (tbx.Rows[i]["ten_viet_tat"].ToString() == "CSCC")
                    {
                        CSCC = CSCC + double.Parse(tbx.Rows[i]["dien_nang_tt"].ToString());
                    }
                    else if (tbx.Rows[i]["ten_viet_tat"].ToString() == "TH")
                    {
                        TH = TH + double.Parse(tbx.Rows[i]["dien_nang_tt"].ToString());
                    }
                    else if (tbx.Rows[i]["ten_viet_tat"].ToString() == "HCSN")
                    {
                        HCSN = HCSN + double.Parse(tbx.Rows[i]["dien_nang_tt"].ToString());
                    }
                    else if (tbx.Rows[i]["ten_viet_tat"].ToString() == "BN")
                    {
                        BN = BN + double.Parse(tbx.Rows[i]["dien_nang_tt"].ToString());
                    }
                    else if (tbx.Rows[i]["ten_viet_tat"].ToString() == "SX")
                    {
                        SX = SX + double.Parse(tbx.Rows[i]["dien_nang_tt"].ToString());
                    }
                    else if (tbx.Rows[i]["ten_viet_tat"].ToString() == "HH")
                    {
                        Double sumDN = 0;
                        Double dn = 0;
                        HH = double.Parse(tbx.Rows[i]["dien_nang_tt"].ToString());
                        string id_bang_gia = tbx.Rows[i]["id_bang_gia_dien"].ToString();
                        clsNhapChiSo myNCS = new clsNhapChiSo();
                        DataTable BangGiaHH = myNCS.lay_bang_gia_chi_tiet(id_bang_gia);
                        int j;
                        for (j = 0; j < BangGiaHH.Rows.Count; j++)
                        {
                            DataTable dtbtemp = myNCS.lay_bang_gia(BangGiaHH.Rows[j]["id_bang_gia_ty_le"].ToString().Trim());
                            int tyle = Convert.ToInt32(BangGiaHH.Rows[j]["ty_le"].ToString().Trim());
                            if (j != BangGiaHH.Rows.Count - 1)
                            {
                                if (dtbtemp.Rows[0]["loai_bg"].ToString().Trim() == "MDK")
                                {
                                    dn = HH * tyle / 100;
                                    dn = Math.Round(dn, 0, MidpointRounding.AwayFromZero);
                                    sumDN = sumDN + dn;
                                    if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "NT")
                                    {
                                        NT = NT + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "BV")
                                    {
                                        BV = BV + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "KD")
                                    {
                                        KD = KD + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "CSCC")
                                    {
                                        CSCC = CSCC + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "TH")
                                    {
                                        TH = TH + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "HCSN")
                                    {
                                        HCSN = HCSN + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "BN")
                                    {
                                        BN = BN + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "SX")
                                    {
                                        SX = SX + dn;
                                    }

                                }
                                if (dtbtemp.Rows[0]["loai_bg"].ToString().Trim() == "BT")
                                {
                                    dn = HH * tyle / 100;
                                    dn = Math.Round(dn, 0, MidpointRounding.AwayFromZero);
                                    sumDN = sumDN + dn;
                                    string[] muc = new string[] { };
                                    muc = cslBC.TINH_BAC_DIEN_SH(dn, int.Parse(tbx.Rows[i]["so_ho"].ToString()));
                                    newRowTong[10] = muc[0];
                                    sh1 = sh1 + double.Parse(muc[0]);
                                    newRowTong[11] = muc[1];
                                    sh2 = sh2 + double.Parse(muc[1]);
                                    newRowTong[12] = muc[2];
                                    sh3 = sh3 + double.Parse(muc[2]);
                                    newRowTong[13] = muc[3];
                                    sh4 = sh4 + double.Parse(muc[3]);
                                    newRowTong[14] = muc[4];
                                    sh5 = sh5 + double.Parse(muc[4]);
                                    newRowTong[15] = muc[5];
                                    sh6 = sh6 + double.Parse(muc[5]);
                                }
                            }
                            else
                            {
                                dn = HH - sumDN;
                                if (dtbtemp.Rows[0]["loai_bg"].ToString().Trim() == "MDK")
                                {

                                    if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "NT")
                                    {
                                        NT = NT + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "BV")
                                    {
                                        BV = BV + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "KD")
                                    {
                                        KD = KD + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "CSCC")
                                    {
                                        CSCC = CSCC + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "TH")
                                    {
                                        TH = TH + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "HCSN")
                                    {
                                        HCSN = HCSN + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "BN")
                                    {
                                        BN = BN + dn;
                                    }
                                    else if (dtbtemp.Rows[0]["ten_viet_tat"].ToString() == "SX")
                                    {
                                        SX = SX + dn;
                                    }

                                }
                                if (dtbtemp.Rows[0]["loai_bg"].ToString().Trim() == "BT")
                                {
                                    string[] muc = new string[] { };
                                    muc = cslBC.TINH_BAC_DIEN_SH(dn, int.Parse(tbx.Rows[i]["so_ho"].ToString()));
                                    newRowTong[10] = muc[0];
                                    sh1 = sh1 + double.Parse(muc[0]);
                                    newRowTong[11] = muc[1];
                                    sh2 = sh2 + double.Parse(muc[1]);
                                    newRowTong[12] = muc[2];
                                    sh3 = sh3 + double.Parse(muc[2]);
                                    newRowTong[13] = muc[3];
                                    sh4 = sh4 + double.Parse(muc[3]);
                                    newRowTong[14] = muc[4];
                                    sh5 = sh5 + double.Parse(muc[4]);
                                    newRowTong[15] = muc[5];
                                    sh6 = sh6 + double.Parse(muc[5]);
                                }
                            }

                        }
                    }
                    else
                    {}
                }

                tong_tien += double.Parse(tbx.Rows[i]["tong_tien_sau_thue"].ToString());
                so_ho += double.Parse(newRowTong[5].ToString());
                san_luong_tt += double.Parse(tbx.Rows[i]["dien_nang_tt"].ToString());
                tbxView.Rows.InsertAt(newRowTong, i);
            }
        }

        DataRow newRow4 = tbxView.NewRow();
        newRow4[1] = "Tổng";
        newRow4[5] = so_ho;
        newRow4[9] = san_luong_tt;

        newRow4[11] = sh1;
        newRow4[12] = sh2;
        newRow4[13] = sh3;
        newRow4[14] = sh4;
        newRow4[15] = sh5;
        newRow4[16] = sh6;
        newRow4[19] = tong_tien;

        tbxView.Rows.InsertAt(newRow4, 0);

        GridView1.DataSource = tbxView;
        GridView1.DataBind();
        ViewState["DataTable"] = tbxView;
        Session["KeTienDienLoai"] = ddlLoai.SelectedValue;
        Session["KeTienDienTable"] = tbxView;
        Session["KeTienDienKyTramBA"] = "Kỳ " + ddlThang.SelectedItem;
        Session["KeTienDienNgayThang"] = "THÁNG " + ddlThang.SelectedItem + " NĂM " + ddlNam.SelectedItem;
        Session["KeTienDienNgayIn"] = "Ngày in:  " + DateTime.Today.ToString("dd/MM/yyyy");
    }

    protected void GridView1_DataBound(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DisplayCurrentPage();
        }
    }
    protected void GridView1_RowDataBound1(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["style"] = "cursor:pointer";
        }
    }

    protected void GridView1_SelectedIndexChanged1(object sender, EventArgs e)
    {
        foreach (GridViewRow row in GridView1.Rows)
        {
            if (row.RowIndex == GridView1.SelectedIndex)
            {
                row.ToolTip = string.Empty;
            }
            else
            {
                row.ToolTip = "Bấm để chọn dữ liệu.";
                Session["madonvi_chon"] = GridView1.SelectedRow.Cells[2].Text.ToString();
            }
        }

    }

}
