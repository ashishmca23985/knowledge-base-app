using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.IO;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Web.Services;
using System.Collections.Generic;

public partial class Campaigns : ThemeBase
{
    private DataBase m_Connection = null;
    private DataTable dtReports = null;
    ReportWS reportws = new ReportWS();
    string nRoleId = "";

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        //lblMessage.Text = "";

        //if (IsPostBack)
        //    return;

    
        //fillGeneralValue(ddlKeyword, "KEYWORD");
        //BindBriefingHeading();
        //if (Session["role_id"]!="")
        //{
        //    nRoleId = Session["role_id"].ToString();
        //}
        //if(nRoleId !="1")
        //{
        //    //btnSave.Visible = false;
        //}

      
        //BindExportCombo();
        //dtFrom.SelectedDate = DateTime.Now.Date;//.AddDays(1 - DateTime.Now.Day);
        //dtTo.SelectedDate = DateTime.Now;
        //FillBriefingDetails();
    }
    #endregion

    //protected void btnSearch_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        FillBriefingDetails();
    //    }
    //    catch (Exception ex)
    //    {

    //       LogMessage(ex.Message, 1);
    //    }


    //}

    //public void FillBriefingDetails()
    //{
    //    lblHeader.Text = "List of Updates : [0 Updates found]" + "[ From Date :" + (dtFrom.SelectedDate ?? DateTime.MinValue).ToString("dd MMM yyyy") + " - To Date : " + (dtTo.SelectedDate ?? DateTime.MinValue).ToString("dd MMM yyyy") + " ]";

    //    if (dtFrom.SelectedDate.HasValue && dtTo.SelectedDate.HasValue)
    //    {
    //        DateTime dtfrom = dtFrom.SelectedDate.Value;
    //        DateTime dtto = dtTo.SelectedDate.Value;
    //        DataSet ds_report = reportws.GetBriefingData(dtfrom, dtto, cmbHeading.SelectedItem.Text.Trim(), "Hotel", ddlKeyword.SelectedValue, "", ""); //txtSearchContent.Text.Trim()
    //        if (Convert.ToInt32(ds_report.Tables["Response"].Rows[0]["ResultCode"]) < 0)
    //        {
    //            LogMessage(ds_report.Tables["Response"].Rows[0]["ResultString"].ToString(), 1);
    //            return;
    //        }
    //        lblHeader.Text = "List of Updates : [" + ds_report.Tables[0].Rows.Count.ToString() + " Updates found]";
    //        rdgCampaigns.DataSource = ds_report.Tables[0];
    //        rdgCampaigns.DataBind();
    //    }       
    //}
    //protected void OnAjaxUpdate(object sender, ToolTipUpdateEventArgs args)
    //{
    //    this.UpdateToolTip(args.Value, args.UpdatePanel);
    //}

    //private void UpdateToolTip(string elementID, UpdatePanel panel)
    //{
    //    try
    //    {
    //        m_Connection = new DataBase();
    //        m_Connection.OpenDB("CRM");

    //        int index = Convert.ToInt32(elementID);
    //        HtmlGenericControl ctrl = new HtmlGenericControl();
    //        ctrl.TagName = "div";
    //        panel.ContentTemplateContainer.Controls.Add(ctrl);

    //        string strSQL = "Exec smsGetToolTip 'EMAIL'," + index;
    //        SqlCommand m_CommandOdbc = new SqlCommand(strSQL, m_Connection.oCon);

    //        ctrl.InnerHtml = m_CommandOdbc.ExecuteScalar().ToString();
    //    }
    //    catch (SqlException ex)
    //    {
    //        LogMessage(ex.Message, 1);
    //    }
    //    catch (Exception ex)
    //    {
    //        LogMessage(ex.Message, 1);
    //    }
    //    finally
    //    {
    //        m_Connection.CloseDB();
    //    }
    //}

    //#region Bind Export Content Type Combo Box
    //public void BindExportCombo()
    //{
    //    try
    //    {
    //        DataSet objDataSet = reportws.FetchGeneralValues("CONTENTTYPE");

    //        if (Convert.ToInt32(objDataSet.Tables["Response"].Rows[0]["ResultCode"]) != 0)
    //        {
    //            LogMessage(Convert.ToString(objDataSet.Tables["Response"].Rows[0]["ResultString"]), 1);
    //            return;
    //        }
    //        cmbExport.DataSource = objDataSet.Tables[0];
    //        cmbExport.DataValueField = "code";
    //        cmbExport.DataTextField = "name";
    //        cmbExport.DataBind();

    //        RadComboBoxItem rdItem = new RadComboBoxItem("Select Format", "");
    //        cmbExport.Items.Insert(0, rdItem);
    //    }
    //    catch (Exception ex)
    //    {
    //        LogMessage(ex.Message, 1);
    //    }
    //}
    //#endregion

    //#region Bind Heading Content
    //public void BindBriefingHeading()
    //{
    //    try
    //    {
    //        DataSet objDataSet = reportws.GetBriefingHeading();

    //        if (Convert.ToInt32(objDataSet.Tables["Response"].Rows[0]["ResultCode"]) != 0)
    //        {
    //            LogMessage(Convert.ToString(objDataSet.Tables["Response"].Rows[0]["ResultString"]), 1);
    //            return;
    //        }
    //        cmbHeading.DataSource = objDataSet.Tables[0];
    //        cmbHeading.DataValueField = "briefing_id";
    //        cmbHeading.DataTextField = "briefing_heading";
    //        cmbHeading.DataBind();

    //        RadComboBoxItem rdItem = new RadComboBoxItem("", "");
    //        cmbHeading.Items.Insert(0, rdItem);
    //    }
    //    catch (Exception ex)
    //    {
    //        LogMessage(ex.Message, 1);
    //    }
    //}
    //#endregion

    //#region Export To Excel Without Pagging
    //protected void imgExport_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string strContentType = cmbExport.SelectedValue;
    //        if (String.IsNullOrEmpty(strContentType))
    //            return;
    //        if (rdgCampaigns.Items.Count <= 0)
    //            return;
    //        switch (strContentType)
    //        {
    //            case "application/ms.doc":
    //                {
    //                    rdgCampaigns.ExportSettings.IgnorePaging = true;
    //                    rdgCampaigns.ExportSettings.OpenInNewWindow = true;
    //                    rdgCampaigns.ExportSettings.FileName = lblHeader.Text;
    //                    rdgCampaigns.MasterTableView.ExportToWord();
    //                }
    //                break;
    //            case "application/ms.xls":
    //                {
    //                    rdgCampaigns.ExportSettings.IgnorePaging = true;
    //                    rdgCampaigns.ExportSettings.OpenInNewWindow = true;
    //                    rdgCampaigns.ExportSettings.ExportOnlyData = true;
    //                    rdgCampaigns.ExportSettings.FileName = lblHeader.Text;
    //                    rdgCampaigns.MasterTableView.ExportToExcel();
    //                }
    //                break;
    //            case "application/ms.pdf":
    //                {
    //                    rdgCampaigns.ExportSettings.IgnorePaging = true;
    //                    rdgCampaigns.ExportSettings.OpenInNewWindow = true;
    //                    rdgCampaigns.ExportSettings.FileName = lblHeader.Text;
    //                    rdgCampaigns.MasterTableView.ExportToPdf();
    //                }
    //                break;
    //            case "application/ms.csv":
    //                {
    //                    rdgCampaigns.ExportSettings.IgnorePaging = true;
    //                    rdgCampaigns.ExportSettings.OpenInNewWindow = true;
    //                    rdgCampaigns.ExportSettings.FileName = lblHeader.Text;
    //                    rdgCampaigns.MasterTableView.ExportToCSV();
    //                }
    //                break;
    //            case "application/ms.txt":
    //                {
    //                    rdgCampaigns.ExportSettings.IgnorePaging = true;
    //                    rdgCampaigns.ExportSettings.OpenInNewWindow = true;
    //                    rdgCampaigns.ExportSettings.ExportOnlyData = true;
    //                    rdgCampaigns.ExportSettings.Csv.FileExtension = "txt";
    //                    rdgCampaigns.ExportSettings.FileName = lblHeader.Text;
    //                    rdgCampaigns.MasterTableView.ExportToCSV();
    //                }
    //                break;
    //        }
    //        cmbExport.SelectedIndex = 0;
    //    }
    //    catch (Exception ex)
    //    {
    //        LogMessage(ex.Message, 1);
    //    }
    //}
    //#endregion

    //#region Item Command
    //protected void rdgCampaigns_ItemCommand(object source, GridCommandEventArgs e)
    //{
    //    string strName = "";
    //    string strEnabled = "";
    //    long nTypeID = 0;
    //    int i = 0;

    //    try
    //    {
    //        if (e.CommandName == "InitInsert")
    //        {
    //            e.Item.Edit = true;
    //            FillBriefingDetails();
    //        }
    //        if (e.CommandName == "Edit")
    //        {
    //            e.Item.Edit = true;
    //            FillBriefingDetails();
    //        }
    //        else if (e.CommandName == "Cancel")
    //        {
    //            e.Item.Edit = true;
    //            FillBriefingDetails();
    //        }
    //        else if (e.CommandName == "Update")
    //        {
    //            //i = Convert.ToInt32(rdgDepartment.EditIndexes[0]);
    //            //strName = ((TextBox)e.Item.FindControl("edit_TypeName")).Text.Trim();
    //            //strEnabled = ((DropDownList)e.Item.FindControl("edit_Enabled")).SelectedValue;
    //            //nTypeID = Convert.ToInt32(rdgDepartment.MasterTableView.DataKeyValues[i]["dept_id"]);

    //            //objDataSet = objMasterWS.InsertUpdateDepartment(nTypeID, strName, strEnabled);

    //            //if (Convert.ToInt32(objDataSet.Tables["Response"].Rows[0]["ResultCode"]) != 0)
    //            //{
    //            //    LogMessage(new Exception(Convert.ToString(objDataSet.Tables["Response"].Rows[0]["ResultString"])), 1);
    //            //    return;
    //            //}
    //            //else
    //            //{
    //            //    LogMessage(new Exception(Convert.ToString(objDataSet.Tables["Response"].Rows[0]["ResultString"])), 2);
    //            //    if (nAccountID != 0 && strEnabled == "Y")
    //            //        objDataSet = objMasterWS.InsertAccountDepartment(nAccountID, strName);
    //            //    FillServices();
    //            //    e.Item.Edit = true;
    //            //    return;
    //            //}
    //        }
    //        else if (e.CommandName == "PerformInsert")
    //        {
    //            //strName = ((TextBox)e.Item.FindControl("edit_TypeName")).Text.Trim();
    //            //strEnabled = ((DropDownList)e.Item.FindControl("edit_Enabled")).SelectedValue;
    //            //nTypeID = 0;

    //            //if (strName == string.Empty)
    //            //{
    //            //    LogMessage(new Exception("Name can not be empty"), 1);
    //            //    return;
    //            //}

    //            //objDataSet = objMasterWS.InsertUpdateDepartment(nTypeID, strName, strEnabled);
    //            //if (Convert.ToInt32(objDataSet.Tables["Response"].Rows[0]["ResultCode"]) != 0)
    //            //{
    //            //    LogMessage(new Exception(Convert.ToString(objDataSet.Tables["Response"].Rows[0]["ResultString"])), 1);
    //            //    return;
    //            //}
    //            //LogMessage(new Exception(Convert.ToString(objDataSet.Tables["Response"].Rows[0]["ResultString"])), 2);
    //            //if (nAccountID != 0 && strEnabled == "Y")
    //            //    objDataSet = objMasterWS.InsertAccountDepartment(nAccountID, strName);

    //            //FillServices();
    //        }
    //    }

    //    catch (Exception ex)
    //    {
    //        LogMessage(ex.Message, 1);
    //    }
    //}
    //#endregion

    //#region Filling Combo of Category for Customers
    //private void fillGeneralValue(RadComboBox cmb, string strGeneralType)
    //{
    //    try
    //    {
    //        DataSet objDataSet = reportws.FetchGeneralValues(strGeneralType);

    //        if (Convert.ToInt64(objDataSet.Tables["Response"].Rows[0]["ResultCode"]) != 0)
    //        {
    //            LogMessage(objDataSet.Tables["Response"].Rows[0]["ResultString"].ToString(), 1);
    //            return;
    //        }
    //        cmb.DataSource = objDataSet.Tables[0];
    //        cmb.DataValueField = "code";
    //        cmb.DataTextField = "name";
    //        cmb.DataBind();

    //        RadComboBoxItem lst = new RadComboBoxItem("", "");
    //        cmb.Items.Insert(0, lst);
    //    }
    //    catch (Exception ex)
    //    {
    //        LogMessage(ex.Message, 1);
    //    }

    //}
    //#endregion

    //#region RadGrid Data Bound
    //protected void rdgCampaigns_ItemDataBound(object sender, GridItemEventArgs e)
    //{
    //    try
    //    {
    //        if ((e.Item is GridEditFormItem) && e.Item.IsInEditMode)
    //        {
    //            //-select values in all dropdown of selected item
    //            //string szEnabled = ((Label)e.Item.FindControl("lblEnabled")).Text;
    //            //DropDownList cmbEnabled = (DropDownList)e.Item.FindControl("edit_Enabled");
    //            //cmbEnabled.SelectedValue = szEnabled;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        LogMessage(ex.Message, 1);
    //    }
    //}
    //#endregion


    //protected void btnView_Click(object sender, EventArgs e)
    //{
    //    LinkButton lnkbtn = sender as LinkButton;


    //    GridViewRow gvrow = lnkbtn.NamingContainer as GridViewRow;
    //    string filePath = "~//FriendPhoto//" + gvFriend.DataKeys[gvrow.RowIndex].Value.ToString();

    //    Response.Write(String.Format("<script>window.open('{0}','_blank');</script>", "viewImage.aspx?fn=" + filePath));
    //}

    //#region Log Message
    //void LogMessage(string errorMessage, Int32 param)
    //{
    //    lblMessage.Text = errorMessage;
    //    if (param == 1)
    //        lblMessage.CssClass = "error";
    //    else
    //        lblMessage.CssClass = "success";
    //}
    //#endregion

    protected void txtContent_TextChanged(object sender, EventArgs e)
    {
        GetContent(txtContent.Text.Trim());
    }

    
    public void GetContent(string prefix)
    {
        List<string> Content = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["CRM"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = @"SELECT  [briefing_id] as 'ID',
                                    [briefing_lob] AS 'Category',
                                    [briefing_keyword] as 'Keyword',
                                    [briefing_heading] as 'Heading',
                                    document_file_name AS 'Attachment' ,
	                                CONVERT(VARCHAR(30),creation_date) as 'Date',
	                                CONVERT(VARCHAR(30),brief_recived_date)  as 'Update Received' FROM crm_briefing  where briefing_keyword like '%' + @SearchText + '%' or briefing_lob like'%' + @SearchText + '%' or briefing_heading like '%' + @SearchText + '%'";

                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();

                DataTable table = new DataTable();
                table.Load(cmd.ExecuteReader());

                rdgCampaigns.DataSource = table;
                rdgCampaigns.DataBind();
                
                
                //using (SqlDataReader sdr = cmd.ExecuteReader())
                //{
                //    while (sdr.Read())
                //    {
                //        Content.Add(string.Format("{0}-{1}", sdr["ID"], sdr["KEYWORD"]));
                //    }
                //}
                conn.Close();
            }
        }
    }
}
