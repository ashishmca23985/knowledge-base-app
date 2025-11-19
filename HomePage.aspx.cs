using System;
using System.Web.UI;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;

public partial class HomePage : ThemeBase
{
    DataBase_New m_Connection = null;
    ReportWS reportws = new ReportWS();
    string nRoleId = "";
    #region Page Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        
        try
        {
            lblMessage.Text = "";
            if (Page.IsPostBack)
                return;
            GetHomePageInformation();
            //GetMarqueDeatils();
        }
        catch (Exception ex)
        {
            LogMessage(ex.Message, 1);
        }
        finally
        {
        }
    }
    #endregion

    private void HeaderInfo(DataTable TableInfo)
    {
        try
        {
            string ImageSize;
            string ImageHeight;
            string ImageWidth;
            int SepratorPosition;

            pagetitle.Text = "YellowStone DigiKnow - " + Session["login_name"].ToString();

            if (!String.IsNullOrEmpty(TableInfo.Rows[0]["header_logo"].ToString()))
            {
                imgLogo.Src = TableInfo.Rows[0]["header_logo"].ToString();

                if (!String.IsNullOrEmpty(TableInfo.Rows[0]["header_logo_size"].ToString()))
                {
                    ImageSize = TableInfo.Rows[0]["header_logo_size"].ToString();
                    SepratorPosition = ImageSize.IndexOf(",");
                    ImageHeight = ImageSize.Substring(0, SepratorPosition);
                    ImageWidth = ImageSize.Substring(SepratorPosition + 1, ImageSize.Length - (SepratorPosition + 1));
                    if (Convert.ToInt32(ImageHeight) != 0)
                        imgLogo.Height = Convert.ToInt32(ImageHeight);
                    if (Convert.ToInt32(ImageWidth) != 0)
                        imgLogo.Width = Convert.ToInt32(ImageWidth);
                }
            }
            else
            {
                imgLogo.Visible = false;
            }

            lblUserInfo.Text = TableInfo.Rows[0]["header_welcome_message"].ToString() + " " + TB_strEmployeeName + ".";

            //--show login time as per local zone time                        
            lblUserLoginDate.Text = "Logged in at:- " + DateTime.Now.ToString("dd MMM yyyy HH:mm:ss");
        }
        catch (Exception ex)
        {
            LogMessage(ex.Message, 1);
            return;
        }
    }

    private void BindMenu(DataTable TableInfo)
    {
        try
        {
            foreach (DataRow row in TableInfo.Rows)
            {
                if (String.IsNullOrEmpty(row["activity_id"].ToString()) || String.IsNullOrEmpty(row["activity_name"].ToString()))
                    continue;
                RadMenuItem rmi = new RadMenuItem(row["activity_name"].ToString());
                int nActivityId = Convert.ToInt32(row["activity_id"]);
                string strActivityAction = row["activity_action_url"].ToString();
                string strContainer = row["activity_action_container"].ToString();

                if (!String.IsNullOrEmpty(strActivityAction))
                    rmi.Value = strActivityAction;                    
               
                GetSubMenuList(nActivityId, rmi);
                rdMenu.Items.Add(rmi);
            }
        }
        catch (Exception ex)
        {
            LogMessage(ex.Message, 1);
        }
    }

    private void BindToolbar(DataTable TableInfo)
    {
        try
        {
            for (int j = 0; j < TableInfo.Rows.Count; j++)
            {
                string strActivityId = TableInfo.Rows[j]["activity_id"].ToString();
                if (string.IsNullOrEmpty(strActivityId))
                    continue;
                string strActivityAction = TableInfo.Rows[j]["activity_action_url"].ToString();
                if (string.IsNullOrEmpty(strActivityAction))
                    continue;
                string strContainer = TableInfo.Rows[j]["activity_action_container"].ToString();
                if (string.IsNullOrEmpty(TableInfo.Rows[j]["image_path"].ToString()) && string.IsNullOrEmpty(TableInfo.Rows[j]["activity_name"].ToString()))
                    continue;
                RadToolBarButton rdItem = new RadToolBarButton();
                RadToolTip tooltip = new RadToolTip();
                rdItem.Value = strActivityId;
                if (!string.IsNullOrEmpty(TableInfo.Rows[j]["image_path"].ToString()))
                    rdItem.ImageUrl = TableInfo.Rows[j]["image_path"].ToString();
                if (!string.IsNullOrEmpty(TableInfo.Rows[j]["activity_name"].ToString()))
                    rdItem.Text = TableInfo.Rows[j]["activity_name"].ToString();

                rdItem.CheckOnClick = true;
                rdItem.AllowSelfUnCheck = true;
                rdItem.Value = strActivityAction;

                rdItem.ToolTip = TableInfo.Rows[j]["activity_description"].ToString();

                toolbarMain.Items.Add(rdItem);
            }
        }
        catch (Exception ex)
        {
            LogMessage(ex.Message, 1);
            return;
        }
    }

    private void GetHomePageInformation()
    {
        try
        {
            m_Connection = new DataBase_New();
            m_Connection.OpenDB("CRM");
            DataTable dtTable1 = new DataTable("HeaderInfo");
            string strSQL = "SELECT TOP 1 header_welcome_message," +
                    " dbo.GetImageInfo(header_image_id,0) AS header_logo," +
                    "header_logout_text," +
                    " dbo.GetImageInfo(header_customization_image_id, 0) AS customization_image," +
                    " dbo.GetImageSize(header_image_id) AS header_logo_size," +
                    " dbo.GetImageSize(header_customization_image_id) AS customization_image_size," +
                    "header_image_id,header_customization_image_id " +
                    "FROM CRM_header_information " ;

            SqlDataAdapter m_DataAdapterOdbc = new SqlDataAdapter(strSQL, m_Connection.oConSQL);
            m_DataAdapterOdbc.Fill(dtTable1);

            DataTable dtTable3 = new DataTable("ToolBarInfo");

            strSQL = "SELECT activity_id,activity_name,ISNULL(activity_description,'') as activity_description," +
                    " dbo.GetImageInfo(activity_image_id,activity_id) AS image_path," +
                    "activity_action_url," +
                    "activity_action_container " +
                    "FROM CRM_activity_master,CRM_role_activity " +
                    "WHERE activity_id=roledet_activity_id " +
                    "AND roledet_role_id in (" + TB_nUserRoleID + ") " +
                    "AND activity_toolbar='Y' " +
                    "ORDER BY activity_order_by";

            m_DataAdapterOdbc = new SqlDataAdapter(strSQL, m_Connection.oConSQL);
            m_DataAdapterOdbc.Fill(dtTable3);

            DataTable dtTable4 = new DataTable("MenuInfo");

            strSQL = "SELECT activity_id,activity_name,ISNULL(activity_description,'') as activity_description," +
                    "activity_action_url," +
                    "activity_action_container " +
                    "FROM CRM_activity_master,CRM_role_activity " +
                    "WHERE activity_id=roledet_activity_id " +
                    "AND roledet_role_id in (" + TB_nUserRoleID + ") " +
                    "AND activity_parent_id=0 AND activity_menu='Y' " +
                    "ORDER BY activity_order_by";

            m_DataAdapterOdbc = new SqlDataAdapter(strSQL, m_Connection.oConSQL);
            m_DataAdapterOdbc.Fill(dtTable4);

            HeaderInfo(dtTable1);
            BindToolbar(dtTable3);
            BindMenu(dtTable4);

            string strActivityId = dtTable3.Rows[0]["activity_id"].ToString();
            if(strActivityId == "4001") //4017 - Hotel ,4018 - Flight
            {
                GetMarqueDeatils(strActivityId);
            }
            else if (strActivityId == "4017") //4017 - Hotel 
            {
                GetMarqueDeatils(strActivityId);
            }
            else if(strActivityId == "4018") //4018 - Flight
            {
                GetMarqueDeatils(strActivityId);
            }

        }
        catch (SqlException ex)
        {
            LogMessage(ex.Message, 1);
        }
        catch (Exception ex)
        {
            LogMessage(ex.Message, 1);
        }
        finally
        {
            m_Connection.CloseDB();
        }
    }

    private void GetSubMenuList(int nParentId, RadMenuItem rmi)
    {
        try
        {
            DataTable dtTable = new DataTable("SubMenuList");
            string strSQL = "SELECT activity_id, activity_name,activity_order_by,activity_parent_id," +
                      "ISNULL(activity_description,'') as activity_description," +
                      "activity_image_id,activity_menu," +
                      "activity_action_url ," +
                      "activity_action_container " +
                      "FROM CRM_activity_master,CRM_role_activity " +
                      "WHERE activity_parent_id=" + nParentId + " " +
                      "AND activity_menu='Y'  " +
                      "AND activity_id=roledet_activity_id " +
                      "AND roledet_role_id IN (" + TB_nUserRoleID + ") " +
                      "ORDER BY activity_id ";

            SqlDataAdapter m_DataAdapterOdbc = new SqlDataAdapter(strSQL, m_Connection.oConSQL);
            m_DataAdapterOdbc.Fill(dtTable);
            foreach (DataRow submenurow in dtTable.Rows)
            {
                RadMenuItem rsmi = new RadMenuItem(submenurow["activity_name"].ToString());
                rsmi.Value = submenurow["activity_action_url"].ToString();
                rmi.Items.Add(rsmi);
            }
        }
        catch (SqlException ex)
        {
            LogMessage(ex.Message, 1);
        }
        catch (Exception ex)
        {
            LogMessage(ex.Message, 1);
        }
    }

    void LogMessage(string Message, Int32 param)
    {
        lblMessage.Text = Message;
        if (param == 1)
            lblMessage.CssClass = "error";
        else
            lblMessage.CssClass = "success";
    }

    public void GetMarqueDeatils(string strActivityId)
    {
        try
        {
            DataSet ds = new DataSet();
            ds = reportws.GetMarqueDeatils(strActivityId);

            string s1;
            s1 = "<table><tr><td>";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                s1 += "<a>" + ds.Tables[0].Rows[i][1].ToString() + "</a></td>";
                s1 += "<br />";
                //s1 += "<br />";
            }
            s1 += "</tr></table>";
            lt2.Text = s1.ToString();
           
        }
        catch (Exception ex)
        {
            LogMessage(ex.Message, -1);
        }
    }
}
