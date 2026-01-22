using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MokaOnline.Utilities.TaxCode
{
    public class Company
    {
        public int ID { get; set; }

        public string Title { set; get; }

        public string DiaChiCongTy { get; set; }

        public string NoiNopThue_DienThoai { get; set; }

        public Customer ConvertToCustomer()
        {
            if (this.ID <= 0)
                return null;

            Customer customer = new Customer()
            {
                ten_kh = this.Title,
                dia_chi = this.DiaChiCongTy,
                dien_thoai = this.NoiNopThue_DienThoai
            };
            return customer;
        }
    }
}
