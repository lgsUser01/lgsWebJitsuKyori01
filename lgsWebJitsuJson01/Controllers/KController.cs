using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace lgsWebJitsuKyori01.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class KController : ControllerBase
    {

        lgsTrkSvr2NETX1.lgsTrkSvr2NETX1 TRKSVR2NETX1 = new lgsTrkSvr2NETX1.lgsTrkSvr2NETX1();

        [HttpGet]
        public ActionResult<Kyori> Get() // public string Get()
        {
            bool blnJoukenExists = Request.Query.ContainsKey("j");
            string? Jouken = blnJoukenExists ? Request.Query["j"].ToString() : null;






            string JsonText= Request.Query["json"].ToString();
            var ask = JsonSerializer.Deserialize<Ask>(JsonText);

            //---------------------------------------------
            Boolean blnReceive = false;
            Boolean blnKeisanStat = false;
            string strKyoriMeter = "";
            int intMeter = 0;

            TRKSVR2NETX1.ServerComputerName = @"MR8400K\lgstrksvr";  //【1】距離計算DBのSQLServerインスタンス
            if (blnJoukenExists)
            {
                TRKSVR2NETX1.KeisanJouken = Convert.ToInt64(Jouken);     //【2】デフォルトの計算条件値
            }
            else
            {
                TRKSVR2NETX1.KeisanJouken = 132020035080;
            }

            Boolean blnConnected = TRKSVR2NETX1.lgsServerConnect();





            string? Kiten = string.Empty;
            string? Shuuten = string.Empty;

            if (ask is not null)
            {
                Kiten = ask.f;
                Shuuten = ask.t;    

            }

           

           
            if (blnConnected)
            {
                TRKSVR2NETX1.Kiten = Kiten;
                TRKSVR2NETX1.Shuuten = Shuuten;

                long lngIraiNo = (long)TRKSVR2NETX1.Request();
                do
                {
                    blnReceive = (bool)TRKSVR2NETX1.Reply(lngIraiNo, ref blnKeisanStat);
                    System.Threading.Thread.Sleep(1);
                } while (blnReceive == false);
                if (blnKeisanStat == true)
                {
                    intMeter = TRKSVR2NETX1.KyoriM;

                    var kyori = new Kyori
                    {
                        KyoriMeter = 538891,
                        f = Kiten,
                        t = Shuuten
                    };

                    return Ok(kyori); // 自動的に JSON 形式で返却される


                    //strKyoriMeter = this.lgsKyoriMeterJson(Kiten,Shuuten,intMeter);

                }
            }
            var xkyori = new Kyori
            {
                KyoriMeter = -1,
                f = Kiten,
                t = Shuuten
            };

            return Ok(xkyori);


        }

        public class Ask
        {
            public string f { get; set; }
            public string t{ get; set; }
        }

        public class Kyori
        {
            public string f { get; set; }
            public string t { get; set; }
            public int KyoriMeter { get; set; }
        }

        private string lgsKyoriMeterJson(string Kiten,string Shuuten,int iMeter)
        {
            var kyori = new Kyori
            {
                f = Kiten,
                t = Shuuten,    
                KyoriMeter = iMeter
            };
            string strJson = JsonSerializer.Serialize(kyori);
            return strJson;
        }

    }



}

