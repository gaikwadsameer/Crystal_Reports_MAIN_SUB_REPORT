<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="test.aspx.cs" Inherits="test.test.test" %>

<%@ Register Assembly="CrystalDecisions.Web" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Employee Report</title>
    <style>
        body { font-family: Arial; margin: 20px; }
        .btn { background: #007bff; color: white; border: none; padding: 6px 14px; cursor: pointer; border-radius: 4px; }
        .btn:hover { background: #0056b3; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:DropDownList ID="ddlYear" runat="server"></asp:DropDownList>
            <asp:Button ID="btnView" runat="server" Text="View Report" CssClass="btn" OnClick="btnView_Click" />
            <asp:Button ID="btnPDF" runat="server" Text="Export to PDF" CssClass="btn" OnClick="btnPDF_Click" />
        </div>
        <br />
  <%--      <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" ToolPanelView="None" 
            EnableDatabaseLogonPrompt="False" EnableParameterPrompt="False" />--%>
    </form>
</body>
</html>

