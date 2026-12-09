<%@ Page Title="Canciones" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV3.Song" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <link href="Content/Song.css" rel="stylesheet" type="text/css" />

    <!-- Student Badge (visible for screenshot - shows student name) -->
    <div class="song-student-badge">
        <span class="dot"></span>
        Dilan Real
    </div>

    <!-- ========== HERO: split copy + geometric image ========== -->
    <section class="song-hero">
        <div class="song-hero-inner">
            <div class="song-hero-copy">
                <div class="song-hero-eyebrow">PoliMusic V3 &mdash; Tienda de Audio</div>
                <h1 class="song-hero-title">
                    Toda la<br />m&uacute;sica
                    <span class="thin">es vida</span>
                </h1>
                <p class="song-hero-desc">
                    Explora nuestra colecci&oacute;n de canciones. Reproduce, disfruta y descubre nuevo sonido en una experiencia dise&ntilde;ada para ti.
                </p>
                <div class="song-hero-student">Estudiante: Dilan Real</div>
            </div>
            <figure class="song-hero-figure">
                <img src="PlaylistImages/song-hero.jpg" alt="Colecci&oacute;n de vinilos y tocadiscos" />
            </figure>
        </div>
    </section>

    <!-- ========== FEATURE ROW: big title left, paragraph right ========== -->
    <section class="song-intro">
        <h2 class="song-intro-title">
            <span class="lead">PoliMusic V3.</span>
            <span class="sub">Mucho m&aacute;s sabrosa.</span>
        </h2>
        <p class="song-intro-text">
            Todo empieza con una idea. Tal vez quieras comenzar un proyecto o convertir un pasatiempo en algo m&aacute;s. O bien, es posible que tengas un proyecto creativo para compartir con el mundo. En PoliMusic cada canci&oacute;n es una receta: el touchstone del &aacute;lbum, la session que inspir&oacute; la banda, el single que lo cambi&oacute; todo.
        </p>
    </section>

    <!-- ========== DIAGONAL MARQUEE (Lexington signature) ========== -->
    <div class="song-marquee-band">
        <div class="song-marquee-track">
            <span>Toda la m&uacute;sica</span>
            <span class="dot">&bull;</span>
            <span>Reproduce y disfruta</span>
            <span class="dot">&bull;</span>
            <span>Sonido sin l&iacute;mites</span>
            <span class="dot">&bull;</span>
            <span>Toda la m&uacute;sica</span>
            <span class="dot">&bull;</span>
            <span>Reproduce y disfruta</span>
            <span class="dot">&bull;</span>
            <span>Sonido sin l&iacute;mites</span>
            <span class="dot">&bull;</span>
        </div>
    </div>

    <!-- ========== BIG CENTERED STATEMENT ========== -->
    <section class="song-statement">
        <h2 class="song-statement-title">Descubre nuestros<br />mejores sonidos.</h2>
    </section>

    <!-- ========== SONG CARDS: horizontal carousel with arrows ========== -->
    <section class="song-catalog">
        <div class="song-catalog-inner">
            <div class="song-catalog-head">
                <div>
                    <p class="song-catalog-eyebrow">Cat&aacute;logo Completo</p>
                    <h2 class="song-catalog-title">Nuestros sonidos</h2>
                </div>
                <div class="song-view-toggle">
                    <button type="button" class="active" data-view="grid">Grid</button>
                    <button type="button" data-view="table">Tabla</button>
                </div>
            </div>

            <!-- Carousel -->
            <div id="gridView" class="song-carousel">
                <button type="button" class="song-arrow song-arrow--prev" id="songPrev" aria-label="Anterior">&#8249;</button>
                <div class="song-carousel-track" id="songTrack">
                    <asp:Repeater ID="rptSongsGrid" runat="server">
                        <ItemTemplate>
                            <article class="song-card">
                                <div class="song-card-art">
                                    <span class="song-card-index">No. <%# Eval("ID") %></span>
                                    <img src="PlaylistImages/playlist<%# ((int)Eval("ID") % 5) + 1 %>.png" alt="Portada de <%# Eval("Name") %>" />
                                    <button type="button"
                                        class="song-card-play"
                                        data-audio-url="<%# ResolveSongUrl(Eval("Path").ToString()) %>"
                                        data-song-id="<%# Eval("ID") %>">
                                        <svg viewBox="0 0 24 24"><path d="M8 5v14l11-7z"/></svg>
                                    </button>
                                </div>
                                <div class="song-card-body">
                                    <h3 class="song-card-title"><%# Eval("Name") %></h3>
                                    <p class="song-card-plays" id="plays-grid-<%# Eval("ID") %>"><%# Eval("Plays") %> reproducciones</p>
                                    <div class="song-card-player">
                                        <button type="button"
                                            class="song-card-player-btn"
                                            data-audio-url="<%# ResolveSongUrl(Eval("Path").ToString()) %>"
                                            data-song-id="<%# Eval("ID") %>">
                                            <svg viewBox="0 0 24 24"><path d="M8 5v14l11-7z"/></svg>
                                        </button>
                                        <div class="song-card-track">
                                            <div class="song-card-fill"></div>
                                        </div>
                                        <span class="song-card-time">0:00</span>
                                    </div>
                                </div>
                            </article>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <button type="button" class="song-arrow song-arrow--next" id="songNext" aria-label="Siguiente">&#8250;</button>
            </div>

            <!-- Table view (GridView style) -->
            <div id="tableView" class="song-table-wrapper song-hidden">
                <table class="song-table">
                    <thead>
                        <tr>
                            <th>#</th>
                            <th>Canci&oacute;n</th>
                            <th>Reproducciones</th>
                            <th>Reproductor</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptSongs" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("ID") %></td>
                                    <td><span class="song-table-song-name"><%# Eval("Name") %></span></td>
                                    <td><span class="song-table-plays" id="plays-<%# Eval("ID") %>"><%# Eval("Plays") %> reproducciones</span></td>
                                    <td class="song-table-play-cell">
                                        <div class="song-inline-player">
                                            <button type="button"
                                                class="song-inline-player-btn"
                                                data-audio-url="<%# ResolveSongUrl(Eval("Path").ToString()) %>"
                                                data-song-id="<%# Eval("ID") %>">
                                                <svg viewBox="0 0 24 24"><path d="M8 5v14l11-7z"/></svg>
                                            </button>
                                            <div class="song-inline-player-track">
                                                <div class="song-inline-player-fill"></div>
                                            </div>
                                            <span class="song-inline-player-time">0:00</span>
                                        </div>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
        </div>
    </section>

    <!-- ========== FULL-WIDTH PHOTO BAND ========== -->
    <section class="song-photo-band">
        <img src="PlaylistImages/song-feature.jpg" alt="Tocando en vivo" />
    </section>

    <!-- ========== INVERSE PANEL: yellow bg, terracotta text ========== -->
    <section class="song-inverse">
        <h2 class="song-inverse-title">&iquest;Qu&eacute; est&aacute; sonando?</h2>
        <p class="song-inverse-text">
            Ponte los aud&iacute;fonos con nuestra selecci&oacute;n de canciones y deja que el ritmo marque el paso.
        </p>
    </section>

    <!-- ========== THREE COLUMN GRID ========== -->
    <section class="song-columns">
        <div>
            <h3 class="song-column-title">C&oacute;mo elegir</h3>
            <a class="song-column-link" href="~/Song">Ver el cat&aacute;logo</a>
            <div class="song-column-figure">
                <img src="PlaylistImages/song-about.jpg" alt="Estudio de grabaci&oacute;n" />
            </div>
        </div>
        <div>
            <h3 class="song-column-title">C&oacute;mo escuchar en casa</h3>
            <a class="song-column-link" href="~/Song">Ver las opciones</a>
            <div class="song-column-figure">
                <img src="PlaylistImages/playlist2.png" alt="Selecci&oacute;n de canciones" />
            </div>
        </div>
        <div>
            <h3 class="song-column-title">C&oacute;mo crear tu propia lista</h3>
            <a class="song-column-link" href="~/Song">Ver c&oacute;mo funciona</a>
            <div class="song-column-figure">
                <img src="PlaylistImages/song-feature.jpg" alt="Reproduciendo una canci&oacute;n" />
            </div>
        </div>
    </section>

    <!-- ========== ABOUT: circular image + marquee footer ========== -->
    <section class="song-about">
        <div class="song-about-inner">
            <div>
                <h2 class="song-about-title">Acerca de<br />Dilan</h2>
                <p class="song-about-text">
                    Estudiante de la Escuela Polit&eacute;cnica Nacional, desarrollador de PoliMusic V3. Esta plataforma acad&eacute;mica presenta una arquitectura en tres capas: acceso a datos, l&oacute;gica de negocio y capa web.
                </p>
                <div class="song-about-name">Dilan Real</div>
            </div>
            <div class="song-about-circle">
                <img src="PlaylistImages/song-about.jpg" alt="Dilan Real con aud&iacute;fonos" />
            </div>
        </div>
    </section>

    <!-- ========== FOOTER MARQUEE ========== -->
    <div class="song-footer-marquee">
        <div class="song-marquee-track">
            <span>PoliMusic V3</span>
            <span class="dot">&bull;</span>
            <span>Arquitectura en 3 capas</span>
            <span class="dot">&bull;</span>
            <span>PoliMusic V3</span>
            <span class="dot">&bull;</span>
            <span>Arquitectura en 3 capas</span>
            <span class="dot">&bull;</span>
        </div>
    </div>

    <script src="Scripts/Song.js" type="text/javascript"></script>

</asp:Content>
