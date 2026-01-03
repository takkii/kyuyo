using System;
using System.Linq;
using System.Diagnostics;

namespace Kyuyo
{
    public static class kinshu
    {
        public static void Main()
        {
            try
            {
                // 宣言
                int days = 7;
                int hour = 4;
                int money = 832;
                int koyo = 10;
                int kekin = 1;
                double kinshu;
                var dt = DateTime.Now;

                // 計算
                kinshu = ((money * hour) * (days-kekin) - (days * koyo));

                // 四捨五入
                double Kyukin = Math.Round(kinshu);

                // 変換
                var nengo = (dt.Year + "年" + dt.Month + "月" + dt.Day + "日" + " : " + dt.Hour + "時" + dt.Minute + "分" +
                             dt.Second + "秒" + " : " + dt.ToString("dddd"));

                string str_kyuyo = String.Format("今月の給与は、{0:#,0} 円です。", Kyukin);

                // 安定ソート
                var checker = new []
                {
                    nengo,
                    str_kyuyo,
                };

                var orderByList = checker.OrderBy(x => x);
                foreach (var x in orderByList )
                {
                    Console.WriteLine(x);
                }
            }

            // 例外捕捉
            catch (Exception e)
            {
                // 出力
                Trace.WriteLine(e.Message);
            }
            finally
            {
                try
                {
                    // 宣言
                    const string ver = "1.0.1";
                    const string KyuyoShaperVersion = "給与計算 ： " + ver;

                    // 安定ソート
                    var versioner = new[]
                    {
                        KyuyoShaperVersion
                    };

                    var orderList = versioner.OrderBy(y => y);

                    foreach (var y in orderList)
                    {
                        Console.WriteLine(y);
                        Console.ReadKey();
                    }
                }
                catch (Exception ex)
                {
                    Trace.WriteLine(ex.Message);
                }
            }
        }
    }
}
