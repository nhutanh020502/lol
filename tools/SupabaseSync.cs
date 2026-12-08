using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;
using SimpleJSON;
using UnityEngine;

namespace SupabaseSync
{
    public static class SyncClient
    {
        private static readonly string[] CandidateUrls = new string[]
        {
            "http://10.0.2.2:9001",
            "http://192.168.1.3:9001",
            "http://26.220.20.118:9001",
            "http://127.0.0.1:9001"
        };
        private static string _cachedUrl;

        public static void SetServerUrl(string url)
        {
            try
            {
                string clean = (url ?? "").Trim().TrimEnd('/');
                if (string.IsNullOrEmpty(clean)) return;
                if (!clean.StartsWith("http://") && !clean.StartsWith("https://"))
                    clean = "http://" + clean;
                _cachedUrl = clean;
                string dir = Application.persistentDataPath;
                if (!string.IsNullOrEmpty(dir))
                {
                    if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                    File.WriteAllText(Path.Combine(dir, "server_url.txt"), clean, Encoding.UTF8);
                }
            }
            catch { }
        }

        private static bool CheckHealth(string baseUrl)
        {
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(baseUrl + "/health");
                req.Method = "GET";
                req.Timeout = 1000;
                req.ReadWriteTimeout = 1000;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    return resp.StatusCode == HttpStatusCode.OK;
                }
            }
            catch
            {
                return false;
            }
        }

        public static string GetServerUrl(string savePath)
        {
            if (_cachedUrl != null) return _cachedUrl;
            try
            {
                string dir = !string.IsNullOrEmpty(savePath)
                    ? Path.GetDirectoryName(savePath)
                    : Application.persistentDataPath;
                if (!string.IsNullOrEmpty(dir))
                {
                    string cfg = Path.Combine(dir, "server_url.txt");
                    if (File.Exists(cfg))
                    {
                        string line = File.ReadAllText(cfg, Encoding.UTF8).Trim().TrimEnd('/');
                        if (!string.IsNullOrEmpty(line))
                        {
                            _cachedUrl = line;
                            return _cachedUrl;
                        }
                    }
                }
            }
            catch { }

            for (int i = 0; i < CandidateUrls.Length; i++)
            {
                if (CheckHealth(CandidateUrls[i]))
                {
                    _cachedUrl = CandidateUrls[i];
                    return _cachedUrl;
                }
            }
            return CandidateUrls[0];
        }

        public static string GetSaveFileName(string accountName)
        {
            string acc = string.IsNullOrEmpty(accountName) ? GetCurrentAccount() : accountName;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < acc.Length; i++)
            {
                char c = acc[i];
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_')
                    sb.Append(c);
                else
                    sb.Append('_');
            }
            if (sb.Length == 0) sb.Append("offline_player");
            return "lmht_offline_save_" + sb.ToString() + ".json";
        }

        public static string GetCurrentAccount()
        {
            return string.IsNullOrEmpty(AuthUI.CurrentAccount) ? "offline_player" : AuthUI.CurrentAccount;
        }

        private static string SafeAccount(string accountName)
        {
            string acc = string.IsNullOrEmpty(accountName) ? GetCurrentAccount() : accountName;
            return Uri.EscapeDataString(acc);
        }

        public static void SanitizeBrokenHeroes(object offlineServer)
        {
            // Remap Gnar skills 10494 (special_b) and 10496 (special_d) to valid clips in gnar01Animation.bundle
            try
            {
                Assembly[] asms = AppDomain.CurrentDomain.GetAssemblies();
                Assembly gameAsm = null;
                for (int i = 0; i < asms.Length; i++)
                {
                    if (asms[i].GetName().Name == "Assembly-CSharp") { gameAsm = asms[i]; break; }
                }
                if (gameAsm == null) return;
                Type scType = gameAsm.GetType("SkillConfig");
                if (scType == null) return;
                FieldInfo dicF = scType.GetField("dic", BindingFlags.Public | BindingFlags.Static);
                IDictionary dic = dicF != null ? (dicF.GetValue(null) as IDictionary) : null;
                if (dic == null) return;
                FieldInfo aniF = scType.GetField("skillAniName", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (aniF == null) return;
                if (dic.Contains(10494) && dic[10494] != null) aniF.SetValue(dic[10494], "attack");
                if (dic.Contains(10496) && dic[10496] != null) aniF.SetValue(dic[10496], "attack");
            }
            catch { }
        }

        public static void PrepareAccount(object offlineServer, string newAccount)
        {
            try
            {
                if (offlineServer == null || string.IsNullOrEmpty(newAccount)) return;
                Type t = offlineServer.GetType();
                FieldInfo initF = t.GetField("_initialized", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                FieldInfo accF = t.GetField("_accountName", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (initF == null || accF == null) return;
                bool isInit = (bool)initF.GetValue(offlineServer);
                string curAcc = accF.GetValue(offlineServer) as string;
                if (isInit && curAcc != newAccount)
                {
                    initF.SetValue(offlineServer, false);
                }
            }
            catch { }
        }

        public static void PullSave(string savePath, string accountName)
        {
            try
            {
                if (string.IsNullOrEmpty(savePath)) return;
                string url = GetServerUrl(savePath) + "/save?account=" + SafeAccount(accountName);
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "GET";
                req.Timeout = 1500;
                req.ReadWriteTimeout = 1500;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    if (resp.StatusCode == HttpStatusCode.OK)
                    {
                        using (Stream s = resp.GetResponseStream())
                        using (StreamReader sr = new StreamReader(s, Encoding.UTF8))
                        {
                            string json = sr.ReadToEnd();
                            if (!string.IsNullOrEmpty(json) && json.TrimStart().StartsWith("{"))
                            {
                                string dir = Path.GetDirectoryName(savePath);
                                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                                    Directory.CreateDirectory(dir);
                                File.WriteAllText(savePath, json, Encoding.UTF8);
                            }
                        }
                    }
                }
            }
            catch (WebException wex)
            {
                HttpWebResponse errResp = wex.Response as HttpWebResponse;
                if (errResp != null && errResp.StatusCode == HttpStatusCode.NotFound && !string.IsNullOrEmpty(accountName) && accountName != "offline_player")
                {
                    // Server is reachable and this new account has no save yet -> remove previous player's local cache
                    try
                    {
                        if (File.Exists(savePath)) File.Delete(savePath);
                    }
                    catch { }
                }
            }
            catch
            {
                // Fallback to local save file if offline or first login
            }
        }

        private static readonly object PushLock = new object();

        public static void PushSave(string savePath, string accountName)
        {
            try
            {
                if (string.IsNullOrEmpty(savePath) || !File.Exists(savePath)) return;
                string json = File.ReadAllText(savePath, Encoding.UTF8);
                if (string.IsNullOrEmpty(json)) return;
                string url = GetServerUrl(savePath) + "/save?account=" + SafeAccount(accountName);
                ThreadPool.QueueUserWorkItem(delegate
                {
                    lock (PushLock)
                    {
                        PostJson(url, json);
                    }
                });
            }
            catch { }
        }

        public static void LogAction(short opcode, string accountName)
        {
            if (opcode == 7) return; // skip periodic time-sync heartbeat
            try
            {
                string url = GetServerUrl(null) + "/action?account=" + SafeAccount(accountName) + "&opcode=" + opcode;
                string json = "{\"opcode\":" + opcode + "}";
                ThreadPool.QueueUserWorkItem(delegate
                {
                    PostJson(url, json);
                });
            }
            catch { }
        }

        public static string PostAuth(string endpoint, string account, string password, out int statusCode)
        {
            statusCode = 0;
            try
            {
                string url = GetServerUrl(null) + endpoint;
                string safeAcc = account.Replace("\\", "\\\\").Replace("\"", "\\\"");
                string safePwd = password.Replace("\\", "\\\\").Replace("\"", "\\\"");
                string json = "{\"account\":\"" + safeAcc + "\",\"password\":\"" + safePwd + "\"}";
                byte[] data = Encoding.UTF8.GetBytes(json);

                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "POST";
                req.ContentType = "application/json; charset=utf-8";
                req.ContentLength = data.Length;
                req.Timeout = 4000;
                req.ReadWriteTimeout = 4000;
                using (Stream s = req.GetRequestStream())
                {
                    s.Write(data, 0, data.Length);
                }
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    statusCode = (int)resp.StatusCode;
                    using (Stream rs = resp.GetResponseStream())
                    using (StreamReader sr = new StreamReader(rs, Encoding.UTF8))
                    {
                        return sr.ReadToEnd();
                    }
                }
            }
            catch (WebException wex)
            {
                HttpWebResponse errResp = wex.Response as HttpWebResponse;
                if (errResp != null)
                {
                    statusCode = (int)errResp.StatusCode;
                    try
                    {
                        using (Stream rs = errResp.GetResponseStream())
                        using (StreamReader sr = new StreamReader(rs, Encoding.UTF8))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                    catch { }
                }
                return "{\"ok\":false,\"error\":\"Khong ket noi duoc server (" + wex.Status + ")\"}";
            }
            catch (Exception ex)
            {
                return "{\"ok\":false,\"error\":\"" + ex.Message.Replace("\"", "'") + "\"}";
            }
        }

        private static void PostJson(string url, string json)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(json);
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "POST";
                req.ContentType = "application/json; charset=utf-8";
                req.ContentLength = data.Length;
                req.Timeout = 2000;
                req.ReadWriteTimeout = 2000;
                using (Stream s = req.GetRequestStream())
                {
                    s.Write(data, 0, data.Length);
                }
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse()) { }
            }
            catch { }
        }

        public static string HttpGet(string pathAndQuery, int timeoutMs)
        {
            try
            {
                string url = GetServerUrl(null) + pathAndQuery;
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "GET";
                req.Timeout = timeoutMs;
                req.ReadWriteTimeout = timeoutMs;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (Stream s = resp.GetResponseStream())
                using (StreamReader sr = new StreamReader(s, Encoding.UTF8))
                {
                    return sr.ReadToEnd();
                }
            }
            catch
            {
                return null;
            }
        }

        public static string HttpPost(string pathAndQuery, string json, int timeoutMs)
        {
            try
            {
                string url = GetServerUrl(null) + pathAndQuery;
                byte[] data = Encoding.UTF8.GetBytes(json ?? "{}");
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "POST";
                req.ContentType = "application/json; charset=utf-8";
                req.ContentLength = data.Length;
                req.Timeout = timeoutMs;
                req.ReadWriteTimeout = timeoutMs;
                using (Stream s = req.GetRequestStream())
                {
                    s.Write(data, 0, data.Length);
                }
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (Stream rs = resp.GetResponseStream())
                using (StreamReader sr = new StreamReader(rs, Encoding.UTF8))
                {
                    return sr.ReadToEnd();
                }
            }
            catch
            {
                return null;
            }
        }
    }

    public static class AuthUI
    {
        public static volatile bool IsAuthenticated = false;
        public static volatile bool IsOpen = false;
        public static volatile string CurrentAccount = "";

        private static int _tab = 0; // 0 = Login, 1 = Register
        private static string _username = "";
        private static string _password = "";
        private static string _confirm = "";
        private static string _serverInput = "";
        private static bool _showServerEdit = false;
        private static volatile string _status = "";
        private static volatile bool _statusOk = false;
        private static volatile bool _busy = false;
        private static bool _loadedPrefill = false;

        private static object _pendingMgr = null;
        private static volatile bool _triggerLoginGame = false;

        private static bool _stylesReady = false;
        private static Texture2D _texDim;
        private static Texture2D _texPanel;
        private static Texture2D _texBorder;
        private static Texture2D _texTabOn;
        private static Texture2D _texTabOff;
        private static Texture2D _texInput;
        private static Texture2D _texBtnGold;
        private static Texture2D _texBtnGray;

        private static GUIStyle _titleStyle;
        private static GUIStyle _labelStyle;
        private static GUIStyle _inputStyle;
        private static GUIStyle _tabOnStyle;
        private static GUIStyle _tabOffStyle;
        private static GUIStyle _btnGoldStyle;
        private static GUIStyle _btnGrayStyle;
        private static GUIStyle _statusStyle;

        public static bool IsBlockingInput()
        {
            return IsOpen || BattleSpeedUI.IsBlockingInput();
        }

        public static bool HandleOnLoginServer(object mgr)
        {
            EnsurePrefill();
            if (IsAuthenticated) return true;
            _pendingMgr = mgr;
            IsOpen = true;
            return false;
        }

        private static void EnsurePrefill()
        {
            if (_loadedPrefill) return;
            _loadedPrefill = true;
            try
            {
                string sessPath = Path.Combine(Application.persistentDataPath, "auth_session.txt");
                if (File.Exists(sessPath))
                {
                    string raw = File.ReadAllText(sessPath, Encoding.UTF8).Trim();
                    if (!string.IsNullOrEmpty(raw))
                    {
                        string decoded = Encoding.UTF8.GetString(Convert.FromBase64String(raw));
                        int sep = decoded.IndexOf('\n');
                        if (sep > 0)
                        {
                            string acc = decoded.Substring(0, sep).Trim();
                            string pwd = decoded.Substring(sep + 1);
                            if (!string.IsNullOrEmpty(acc))
                            {
                                _username = acc;
                                _password = pwd;
                                CurrentAccount = acc;
                                IsAuthenticated = true;
                                return;
                            }
                        }
                    }
                }
                string path = Path.Combine(Application.persistentDataPath, "last_account.txt");
                if (File.Exists(path))
                {
                    string saved = File.ReadAllText(path, Encoding.UTF8).Trim();
                    if (!string.IsNullOrEmpty(saved)) _username = saved;
                }
            }
            catch { }
        }

        private static void SaveLastAccount(string acc)
        {
            try
            {
                string path = Path.Combine(Application.persistentDataPath, "last_account.txt");
                File.WriteAllText(path, acc, Encoding.UTF8);
            }
            catch { }
        }

        public static void SaveSession(string acc, string pwd)
        {
            try
            {
                SaveLastAccount(acc);
                string sessPath = Path.Combine(Application.persistentDataPath, "auth_session.txt");
                string b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(acc + "\n" + (pwd ?? "")));
                File.WriteAllText(sessPath, b64, Encoding.UTF8);
            }
            catch { }
        }

        public static void ClearSession()
        {
            try
            {
                string sessPath = Path.Combine(Application.persistentDataPath, "auth_session.txt");
                if (File.Exists(sessPath)) File.Delete(sessPath);
            }
            catch { }
        }

        private static Texture2D MakeTex(Color col)
        {
            Texture2D t = new Texture2D(1, 1);
            t.SetPixel(0, 0, col);
            t.Apply();
            return t;
        }

        private static void EnsureStyles()
        {
            if (_stylesReady) return;
            _stylesReady = true;

            _texDim = MakeTex(new Color(0.02f, 0.03f, 0.06f, 0.78f));
            _texPanel = MakeTex(new Color(0.08f, 0.11f, 0.18f, 0.98f));
            _texBorder = MakeTex(new Color(0.84f, 0.66f, 0.25f, 0.95f));
            _texTabOn = MakeTex(new Color(0.82f, 0.62f, 0.20f, 1f));
            _texTabOff = MakeTex(new Color(0.14f, 0.18f, 0.27f, 1f));
            _texInput = MakeTex(new Color(0.05f, 0.07f, 0.12f, 1f));
            _texBtnGold = MakeTex(new Color(0.86f, 0.65f, 0.18f, 1f));
            _texBtnGray = MakeTex(new Color(0.22f, 0.26f, 0.35f, 1f));

            _titleStyle = new GUIStyle(GUI.skin.label);
            _titleStyle.fontSize = 22;
            _titleStyle.fontStyle = FontStyle.Bold;
            _titleStyle.alignment = TextAnchor.MiddleCenter;
            _titleStyle.normal.textColor = new Color(0.98f, 0.84f, 0.42f, 1f);

            _labelStyle = new GUIStyle(GUI.skin.label);
            _labelStyle.fontSize = 15;
            _labelStyle.fontStyle = FontStyle.Bold;
            _labelStyle.normal.textColor = new Color(0.86f, 0.90f, 0.96f, 1f);

            _inputStyle = new GUIStyle(GUI.skin.textField);
            _inputStyle.fontSize = 17;
            _inputStyle.alignment = TextAnchor.MiddleLeft;
            _inputStyle.padding = new RectOffset(10, 10, 6, 6);
            _inputStyle.normal.background = _texInput;
            _inputStyle.focused.background = _texInput;
            _inputStyle.normal.textColor = Color.white;
            _inputStyle.focused.textColor = Color.white;

            _tabOnStyle = new GUIStyle(GUI.skin.button);
            _tabOnStyle.fontSize = 16;
            _tabOnStyle.fontStyle = FontStyle.Bold;
            _tabOnStyle.normal.background = _texTabOn;
            _tabOnStyle.hover.background = _texTabOn;
            _tabOnStyle.normal.textColor = new Color(0.08f, 0.08f, 0.10f, 1f);

            _tabOffStyle = new GUIStyle(GUI.skin.button);
            _tabOffStyle.fontSize = 16;
            _tabOffStyle.fontStyle = FontStyle.Bold;
            _tabOffStyle.normal.background = _texTabOff;
            _tabOffStyle.hover.background = _texTabOff;
            _tabOffStyle.normal.textColor = new Color(0.75f, 0.80f, 0.88f, 1f);

            _btnGoldStyle = new GUIStyle(GUI.skin.button);
            _btnGoldStyle.fontSize = 17;
            _btnGoldStyle.fontStyle = FontStyle.Bold;
            _btnGoldStyle.normal.background = _texBtnGold;
            _btnGoldStyle.hover.background = _texBtnGold;
            _btnGoldStyle.normal.textColor = new Color(0.08f, 0.08f, 0.10f, 1f);

            _btnGrayStyle = new GUIStyle(GUI.skin.button);
            _btnGrayStyle.fontSize = 14;
            _btnGrayStyle.fontStyle = FontStyle.Bold;
            _btnGrayStyle.normal.background = _texBtnGray;
            _btnGrayStyle.hover.background = _texBtnGray;
            _btnGrayStyle.normal.textColor = new Color(0.85f, 0.88f, 0.94f, 1f);

            _statusStyle = new GUIStyle(GUI.skin.label);
            _statusStyle.fontSize = 14;
            _statusStyle.fontStyle = FontStyle.Bold;
            _statusStyle.alignment = TextAnchor.MiddleCenter;
            _statusStyle.wordWrap = true;
        }

        private static string ExtractJsonError(string resp)
        {
            if (string.IsNullOrEmpty(resp)) return "Loi ket noi server";
            int idx = resp.IndexOf("\"error\"");
            if (idx < 0) return "Loi khong xac dinh";
            int colon = resp.IndexOf(':', idx);
            if (colon < 0) return "Loi khong xac dinh";
            int q1 = resp.IndexOf('"', colon + 1);
            if (q1 < 0) return "Loi khong xac dinh";
            int q2 = resp.IndexOf('"', q1 + 1);
            if (q2 < 0) return "Loi khong xac dinh";
            return resp.Substring(q1 + 1, q2 - q1 - 1);
        }

        private static void SubmitAuth(bool isRegister)
        {
            string acc = (_username ?? "").Trim();
            string pwd = _password ?? "";
            string cfm = _confirm ?? "";

            if (acc.Length < 3 || acc.Length > 24)
            {
                _statusOk = false;
                _status = "Tai khoan phai tu 3 - 24 ky tu (chu, so, _)";
                return;
            }
            if (pwd.Length < 4)
            {
                _statusOk = false;
                _status = "Mat khau toi thieu 4 ky tu";
                return;
            }
            if (isRegister && pwd != cfm)
            {
                _statusOk = false;
                _status = "Mat khau nhap lai khong khop";
                return;
            }

            _busy = true;
            _statusOk = true;
            _status = "Dang ket noi server...";

            string endpoint = isRegister ? "/auth/register" : "/auth/login";
            ThreadPool.QueueUserWorkItem(delegate
            {
                int code;
                string resp = SyncClient.PostAuth(endpoint, acc, pwd, out code);
                if (code == 200 && resp.Replace(" ", "").Contains("\"ok\":true"))
                {
                    CurrentAccount = acc;
                    SaveSession(acc, pwd);
                    IsAuthenticated = true;
                    _statusOk = true;
                    _status = "Thanh cong! Dang vao game...";
                    IsOpen = false;
                    _triggerLoginGame = true;
                }
                else
                {
                    _statusOk = false;
                    _status = ExtractJsonError(resp);
                }
                _busy = false;
            });
        }

        private static void CompletePendingLogin()
        {
            _triggerLoginGame = false;
            object mgr = _pendingMgr;
            _pendingMgr = null;
            if (mgr == null) return;

            try
            {
                Type t = mgr.GetType();
                Type baseType = t.BaseType;
                while (baseType != null && baseType.Name != "BasePlatFunc")
                {
                    baseType = baseType.BaseType;
                }
                Type targetType = baseType ?? t;

                FieldInfo uidField = targetType.GetField("uid", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (uidField != null) uidField.SetValue(mgr, SyncClient.GetCurrentAccount());

                FieldInfo loginedField = targetType.GetField("_isLogined", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (loginedField != null) loginedField.SetValue(mgr, true);

                MethodInfo loginMethod = t.GetMethod("LoginGame", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (loginMethod != null) loginMethod.Invoke(mgr, null);
            }
            catch (Exception ex)
            {
                _statusOk = false;
                _status = "Loi vao game: " + ex.Message;
                IsOpen = true;
            }
        }

        public static void Draw()
        {
            EnsurePrefill();
            ScreenResponsive.Tick();
            BattleSpeedUI.Draw();
            BattleSpeedUI.DrawLoginSwitchButton();
            if (_triggerLoginGame)
            {
                CompletePendingLogin();
            }
            if (!IsOpen) return;

            EnsureStyles();
            EnsurePrefill();

            Matrix4x4 prevMatrix = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            if (scale <= 0.01f) scale = 1f;
            float virtW = Screen.width / scale;
            float virtH = Screen.height / scale;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));

            GUI.DrawTexture(new Rect(0, 0, virtW, virtH), _texDim);

            float w = Mathf.Min(480f, virtW - 40f);
            float extraH = _showServerEdit ? 66f : 0f;
            float h = ((_tab == 1) ? 430f : 365f) + extraH;
            float x = (virtW - w) * 0.5f;
            float y = Mathf.Max(18f, (virtH - h) * 0.25f);

            // Gold border + dark panel
            GUI.DrawTexture(new Rect(x - 2, y - 2, w + 4, h + 4), _texBorder);
            GUI.DrawTexture(new Rect(x, y, w, h), _texPanel);

            float pad = 28f;
            float cx = x + pad;
            float cw = w - pad * 2f;
            float cy = y + 18f;

            GUI.Label(new Rect(cx, cy, cw - 68f, 34), "LMHT MOBILE - TAI KHOAN", _titleStyle);
            if (GUI.Button(new Rect(cx + cw - 64f, cy + 3f, 64f, 28f), "Server", _btnGrayStyle) && !_busy)
            {
                _showServerEdit = !_showServerEdit;
                if (_showServerEdit && string.IsNullOrEmpty(_serverInput))
                    _serverInput = SyncClient.GetServerUrl(null);
            }
            cy += 44f;

            if (_showServerEdit)
            {
                GUI.Label(new Rect(cx, cy, cw, 20), "Dia chi Server (VD: http://ip:9001):", _labelStyle);
                cy += 22f;
                _serverInput = GUI.TextField(new Rect(cx, cy, cw - 74f, 32f), _serverInput ?? "", 120, _inputStyle);
                if (GUI.Button(new Rect(cx + cw - 68f, cy, 68f, 32f), "Luu", _btnGoldStyle))
                {
                    SyncClient.SetServerUrl(_serverInput);
                    _showServerEdit = false;
                    _statusOk = true;
                    _status = "Da luu server: " + SyncClient.GetServerUrl(null);
                }
                cy += 42f;
            }

            // Tabs
            float half = (cw - 10f) * 0.5f;
            if (GUI.Button(new Rect(cx, cy, half, 38), "DANG NHAP", _tab == 0 ? _tabOnStyle : _tabOffStyle) && !_busy)
            {
                _tab = 0;
                _status = "";
            }
            if (GUI.Button(new Rect(cx + half + 10f, cy, half, 38), "DANG KY", _tab == 1 ? _tabOnStyle : _tabOffStyle) && !_busy)
            {
                _tab = 1;
                _status = "";
            }
            cy += 52f;

            // Username
            GUI.Label(new Rect(cx, cy, cw, 22), "Tai khoan:", _labelStyle);
            cy += 24f;
            _username = GUI.TextField(new Rect(cx, cy, cw, 36), _username ?? "", 24, _inputStyle);
            cy += 46f;

            // Password
            GUI.Label(new Rect(cx, cy, cw, 22), "Mat khau:", _labelStyle);
            cy += 24f;
            _password = GUI.PasswordField(new Rect(cx, cy, cw, 36), _password ?? "", '*', 32, _inputStyle);
            cy += 46f;

            // Confirm Password (Register)
            if (_tab == 1)
            {
                GUI.Label(new Rect(cx, cy, cw, 22), "Nhap lai mat khau:", _labelStyle);
                cy += 24f;
                _confirm = GUI.PasswordField(new Rect(cx, cy, cw, 36), _confirm ?? "", '*', 32, _inputStyle);
                cy += 46f;
            }

            // Status message
            if (!string.IsNullOrEmpty(_status))
            {
                _statusStyle.normal.textColor = _statusOk
                    ? new Color(0.35f, 0.92f, 0.55f, 1f)
                    : new Color(1f, 0.42f, 0.42f, 1f);
                GUI.Label(new Rect(cx, cy - 4, cw, 26), _status, _statusStyle);
            }
            cy += 28f;

            // Submit + Offline fallback buttons
            float mainW = cw * 0.65f;
            float offW = cw - mainW - 10f;
            string btnText = _busy ? "DANG XU LY..." : (_tab == 1 ? "TAO TAI KHOAN" : "DANG NHAP");
            if (GUI.Button(new Rect(cx, cy, mainW, 42), btnText, _btnGoldStyle) && !_busy)
            {
                SubmitAuth(_tab == 1);
            }
            if (GUI.Button(new Rect(cx + mainW + 10f, cy, offW, 42), "CHOI OFFLINE", _btnGrayStyle) && !_busy)
            {
                CurrentAccount = "offline_player";
                IsAuthenticated = true;
                IsOpen = false;
                _triggerLoginGame = true;
            }

            GUI.matrix = prevMatrix;
        }
    }

    public static class ScreenResponsive
    {
        private static float _nextCheckTime = 0f;
        private static int _lastW = 0;
        private static int _lastH = 0;
        private static bool _gnarHidden = false;
        private static readonly Dictionary<int, int> BaseHeights = new Dictionary<int, int>();
        private static readonly Dictionary<int, Vector3> BaseBgScales = new Dictionary<int, Vector3>();

        private static Type _uiRootType;
        private static Type _uiViewportType;
        private static Type _uiTextureType;
        private static Type _uiSpriteType;
        private static bool _typesResolved = false;

        private static void ResolveTypes()
        {
            if (_typesResolved) return;
            _typesResolved = true;
            Assembly[] asms = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < asms.Length; i++)
            {
                if (_uiRootType == null) _uiRootType = asms[i].GetType("UIRoot");
                if (_uiViewportType == null) _uiViewportType = asms[i].GetType("UIViewport");
                if (_uiTextureType == null) _uiTextureType = asms[i].GetType("UITexture");
                if (_uiSpriteType == null) _uiSpriteType = asms[i].GetType("UISprite");
            }
        }

        public static void Tick()
        {
            if (Application.targetFrameRate != 60) Application.targetFrameRate = 60;
            if (QualitySettings.vSyncCount != 0) QualitySettings.vSyncCount = 0;
            if (!_gnarHidden)
            {
                try
                {
                    ResolveTypes();
                    SyncClient.SanitizeBrokenHeroes(null);
                    _gnarHidden = true;
                }
                catch { }
            }

            float now = Time.realtimeSinceStartup;
            if (Screen.width == _lastW && Screen.height == _lastH && now < _nextCheckTime)
                return;
            _lastW = Screen.width;
            _lastH = Screen.height;
            _nextCheckTime = now + 0.5f;

            try
            {
                ResolveTypes();
                FixCameras();
                FixUIRoots();
            }
            catch { }
        }

        private static void FixCameras()
        {
            Camera[] cams = Camera.allCameras;
            for (int i = 0; i < cams.Length; i++)
            {
                Camera cam = cams[i];
                if (cam == null) continue;
                if (_uiViewportType != null && cam.GetComponent(_uiViewportType) != null)
                    continue;

                Rect r = cam.rect;
                if (r.x > 0.001f || r.y > 0.001f || r.width < 0.999f || r.height < 0.999f)
                {
                    cam.rect = new Rect(0f, 0f, 1f, 1f);
                }
            }
        }

        private static void FixUIRoots()
        {
            if (_uiRootType == null || Screen.height <= 0) return;
            PropertyInfo listProp = _uiRootType.GetProperty("list", BindingFlags.Public | BindingFlags.Static);
            if (listProp == null) return;
            IList roots = listProp.GetValue(null, null) as IList;
            if (roots == null) return;

            float screenAspect = (float)Screen.width / (float)Screen.height;
            const float refAspect = 16f / 9f;

            FieldInfo manualHeightField = _uiRootType.GetField("manualHeight", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            FieldInfo scalingField = _uiRootType.GetField("scalingStyle", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            PropertyInfo activeHeightProp = _uiRootType.GetProperty("activeHeight", BindingFlags.Public | BindingFlags.Instance);

            for (int i = 0; i < roots.Count; i++)
            {
                Component root = roots[i] as Component;
                if (root == null) continue;
                int id = root.GetInstanceID();

                if (scalingField != null)
                {
                    // Set Scaling.FixedSize (1) so all screens scale consistently
                    scalingField.SetValue(root, Enum.ToObject(scalingField.FieldType, 1));
                }

                if (manualHeightField != null)
                {
                    int curManual = (int)manualHeightField.GetValue(root);
                    if (!BaseHeights.ContainsKey(id))
                        BaseHeights[id] = curManual > 0 ? curManual : 640;

                    int baseH = BaseHeights[id];
                    int targetH = (screenAspect < refAspect)
                        ? Mathf.RoundToInt(baseH * (refAspect / screenAspect))
                        : baseH;

                    if (curManual != targetH)
                        manualHeightField.SetValue(root, targetH);
                }

                int activeH = activeHeightProp != null ? (int)activeHeightProp.GetValue(root, null) : 640;
                float activeW = activeH * screenAspect;
                FixBackgroundWidgets(root, activeW, (float)activeH);
            }
        }

        private static void FixBackgroundWidgets(Component root, float activeW, float activeH)
        {
            if (_uiTextureType != null)
            {
                Component[] texs = root.GetComponentsInChildren(_uiTextureType, false);
                ScaleCoverWidgets(texs, activeW, activeH);
            }
            if (_uiSpriteType != null)
            {
                Component[] sprites = root.GetComponentsInChildren(_uiSpriteType, false);
                ScaleCoverWidgets(sprites, activeW, activeH);
            }
        }

        private static void ScaleCoverWidgets(Component[] widgets, float activeW, float activeH)
        {
            if (widgets == null) return;
            for (int i = 0; i < widgets.Length; i++)
            {
                Component w = widgets[i];
                if (w == null) continue;
                string n = w.name.ToLower();
                if (n.IndexOf("bg") < 0 && n.IndexOf("back") < 0) continue;

                Transform tr = w.transform;
                int id = w.GetInstanceID();
                if (!BaseBgScales.ContainsKey(id))
                    BaseBgScales[id] = tr.localScale;

                Vector3 baseScale = BaseBgScales[id];
                // Only adjust full-screen background panels (not modal/popup backgrounds)
                float bw = Mathf.Abs(baseScale.x);
                float bh = Mathf.Abs(baseScale.y);
                if (bw >= activeW * 0.85f && bh >= activeH * 0.80f)
                {
                    float factor = Mathf.Max(activeW / bw, activeH / bh);
                    if (factor > 1.0f)
                    {
                        tr.localScale = new Vector3(baseScale.x * factor, baseScale.y * factor, baseScale.z);
                    }
                }
            }
        }
    }

    public static class FeatureHandlers
    {
        private static Assembly _gameAsm;
        private static int _bossBoostLv = 0;
        private static int _goldBoostCount = 0;
        private static long _lastBoostTime = 0;
        private static long _lastBattleTime = 0;
        private static readonly Dictionary<string, bool> UsedCodes = new Dictionary<string, bool>();

        private static Assembly GameAsm
        {
            get
            {
                if (_gameAsm == null)
                {
                    Assembly[] asms = AppDomain.CurrentDomain.GetAssemblies();
                    for (int i = 0; i < asms.Length; i++)
                    {
                        if (asms[i].GetName().Name == "Assembly-CSharp")
                        {
                            _gameAsm = asms[i];
                            break;
                        }
                    }
                }
                return _gameAsm;
            }
        }

        private static object NewObj(string typeName)
        {
            Type t = GameAsm != null ? GameAsm.GetType(typeName) : null;
            return t != null ? Activator.CreateInstance(t) : null;
        }

        private static Array NewArr(string typeName, int len)
        {
            Type t = GameAsm != null ? GameAsm.GetType(typeName) : null;
            return t != null ? Array.CreateInstance(t, len) : null;
        }

        private static void SetF(object obj, string field, object val)
        {
            if (obj == null) return;
            FieldInfo f = obj.GetType().GetField(field, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (f != null) f.SetValue(obj, val);
        }

        private static object GetF(object obj, string field)
        {
            if (obj == null) return null;
            FieldInfo f = obj.GetType().GetField(field, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            return f != null ? f.GetValue(obj) : null;
        }

        private static object CallM(object obj, string method, params object[] args)
        {
            if (obj == null) return null;
            MethodInfo m = obj.GetType().GetMethod(method, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            return m != null ? m.Invoke(obj, args) : null;
        }

        private static string EscJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", " ");
        }

        private static long NowMs()
        {
            return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
        }

        private static string GetPlayerName(object srv)
        {
            object v = GetF(srv, "_playerName");
            string s = v != null ? v.ToString() : "";
            return string.IsNullOrEmpty(s) ? SyncClient.GetCurrentAccount() : s;
        }

        private static int GetPlayerLv(object srv)
        {
            object v = CallM(srv, "get_CurrentLevel");
            return v is int ? (int)v : 1;
        }

        private static string GetPlayerIcon(object srv)
        {
            object v = GetF(srv, "_playerIcon");
            return v != null ? v.ToString() : "";
        }

        public static bool TryHandle(short opcode, object[] args, object client, object offlineServer)
        {
            try
            {
                if (opcode == 503) // pvpGetTops -> Real Supabase leaderboard
                {
                    if (HandleArenaTops(client, offlineServer)) return true;
                    return false;
                }
                if (opcode == 1400)
                {
                    int ch = (args != null && args.Length > 0 && args[0] is int) ? (int)args[0] : 0;
                    string resp = SyncClient.HttpGet("/chat?channel=" + ch, 2000);
                    if (!string.IsNullOrEmpty(resp)) DispatchChatList(resp, client);
                    return true;
                }
                if (opcode == 1401)
                {
                    int ch = (args != null && args.Length > 0 && args[0] is int) ? (int)args[0] : 0;
                    string content = (args != null && args.Length > 1 && args[1] != null) ? args[1].ToString().Trim() : "";
                    if (string.IsNullOrEmpty(content)) return true;
                    string body = "{\"channelId\":" + ch
                        + ",\"account\":\"" + EscJson(SyncClient.GetCurrentAccount())
                        + "\",\"name\":\"" + EscJson(GetPlayerName(offlineServer))
                        + "\",\"lv\":" + GetPlayerLv(offlineServer)
                        + ",\"icon\":\"" + EscJson(GetPlayerIcon(offlineServer))
                        + "\",\"content\":\"" + EscJson(content) + "\"}";
                    string resp = SyncClient.HttpPost("/chat", body, 2500);
                    if (!string.IsNullOrEmpty(resp)) DispatchChatList(resp, client);
                    CallM(client, "PlayerUpdateChatCount", 1, NowMs());
                    return true;
                }
                if (opcode == 1603)
                {
                    HandleBossInfo(client, offlineServer);
                    return true;
                }
                if (opcode == 1600)
                {
                    HandleBossAttack(args, client, offlineServer);
                    return true;
                }
                if (opcode == 1601)
                {
                    if (_bossBoostLv >= 10)
                    {
                        CallM(client, "PlayerError", "Da dat cap co vu toi da (Lv.10)!");
                        return true;
                    }
                    bool useGold = (args != null && args.Length > 0 && args[0] is bool) ? (bool)args[0] : false;
                    _bossBoostLv++;
                    if (useGold) _goldBoostCount++;
                    _lastBoostTime = NowMs();
                    CallM(client, "BossBoost", _bossBoostLv, _lastBoostTime, _goldBoostCount);
                    return true;
                }
                if (opcode == 1602)
                {
                    _lastBattleTime = 0;
                    CallM(client, "BossRevive");
                    return true;
                }
                if (opcode == 1200)
                {
                    string code = (args != null && args.Length > 0 && args[0] != null) ? args[0].ToString().Trim().ToUpper() : "";
                    if ((code == "TANTHU" || code == "VIP999" || code == "LMHT2026") && !UsedCodes.ContainsKey(code))
                    {
                        UsedCodes[code] = true;
                        CallM(offlineServer, "AdminRun", "addgold 2000");
                        CallM(offlineServer, "AdminRun", "addcoin 100000");
                        CallM(offlineServer, "SaveState");
                        CallM(client, "PlayerError", "Nhan qua Giftcode " + code + " thanh cong (+2000 KC, +100K Vang)!");
                    }
                    else
                    {
                        CallM(client, "PlayerError", "Giftcode khong hop le hoac da su dung!");
                    }
                    return true;
                }
                if (opcode == 1300)
                {
                    CallM(offlineServer, "AdminRun", "addgold 1000");
                    CallM(offlineServer, "SaveState");
                    CallM(client, "PlayerError", "Da nhan goi ho tro (+1000 KC)!");
                    return true;
                }
            }
            catch { }
            return false;
        }

        private static bool HandleArenaTops(object client, object srv)
        {
            string resp = SyncClient.HttpGet("/arena/tops", 2000);
            if (string.IsNullOrEmpty(resp)) return false;
            JSONNode root = JSON.Parse(resp);
            JSONArray arrNode = root != null ? root["tops"].AsArray : null;
            int n = arrNode != null ? arrNode.Count : 0;
            if (n <= 0) return false;

            Array wraps = NewArr("ArenaWrap", n);
            if (wraps == null) return false;
            MethodInfo buildRobots = srv != null
                ? srv.GetType().GetMethod("BuildRobotHeroWraps", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                : null;

            for (int i = 0; i < n; i++)
            {
                JSONNode item = arrNode[i];
                object aw = NewObj("ArenaWrap");
                SetF(aw, "uid", 5000L + i);
                SetF(aw, "name", item["name"].Value);
                SetF(aw, "icon", item["icon"].Value);
                SetF(aw, "level", item["level"].AsInt);
                SetF(aw, "rank", item["rank"].AsInt);
                SetF(aw, "maxRank", item["rank"].AsInt);
                SetF(aw, "win", 10);
                SetF(aw, "total", 12);

                JSONArray hArr = item["heroIds"].AsArray;
                int[] hIds = new int[hArr != null ? hArr.Count : 0];
                for (int k = 0; k < hIds.Length; k++) hIds[k] = hArr[k].AsInt;
                object heroWraps = (buildRobots != null && hIds.Length > 0)
                    ? buildRobots.Invoke(srv, new object[] { hIds })
                    : NewArr("HeroWrap", 0);
                SetF(aw, "heros", heroWraps);
                wraps.SetValue(aw, i);
            }

            CallM(client, "ArenaTops", wraps);
            CallM(srv, "HideConnecting");
            return true;
        }

        private static void DispatchChatList(string resp, object client)
        {
            if (string.IsNullOrEmpty(resp))
            {
                Array empty = NewArr("MessageWrap", 0);
                if (empty != null) CallM(client, "PostChatMessage", empty);
                return;
            }
            JSONNode root = JSON.Parse(resp);
            JSONArray arrNode = root != null ? root["messages"].AsArray : null;
            int n = arrNode != null ? arrNode.Count : 0;
            Array wraps = NewArr("MessageWrap", n);
            if (wraps == null) return;
            for (int i = 0; i < n; i++)
            {
                JSONNode m = arrNode[i];
                object w = NewObj("MessageWrap");
                SetF(w, "channelId", m["channelId"].AsInt);
                SetF(w, "name", m["name"].Value);
                SetF(w, "lv", m["lv"].AsInt);
                SetF(w, "icon", m["icon"].Value);
                SetF(w, "content", m["content"].Value);
                SetF(w, "time", (long)m["time"].AsDouble);
                wraps.SetValue(w, i);
            }
            CallM(client, "PostChatMessage", wraps);
        }

        private static object BuildDamWrap(int rank, string name, int lv, string icon, double damage)
        {
            object d = NewObj("BossDamWrap");
            SetF(d, "rank", rank);
            SetF(d, "playerUID", 1000L + rank);
            SetF(d, "playerLv", lv);
            SetF(d, "playerName", name);
            SetF(d, "playerIcon", icon);
            SetF(d, "figureID", 1001);
            SetF(d, "damage", damage);
            SetF(d, "skinIdx", 0);
            return d;
        }

        private static void HandleBossInfo(object client, object srv)
        {
            string resp = SyncClient.HttpGet("/boss?account=" + Uri.EscapeDataString(SyncClient.GetCurrentAccount()), 2000);
            JSONNode root = !string.IsNullOrEmpty(resp) ? JSON.Parse(resp) : null;
            object wrap = NewObj("BossWrap");
            if (wrap == null) return;

            int bossLv = root != null && root["bossLv"].AsInt > 0 ? root["bossLv"].AsInt : 1;
            double bossHp = root != null && root["bossHP"].AsDouble > 0 ? root["bossHP"].AsDouble : 5000000.0;
            string killerName = root != null ? root["killerName"].Value : "";
            double myDam = root != null ? root["myDamage"].AsDouble : 0.0;
            int myRank = root != null ? root["myRank"].AsInt : 0;
            int atkCnt = root != null ? root["attackCount"].AsInt : 0;

            JSONArray topArr = root != null ? root["topTen"].AsArray : null;
            int tn = topArr != null ? topArr.Count : 0;
            Array topTen = NewArr("BossDamWrap", tn);
            for (int i = 0; i < tn; i++)
            {
                JSONNode t = topArr[i];
                topTen.SetValue(BuildDamWrap(t["rank"].AsInt, t["name"].Value, t["lv"].AsInt, t["icon"].Value, t["damage"].AsDouble), i);
            }

            SetF(wrap, "bossLv", bossLv);
            SetF(wrap, "bossHP", bossHp);
            SetF(wrap, "bossStarted", true);
            SetF(wrap, "killer", string.IsNullOrEmpty(killerName) ? null : BuildDamWrap(1, killerName, 1, "", 0));
            SetF(wrap, "topTen", topTen);
            SetF(wrap, "boostLv", _bossBoostLv);
            SetF(wrap, "lastBoostTime", _lastBoostTime);
            SetF(wrap, "lastBattleTime", _lastBattleTime);
            SetF(wrap, "goldBoostCount", _goldBoostCount);
            SetF(wrap, "damage", myDam);
            SetF(wrap, "rank", myRank);
            SetF(wrap, "attackCount", atkCnt);

            CallM(client, "BossUpdateInfo", wrap);
        }

        private static double GetHeroMaxHp(long huid)
        {
            try
            {
                if (GameAsm == null) return 1000.0;
                Type appType = GameAsm.GetType("App");
                if (appType == null) return 1000.0;
                PropertyInfo propP = appType.GetProperty("Prop", BindingFlags.Public | BindingFlags.Static);
                object propMgr = propP != null ? propP.GetValue(null, null) : null;
                if (propMgr == null) return 1000.0;
                object heroProp = CallM(propMgr, "GetHeroByUID", huid);
                if (heroProp == null) return 1000.0;

                Type propDefType = GameAsm.GetType("UnitProp+PropDef");
                if (propDefType != null)
                {
                    MethodInfo getPropM = heroProp.GetType().GetMethod(
                        "GetProp",
                        BindingFlags.Public | BindingFlags.Instance,
                        null,
                        new Type[] { propDefType, typeof(bool) },
                        null
                    );
                    if (getPropM != null)
                    {
                        object hpVal = getPropM.Invoke(heroProp, new object[] { Enum.ToObject(propDefType, 4), true }); // HP_MAX = 4
                        double v = Convert.ToDouble(hpVal);
                        if (v > 0) return v;
                    }
                }
            }
            catch { }
            return 1000.0;
        }

        private static int GetHeroSkillId(long huid, bool ult)
        {
            try
            {
                if (GameAsm == null) return 0;
                Type appType = GameAsm.GetType("App");
                if (appType == null) return 0;
                PropertyInfo propP = appType.GetProperty("Prop", BindingFlags.Public | BindingFlags.Static);
                object propMgr = propP != null ? propP.GetValue(null, null) : null;
                if (propMgr == null) return 0;
                object heroProp = CallM(propMgr, "GetHeroByUID", huid);
                if (heroProp == null) return 0;
                if (ult)
                {
                    PropertyInfo mp = heroProp.GetType().GetProperty("MainSkill", BindingFlags.Public | BindingFlags.Instance);
                    if (mp != null) return (int)mp.GetValue(heroProp, null);
                }
                PropertyInfo op = heroProp.GetType().GetProperty("OtherSkill", BindingFlags.Public | BindingFlags.Instance);
                int[] others = op != null ? (op.GetValue(heroProp, null) as int[]) : null;
                if (others != null && others.Length > 0) return others[0];
            }
            catch { }
            return 0;
        }

        private static void SyncBossTeam(long[] uids)
        {
            try
            {
                if (GameAsm == null || uids == null || uids.Length == 0) return;
                Type appType = GameAsm.GetType("App");
                if (appType == null) return;
                PropertyInfo propP = appType.GetProperty("Prop", BindingFlags.Public | BindingFlags.Static);
                object propMgr = propP != null ? propP.GetValue(null, null) : null;
                if (propMgr == null) return;
                object team10 = CallM(propMgr, "GetTeamByID", 10);
                if (team10 == null) return;
                MethodInfo parseM = team10.GetType().GetMethod(
                    "ParseWrap",
                    BindingFlags.Public | BindingFlags.Instance,
                    null,
                    new Type[] { typeof(int), typeof(long[]) },
                    null
                );
                if (parseM != null)
                {
                    parseM.Invoke(team10, new object[] { 10, uids });
                }
            }
            catch { }
        }

        private static void HandleBossAttack(object[] args, object client, object srv)
        {
            int lv = GetPlayerLv(srv);
            string pname = GetPlayerName(srv);
            string icon = GetPlayerIcon(srv);
            long[] uids = (args != null && args.Length > 0) ? (args[0] as long[]) : null;
            SyncBossTeam(uids);
            int heroCnt = uids != null ? uids.Length : 1;
            double baseDmg = (8000.0 + lv * 2000.0) * Math.Max(1, heroCnt) * (1.0 + 0.15 * _bossBoostLv);

            string body = "{\"account\":\"" + EscJson(SyncClient.GetCurrentAccount())
                + "\",\"name\":\"" + EscJson(pname)
                + "\",\"lv\":" + lv
                + ",\"icon\":\"" + EscJson(icon)
                + "\",\"damage\":" + Math.Round(baseDmg) + "}";
            string resp = SyncClient.HttpPost("/boss/attack", body, 2500);
            JSONNode root = !string.IsNullOrEmpty(resp) ? JSON.Parse(resp) : null;
            double newHp = root != null ? root["bossHP"].AsDouble : 9950000.0;
            double prevHp = (root != null && root["prevHP"].AsDouble > 0) ? root["prevHP"].AsDouble : (newHp + baseDmg);
            bool isWin = root != null && root["isWin"].AsBool;

            _lastBattleTime = NowMs();
            long bossUid = 999001L;
            double startBossHp = prevHp;
            object damWrap = BuildDamWrap(1, pname, lv, icon, baseDmg);

            List<object> skillList = new List<object>();
            List<object> effList = new List<object>();

            long t = 1000L;
            if (uids != null && uids.Length > 0)
            {
                int rounds = 6;
                int validCount = 0;
                Dictionary<long, double> heroMaxHps = new Dictionary<long, double>();
                for (int i = 0; i < uids.Length; i++)
                {
                    if (uids[i] > 0)
                    {
                        validCount++;
                        heroMaxHps[uids[i]] = GetHeroMaxHp(uids[i]);
                    }
                }
                double perHit = baseDmg / Math.Max(1, validCount * rounds);
                double curBoss = startBossHp;

                for (int r = 0; r < rounds; r++)
                {
                    bool useUlt = (r % 2 == 1);
                    for (int i = 0; i < uids.Length; i++)
                    {
                        long huid = uids[i];
                        if (huid <= 0) continue;
                        double hMax = heroMaxHps.ContainsKey(huid) ? heroMaxHps[huid] : 1000.0;
                        double heroEpAfterAtk = useUlt ? 0.0 : 650.0;

                        int sid = GetHeroSkillId(huid, useUlt);
                        if (sid > 0)
                        {
                            object sk = NewObj("BattleReportSkill");
                            SetF(sk, "timestamp", t);
                            SetF(sk, "uid", huid);
                            SetF(sk, "targetUIDs", new long[] { bossUid });
                            SetF(sk, "skillID", sid);
                            SetF(sk, "callUnitUID", 0L);
                            skillList.Add(sk);
                        }

                        bool isLastHit = (r == rounds - 1 && i == uids.Length - 1);
                        curBoss = Math.Max(isWin && isLastHit ? 0.0 : newHp, curBoss - perHit);
                        object ef = NewObj("BattleReportEffect");
                        SetF(ef, "timestamp", t + 260L);
                        SetF(ef, "uid", bossUid);
                        SetF(ef, "srcUID", huid);
                        SetF(ef, "srcSkillImplID", 0);
                        SetF(ef, "curHP", curBoss);
                        SetF(ef, "curEP", 0.0);
                        SetF(ef, "srcCurHP", hMax * Math.Max(0.25, 1.0 - 0.12 * r));
                        SetF(ef, "srcCurEP", heroEpAfterAtk);
                        SetF(ef, "srcBuffID", 0);
                        SetF(ef, "effectState", 0);
                        SetF(ef, "buffIDs", new int[0]);
                        effList.Add(ef);

                        t += 400L;
                    }

                    // Baron deals gentle ~12% HP per round and grants +EP when hit
                    if (!isWin || r < rounds - 1)
                    {
                        double hpRatio = (r == rounds - 1 && !isWin) ? 0.0 : Math.Max(0.25, 1.0 - 0.13 * (r + 1));
                        double epAfterHit = (r == rounds - 1 && !isWin) ? 0.0 : (useUlt ? 300.0 : 1000.0);
                        for (int i = 0; i < uids.Length; i++)
                        {
                            long huid = uids[i];
                            if (huid <= 0) continue;
                            double hMax = heroMaxHps.ContainsKey(huid) ? heroMaxHps[huid] : 1000.0;
                            object ef = NewObj("BattleReportEffect");
                            SetF(ef, "timestamp", t);
                            SetF(ef, "uid", huid);
                            SetF(ef, "srcUID", bossUid);
                            SetF(ef, "srcSkillImplID", 0);
                            SetF(ef, "curHP", Math.Round(hMax * hpRatio));
                            SetF(ef, "curEP", epAfterHit);
                            SetF(ef, "srcCurHP", curBoss);
                            SetF(ef, "srcCurEP", 0.0);
                            SetF(ef, "srcBuffID", 0);
                            SetF(ef, "effectState", 0);
                            SetF(ef, "buffIDs", new int[0]);
                            effList.Add(ef);
                            t += 100L;
                        }
                        t += 260L;
                    }
                }
            }

            Array skArr = NewArr("BattleReportSkill", skillList.Count);
            for (int i = 0; i < skillList.Count; i++) skArr.SetValue(skillList[i], i);

            Array efArr = NewArr("BattleReportEffect", effList.Count);
            for (int i = 0; i < effList.Count; i++) efArr.SetValue(effList[i], i);

            object report = NewObj("BossBattleReport");
            SetF(report, "playerInfo", damWrap);
            SetF(report, "bossUID", bossUid);
            SetF(report, "bossHP", startBossHp);
            SetF(report, "isWin", isWin);
            SetF(report, "reportSkills", skArr);
            SetF(report, "reportEffect", efArr);

            CallM(client, "BossPlayBattle", report);
            CallM(client, "BossUpdateHp", newHp, damWrap);
            if (isWin)
            {
                object bWrap = NewObj("BossBonusWrap");
                if (bWrap != null)
                {
                    object bw = NewObj("BonusWrap");
                    if (bw != null)
                    {
                        SetF(bw, "bonusTypes", new int[0]);
                        SetF(bw, "bonusCounts", new int[0]);
                        SetF(bw, "itemIDs", new int[0]);
                        SetF(bw, "itemCounts", new int[0]);
                        SetF(bw, "heroIDs", new int[0]);
                    }
                    SetF(bWrap, "bossLv", root != null && root["bossLv"].AsInt > 0 ? root["bossLv"].AsInt - 1 : 1);
                    SetF(bWrap, "killerName", pname);
                    SetF(bWrap, "aPlayerToBossHurt", baseDmg);
                    SetF(bWrap, "aPlayerRank", 1);
                    SetF(bWrap, "bonusWrap", bw);
                    CallM(client, "BossBonus", bWrap);
                }
                CallM(srv, "AdminRun", "addgold 1000");
                CallM(srv, "AdminRun", "addcoin 100000");
            }
            else
            {
                CallM(srv, "AdminRun", "addcoin 15000");
            }
            CallM(srv, "SaveState");
        }
    }

    public static class BattleSpeedUI
    {
        private static float _speed = 1f;
        private static bool _stylesReady = false;
        private static Texture2D _texX1;
        private static Texture2D _texX2;
        private static Texture2D _texX3;
        private static Texture2D _texPause;
        private static GUIStyle _btnX1;
        private static GUIStyle _btnX2;
        private static GUIStyle _btnX3;
        private static GUIStyle _btnPause;
        private static GUIStyle _labelText;
        private static GUIStyle _labelOutline;
        private static GUIStyle _smallText;
        private static GUIStyle _smallOutline;

        private static Assembly _gameAsm;
        private static Type _appType;

        public static bool IsStateId(int targetId, out object stateMgr, out object activeState)
        {
            stateMgr = null;
            activeState = null;
            try
            {
                if (_gameAsm == null)
                {
                    Assembly[] asms = AppDomain.CurrentDomain.GetAssemblies();
                    for (int i = 0; i < asms.Length; i++)
                    {
                        if (asms[i].GetName().Name == "Assembly-CSharp")
                        {
                            _gameAsm = asms[i];
                            break;
                        }
                    }
                }
                if (_gameAsm == null) return false;
                if (_appType == null) _appType = _gameAsm.GetType("App");
                if (_appType == null) return false;

                PropertyInfo stateProp = _appType.GetProperty("State", BindingFlags.Public | BindingFlags.Static);
                if (stateProp == null) return false;
                stateMgr = stateProp.GetValue(null, null);
                if (stateMgr == null) return false;

                PropertyInfo actProp = stateMgr.GetType().GetProperty("ActivedState", BindingFlags.Public | BindingFlags.Instance);
                if (actProp == null) return false;
                activeState = actProp.GetValue(stateMgr, null);
                if (activeState == null) return false;

                PropertyInfo idProp = activeState.GetType().GetProperty("ID", BindingFlags.Public | BindingFlags.Instance);
                if (idProp == null) return false;
                int idVal = Convert.ToInt32(idProp.GetValue(activeState, null));
                return idVal == targetId;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsInBattle(out object stateMgr, out object activeState)
        {
            return IsStateId(5, out stateMgr, out activeState);
        }

        private static bool IsBossBattle(object activeState)
        {
            try
            {
                if (activeState == null) return false;
                PropertyInfo btProp = activeState.GetType().GetProperty("BattleType", BindingFlags.Public | BindingFlags.Instance);
                if (btProp == null) return false;
                return Convert.ToInt32(btProp.GetValue(activeState, null)) == 6; // World Boss
            }
            catch
            {
                return false;
            }
        }

        private static Rect GetSpeedRect(float virtW, float virtH)
        {
            return new Rect(virtW - 104f, virtH - 134f, 82f, 82f);
        }

        private static Rect GetBossPauseRect()
        {
            return new Rect(18f, 18f, 64f, 64f);
        }

        public static bool IsBlockingInput()
        {
            if (Event.current == null) return false;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            if (scale <= 0.01f) scale = 1f;
            float virtW = Screen.width / scale;
            float virtH = Screen.height / scale;
            Vector2 pos = Event.current.mousePosition / scale;

            object sm, st;
            if (IsInBattle(out sm, out st))
            {
                if (GetSpeedRect(virtW, virtH).Contains(pos)) return true;
                if (IsBossBattle(st) && GetBossPauseRect().Contains(pos)) return true;
            }
            else if (!AuthUI.IsOpen && IsStateId(3, out sm, out st))
            {
                Rect swRect = new Rect(virtW - 196f, 16f, 180f, 44f);
                if (swRect.Contains(pos)) return true;
            }
            return false;
        }

        private static float RoundedRectSDF(float px, float py, float w, float h, float r)
        {
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float dx = Mathf.Abs(px - cx) - (cx - r);
            float dy = Mathf.Abs(py - cy) - (cy - r);
            float outDist = Mathf.Sqrt(Mathf.Max(dx, 0f) * Mathf.Max(dx, 0f) + Mathf.Max(dy, 0f) * Mathf.Max(dy, 0f));
            float inDist = Mathf.Min(Mathf.Max(dx, dy), 0f);
            return outDist + inDist - r;
        }

        private static Texture2D MakeCartoonButtonTex(Color topCol, Color botCol, Color rimDark, Color rimLight, bool drawPauseBars)
        {
            int size = 128;
            float radius = 22f;
            Texture2D tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            for (int y = 0; y < size; y++)
            {
                float ny = (float)y / (float)(size - 1); // 0=bottom, 1=top
                for (int x = 0; x < size; x++)
                {
                    float d = RoundedRectSDF(x + 0.5f, y + 0.5f, size, size, radius);
                    if (d > 1.0f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float alpha = Mathf.Clamp01(1.0f - d);
                    Color col;
                    if (d > -4.5f)
                    {
                        col = rimDark;
                    }
                    else if (d > -8.5f)
                    {
                        col = Color.Lerp(rimDark, rimLight, ny * 0.8f + 0.2f);
                    }
                    else
                    {
                        col = Color.Lerp(botCol, topCol, ny);
                        // Glossy cartoon highlight on top 42%
                        if (ny > 0.58f)
                        {
                            float gloss = (ny - 0.58f) / 0.42f;
                            col = Color.Lerp(col, Color.white, 0.16f + gloss * 0.30f);
                        }
                        // Soft bottom shadow
                        if (ny < 0.18f)
                        {
                            float sh = (0.18f - ny) / 0.18f;
                            col = Color.Lerp(col, rimDark, sh * 0.30f);
                        }
                    }

                    if (drawPauseBars)
                    {
                        // Two crisp white rounded vertical bars
                        bool inLeft = (x >= 38 && x <= 54 && y >= 30 && y <= 98);
                        bool inRight = (x >= 74 && x <= 90 && y >= 30 && y <= 98);
                        if (inLeft || inRight)
                        {
                            bool isEdge = (x == 38 || x == 54 || x == 74 || x == 90 || y == 30 || y == 98);
                            col = isEdge ? new Color(0.90f, 0.92f, 0.96f, 1f) : Color.white;
                        }
                    }

                    col.a *= alpha;
                    tex.SetPixel(x, y, col);
                }
            }
            tex.Apply();
            return tex;
        }

        private static GUIStyle MakeIconBtnStyle(Texture2D tex)
        {
            GUIStyle st = new GUIStyle();
            st.normal.background = tex;
            st.hover.background = tex;
            st.active.background = tex;
            st.border = new RectOffset(0, 0, 0, 0);
            st.padding = new RectOffset(0, 0, 0, 0);
            st.margin = new RectOffset(0, 0, 0, 0);
            return st;
        }

        private static void EnsureStyles()
        {
            if (_stylesReady) return;
            _stylesReady = true;

            _texX1 = MakeCartoonButtonTex(
                new Color(0.28f, 0.56f, 0.88f, 1f),
                new Color(0.10f, 0.28f, 0.54f, 1f),
                new Color(0.04f, 0.10f, 0.20f, 1f),
                new Color(0.55f, 0.82f, 1.00f, 1f),
                false
            );
            _texX2 = MakeCartoonButtonTex(
                new Color(0.25f, 0.84f, 0.36f, 1f),
                new Color(0.06f, 0.45f, 0.14f, 1f),
                new Color(0.03f, 0.16f, 0.05f, 1f),
                new Color(0.62f, 0.98f, 0.58f, 1f),
                false
            );
            _texX3 = MakeCartoonButtonTex(
                new Color(1.00f, 0.72f, 0.16f, 1f),
                new Color(0.82f, 0.34f, 0.04f, 1f),
                new Color(0.28f, 0.09f, 0.02f, 1f),
                new Color(1.00f, 0.92f, 0.52f, 1f),
                false
            );
            _texPause = MakeCartoonButtonTex(
                new Color(0.92f, 0.30f, 0.14f, 1f),
                new Color(0.58f, 0.10f, 0.04f, 1f),
                new Color(0.22f, 0.04f, 0.02f, 1f),
                new Color(1.00f, 0.62f, 0.35f, 1f),
                true
            );

            _btnX1 = MakeIconBtnStyle(_texX1);
            _btnX2 = MakeIconBtnStyle(_texX2);
            _btnX3 = MakeIconBtnStyle(_texX3);
            _btnPause = MakeIconBtnStyle(_texPause);

            _labelText = new GUIStyle(GUI.skin.label);
            _labelText.fontSize = 30;
            _labelText.fontStyle = FontStyle.Bold;
            _labelText.alignment = TextAnchor.MiddleCenter;
            _labelText.normal.textColor = new Color(1.0f, 0.99f, 0.88f, 1f);

            _labelOutline = new GUIStyle(_labelText);
            _labelOutline.normal.textColor = new Color(0.06f, 0.10f, 0.06f, 0.95f);

            _smallText = new GUIStyle(_labelText);
            _smallText.fontSize = 15;
            _smallOutline = new GUIStyle(_labelOutline);
            _smallOutline.fontSize = 15;
        }

        private static void DrawOutlinedLabel(Rect r, string text)
        {
            int[] dx = new int[] { -2, 2, 0, 0, -2, 2, -2, 2 };
            int[] dy = new int[] { 0, 0, -2, 2, -2, -2, 2, 2 };
            for (int i = 0; i < dx.Length; i++)
            {
                GUI.Label(new Rect(r.x + dx[i], r.y + dy[i], r.width, r.height), text, _labelOutline);
            }
            GUI.Label(r, text, _labelText);
        }

        private static void ExitBattle(object stateMgr, object activeState)
        {
            _speed = 1f;
            Time.timeScale = 1f;
            try
            {
                if (stateMgr != null)
                {
                    Type stateIdType = _gameAsm.GetType("StateID");
                    if (stateIdType != null)
                    {
                        MethodInfo setAct = stateMgr.GetType().GetMethod("SetActive", BindingFlags.Public | BindingFlags.Instance);
                        if (setAct != null)
                        {
                            setAct.Invoke(stateMgr, new object[] { Enum.ToObject(stateIdType, 4) }); // HALL_STATE
                            return;
                        }
                    }
                }
                if (activeState != null)
                {
                    MethodInfo endM = activeState.GetType().GetMethod("EndBattle", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (endM != null) endM.Invoke(activeState, null);
                }
            }
            catch { }
        }

        public static void Draw()
        {
            object stateMgr, activeState;
            if (!IsInBattle(out stateMgr, out activeState))
            {
                if (Time.timeScale > 1.01f) Time.timeScale = 1f;
                return;
            }

            if (Time.timeScale > 0.01f && Mathf.Abs(Time.timeScale - _speed) > 0.05f)
            {
                Time.timeScale = _speed;
            }

            EnsureStyles();

            Matrix4x4 prevMatrix = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            if (scale <= 0.01f) scale = 1f;
            float virtW = Screen.width / scale;
            float virtH = Screen.height / scale;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));

            // Glossy cartoon speed button right next to Auto (bottom-right)
            Rect spRect = GetSpeedRect(virtW, virtH);
            string spLabel = _speed >= 2.5f ? "x3" : (_speed >= 1.5f ? "x2" : "x1");
            GUIStyle spStyle = _speed >= 2.5f ? _btnX3 : (_speed >= 1.5f ? _btnX2 : _btnX1);
            if (GUI.Button(spRect, "", spStyle))
            {
                _speed = _speed < 1.5f ? 2f : (_speed < 2.5f ? 3f : 1f);
                Time.timeScale = _speed;
            }
            DrawOutlinedLabel(spRect, spLabel);

            // Glossy cartoon Pause/Exit button (top-left) only in Boss battle
            if (IsBossBattle(activeState))
            {
                Rect exRect = GetBossPauseRect();
                if (GUI.Button(exRect, "", _btnPause))
                {
                    ExitBattle(stateMgr, activeState);
                }
            }

            GUI.matrix = prevMatrix;
        }

        public static void DrawLoginSwitchButton()
        {
            object sm, st;
            if (AuthUI.IsOpen || !IsStateId(3, out sm, out st)) return; // StateID.LOGIN_STATE = 3
            EnsureStyles();

            Matrix4x4 prevMatrix = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            if (scale <= 0.01f) scale = 1f;
            float virtW = Screen.width / scale;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));

            Rect swRect = new Rect(virtW - 196f, 16f, 180f, 44f);
            if (GUI.Button(swRect, "", _btnX1))
            {
                AuthUI.ClearSession();
                AuthUI.IsAuthenticated = false;
                AuthUI.IsOpen = true;
            }
            string acc = SyncClient.GetCurrentAccount();
            if (acc.Length > 10) acc = acc.Substring(0, 10) + "..";
            string lbl = "TK: " + acc + " | Doi";
            GUI.Label(new Rect(swRect.x + 1, swRect.y + 1, swRect.width, swRect.height), lbl, _smallOutline);
            GUI.Label(swRect, lbl, _smallText);

            GUI.matrix = prevMatrix;
        }
    }
}
