// En place ! — serveur local portable et synchronisation facultative.
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Linq;
using System.Drawing;
using System.Threading;
using System.Diagnostics;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using System.Reflection;
[assembly: AssemblyTitle("En place !")]
[assembly: AssemblyProduct("En place !")]
[assembly: AssemblyVersion("1.5.0.0")]
[assembly: AssemblyFileVersion("1.5.0.0")]

static class Paths
{
#if PORTABLE
    public static readonly bool Portable = true;
#else
    public static readonly bool Portable = false;
#endif
    public static readonly string Session = Guid.NewGuid().ToString("N");
    public static readonly string Root = Path.GetDirectoryName(Application.ExecutablePath);
    public static readonly string Reglages = Path.Combine(Root, "donnees");
    public static readonly bool Removable = new DriveInfo(Path.GetPathRoot(Root)).DriveType == DriveType.Removable;
}
sealed class WebApp
{
    public string Id, Dir;
    public string Data { get { return Path.Combine(Dir, "donnees"); } }
    public string Backups { get { return Path.Combine(Data, "sauvegardes"); } }
}
static class Registre
{
    public static readonly WebApp[] Web = { new WebApp { Id = "en-place", Dir = Paths.Root } };
    public static WebApp Par(string id) { return id == Web[0].Id ? Web[0] : null; }
}

sealed class Server
{
    HttpListener listener = new HttpListener();
    public int Port;

    static readonly object writeLock = new object();
    static readonly Regex SafeName = new Regex("^[a-z0-9-]{1,40}$");
    static readonly Dictionary<string, string> Mime = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
        {".html","text/html; charset=utf-8"},{".htm","text/html; charset=utf-8"},{".js","text/javascript; charset=utf-8"},
        {".css","text/css; charset=utf-8"},{".json","application/json; charset=utf-8"},{".svg","image/svg+xml"},
        {".png","image/png"},{".jpg","image/jpeg"},{".jpeg","image/jpeg"},{".webp","image/webp"},{".gif","image/gif"},
        {".ico","image/x-icon"},{".woff2","font/woff2"},{".woff","font/woff"},{".mp3","audio/mpeg"},{".wav","audio/wav"},{".txt","text/plain; charset=utf-8"}
    };

    public bool Start()
    {
        // Port déjà pris (autre copie d'Applis Pro, autre logiciel) : on essaie le suivant.
        // Un HttpListener dont le démarrage a échoué est inutilisable : il en faut un neuf à chaque essai.
        for (int p = 8795; p < 8815; p++)
        {
            var l = new HttpListener();
            try
            {
                l.Prefixes.Add("http://localhost:" + p + "/");
                l.Start();
                listener = l;
                Port = p;
                new Thread(Loop) { IsBackground = true }.Start();
                return true;
            }
            catch (Exception) { try { l.Close(); } catch { } }
        }
        return false;
    }

    public void Stop() { try { listener.Stop(); } catch { } }

    void Loop()
    {
        while (listener.IsListening)
        {
            HttpListenerContext ctx;
            try { ctx = listener.GetContext(); } catch { return; }
            ThreadPool.QueueUserWorkItem(delegate { Handle(ctx); });
        }
    }

    static void Send(HttpListenerResponse res, int code, string type, byte[] body)
    {
        res.StatusCode = code;
        res.ContentType = type;
        res.Headers["Cache-Control"] = "no-store";
        res.ContentLength64 = body.Length;
        res.OutputStream.Write(body, 0, body.Length);
    }
    static void SendText(HttpListenerResponse res, int code, string type, string text) { Send(res, code, type, new UTF8Encoding(false).GetBytes(text)); }
    static string Js(string s) { return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\""; }

    // Seule requête de mise à jour, déclenchée par le bouton de la session portable.
    static string CheckVersion()
    {
        ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;
        var request = (HttpWebRequest)WebRequest.Create("https://api.github.com/repos/Talobius/en-place/releases/latest");
        request.UserAgent = "En-place-Portable";
        request.Timeout = request.ReadWriteTimeout = 7000;
        var json = new JavaScriptSerializer();
        using (var response = request.GetResponse())
        using (var reader = new StreamReader(response.GetResponseStream()))
        {
            var release = (Dictionary<string,object>)json.DeserializeObject(reader.ReadToEnd());
            string tag = (string)release["tag_name"];
            Version latest;
            if (!Regex.IsMatch(tag, @"^v[0-9]+\.[0-9]+\.[0-9]+$") || !Version.TryParse(tag.Substring(1), out latest))
                throw new InvalidDataException();
            var assets = (object[])release["assets"];
            if (!assets.Cast<Dictionary<string,object>>().Any(a => (string)a["name"] == "En-place-Portable.zip" &&
                    (string)a["state"] == "uploaded")) throw new InvalidDataException();
            return json.Serialize(new { latest = latest.ToString(), newer = latest > Assembly.GetExecutingAssembly().GetName().Version });
        }
    }

    void Handle(HttpListenerContext ctx)
    {
        var req = ctx.Request; var res = ctx.Response;
        try
        {
            string path = Uri.UnescapeDataString(req.Url.AbsolutePath);
            if (Paths.Portable)
            {
                res.Headers["Content-Security-Policy"] = "default-src 'none'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; img-src 'self' data: blob:; font-src 'self'; connect-src 'self'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'";
                res.Headers["Referrer-Policy"] = "no-referrer";
                if (path.StartsWith("/api/"))
                {
                    if (req.Headers["X-Portable"] != Paths.Session)
                    { SendText(res,403,"text/plain","Session fermée"); return; }
                    if (path == "/api/portable/version" && req.HttpMethod == "GET")
                    {
                        try { SendText(res,200,"application/json",CheckVersion()); }
                        catch { SendText(res,503,"text/plain","Vérification indisponible"); }
                        return;
                    }
                    if (path == "/api/portable/previous" && req.HttpMethod == "PUT")
                    {
                        using (var ms = new MemoryStream())
                        {
                            req.InputStream.CopyTo(ms);
                            if (ms.Length == 0 || ms.Length > 50*1024*1024) { SendText(res,400,"text/plain","taille"); return; }
                            lock (writeLock)
                            {
                                string folder = Registre.Web[0].Backups;
                                Directory.CreateDirectory(folder);
                                ReplaceFile(Path.Combine(folder, "avant-recuperation.json"), ms.ToArray());
                            }
                        }
                        SendText(res,200,"application/json","{}"); return;
                    }
                    if (path != "/api/portable/info" && path != "/api/portable/data/en-place")
                    { SendText(res,403,"text/plain","Session fermée"); return; }
                    path = path.Replace("/api/portable/", "/api/");
                }
                else if ((path == "/en-place/" || path == "/en-place/index.html") &&
                         req.QueryString["session"] != Paths.Session)
                { SendText(res,403,"text/plain","Relance En place !"); return; }
            }
            if (path == "/api/info")
            {
                string qui = req.QueryString["app"];
                if (qui == null && req.UrlReferrer != null) qui = req.UrlReferrer.AbsolutePath.Trim('/').Split('/')[0];
                var wa = Registre.Par(qui ?? "") ?? Registre.Web.FirstOrDefault();
                SendText(res, 200, "application/json; charset=utf-8",
                    "{\"app\":\"applis-pro\",\"donnees\":" + Js(wa != null ? wa.Data : Paths.Root) + ",\"version\":" + Js(Assembly.GetExecutingAssembly().GetName().Version.ToString(3)) + ",\"cle\":" + (Paths.Removable ? "true" : "false") + "}");
            }
            else if (path == "/api/nuage" || path.StartsWith("/api/nuage/"))
            {
                // Même garde que pour l'écriture : seules les pages d'Applis Pro peuvent s'en servir.
                if (req.Headers["X-Applis-Pro"] != "1") { SendText(res, 403, "text/plain", "refusé"); return; }
                string[] p = path.Substring(10).Trim('/').Split('/');
                string action = p[0], nom = p.Length > 1 ? p[1] : "";
                const string JSON = "application/json; charset=utf-8";
                if (nom != "" && nom != "en-place") { SendText(res, 400, "text/plain", "nom invalide"); return; }
                bool post = req.HttpMethod == "POST";
                if (action == "" && !post) SendText(res, 200, JSON, Nuage.Etat());
                else if (action == "connexion" && post)
                {
                    string url = Nuage.Connecter();
                    if (url != null) { try { Process.Start(url); } catch { } }
                    SendText(res, 200, JSON, Nuage.Etat());
                }
                else if (action == "annuler" && post) { Nuage.Annuler(); SendText(res, 200, JSON, Nuage.Etat()); }
                else if (action == "deconnexion" && post) { Nuage.Deconnecter(); SendText(res, 200, JSON, Nuage.Etat()); }
                else if (action == "envoyer" && post && nom != "") { Nuage.Envoyer(nom, req.QueryString["force"] == "1"); SendText(res, 200, JSON, Nuage.Etat()); }
                else if (action == "verifier" && !post && nom != "") SendText(res, 200, JSON, Nuage.Verifier(nom));
                else if (action == "fichier" && !post && nom != "")
                {
                    int code; byte[] d = Nuage.Telecharger(nom, out code);
                    if (d != null) Send(res, 200, JSON, d); else SendText(res, code == 404 ? 404 : 502, "text/plain", "absent");
                }
                else if (action == "adopter" && post && nom != "")
                {
                    long t; long.TryParse(req.QueryString["t"], out t);
                    Nuage.Adopter(nom, t); SendText(res, 200, JSON, Nuage.Etat());
                }
                else SendText(res, 404, "text/plain", "inconnu");
            }
            else if (path.StartsWith("/api/data/"))
            {
                string name = path.Substring(10);
                if (!SafeName.IsMatch(name)) { SendText(res, 400, "text/plain", "nom invalide"); return; }
                var app = Registre.Par(name);
                if (app == null) { SendText(res, 404, "text/plain", "appli inconnue"); return; }
                string file = Path.Combine(app.Data, name + ".json");
                if (req.HttpMethod == "GET")
                {
                    if (File.Exists(file)) Send(res, 200, "application/json; charset=utf-8", File.ReadAllBytes(file));
                    else SendText(res, 404, "application/json", "null");
                }
                else if (req.HttpMethod == "PUT")
                {
                    // L'en-tête maison force un contrôle préalable du navigateur : un site extérieur ne peut pas écrire ici.
                    if (req.Headers["X-Applis-Pro"] != "1") { SendText(res, 403, "text/plain", "refusé"); return; }
                    byte[] body;
                    using (var ms = new MemoryStream()) { req.InputStream.CopyTo(ms); body = ms.ToArray(); }
                    if (body.Length == 0 || body.Length > 50 * 1024 * 1024) { SendText(res, 400, "text/plain", "taille"); return; }
                    Write(app, name, file, body);
                    if (!Paths.Portable) Nuage.Planifier(name);

                    SendText(res, 200, "application/json", "{\"ok\":true}");
                }
                else SendText(res, 405, "text/plain", "méthode");
            }
            else if (req.HttpMethod == "GET" || req.HttpMethod == "HEAD")
            {
                // L'exécutable sert uniquement les ressources compilées, jamais le contenu du disque.
                if (path == "/" || path == "/en-place") { res.Redirect("/en-place/"); return; }
                if (!path.StartsWith("/en-place/", StringComparison.Ordinal)) { SendText(res,404,"text/plain","Introuvable"); return; }
                string rel = path.Substring("/en-place/".Length);
                if (rel == "") rel = "index.html";
                using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("web/" + rel))
                {
                    if (stream == null) { SendText(res,404,"text/plain","Introuvable"); return; }
                    string type;
                    if (!Mime.TryGetValue(Path.GetExtension(rel),out type)) type = "application/octet-stream";
                    if (Paths.Portable && rel == "index.html")
                    {
                        using (var reader = new StreamReader(stream, Encoding.UTF8))
                            SendText(res,200,type,reader.ReadToEnd().Replace("const portableSession='';",
                                "const portableSession='" + Paths.Session + "';"));
                        return;
                    }
                    using (var data = new MemoryStream()) { stream.CopyTo(data); Send(res,200,type,data.ToArray()); }
                }
            }
            else SendText(res, 405, "text/plain", "méthode");
        }
        catch (Exception ex)
        {
            try { SendText(res, 500, "text/plain; charset=utf-8", ex.Message); } catch { }
        }
        finally { try { res.Close(); } catch { } }
    }

    static void Write(WebApp app, string name, string file, byte[] body)
    {
        lock (writeLock)
        {
            Directory.CreateDirectory(app.Data);
            if (File.Exists(file))
            {
                // Une copie par jour de la version précédente, on garde les 30 dernières.
                Directory.CreateDirectory(app.Backups);
                string daily = Path.Combine(app.Backups, name + "-" + DateTime.Now.ToString("yyyy-MM-dd") + ".json");
                if (!File.Exists(daily)) File.Copy(file, daily);
                var old = Directory.GetFiles(app.Backups, name + "-*.json").OrderByDescending(f => f).Skip(30);
                foreach (var f in old) { try { File.Delete(f); } catch { } }
            }
            ReplaceFile(file,body);
        }
    }

    static void ReplaceFile(string file, byte[] body)
    {
        string tmp = file + ".tmp";
        File.WriteAllBytes(tmp, body);
        if (File.Exists(file)) File.Replace(tmp, file, null);
        else File.Move(tmp, file);
    }
}

// Sauvegarde dans le Nuage d'apps.education.fr (Nextcloud de l'Éducation nationale).
// Connexion « Login Flow v2 » : l'enseignant se connecte dans son navigateur et clique « Accorder l'accès » ;
// Nextcloud fabrique lui-même un mot de passe d'application, que l'on garde chiffré (DPAPI : lisible seulement
// par ce compte Windows) dans donnees\nuage.cfg du lanceur. Les données partent dans « Applis Pro/<nom>.json » du Nuage.
// On ne parle qu'à *.apps.education.fr.
static class Nuage
{
    const string Entree = "https://nuage.apps.education.fr";
    const string Dossier = "Applis Pro";
    static readonly object lk = new object(), envoiLk = new object();
    static readonly JavaScriptSerializer J = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
    static string serveur, utilisateur, mdp, erreur, attenteToken, attenteEndpoint, attenteUrl;
    static bool reconnecter;
    static int attenteId;
    static Dictionary<string, long> bases = new Dictionary<string, long>();
    static readonly Dictionary<string, Dictionary<string, object>> fichiers = new Dictionary<string, Dictionary<string, object>>();
    static readonly Dictionary<string, System.Threading.Timer> minuteries = new Dictionary<string, System.Threading.Timer>();
    static string Cfg { get { return Path.Combine(Paths.Reglages, "nuage.cfg"); } }
    static string Fichier(string nom) { var a = Registre.Par(nom); return a == null ? null : Path.Combine(a.Data, nom + ".json"); }
    static bool Connecte { get { return serveur != null && mdp != null; } }

    static bool HoteSur(string url)
    {
        Uri u;
        return Uri.TryCreate(url, UriKind.Absolute, out u) && u.Scheme == "https"
            && (u.Host == "apps.education.fr" || u.Host.EndsWith(".apps.education.fr"));
    }

    public static void Charger()
    {
        ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2
        lock (lk)
        {
            try
            {
                string cfg = Cfg;
                if (!File.Exists(cfg)) return;
                var d = (Dictionary<string, object>)J.DeserializeObject(File.ReadAllText(cfg, Encoding.UTF8));
                serveur = d.ContainsKey("serveur") ? d["serveur"] as string : null;
                utilisateur = d.ContainsKey("utilisateur") ? d["utilisateur"] as string : null;
                if (serveur != null && !HoteSur(serveur)) serveur = null;
                var b = d.ContainsKey("bases") ? d["bases"] as Dictionary<string, object> : null;
                if (b != null) foreach (var kv in b) bases[kv.Key] = Convert.ToInt64(kv.Value);
                string chiffre = d.ContainsKey("mdp") ? d["mdp"] as string : null;
                if (!string.IsNullOrEmpty(chiffre))
                {
                    try
                    {
                        byte[] raw = new byte[chiffre.Length / 2];
                        for (int i = 0; i < raw.Length; i++) raw[i] = Convert.ToByte(chiffre.Substring(i * 2, 2), 16);
                        mdp = Encoding.Unicode.GetString(ProtectedData.Unprotect(raw, null, DataProtectionScope.CurrentUser));
                    }
                    catch { mdp = null; reconnecter = serveur != null; } // autre PC ou autre compte Windows : il faut se reconnecter
                }
            }
            catch { }
        }
    }

    static void Enregistrer()
    {
        var d = new Dictionary<string, object>();
        d["serveur"] = serveur; d["utilisateur"] = utilisateur; d["bases"] = bases;
        if (mdp != null)
            d["mdp"] = BitConverter.ToString(ProtectedData.Protect(Encoding.Unicode.GetBytes(mdp), null, DataProtectionScope.CurrentUser)).Replace("-", "").ToLowerInvariant();
        Directory.CreateDirectory(Paths.Reglages);
        string tmp = Cfg + ".tmp";
        File.WriteAllText(tmp, J.Serialize(d), new UTF8Encoding(false));
        if (File.Exists(Cfg)) File.Replace(tmp, Cfg, null); else File.Move(tmp, Cfg);
    }

    // Requête HTTP ; renvoie le code (0 si le réseau ne répond pas).
    static int Http(string method, string url, byte[] body, string type, bool auth, out byte[] reponse)
    {
        reponse = new byte[0];
        if (!HoteSur(url)) return -1;
        try
        {
            var r = (HttpWebRequest)WebRequest.Create(url);
            r.Method = method; r.UserAgent = "En place/1.2.1"; r.Timeout = delai; r.ReadWriteTimeout = delai + 10000;
            r.AllowAutoRedirect = false;
            if (auth) r.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(utilisateur + ":" + mdp));
            r.Headers["OCS-APIRequest"] = "true";
            if (body != null)
            {
                if (type != null) r.ContentType = type;
                r.ContentLength = body.Length;
                using (var s = r.GetRequestStream()) s.Write(body, 0, body.Length);
            }
            using (var resp = (HttpWebResponse)r.GetResponse()) { reponse = Lire(resp); return (int)resp.StatusCode; }
        }
        catch (WebException ex)
        {
            var resp = ex.Response as HttpWebResponse;
            if (resp == null) return 0;
            using (resp) { reponse = Lire(resp); return (int)resp.StatusCode; }
        }
        catch { return 0; }
    }
    static byte[] Lire(HttpWebResponse resp) { using (var ms = new MemoryStream()) { resp.GetResponseStream().CopyTo(ms); return ms.ToArray(); } }

    static string Dav(string nom)
    {
        return serveur + "/remote.php/webdav/" + Uri.EscapeDataString(Dossier) + (nom == null ? "" : "/" + Uri.EscapeDataString(nom + ".json"));
    }

    static long LireT(byte[] json)
    {
        try
        {
            var d = J.DeserializeObject(Encoding.UTF8.GetString(json)) as Dictionary<string, object>;
            return d != null && d.ContainsKey("_t") && d["_t"] != null ? Convert.ToInt64(d["_t"]) : 0;
        }
        catch { return 0; }
    }

    static Dictionary<string, object> Fiche(string nom)
    {
        Dictionary<string, object> f;
        if (!fichiers.TryGetValue(nom, out f)) { f = new Dictionary<string, object>(); fichiers[nom] = f; }
        return f;
    }

    public static string Etat()
    {
        lock (lk)
        {
            var d = new Dictionary<string, object>();
            d["dispo"] = true; d["connecte"] = Connecte; d["reconnecter"] = reconnecter;
            d["serveur"] = serveur == null ? null : new Uri(serveur).Host; d["utilisateur"] = utilisateur;
            d["attente"] = attenteToken != null; d["url"] = attenteUrl; d["erreur"] = erreur;
            d["fichiers"] = fichiers;
            return J.Serialize(d);
        }
    }

    // Étape 1 : demande au Nuage une page de connexion, puis guette l'autorisation en arrière-plan.
    public static string Connecter()
    {
        byte[] rep;
        int code = Http("POST", Entree + "/index.php/login/v2", new byte[0], null, false, out rep);
        if (code != 200) { lock (lk) erreur = code == 0 ? "Le Nuage ne répond pas : vérifie la connexion à Internet." : "Le Nuage a refusé la connexion (code " + code + ")."; return null; }
        var d = (Dictionary<string, object>)J.DeserializeObject(Encoding.UTF8.GetString(rep));
        var poll = (Dictionary<string, object>)d["poll"];
        string login = d["login"] as string, endpoint = poll["endpoint"] as string, token = poll["token"] as string;
        if (!HoteSur(login) || !HoteSur(endpoint)) { lock (lk) erreur = "Réponse inattendue du Nuage."; return null; }
        int id;
        lock (lk) { attenteToken = token; attenteEndpoint = endpoint; attenteUrl = login; erreur = null; id = ++attenteId; }
        new Thread(delegate() { Guetter(id); }) { IsBackground = true }.Start();
        return login;
    }

    static void Guetter(int id)
    {
        var fin = DateTime.UtcNow.AddMinutes(20);
        while (DateTime.UtcNow < fin)
        {
            Thread.Sleep(2000);
            string token, endpoint;
            lock (lk) { if (id != attenteId || attenteToken == null) return; token = attenteToken; endpoint = attenteEndpoint; }
            byte[] rep;
            int code = Http("POST", endpoint, Encoding.UTF8.GetBytes("token=" + Uri.EscapeDataString(token)), "application/x-www-form-urlencoded", false, out rep);
            if (code != 200) continue;   // 404 : pas encore autorisé
            try
            {
                var d = (Dictionary<string, object>)J.DeserializeObject(Encoding.UTF8.GetString(rep));
                string srv = (d["server"] as string ?? "").TrimEnd('/');
                if (!HoteSur(srv)) { lock (lk) { erreur = "Adresse de Nuage inattendue."; attenteToken = null; } return; }
                lock (lk)
                {
                    if (id != attenteId) return;
                    bool autreCompte = serveur != null && (serveur != srv || utilisateur != (d["loginName"] as string));
                    serveur = srv; utilisateur = d["loginName"] as string; mdp = d["appPassword"] as string;
                    if (autreCompte) bases.Clear();
                    reconnecter = false; erreur = null; attenteToken = null; attenteUrl = null; fichiers.Clear();
                    Enregistrer();
                }
                // Premier passage : vérifie ce qui est déjà sur le Nuage pour chaque appli.
                foreach (var a in Registre.Web) if (File.Exists(Fichier(a.Id))) Envoyer(a.Id, false);
            }
            catch { lock (lk) { erreur = "Réponse inattendue du Nuage."; attenteToken = null; } }
            return;
        }
        lock (lk) { if (id == attenteId) { attenteToken = null; attenteUrl = null; erreur = "Temps écoulé : relance la connexion."; } }
    }

    public static void Annuler() { lock (lk) { attenteToken = null; attenteUrl = null; attenteId++; } }

    public static void Deconnecter()
    {
        if (Connecte) { byte[] r; Http("DELETE", serveur + "/ocs/v2.php/core/apppassword", null, null, true, out r); } // révoque le mot de passe d'application
        lock (lk) { serveur = null; utilisateur = null; mdp = null; reconnecter = false; bases.Clear(); fichiers.Clear(); erreur = null; try { File.Delete(Cfg); } catch { } }
    }

    // Après chaque enregistrement, envoi groupé quelques secondes plus tard.
    public static void Planifier(string nom)
    {
        lock (lk)
        {
            if (!Connecte) return;
            System.Threading.Timer t;
            if (minuteries.TryGetValue(nom, out t)) t.Change(8000, Timeout.Infinite);
            else minuteries[nom] = new System.Threading.Timer(delegate { Envoyer(nom, false); }, null, 8000, Timeout.Infinite);
            Fiche(nom)["etat"] = "attente";
        }
    }

    // Délai réseau : 20 s en temps normal, 4 s quand on quitte (pour ne pas faire attendre).
    static volatile int delai = 20000;
    public static void DelaiCourt() { delai = 4000; }
    public static bool EnAttente()
    {
        lock (lk) return Connecte && fichiers.Any(kv => (kv.Value.ContainsKey("etat") ? kv.Value["etat"] as string : "") == "attente");
    }

    public static void ToutEnvoyer()
    {
        List<string> noms;
        lock (lk) { noms = fichiers.Where(kv => (kv.Value.ContainsKey("etat") ? kv.Value["etat"] as string : "") == "attente").Select(kv => kv.Key).ToList(); }
        foreach (var n in noms) Envoyer(n, false);
    }

    // Envoie donnees\<nom>.json, sauf si le Nuage a reçu entre-temps une version faite ailleurs (conflit, sauf force).
    public static void Envoyer(string nom, bool force)
    {
        lock (envoiLk)
        {
            string file = Fichier(nom);
            if (!Connecte || file == null || !File.Exists(file)) return;
            byte[] local = File.ReadAllBytes(file), distant;
            bool queExemple;
            local = SansExemple(local, out queExemple);
            if (queExemple) { lock (lk) { var f = Fiche(nom); f["etat"] = "exemple"; f.Remove("erreur"); } return; }
            long tl = LireT(local), b;
            lock (lk) { Fiche(nom)["etat"] = "envoi"; if (!bases.TryGetValue(nom, out b)) b = -1; }
            int code = Http("GET", Dav(nom), null, null, true, out distant);
            if (code == 401) { Echec(nom, "Le Nuage a refusé l'accès : reconnecte-toi.", true); return; }
            if (code != 200 && code != 404) { Echec(nom, code == 0 ? "Pas de connexion à Internet : nouvel essai au prochain enregistrement." : "Le Nuage ne répond pas comme prévu (code " + code + ").", false); return; }
            long td = code == 200 ? LireT(distant) : -1;
            lock (lk) Fiche(nom)["distant"] = td;
            if (code == 200 && td == tl) { lock (lk) { bases[nom] = tl; Enregistrer(); Ok(nom); } return; }
            if (!force && code == 200 && td > b)
            {
                lock (lk) Fiche(nom)["etat"] = "conflit";
                return;
            }
            byte[] r;
            if (code == 404) Http("MKCOL", Dav(null), null, null, true, out r);
            int put = Http("PUT", Dav(nom), local, "application/json", true, out r);
            if (put >= 200 && put < 300) { lock (lk) { bases[nom] = tl; Fiche(nom)["distant"] = tl; Enregistrer(); Ok(nom); } }
            else Echec(nom, put == 0 ? "Pas de connexion à Internet : nouvel essai au prochain enregistrement." : "Envoi refusé par le Nuage (code " + put + ").", put == 401);
        }
    }
    // La classe d'exemple (noms inventés, "sample": true) ne part jamais dans le Nuage.
    // S'il n'y a qu'elle (premier lancement, ou « Tout effacer »), rien n'est envoyé : la copie du Nuage reste intacte.
    static byte[] SansExemple(byte[] json, out bool queExemple)
    {
        queExemple = false;
        try
        {
            var d = J.DeserializeObject(Encoding.UTF8.GetString(json)) as Dictionary<string, object>;
            if (d == null || !d.ContainsKey("classes") || !(d["classes"] is System.Collections.IEnumerable)) return json;
            var garder = new List<object>(); int exemples = 0;
            foreach (var o in (System.Collections.IEnumerable)d["classes"])
            {
                var c = o as Dictionary<string, object>; object s;
                if (c != null && c.TryGetValue("sample", out s) && s is bool && (bool)s) exemples++; else garder.Add(o);
            }
            if (exemples == 0) return json;
            if (garder.Count == 0) { queExemple = true; return json; }
            d["classes"] = garder.ToArray();
            object id;
            if (d.TryGetValue("classId", out id) && !garder.Any(o => { var c = o as Dictionary<string, object>; object x; return c != null && c.TryGetValue("id", out x) && Equals(x, id); }))
            {
                var c0 = garder[0] as Dictionary<string, object>; object x;
                d["classId"] = c0 != null && c0.TryGetValue("id", out x) ? x : null;
            }
            return new UTF8Encoding(false).GetBytes(J.Serialize(d));
        }
        catch { return json; }
    }

    static void Ok(string nom) { var f = Fiche(nom); f["etat"] = "ok"; f["quand"] = DateTime.UtcNow.ToString("o"); f.Remove("erreur"); }
    static void Echec(string nom, string msg, bool auth)
    {
        lock (lk) { var f = Fiche(nom); f["etat"] = "erreur"; f["erreur"] = msg; if (auth) { reconnecter = true; mdp = null; } }
    }

    // Contenu de la copie du Nuage (pour la récupérer), ou null.
    public static byte[] Telecharger(string nom, out int code)
    {
        byte[] d = null; code = Connecte ? Http("GET", Dav(nom), null, null, true, out d) : 0;
        if (code == 200) { lock (lk) Fiche(nom)["distant"] = LireT(d); return d; }
        return null;
    }

    // La version du Nuage a été reprise sur ce PC : elle devient la référence.
    public static void Adopter(string nom, long t) { lock (lk) { bases[nom] = t; Fiche(nom)["etat"] = "attente"; Enregistrer(); } }

    public static string Verifier(string nom)
    {
        int code; var d = Telecharger(nom, out code);
        long b;
        lock (lk)
        {
            if (!bases.TryGetValue(nom, out b)) b = -1;
            var o = new Dictionary<string, object>();
            o["code"] = code; o["distant"] = d == null ? -1 : LireT(d); o["base"] = b;
            return J.Serialize(o);
        }
    }
}

static class EnPlace
{
    static string FindBrowser()
    {
        var candidates = new List<string>();
        foreach (var sf in new[] { Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86, Environment.SpecialFolder.LocalApplicationData })
        {
            string b = Environment.GetFolderPath(sf);
            if (string.IsNullOrEmpty(b)) continue;
            candidates.Add(Path.Combine(b, @"Google\Chrome\Application\chrome.exe"));
            candidates.Add(Path.Combine(b, @"Microsoft\Edge\Application\msedge.exe"));
        }
        return candidates.FirstOrDefault(File.Exists);
    }
    // Le profil, les caches et les fichiers temporaires du navigateur suivent le support.
    static int Portable(int port)
    {
        string browser = FindBrowser();
        if (browser == null) { MessageBox.Show("Chrome ou Edge est nécessaire.", "En place !"); return 1; }
        string profile = Path.Combine(Paths.Root, ".session-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(profile);
            string url = "http://localhost:" + port + "/en-place/?session=" + Paths.Session;
            string privacy = browser.EndsWith("msedge.exe", StringComparison.OrdinalIgnoreCase) ? "--inprivate" : "--incognito";
            var start = new ProcessStartInfo(browser, "--user-data-dir=\"" + profile + "\" " + privacy +
                " --no-first-run --no-default-browser-check --disable-extensions --disable-sync --disable-background-mode" +
                " --disable-background-networking --disable-breakpad --disable-crash-reporter --start-maximized --app=\"" + url + "\"");
            start.UseShellExecute = false;
            start.EnvironmentVariables["TEMP"] = start.EnvironmentVariables["TMP"] = profile;
            using (var process = Process.Start(start))
            {
                process.WaitForExit();
                if (process.ExitCode != 0) throw new IOException("Le navigateur s’est arrêté. Vérifie que le dossier est accessible en écriture et que Chrome ou Edge est autorisé.");
            }
            return 0;
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "En place ! portable"); return 1; }
        finally
        {
            // Uniquement le répertoire aléatoire créé pour cette session.
            for (int i=0; i<10 && Directory.Exists(profile); i++)
            {
                try { Directory.Delete(profile,true); }
                catch { Thread.Sleep(150); }
            }
        }
    }

    static void Ouvrir(int port)
    {
        string url = "http://localhost:" + port + "/en-place/";
        try
        {
            string browser = FindBrowser();
            if (browser == null) Process.Start(url);
            else Process.Start(new ProcessStartInfo(browser, "--app=\"" + url + "\" --start-maximized") { UseShellExecute=false });
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "En place !"); }
    }

    // Si Applis Pro sert déjà cette appli (même dossier de données), on ouvre sa page au lieu de lancer un 2e serveur.
    static bool DejaServie(WebApp app)
    {
        var ecoute = new HashSet<int>();
        try { foreach (var ep in System.Net.NetworkInformation.IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners()) ecoute.Add(ep.Port); } catch { }
        for (int p = 8795; p < 8815; p++)
        {
            if (!ecoute.Contains(p)) continue;   // seulement les ports où un serveur écoute : instantané
            try
            {
                var r = (HttpWebRequest)WebRequest.Create("http://localhost:" + p + "/api/info?app=" + app.Id);
                r.Timeout = 400; r.ReadWriteTimeout = 400; r.Proxy = null;
                string txt; using (var resp = r.GetResponse()) using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8)) txt = sr.ReadToEnd();
                var d = new JavaScriptSerializer().DeserializeObject(txt) as Dictionary<string, object>;
                if (d == null || (d["app"] as string) != "applis-pro" || !string.Equals(d["donnees"] as string, app.Data, StringComparison.OrdinalIgnoreCase)) continue;
                Ouvrir(p);
                return true;
            }
            catch { }
        }
        return false;
    }

    static void TerminerEnvois()
    {
        bool reseau = false;
        try { reseau = System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable(); } catch { }
        if (reseau && Nuage.EnAttente())
        {
            Nuage.DelaiCourt();
            var t = new Thread(delegate () { try { Nuage.ToutEnvoyer(); } catch { } });
            t.IsBackground = true; t.Start();
            var sw = Stopwatch.StartNew();
            while (t.IsAlive && sw.ElapsedMilliseconds < 8000) { Application.DoEvents(); Thread.Sleep(50); }
        }
    }

    [STAThread]
    static int Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        string id = "ApplisPro-" + ((uint)Paths.Root.ToLowerInvariant().GetHashCode()).ToString("x");
        bool first;
        using (var mutex = new Mutex(true, id, out first))
        using (var signal = new EventWaitHandle(false, EventResetMode.AutoReset, id+"-show"))
        {
            bool test = args.Length >= 2 && args[0]=="--test";
            if (!first) { if (!test) { if (Paths.Portable) MessageBox.Show("En place ! est déjà ouvert.", "En place !"); else signal.Set(); } return test ? 2 : 0; }
            if (!test && !Paths.Portable && DejaServie(Registre.Web[0])) return 0;
            if (!Paths.Portable) Nuage.Charger();
            var server = new Server();
            if (!server.Start())
            {
                if (!test) MessageBox.Show("Le serveur local n’a pas pu démarrer. Ferme les autres copies et réessaie.", "En place !");
                return 1;
            }
            try
            {
                if (Paths.Portable && !test) return Portable(server.Port);
                using (var tray = new NotifyIcon())
                using (var icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath))
                using (var menu = new ContextMenuStrip())
                using (var timer = new System.Windows.Forms.Timer())
                {
                    tray.Icon=icon; tray.Text="En place !"; tray.ContextMenuStrip=menu;
                    tray.DoubleClick += delegate { Ouvrir(server.Port); };
                    menu.Items.Add("Ouvrir En place !", null, delegate { Ouvrir(server.Port); });
                    menu.Items.Add("Dossier des données", null, delegate {
                        try { Directory.CreateDirectory(Paths.Reglages); Process.Start(Paths.Reglages); }
                        catch (Exception ex) { MessageBox.Show(ex.Message, "En place !"); }
                    });
                    menu.Items.Add("Licence de la police", null, delegate { Process.Start("http://localhost:" + server.Port + "/en-place/polices/OFL.txt"); });
                    menu.Items.Add("Quitter", null, delegate { Application.ExitThread(); });
                    int seconds;
                    if (args.Length<3 || !int.TryParse(args[2],out seconds)) seconds=30;
                    var stop=DateTime.UtcNow.AddSeconds(Math.Min(300,Math.Max(1,seconds)));
                    timer.Interval=250;
                    timer.Tick += delegate {
                        if (test && DateTime.UtcNow>=stop) Application.ExitThread();
                        else if (signal.WaitOne(0) && !test) Ouvrir(server.Port);
                    };
                    if (test) File.WriteAllText(args[1],server.Port.ToString() + (Paths.Portable ? "?session=" + Paths.Session : ""));
                    else { tray.Visible=true; Ouvrir(server.Port); }
                    timer.Start();
                    Application.Run();
                    tray.Visible=false;
                }
            }
            finally { server.Stop(); if (!Paths.Portable) TerminerEnvois(); }
        }
        return 0;
    }
}
