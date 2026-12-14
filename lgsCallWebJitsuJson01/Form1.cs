using System.Diagnostics;
using System.Net;
using System.Reflection.Metadata;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Text.Unicode;
using static System.Resources.ResXFileRef;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace lgsCallWebJitsuJson01
{
    public partial class Form1 : Form
    {
        private Encoding sjis;

        public Form1()
        {
            InitializeComponent();
            this.lgsInit();
        }

        private void lgsInit()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            this.sjis = Encoding.GetEncoding("shift_jis");

            Directory.SetCurrentDirectory(@"C:\20261211_CSV_JSON_Data");
            string current = Directory.GetCurrentDirectory();

            //Import - Csv - Path.\input.csv - Encoding oem | ConvertTo - Json - Depth 2 | Out - File - FilePath.\input.json - Encoding oem
            this.textBoxpwsh1.Text = "Import-Csv -Path .\\input.csv -Encoding oem | ConvertTo-Json -Depth 2 | Out-File -FilePath .\\input.json -Encoding oem";


            //$data = Get - Content - Path ".\input.json" - Raw - Encoding 932 | ConvertFrom - Json
            //foreach ($item in $data) {
            //    # UTF-8 として URL エンコードする場合
            //    $item.f = [System.Uri]::EscapeDataString($item.f)
            //    $item.t = [System.Uri]::EscapeDataString($item.t)
            //}
            //$data | ConvertTo - Json | Out - File - FilePath ".\inputURL.json" - Encoding UTF8

            this.textBoxpwsh2.Text = "$data = Get-Content -Path \".\\input.json\" -Raw -Encoding 932 | ConvertFrom-Json\r\n" +
                "foreach ($item in $data) {\r\n" +
                "    # UTF-8 として URL エンコードする場合\r\n" +
                "    $item.f = [System.Uri]::EscapeDataString($item.f)\r\n" +
                "    $item.t = [System.Uri]::EscapeDataString($item.t)\r\n" +
                "}\r\n" +
                "$data | ConvertTo-Json | Out-File -FilePath \".\\inputURL.json\" -Encoding UTF8";

            //WebApiUrl
            this.textBoxWebApiUrl.Text = "http://localhost/lgsWebJitsuJson01/api/K/?json=";

            this.textBoxpwsh3.Text = "Get-Content -Path \".\\output.json\" -Raw -Encoding UTF8 |\r\n" +
                "    ConvertFrom-Json |\r\n" +
                "    Export-Csv -Path \".\\output.csv\" -NoTypeInformation -Encoding 932";
            
        }
        // ①CSV読み込み
        private void button1_Click(object sender, EventArgs e)
        {
            Encoding sjis = Encoding.GetEncoding("shift_jis");


            var fileContent = string.Empty;
            var filePath = string.Empty;

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory = "c:\\";
                openFileDialog.Filter = "csv files (*.csv)|*.csv|All files (*.*)|*.*";
                openFileDialog.FilterIndex = 2;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    //Get the path of specified file
                    filePath = openFileDialog.FileName;
                    this.textBoxinputcsvPath.Text = filePath;
                    //Read the contents of the file into a stream
                    var fileStream = openFileDialog.OpenFile();

                    using (StreamReader reader = new StreamReader(fileStream, sjis))
                    {
                        fileContent = reader.ReadToEnd();
                        this.textBoxinputcsv.Text = fileContent;
                    }
                }

                // 読み込み例
                //using var fsRead = new FileStream("sample.csv", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                //using var sr = new StreamReader(fsRead, sjis);
                //string? line = sr.ReadLine()


            }
        }
        // ②JSON変換
        private void button2_Click(object sender, EventArgs e)
        {
            string strCommand = this.textBoxpwsh1.Text;
            string strOutput = string.Empty;
            string strError = string.Empty;
            //lgspwshExecute("Import-Csv -Path .\\input.csv -Encoding oem | ConvertTo-Json -Depth 2 | Out-File -FilePath .\\input.json -Encoding oem",
            //    ref strOutput, ref strError);
            lgspwshExecute(strCommand, ref strOutput, ref strError);
            string strPath = "input.json"; // @"C:\20261211_CSV_JSON_Data\input.json";
            this.textBoxJSON.Text = File.ReadAllText(strPath, sjis); // Encoding.GetEncoding("Shift_JIS"));
        }

        private void lgspwshExecute(string sCommand, ref string sOutput, ref string sError)
        {
            var psi = new ProcessStartInfo
            {
                FileName = @"pwsh.exe", //@"C:\Program Files\PowerShell\7\pwsh.exe", // PATHが通っていない場合はフルパス（例: @"C:\Program Files\PowerShell\7\pwsh.exe"）を指定
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }; // // //

            psi.ArgumentList.Add("-NoProfile");
            psi.ArgumentList.Add("-Command");
            psi.ArgumentList.Add(sCommand);

            using var process = Process.Start(psi);
            if (process != null)
            {
                sOutput = process.StandardOutput.ReadToEnd();
                sError = process.StandardError.ReadToEnd();
                process.WaitForExit();

                Console.WriteLine("--- 出力結果 ---");
                Console.WriteLine(sOutput);

                if (!string.IsNullOrEmpty(sError))
                {
                    Console.WriteLine("--- エラー ---");
                    Console.WriteLine(sError);
                }
            }




        }
        // ③URLエンコード
        private void button3_Click(object sender, EventArgs e)
        {
            string strCommand = this.textBoxpwsh2.Text;
            string strOutput = string.Empty;
            string strError = string.Empty;
            //lgspwshExecute("Import-Csv -Path .\\input.csv -Encoding oem | ConvertTo-Json -Depth 2 | Out-File -FilePath .\\input.json -Encoding oem",
            //    ref strOutput, ref strError);
            lgspwshExecute(strCommand, ref strOutput, ref strError);
            string strPath = "inputURL.json"; // @"C:\20261211_CSV_JSON_Data\input.json";
            this.textBoxURLエンコード.Text = File.ReadAllText(strPath, sjis); // Encoding.GetEncoding("Shift_JIS"));
            this.textBoxHTTPRequest.Text = this.textBoxWebApiUrl.Text + this.textBoxURLエンコード.Text;

        }
        // ④HTTP Request
        private async void button4_Click(object sender, EventArgs e)
        {

            string Url = this.textBoxHTTPRequest.Text;
            // WebApi呼び出し
            Kyori[]? kyori = await WebApiKyoriMeter(Url);

            // 結果
            this.textBoxReplyJSON.Text = kyori is null
                ? string.Empty
                : JsonSerializer.Serialize(kyori, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
            //"output.json"
            string strPath = "output.json"; // @"C:\20261211_CSV_JSON_Data\input.json";
            Encoding utf8WithoutBom = new UTF8Encoding(false);
            File.WriteAllText(strPath, this.textBoxReplyJSON.Text, utf8WithoutBom);

        }


        private async Task<Kyori[]?> WebApiKyoriMeter(string Url)
        {

            // 【2】プロキシ認証の指定
            string strProxyServer = "ProxyServer"; //.Pstring.Empty;   // (1)サーバ名
            string strUserName = "ProxyUserName"; // string.Empty;  // (2)ユーザ名
            string strPassword = "ProxyPassword"; // string.Empty;  // (3)パスワード

            strProxyServer = "";



            HttpClientHandler httpClientHandler = new HttpClientHandler();

            WebProxy webProxy = new WebProxy();

            if (strProxyServer == "")
            {
                httpClientHandler.Proxy = null;
            }
            else
            {
                Uri newUri = new Uri(strProxyServer);
                webProxy.Address = newUri;
                webProxy.Credentials = new NetworkCredential(strUserName, strPassword);
                httpClientHandler.Proxy = webProxy;
            }

            //  HttpClientクラスのインスタンス(client)を生成
            HttpClient client = new HttpClient(handler: httpClientHandler, disposeHandler: true);



            Kyori[]? kyori = null;

            HttpResponseMessage response = await client.GetAsync(Url);

            if (response.IsSuccessStatusCode)
            {
                string strResponse = await response.Content.ReadAsStringAsync();
                kyori = JsonSerializer.Deserialize<Kyori[]>(strResponse);

            }
            return kyori;

        }
        public class Kyori
        {
            public string f { get; set; }
            public string t { get; set; }
            public int m { get; set; }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        // ⑤CSV変換
        private void button5_Click(object sender, EventArgs e)
        {
            string strCommand = this.textBoxpwsh3.Text;
            string strOutput = string.Empty;
            string strError = string.Empty;
            //lgspwshExecute("Import-Csv -Path .\\input.csv -Encoding oem | ConvertTo-Json -Depth 2 | Out-File -FilePath .\\input.json -Encoding oem",
            //    ref strOutput, ref strError);
            lgspwshExecute(strCommand, ref strOutput, ref strError);
            string strPath = "output.csv"; // @"C:\20261211_CSV_JSON_Data\input.json";
            this.textBoxCSV.Text = File.ReadAllText(strPath, sjis); // Encoding.GetEncoding("Shift_JIS"));


            ////"output.json"
            //string strPath = "output.json"; // @"C:\20261211_CSV_JSON_Data\input.json";
            //Encoding utf8WithoutBom = new UTF8Encoding(false);
            //File.WriteAllText(strPath, this.textBoxReplyJSON.Text, utf8WithoutBom);
        }
    }
}
