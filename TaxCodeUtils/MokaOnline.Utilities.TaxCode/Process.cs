using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//using System.Threading.Tasks;
using System.Configuration;
using System.Web;
//using System.Net.Http;
using System.Web.Script.Serialization;
using BSECUS;

namespace MokaOnline.Utilities.TaxCode
{
    public class Process
    {
        public static void ProcessRequest(HttpContext context, Arguments args)
        {
            Constants.BkavPartnerGUID = ConfigurationManager.AppSettings["Bkav_GUID"].Trim();
            Constants.BkavPartnerToken = ConfigurationManager.AppSettings["Bkav_TOKEN"].Trim();

            ExecCommandFunc wsExecCommand = null;
            var webservice = new WSPublicEHoaDon.WSPublicEHoaDon();
            wsExecCommand = webservice.ExecuteCommand;
            webservice.Url = "https://wsdemo.ehoadon.vn/WSPublicEHoaDon.asmx";

            // Khởi tạo đối tượng RemoteCommand, đối tượng có nhiệm vụ gửi Mã lệnh CommandType và Đối tượng lệnh CommandObject lên Webservice eHoadon của Bkav
            RemoteCommand remoteCommand = new RemoteCommand(wsExecCommand, Constants.BkavPartnerGUID, Constants.BkavPartnerToken, Constants.Mode);

            string msg = "";
            Result result = null;
            Customer customer = new Customer();

            msg = remoteCommand.TransferCommandAndProcessResult(CommandType.GetUnitInforByTaxCode, args.taxCode, out result);
            if (msg.Length > 0)
            {
                string json = string.Format("{{\"error\": true, \"message\": {0}}}", msg);
                context.Response.Write(json);
                return;
            }
            else
            {
                // Không có lỗi, Hệ thống trả đối tượng chưa thông tin doanh nghiệp
                List<BusinessInfo> oBusinessInfoList = null;
                msg = Convertor.StringToObject(false, Convert.ToString(result.Object), out oBusinessInfoList);
                if (msg.Length > 0)
                {
                    string json = string.Format("{{\"error\": true, \"message\": {0}}}", msg);
                    context.Response.Write(json);
                    return;
                }
                var oBusinessInfo = oBusinessInfoList[0];
                customer.ten_kh = oBusinessInfo.TenChinhThuc;
                customer.dia_chi = oBusinessInfo.DiaChiGiaoDichChinh;
                customer.dai_dien = oBusinessInfo.ChuDoanhNghiep;
                customer.dien_thoai = oBusinessInfo.SoDienThoai;
            }

            // Serializing object to json data  
            JavaScriptSerializer js = new JavaScriptSerializer();
            string jsonData = customer != null ? js.Serialize(customer) : "";

            //response to client
            context.Response.Write(jsonData);
        }
    }
}
