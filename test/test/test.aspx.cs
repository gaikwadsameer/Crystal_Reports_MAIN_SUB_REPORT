using System;
using System.Data;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Configuration;

namespace test.test
{
    public partial class test : System.Web.UI.Page
    {
        string connectionString = "Data Source=DESKTOP-GSHNUAF\\SQLEXPRESS;Initial Catalog=TEST;Integrated Security=True";
        ReportDocument rptDoc = new ReportDocument();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadYears();
        }

        private void LoadYears()
        {
            ddlYear.Items.Clear();
            ddlYear.Items.Add("-- Select Year --");
            for (int y = DateTime.Now.Year; y >= 2000; y--)
            {
                ddlYear.Items.Add(y.ToString());
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            if (ddlYear.SelectedIndex <= 0)
                return;

            int selectedYear = Convert.ToInt32(ddlYear.SelectedValue);
            DataTable dt = GetData(selectedYear);

            rptDoc.Load(Server.MapPath("EmployeeMainReport.rpt"));
            rptDoc.SetDataSource(dt);

            // Load Subreport (Salary details, for example)
            DataTable dtSub = GetSubData(selectedYear);
            rptDoc.Subreports["EmployeeSubReport.rpt"].SetDataSource(dtSub);

            // Page setup: Landscape A4
            rptDoc.PrintOptions.PaperOrientation = PaperOrientation.Landscape;
            rptDoc.PrintOptions.PaperSize = PaperSize.PaperA4;

            //CrystalReportViewer1.ReportSource = rptDoc;
            //CrystalReportViewer1.RefreshReport();
            rptDoc.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "DepartmentReport");
        }

        protected void btnPDF_Click(object sender, EventArgs e)
        {
            if (rptDoc == null || rptDoc.ReportDefinition == null)
                btnView_Click(sender, e); // Ensure report is loaded first

            // Export as PDF
            rptDoc.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, "Employee_Report");
        }

        private DataTable GetData(int year)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT e.EmpID, e.EmpName, d.DeptName, e.JoinYear, s.BasicSalary, s.Bonus
                                 FROM C_Employee e
                                 INNER JOIN C_Department d ON e.DeptID = d.DeptID
                                 INNER JOIN C_Salary s ON e.EmpID = s.EmpID
                                 WHERE e.JoinYear = @year
                                 ORDER BY d.DeptName, e.EmpName";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@year", year);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private DataTable GetSubData(int year)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT e.EmpID, e.EmpName, s.BasicSalary, s.Bonus
                                 FROM C_Employee e
                                 INNER JOIN C_Salary s ON e.EmpID = s.EmpID
                                 WHERE e.JoinYear = @year";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@year", year);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}