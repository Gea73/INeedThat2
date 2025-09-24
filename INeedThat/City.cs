using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace INeedThat
{
    public class City
    {

        public static void DrawMap()
        {

            Console.WriteLine("                                                             +--------+             +-------+                                ");
            Console.WriteLine("                                                             |Filomena|             |Iracema|                                ");
            Console.WriteLine("                                         +------+            +--------+             +-------+                                ");
            Console.WriteLine("                                         |Canyon|                           +-------+                                        ");
            Console.WriteLine("                                         +------+                           |Serrano|                                        ");
            Console.WriteLine("                                                                            +-------+                                        ");
            Console.WriteLine("                             +------+        +-----+    +----+                                                               ");
            Console.WriteLine("                             |Vl.Ipe|        |St.Fe|    |Belo|                                                               ");
            Console.WriteLine("                             +------+        +-----+    +----+                                                               ");
            Console.WriteLine("                                                                                                                             ");
            Console.WriteLine("                                           +----------+                                 +-------+                            ");
            Console.WriteLine("                                           |Centenário|                                 |Castelo|                            ");
            Console.WriteLine("                                           +----------+                                 +-------+                            ");
            Console.WriteLine("                             +--------+                                                                                      ");
            Console.WriteLine("                             |Pioneiro|                                                                                      ");
            Console.WriteLine("                             +--------+  +-------+                 +---------+                                               ");
            Console.WriteLine("                                         |Fatima |                 |Seculo XX|                                               ");
            Console.WriteLine("                                         +-------+                 +---------+                                 +------+      ");
            Console.WriteLine("                                                                                                               |Campos|      ");
            Console.WriteLine("               +--------------+                +------+     +-----------+                                      +------+      ");
            Console.WriteLine("               |Cinquentenário|                |1 Maio|     |1 MaioJd.Am|                          +----------+              ");
            Console.WriteLine("               +--------------+                +------+     +-----------+                          |Diamantino|              ");
            Console.WriteLine("                                                       +-----+                +-----------+        +----------+              ");
            Console.WriteLine("      +------+                                         |Burgo|                |Pres.Vargas|               +-------+          ");
            Console.WriteLine("      |Reolon|                                         +------+               +-----------+               |Rocinha|          ");
            Console.WriteLine("      +------+                                         |Antena|                                           +-------+          ");
            Console.WriteLine("                                                       +------+ +------+                                                     ");
            Console.WriteLine("                                                                |Buraco|                                                     ");
            Console.WriteLine("                     +-----------+                              +------+                                                     ");
            Console.WriteLine("                     |Charqueadas|                                                         +--------+         +--------+     ");
            Console.WriteLine("                     +-----------+                                                         |Cruzeiro|         |Pedreira|     ");
            Console.WriteLine("                                                                                           +--------+         +--------+     ");
            Console.WriteLine("                           +------------+                                                                                    ");
            Console.WriteLine("                           |Desvio Rizzo|                                                                                    ");
            Console.WriteLine("                           +------------+                            +--------+                                              ");
            Console.WriteLine("                                                                     |Planalto|                                              ");
            Console.WriteLine("                                                                     +--------+                                              ");
            Console.WriteLine("                                                           +-----+                                                           ");
            Console.WriteLine("                                                           |Chapa|                                                           ");
            Console.WriteLine("                                                           +-----+        +------+                                           ");
            Console.WriteLine("                                                                          |Victor|                                           ");
            Console.WriteLine("                                                                          +------+                                           ");
            Console.WriteLine("                                                                                                                             ");
            Console.WriteLine("                                                         +------------+                                                      ");
            Console.WriteLine("                                                         |Monte Camelo|                                                      ");
            Console.WriteLine("                                                         +------------+                                                      ");



        }
        /*
        public static async Task<List<Hood>> CreateCaxiasDoSul()
        {
           await using var db = new GameDbContext();
                
                Hood priMa = new Hood("1ºMaio", 4);
                Hood priJa = new Hood("1ºMaio Jd America", 3);
                Hood burg = new Hood("Burgo", 3);
                Hood anten = new Hood("Antena", 4);
                Hood burac = new Hood("Buraco", 3);
                Hood fatim = new Hood("Fatima Baixo", 3);
                Hood pione = new Hood("Pioneiro", 2);
                Hood cent = new Hood("Centenario", 2);
                Hood cinq = new Hood("Cinquentenário", 4);
                Hood reol = new Hood("Reolon", 3);
                Hood cruze = new Hood("Cruzeiro", 2);
                Hood pedr = new Hood("Pedreira", 2);
                Hood pla = new Hood("Planalto", 3);
                Hood vict = new Hood("São Victor", 2);
                Hood chap = new Hood("Chapa", 3);
                Hood charq = new Hood("Charqueadas", 1);
                Hood mont = new Hood("Monte Carmelo", 2);
                Hood diam = new Hood("Diamantino", 3);
                Hood roci = new Hood("Rocinha", 3);
                Hood pres = new Hood("Presidente Vargas", 1);
                Hood camp = new Hood("Campos da Serra", 2);
                Hood stFe = new Hood("Santa Fé", 4);
                Hood cany = new Hood("Canyon", 3);
                Hood bel = new Hood("Belo Horizonte", 2);
                Hood ipe = new Hood("Vila Ipê", 3);
                Hood ser = new Hood("Serrano", 2);
                Hood ira = new Hood("Jardim Iracema", 1);
                Hood fil = new Hood("Filomena", 2);
                Hood cast = new Hood("Castelo", 2);
                Hood sec = new Hood("Seculo XX", 2);
                Hood des = new Hood("Desvio Rizzo", 1);
                Hood urb = new Hood("Região Urbana", 0);
             db.SaveChanges();
            //define the adjacences of each hood
            //prima prija
            priMa.AdjTop = fatim; priJa.AdjTop = fatim;
            priMa.AdjBot = urb; priJa.AdjBot = urb;
            priMa.AdjRig = priJa; priJa.AdjRig = burg;
            priMa.AdjLef = urb; priJa.AdjLef = priMa;
            //burg anten burac
            burg.AdjTop = priJa; anten.AdjTop = burg; burac.AdjTop = anten;
            burg.AdjBot = anten; anten.AdjBot = burac; burac.AdjBot = urb;
            burg.AdjRig = pres; anten.AdjRig = burg; burac.AdjRig = anten;
            burg.AdjLef = priJa; anten.AdjLef = burg; burac.AdjLef = anten;
            //fatim pione cent
            fatim.AdjTop = cent; pione.AdjTop = cent; cent.AdjTop = stFe;
            fatim.AdjBot = priMa; pione.AdjBot = urb; cent.AdjBot = fatim;
            fatim.AdjRig = sec; pione.AdjRig = fatim; cent.AdjRig = sec;
            fatim.AdjLef = pione; pione.AdjLef = urb; cent.AdjLef = pione;
            //stfe cany ipe bel
            stFe.AdjTop = cany; cany.AdjTop = urb; ipe.AdjTop = cany; bel.AdjTop = cany;
            stFe.AdjBot = cent; cany.AdjBot = stFe; ipe.AdjBot = cent; bel.AdjBot = cent;
            stFe.AdjRig = bel; cany.AdjRig = ser; ipe.AdjRig = stFe; bel.AdjRig = ser;
            stFe.AdjLef = ipe; cany.AdjLef = ipe; ipe.AdjLef = urb; bel.AdjLef = stFe;
            // ser ira fil cast sec
            ser.AdjTop = ira; ira.AdjTop = urb; fil.AdjTop = urb; cast.AdjTop = ser; sec.AdjTop = ser;
            ser.AdjBot = sec; ira.AdjBot = ser; fil.AdjBot = ser; cast.AdjBot = diam; sec.AdjBot = urb;
            ser.AdjRig = cast; ira.AdjRig = urb; fil.AdjRig = ira; cast.AdjRig = urb; sec.AdjRig = cast;
            ser.AdjLef = fil; ira.AdjLef = fil; fil.AdjLef = urb; cast.AdjLef = sec; sec.AdjLef = fatim;
            // diam cap roci pres
            diam.AdjTop = cast; camp.AdjTop = cast; roci.AdjTop = diam; pres.AdjTop = diam;
            diam.AdjBot = roci; camp.AdjBot = roci; roci.AdjBot = cruze; pres.AdjBot = cruze;
            diam.AdjRig = camp; camp.AdjRig = urb; roci.AdjRig = camp; pres.AdjRig = roci;
            diam.AdjLef = pres; camp.AdjLef = diam; roci.AdjLef = pres; pres.AdjLef = burg;
            // plan vict chap
            pla.AdjTop = urb; vict.AdjTop = pla; chap.AdjTop = pla;
            pla.AdjBot = vict; vict.AdjBot = mont; chap.AdjBot = vict;
            pla.AdjRig = cruze; vict.AdjRig = urb; chap.AdjRig = pla;
            pla.AdjLef = chap; vict.AdjLef = chap; chap.AdjLef = urb;
            // mont des charq reol
            mont.AdjTop = vict; des.AdjTop = charq; charq.AdjTop = cinq; reol.AdjTop = urb;
            mont.AdjBot = urb; des.AdjBot = urb; charq.AdjBot = des; reol.AdjBot = des;
            mont.AdjRig = vict; des.AdjRig = mont; charq.AdjRig = urb; reol.AdjRig = cinq;
            mont.AdjLef = des; des.AdjLef = reol; charq.AdjLef = des; reol.AdjLef = urb;
            // cinq cruze pedr
            cinq.AdjTop = urb; cruze.AdjTop = roci; pedr.AdjTop = urb;
            cinq.AdjBot = charq; cruze.AdjBot = pla; pedr.AdjBot = urb;
            cinq.AdjLef = reol; cruze.AdjRig = pedr; pedr.AdjRig = urb;
            cinq.AdjRig = urb; cruze.AdjLef = pres; pedr.AdjLef = cruze;

            db.SaveChanges();


            return new List<Hood>
            {
            priMa, priJa, burg, anten, burac, fatim, pione, cent, cinq, reol,
            cruze, pedr, pla, vict, chap, charq, mont, diam, roci, pres,
            camp, stFe, cany, bel, ipe, ser, ira, fil, cast, sec, des, urb
            };
        }

       */
    }
}
