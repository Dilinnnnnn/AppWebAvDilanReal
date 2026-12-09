using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Net;
using System.Threading.Tasks;
using System.Web.UI;
using Newtonsoft.Json;

namespace WebAppPoliMusicV4
{
    public partial class Song : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    BindData();
                    BindDataSet();
                }
                catch (Exception ex)
                {
                    ShowError("No se pudieron cargar los datos SOAP: " + ex.Message);
                }

                RegisterAsyncTask(new PageAsyncTask(LoadSongsRestJsonAsync));
            }
        }

        private async Task LoadSongsRestJsonAsync()
        {
            string apiSongUrl = ConfigurationManager.AppSettings["ApiSongUrl"];
            Uri apiUri;
            if (!Uri.TryCreate(apiSongUrl, UriKind.Absolute, out apiUri) ||
                (apiUri.Scheme != Uri.UriSchemeHttp && apiUri.Scheme != Uri.UriSchemeHttps))
            {
                ShowError("La configuración ApiSongUrl no contiene una URL HTTP o HTTPS válida.");
                return;
            }

            try
            {
                using (WebClient client = new WebClient())
                {
                    client.Headers[HttpRequestHeader.Accept] = "application/json";
                    string json = await client.DownloadStringTaskAsync(apiUri);
                    List<ServiceReferenceSong.Song> songs =
                        JsonConvert.DeserializeObject<List<ServiceReferenceSong.Song>>(json);
                    if (songs == null)
                    {
                        throw new JsonSerializationException("La API REST devolvió una respuesta JSON vacía o inválida.");
                    }

                    gridViewSongRestXml.DataSource = songs;
                    gridViewSongRestXml.DataBind();
                }
            }
            catch (WebException ex)
            {
                using (HttpWebResponse response = ex.Response as HttpWebResponse)
                {
                    string details = response == null
                        ? ex.Message
                        : "HTTP " + (int)response.StatusCode + " " + response.StatusDescription;
                    ShowError("No se pudo obtener la respuesta de la API REST: " + details);
                }
            }
            catch (JsonException ex)
            {
                ShowError("No se pudo interpretar la respuesta JSON de la API REST: " + ex.Message);
            }
        }

        private void ShowError(string message)
        {
            litError.Text += "<div class=\"alert alert-danger\">"
                + Server.HtmlEncode(message)
                + "</div>";
        }

        private void BindData()
        {
            ServiceReferenceSong.Song[] songs = new ServiceReferenceSong.WebServiceSongSoapClient().Read();
            if (songs != null && songs.Length > 0)
            {
                gridViewSong.DataSource = songs;
                gridViewSong.DataBind();
            }
        }

        private void BindDataSet()
        {
            DataTable dtSong = new ServiceReferenceSong.WebServiceSongSoapClient().ReadDataSet().Tables[0];
            if (dtSong != null && dtSong.Rows.Count > 0)
            {
                gridViewSong1.DataSource = dtSong;
                gridViewSong1.DataBind();
            }
        }

        /// <summary>
        /// Converts a stored path such as "~/SongFiles/song.mp3" into a browser URL.
        /// </summary>
        public string ResolveSongUrl(object songPath)
        {
            string path = Convert.ToString(songPath);
            if (string.IsNullOrWhiteSpace(path))
            {
                return string.Empty;
            }

            if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("//"))
            {
                return path;
            }

            path = path.Replace('\\', '/').TrimStart('~', '.', '/');
            return ResolveUrl("~/" + path);
        }
    }
}
