using System;
using System.ServiceModel;
using WebAppPoliMusicV4.ServiceReferenceSong;

namespace WebAppPoliMusicV4
{
    public partial class Song : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            var client = new WebServiceSongSoapClient();
            try
            {
                gridViewSong.DataSource = client.Read();
                gridViewSong.DataBind();

                var tables = client.ReadDataSet().Tables;
                if (tables.Count > 0)
                {
                    gridViewSong1.DataSource = tables[0];
                    gridViewSong1.DataBind();
                }

                client.Close();
            }
            finally
            {
                if (client.State != CommunicationState.Closed)
                {
                    client.Abort();
                }
            }
        }
    }
}
