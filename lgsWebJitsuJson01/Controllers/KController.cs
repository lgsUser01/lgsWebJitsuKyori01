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



            Ask[]? asks = JsonSerializer.Deserialize<Ask[]>(
                Request.Query["json"].ToString());

            if (asks is null || asks.Length == 0)
            {
                return BadRequest("askに1件以上指定してください。");
            }


            //string JsonText= Request.Query["json"].ToString();
            //var ask = JsonSerializer.Deserialize<Ask>(JsonText);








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

            //Boolean blnConnected = TRKSVR2NETX1.lgsServerConnect();

            // 接続と計算条件の設定は、現在の処理と同様にここで行う
            if (!TRKSVR2NETX1.lgsServerConnect())
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable);
            }

            var results = new List<Kyori>();

            foreach (var ask in asks)
            {
                TRKSVR2NETX1.Kiten = ask.f;
                TRKSVR2NETX1.Shuuten = ask.t;

                bool received;
                bool calculationSucceeded = false;
                long requestNo = (long)TRKSVR2NETX1.Request();

                do
                {
                    received = (bool)TRKSVR2NETX1.Reply(
                        requestNo, ref calculationSucceeded);

                    if (!received)
                    {
                        System.Threading.Thread.Sleep(1);
                    }
                } while (!received);

                results.Add(new Kyori
                {
                    f = ask.f,
                    t = ask.t,
                    KyoriMeter = calculationSucceeded
                        ? TRKSVR2NETX1.KyoriM
                        : -1
                });
            }

            return Ok(results);












            //string? Kiten = string.Empty;
            //string? Shuuten = string.Empty;

            //if (ask is not null)
            //{
            //    Kiten = ask.f;
            //    Shuuten = ask.t;    

            //}

           

           
            //if (blnConnected)
            //{
            //    TRKSVR2NETX1.Kiten = Kiten;
            //    TRKSVR2NETX1.Shuuten = Shuuten;

            //    long lngIraiNo = (long)TRKSVR2NETX1.Request();
            //    do
            //    {
            //        blnReceive = (bool)TRKSVR2NETX1.Reply(lngIraiNo, ref blnKeisanStat);
            //        System.Threading.Thread.Sleep(1);
            //    } while (blnReceive == false);
            //    if (blnKeisanStat == true)
            //    {
            //        intMeter = TRKSVR2NETX1.KyoriM;

            //        var kyori = new Kyori
            //        {
            //            KyoriMeter = 538891,
            //            f = Kiten,
            //            t = Shuuten
            //        };

            //        return Ok(kyori); // 自動的に JSON 形式で返却される


            //        //strKyoriMeter = this.lgsKyoriMeterJson(Kiten,Shuuten,intMeter);

            //    }
            //}
            //var xkyori = new Kyori
            //{
            //    KyoriMeter = -1,
            //    f = Kiten,
            //    t = Shuuten
            //};

            //return Ok(xkyori);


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

