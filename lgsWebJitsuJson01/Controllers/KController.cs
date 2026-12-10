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
        public string Get()
        {

            string? Kiten = Request.Query["f"].ToString();
            string? Shuuten = Request.Query["t"].ToString();
            bool blnJoukenExists = Request.Query.ContainsKey("j");
            string? Jouken = blnJoukenExists ? Request.Query["j"].ToString() : null;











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

            Boolean blnCond = TRKSVR2NETX1.lgsServerConnect();
            if (blnCond)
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
                    strKyoriMeter = this.lgsKyoriMeterJson(intMeter);

                }
            }
            return strKyoriMeter;



        }


        public class Kyori
        {
            public int KyoriMeter { get; set; }
        }

        private string lgsKyoriMeterJson(int iMeter)
        {
            var kyori = new Kyori
            {
                KyoriMeter = iMeter
            };
            string strJson = JsonSerializer.Serialize(kyori);
            return strJson;
        }

    }



}


//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace lgsWebJitsuJson01.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class KController : ControllerBase
//    {
//    }
//}
