using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Web.UI;
using System.Xml;
using System.Xml.Serialization;
using WebAppPoliMusicV4.Models;
using WebAppPoliMusicV4.ServiceReferenceSong;

namespace WebAppPoliMusicV4
{
    public partial class Song : Page
    {
        private static readonly HttpClient RestClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        private static readonly XmlSerializer RestSongSerializer =
            new XmlSerializer(typeof(List<SongModel>), new XmlRootAttribute("ArrayOfSong"));

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            BindSoapSongs();
            RegisterAsyncTask(new PageAsyncTask(LoadSongsRestXmlAsync));
        }

        private async Task LoadSongsRestXmlAsync()
        {
            var apiUrl = ConfigurationManager.AppSettings["ApiSongUrl"];
            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get, apiUrl))
                {
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
                    using (var response = await RestClient.SendAsync(request))
                    {
                        response.EnsureSuccessStatusCode();
                        using (var stream = await response.Content.ReadAsStreamAsync())
                        using (var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit }))
                        {
                            gridViewSongRestXml.DataSource = (List<SongModel>)RestSongSerializer.Deserialize(reader);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException ||
                ex is InvalidOperationException || ex is IOException)
            {
                restXmlError.Visible = true;
                return;
            }

            gridViewSongRestXml.DataBind();
        }

        private void BindSoapSongs()
        {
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
