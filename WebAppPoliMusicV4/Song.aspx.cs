using System;
using System.Data;
using System.Web.UI;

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
                    litError.Text = "<div class=\"alert alert-danger\">"
                        + "No se pudo conectar con el servicio SOAP: "
                        + Server.HtmlEncode(ex.Message)
                        + ". Verifique que WebServicePoliMusicV4 esté ejecutándose en "
                        + "http://localhost:44381/WebServiceSong.asmx"
                        + "</div>";
                }
            }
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
