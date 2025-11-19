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
using System.Collections.Generic;

public partial class Reports : ThemeBase
{
    private DataBase m_Connection = null;
    private DataTable dtReports = null;
    ReportWS reportws = new ReportWS();

    //DateTime FromDate = DateTime.Now.Date.AddDays(1 - DateTime.Now.Day), 
    //ToDate = DateTime.Now;

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        lblMessage.Text = "";
      
        if (IsPostBack)
            return;

        Session["REPORT"] = null;
        BindExportCombo();
        BindBriefingHeading();
        dtFrom.SelectedDate = DateTime.Now.Date; //.AddDays(1 - DateTime.Now.Day);
        dtTo.SelectedDate = DateTime.Now;


    }
    #endregion
    #region Bind Heading Content
    public void BindBriefingHeading()
    {
        try
        {
            DataSet objDataSet = reportws.GetBriefingHeading();

            if (Convert.ToInt32(objDataSet.Tables["Response"].Rows[0]["ResultCode"]) != 0)
            {
                LogMessage(Convert.ToString(objDataSet.Tables["Response"].Rows[0]["ResultString"]), 1);
                return;
            }
            cmbHeading.DataSource = objDataSet.Tables[0];
            cmbHeading.DataValueField = "briefing_id";
            cmbHeading.DataTextField = "briefing_heading";
            cmbHeading.DataBind();

            RadComboBoxItem rdItem = new RadComboBoxItem("", "");
            cmbHeading.Items.Insert(0, rdItem);
        }
        catch (Exception ex)
        {
            LogMessage(ex.Message, 1);
        }
    }
    #endregion
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {

            lblHeader.Text = cmbReport.Text + "[ From Date :" + (dtFrom.SelectedDate ?? DateTime.MinValue).ToString("dd MMM yyyy") + " - To Date : " + (dtTo.SelectedDate ?? DateTime.MinValue).ToString("dd MMM yyyy") + " ]";
            if (cmbReport.SelectedValue != "" && dtFrom.SelectedDate.HasValue && dtTo.SelectedDate.HasValue)
            {
                    DateTime dtfrom = dtFrom.SelectedDate.Value;
                    DateTime dtto = dtTo.SelectedDate.Value;

                    DataSet ds_report = new DataSet();
                    ds_report = reportws.GetBriefReports(dtfrom, dtto, cmbReport.SelectedItem.Text, cmbHeading.SelectedItem.Text.Trim());
                    if (Convert.ToInt32(ds_report.Tables["Response"].Rows[0]["ResultCode"]) < 0)
                    {
                        LogMessage(ds_report.Tables["Response"].Rows[0]["ResultString"].ToString(), 1);
                        return;
                    }
                    Session["REPORT"] = ds_report.Tables["Report"];
                    rdgReports.DataSource = ds_report;
                    rdgReports.DataBind();

                    //rdgReports.Rebind();
                }
            }
     
        catch (Exception ex)
        {
            LogMessage(ex.Message, 1);
        }
    }

    protected void OnAjaxUpdate(object sender, ToolTipUpdateEventArgs args)
    {
    }

   
    //protected void rdgReports_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    //{
    //    try
    //    {
    //        if (Session["REPORT"] != null)
    //            rdgReports.DataSource = (DataTable)Session["REPORT"];
    //    }

    //    catch (Exception ex)
    //    {
    //        LogMessage(ex.Message, 1);
    //    }

    //}

    #region Log Message
    void LogMessage(string errorMessage, Int32 param)
    {
        lblMessage.Text = errorMessage;
        if (param == 1)
            lblMessage.CssClass = "error";
        else
            lblMessage.CssClass = "success";
    }
    #endregion
  

    protected void cmbReport_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        txtparameter.Text = "";
        //lblparametere.Text = "";
        if (cmbReport.SelectedIndex > 0)
        {
            //string strparametre = cmbReport.SelectedValue;
            //string[] parameters = strparametre.Split('|');
            //string parm = parameters[2];
            ////  lblparametere.Text = "SP:" + parameters[1] + ", Parameters:(" + parameters[2];
            //if (parameters.Length == 4)
            //{
            //    // lblparametere.Text += "," + parameters[3];
            //    if (parameters[3]!="")
            //    parm += "," + parameters[3];
            //    string[] arrmanualparm = parameters[3].Split(',');
            //    foreach (var item in arrmanualparm)
            //    {
            //        string[] strvalue = item.ToString().Split('=');
            //        if (strvalue.Length == 2)
            //        {
            //            if (txtparameter.Text == "")
            //                txtparameter.Text += item;
            //            else
            //                txtparameter.Text += "," + item;
            //        }
            //        else
            //        {
            //            if (txtparameter.Text == "")
            //                txtparameter.Text += item + "=";
            //            else
            //                txtparameter.Text += "," + item + "=";
            //        }
                   
            //    }
            //}
            //// lblparametere.Text += ")";
            //if (parm != "")
            //{
                
            //    parm = parm.Replace(",", ",@");
            //    lblparametere.Text = "SP:" + parameters[1] + ", Parameters:(@" + parm.ToLower() + ")";
            //}
            //else
            //    lblparametere.Text = "SP:" + parameters[1] + ", Parameters:()";
            //lblparametere.Text=lblparametere.Text.Replace("fromdate", "dtFrom");
            //lblparametere.Text = lblparametere.Text.Replace("todate", "dtTo");
            //lblparametere.Text = lblparametere.Text.Replace("reportname", "szReportName");
            //lblparametere.Text = lblparametere.Text.Replace("servicename", "szServiceName");
        }
    }
    #region Bind Export Content Type Combo Box
    public void BindExportCombo()
    {
        try
        {
            DataSet objDataSet = reportws.FetchGeneralValues("CONTENTTYPE");

            if (Convert.ToInt32(objDataSet.Tables["Response"].Rows[0]["ResultCode"]) != 0)
            {
                LogMessage(Convert.ToString(objDataSet.Tables["Response"].Rows[0]["ResultString"]), 1);
                return;
            }
            cmbExport.DataSource = objDataSet.Tables[0];
            cmbExport.DataValueField = "code";
            cmbExport.DataTextField = "name";
            cmbExport.DataBind();

            RadComboBoxItem rdItem = new RadComboBoxItem("Select Format", "");
            cmbExport.Items.Insert(0, rdItem);
        }
        catch (Exception ex)
        {
            LogMessage(ex.Message, 1);
        }
    }
    #endregion
    #region Export To Excel Without Pagging
    protected void imgExport_Click(object sender, EventArgs e)
    {
        try
        {
            string strContentType = cmbExport.SelectedValue;
            if (String.IsNullOrEmpty(strContentType))
                return;
            if (rdgReports.Items.Count <= 0)
                return;
            switch (strContentType)
            {
                case "application/ms.doc":
                    {
                        rdgReports.ExportSettings.IgnorePaging = true;
                        rdgReports.ExportSettings.OpenInNewWindow = true;
                        rdgReports.ExportSettings.FileName = lblHeader.Text;
                        rdgReports.MasterTableView.ExportToWord();
                    }
                    break;
                case "application/ms.xls":
                    {
                        rdgReports.ExportSettings.IgnorePaging = true;
                        rdgReports.ExportSettings.OpenInNewWindow = true;
                        rdgReports.ExportSettings.ExportOnlyData = true;
                        rdgReports.ExportSettings.FileName = lblHeader.Text;
                        rdgReports.MasterTableView.ExportToExcel();
                    }
                    break;
                case "application/ms.pdf":
                    {
                        rdgReports.ExportSettings.IgnorePaging = true;
                        rdgReports.ExportSettings.OpenInNewWindow = true;
                        rdgReports.ExportSettings.FileName = lblHeader.Text;
                        rdgReports.MasterTableView.ExportToPdf();
                    }
                    break;
                case "application/ms.csv":
                    {
                        rdgReports.ExportSettings.IgnorePaging = true;
                        rdgReports.ExportSettings.OpenInNewWindow = true;
                        rdgReports.ExportSettings.FileName = lblHeader.Text;
                        rdgReports.MasterTableView.ExportToCSV();
                    }
                    break;
                case "application/ms.txt":
                    {
                        rdgReports.ExportSettings.IgnorePaging = true;
                        rdgReports.ExportSettings.OpenInNewWindow = true;
                        rdgReports.ExportSettings.ExportOnlyData = true;
                        rdgReports.ExportSettings.Csv.FileExtension = "txt";
                        rdgReports.ExportSettings.FileName = lblHeader.Text;
                        rdgReports.MasterTableView.ExportToCSV();
                    }
                    break;
            }
            cmbExport.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            LogMessage(ex.Message, 1);
        }
    }
    #endregion
}
