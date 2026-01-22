<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="TaxCodeDemo.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="/js/jquery-2.1.1.min.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Tax code demo</h1>
        <table>
            <tr>
                <td>Lấy thông tin BTI</td>
                <td class="auto-style1">
                    <asp:TextBox runat="server" ID="txtTaxcode" ClientIDMode="Static" placeholder="nhập mã số thuế" Width="304px"></asp:TextBox></td>
                <td>
                    <button id="btnGetTaxCode" onclick="getTaxCode();">Lấy thông tin theo MST</button>
                    <script>
                        function getTaxCode() {
                            event.preventDefault();
                            var mst = document.getElementById('txtTaxcode').value;

                            var data = { taxCode: mst },
                                jsonData = JSON.stringify(data);
                            $.ajax({
                                  type: "POST",
                                  url: "TaxCode.ashx",
                                  data: jsonData,
                                  contentType: "application/json; charset=utf-8",      
                                  success: function (response) {
                                      console.log(response);
                                      document.getElementById('result').innerHTML = response;
                                  },
                                  failure: function (msg) {
                                  }
                              });
                        }
                    </script>

                </td>
            </tr>
        </table>
        <p id="result"></p>
    </form>
</body>
</html>
