using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Udemy_BlogWebSite
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DataSetTableAdapters.Tbl_HakkimdaTableAdapter dt = new DataSetTableAdapters.Tbl_HakkimdaTableAdapter();
            Repeater1.DataSource = dt.HakkimdaListele();
            Repeater1.DataBind();

            DataSetTableAdapters.Tbl_DeneyimTableAdapter dt2 = new DataSetTableAdapters.Tbl_DeneyimTableAdapter();
            Repeater2.DataSource = dt2.DeneyimListesi();
            Repeater2.DataBind();

            DataSetTableAdapters.Tbl_EgitimTableAdapter dt3 = new DataSetTableAdapters.Tbl_EgitimTableAdapter();
            Repeater3.DataSource = dt3.EgitimListesi();
            Repeater3.DataBind();

            DataSetTableAdapters.Tbl_HobilerTableAdapter dt4 = new DataSetTableAdapters.Tbl_HobilerTableAdapter();
            Repeater4.DataSource = dt4.HobiListele();
            Repeater4.DataBind();

            DataSetTableAdapters.Tbl_SertifikalarTableAdapter dt5 = new DataSetTableAdapters.Tbl_SertifikalarTableAdapter();
            Repeater5.DataSource = dt5.SertifikaListesi();
            Repeater5.DataBind();

            DataSetTableAdapters.Tbl_YetenekTableAdapter dt6 = new DataSetTableAdapters.Tbl_YetenekTableAdapter();
            Repeater6.DataSource = dt6.YetenekListele();
            Repeater6.DataBind();
        }
    }
}