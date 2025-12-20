using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EVYELI4TARAFADA
{
    public partial class AYARLAR : Form
    {
        Form1 dort45;
        public AYARLAR(Form1 frm)
        {
            InitializeComponent();
            dort45 = frm; 
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void zKacikligi_TextChanged(object sender, EventArgs e)
        {

        }
        string testerecapi;
        private void AYARLAR_Load(object sender, EventArgs e)
        {
            testerecapi = testerecap.Text;

            CenterToScreen();

            testerePayi.Text = dort45.testerePayi.Text;
            testereHizi.Text = dort45.testereHizi.Text;
            ilerlemeHizi.Text = dort45.ilerlemeHizi.Text;
            dalmaHizi.Text = dort45.dalmaHizi.Text;
            parcaYuksekligi.Text = dort45.parcaYuksekligi.Text;

            testerecap.Text = dort45.testerecap.Text;


            //kaciklik
            //400lük testere

            StreamReader zkacikoku = new StreamReader("zOffset.txt");
            zKacikligi.Text = zkacikoku.ReadLine();
            zkacikoku.Close();
            StreamReader xykacikoku = new StreamReader("xyOffset.txt");
            xyKacikligi.Text = xykacikoku.ReadLine();
            xykacikoku.Close();
            StreamReader z180guvenlik = new StreamReader("yuzseksenZsifir.txt");
            yuzSeksenZsifir.Text = z180guvenlik.ReadLine();
            z180guvenlik.Close();
            StreamReader ustkaciklikoku = new StreamReader("ustkacik.txt");
            kırkbes180kesimayarla.Text = ustkaciklikoku.ReadLine();
            ustkaciklikoku.Close();
            StreamReader solkaciklikoku = new StreamReader("solkacik.txt");
            sol45kesimkacik.Text = solkaciklikoku.ReadLine();
            solkaciklikoku.Close();
            StreamReader sagkaciklikoku = new StreamReader("sagkacik.txt");
            sag45kacık.Text = sagkaciklikoku.ReadLine();
            sagkaciklikoku.Close();
            StreamReader altkacikoku = new StreamReader("altkacik.txt");
            sifir45kesim.Text = altkacikoku.ReadLine();
            altkacikoku.Close();

            //400lük bitiş

            //350 başla
            StreamReader zkacikoku350 = new StreamReader("zOffset350.txt");
            zKacikligi350.Text = zkacikoku350.ReadLine();
            zkacikoku350.Close();
            StreamReader xykacikoku350 = new StreamReader("xyOffset350.txt");
            xyKacikligi350.Text = xykacikoku350.ReadLine();
            xykacikoku350.Close();
            StreamReader z180guvenlik350 = new StreamReader("yuzseksenZsifir350.txt");
            yuzSeksenZsifir350.Text = z180guvenlik350.ReadLine();
            z180guvenlik350.Close();
            StreamReader ustkaciklikoku350 = new StreamReader("ustkacik350.txt");
            kırkbes180kesimayarla350.Text = ustkaciklikoku350.ReadLine();
            ustkaciklikoku350.Close();
            StreamReader solkaciklikoku350 = new StreamReader("solkacik350.txt");
            sol45kesimkacik350.Text = solkaciklikoku350.ReadLine();
            solkaciklikoku350.Close();
            StreamReader sagkaciklikoku350 = new StreamReader("sagkacik350.txt");
            sag45kacık350.Text = sagkaciklikoku350.ReadLine();
            sagkaciklikoku350.Close();
            StreamReader altkacikoku350 = new StreamReader("altkacik350.txt");
            sifir45kesim350.Text = altkacikoku350.ReadLine();
            altkacikoku350.Close();
            //350 bitiş



            //300 başlangıç 
            StreamReader zkacikoku300 = new StreamReader("zOffset300.txt");
            zKacikligi300.Text = zkacikoku300.ReadLine();
            zkacikoku300.Close();
            StreamReader xykacikoku300 = new StreamReader("xyOffset300.txt");
            xyKacikligi300.Text = xykacikoku300.ReadLine();
            xykacikoku300.Close();
            StreamReader z180guvenlik300 = new StreamReader("yuzseksenZsifir300.txt");
            yuzSeksenZsifir300.Text = z180guvenlik300.ReadLine();
            z180guvenlik300.Close();
            StreamReader ustkaciklikoku300 = new StreamReader("ustkacik300.txt");
            kırkbes180kesimayarla300.Text = ustkaciklikoku300.ReadLine();
            ustkaciklikoku300.Close();
            StreamReader solkaciklikoku300 = new StreamReader("solkacik300.txt");
            sol45kesimkacik300.Text = solkaciklikoku300.ReadLine();
            solkaciklikoku300.Close();
            StreamReader sagkaciklikoku300 = new StreamReader("sagkacik300.txt");
            sag45kacık300.Text = sagkaciklikoku300.ReadLine();
            sagkaciklikoku300.Close();
            StreamReader altkacikoku300 = new StreamReader("altkacik300.txt");
            sifir45kesim300.Text = altkacikoku300.ReadLine();
            altkacikoku300.Close();
            //300 bitiş

            tcap3.Text = dort45.tcap3.Text;
            tcap35.Text = dort45.tcap35.Text;
            tcap4.Text = dort45.tcap4.Text;
           

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (testerecap.Text != "300" && testerecap.Text != "350" && testerecap.Text != "400")
            { MessageBox.Show("TESTERE ÇAPINI KONTROL EDİNİZ"); }
            else
            {
                DialogResult dialogResult = MessageBox.Show("TESTERE ÇAPINI " + testerecap.Text + " OLARAK AYARLADINIZ DEVAM ETMEK İSTİYORMUSUNUZ ?", "DİKKAT", MessageBoxButtons.YesNo);

                if (dialogResult == DialogResult.Yes)
                {
                    if (testerecap.Text == "300")
                    {
                        dort45.testerePayi.Text = testerePayi.Text;
                        dort45.testereHizi.Text = testereHizi.Text;
                        dort45.ilerlemeHizi.Text = ilerlemeHizi.Text;
                        dort45.dalmaHizi.Text = dalmaHizi.Text;
                        dort45.parcaYuksekligi.Text = parcaYuksekligi.Text;
                        dort45.yuzSeksenZsifir.Text = yuzSeksenZsifir300.Text;
                        dort45.zKacikligi.Text = (Convert.ToDouble(zKacikligi300.Text)).ToString();
                        dort45.xyKacikligi.Text = (Convert.ToDouble(xyKacikligi300.Text)).ToString();
                        dort45.testerecap.Text = testerecap.Text;
                        //kaciklik
                        dort45.ustkacik.Text = kırkbes180kesimayarla300.Text;
                        dort45.solkacik.Text = sol45kesimkacik300.Text;
                        dort45.altkacik.Text = sifir45kesim300.Text;
                        dort45.sagkacik.Text = sag45kacık300.Text;


                        StreamWriter zkacikoku = new StreamWriter("zOffset300.txt");
                        zkacikoku.WriteLine(zKacikligi300.Text);
                        zkacikoku.Close();
                        //xy kaçıklığını ayarlara yazma
                        StreamWriter xykacikoku = new StreamWriter("xyOffset300.txt");
                        xykacikoku.WriteLine(xyKacikligi300.Text);
                        xykacikoku.Close();
                        //z 180 yükseklik
                        StreamWriter z180guvenlik = new StreamWriter("yuzseksenZsifir300.txt");
                        z180guvenlik.WriteLine(yuzSeksenZsifir300.Text);
                        z180guvenlik.Close();


                        StreamWriter solk = new StreamWriter("solkacik300.txt");
                        solk.WriteLine(sol45kesimkacik300.Text);
                        solk.Close();

                        StreamWriter sagk = new StreamWriter("sagkacik300.txt");
                        sagk.WriteLine(sag45kacık300.Text);
                        sagk.Close();
                        StreamWriter altk = new StreamWriter("altkacik300.txt");
                        altk.WriteLine(sifir45kesim300.Text);
                        altk.Close();


                        StreamWriter ustk = new StreamWriter("ustkacik300.txt");
                        ustk.WriteLine(kırkbes180kesimayarla300.Text);
                        ustk.Close();

                    }
                    else if (testerecap.Text == "350")
                    {
                        dort45.testerePayi.Text = testerePayi.Text;
                        dort45.testereHizi.Text = testereHizi.Text;
                        dort45.ilerlemeHizi.Text = ilerlemeHizi.Text;
                        dort45.dalmaHizi.Text = dalmaHizi.Text;
                        dort45.parcaYuksekligi.Text = parcaYuksekligi.Text;
                        dort45.yuzSeksenZsifir.Text = yuzSeksenZsifir350.Text;
                        dort45.zKacikligi.Text = (Convert.ToDouble(zKacikligi350.Text)).ToString();
                        dort45.xyKacikligi.Text = (Convert.ToDouble(xyKacikligi350.Text)).ToString();
                        dort45.testerecap.Text = testerecap.Text;
                        //kaciklik
                        dort45.ustkacik.Text = kırkbes180kesimayarla350.Text;
                        dort45.solkacik.Text = sol45kesimkacik350.Text;
                        dort45.altkacik.Text = sifir45kesim350.Text;
                        dort45.sagkacik.Text = sag45kacık350.Text;


                        StreamWriter zkacikoku = new StreamWriter("zOffset350.txt");
                        zkacikoku.WriteLine(zKacikligi350.Text);
                        zkacikoku.Close();
                        //xy kaçıklığını ayarlara yazma
                        StreamWriter xykacikoku = new StreamWriter("xyOffset350.txt");
                        xykacikoku.WriteLine(xyKacikligi350.Text);
                        xykacikoku.Close();
                        //z 180 yükseklik
                        StreamWriter z180guvenlik = new StreamWriter("yuzseksenZsifir350.txt");
                        z180guvenlik.WriteLine(yuzSeksenZsifir350.Text);
                        z180guvenlik.Close();


                        StreamWriter solk = new StreamWriter("solkacik350.txt");
                        solk.WriteLine(sol45kesimkacik350.Text);
                        solk.Close();

                        StreamWriter sagk = new StreamWriter("sagkacik350.txt");
                        sagk.WriteLine(sag45kacık350.Text);
                        sagk.Close();
                        StreamWriter altk = new StreamWriter("altkacik350.txt");
                        altk.WriteLine(sifir45kesim350.Text);
                        altk.Close();


                        StreamWriter ustk = new StreamWriter("ustkacik350.txt");
                        ustk.WriteLine(kırkbes180kesimayarla350.Text);
                        ustk.Close();

                    }
                    else if (testerecap.Text == "400")
                    {
                        dort45.testerePayi.Text = testerePayi.Text;
                        dort45.testereHizi.Text = testereHizi.Text;
                        dort45.ilerlemeHizi.Text = ilerlemeHizi.Text;
                        dort45.dalmaHizi.Text = dalmaHizi.Text;
                        dort45.parcaYuksekligi.Text = parcaYuksekligi.Text;
                        dort45.yuzSeksenZsifir.Text = yuzSeksenZsifir.Text;
                        dort45.zKacikligi.Text = (Convert.ToDouble(zKacikligi.Text)).ToString();
                        dort45.xyKacikligi.Text = (Convert.ToDouble(xyKacikligi.Text)).ToString();
                        dort45.testerecap.Text = testerecap.Text;
                        //kaciklik
                        dort45.ustkacik.Text = kırkbes180kesimayarla.Text;
                        dort45.solkacik.Text = sol45kesimkacik.Text;
                        dort45.altkacik.Text = sifir45kesim.Text;
                        dort45.sagkacik.Text = sag45kacık.Text;


                        StreamWriter zkacikoku = new StreamWriter("zOffset.txt");
                        zkacikoku.WriteLine(zKacikligi.Text);
                        zkacikoku.Close();
                        //xy kaçıklığını ayarlara yazma
                        StreamWriter xykacikoku = new StreamWriter("xyOffset.txt");
                        xykacikoku.WriteLine(xyKacikligi.Text);
                        xykacikoku.Close();
                        //z 180 yükseklik
                        StreamWriter z180guvenlik = new StreamWriter("yuzseksenZsifir.txt");
                        z180guvenlik.WriteLine(yuzSeksenZsifir.Text);
                        z180guvenlik.Close();


                        StreamWriter solk = new StreamWriter("solkacik.txt");
                        solk.WriteLine(sol45kesimkacik.Text);
                        solk.Close();

                        StreamWriter sagk = new StreamWriter("sagkacik.txt");
                        sagk.WriteLine(sag45kacık.Text);
                        sagk.Close();
                        StreamWriter altk = new StreamWriter("altkacik.txt");
                        altk.WriteLine(sifir45kesim.Text);
                        altk.Close();


                        StreamWriter ustk = new StreamWriter("ustkacik.txt");
                        ustk.WriteLine(kırkbes180kesimayarla.Text);
                        ustk.Close();

                    }


                    dort45.tcap3.Text = tcap3.Text;
                    dort45.tcap35.Text = tcap35.Text;
                    dort45.tcap4.Text = tcap4.Text;




                    StreamWriter motorhizi = new StreamWriter("motorhizi.txt");
                    motorhizi.WriteLine(testereHizi.Text);
                    motorhizi.Close();
                    StreamWriter dalmahiziO = new StreamWriter("dalmahizi.txt");
                    dalmahiziO.WriteLine(dalmaHizi.Text);
                    dalmahiziO.Close();
                    StreamWriter fhiziO = new StreamWriter("fhizi.txt");
                    fhiziO.WriteLine(ilerlemeHizi.Text);
                    fhiziO.Close();
                    StreamWriter yukseklikO = new StreamWriter("yukseklik.txt");
                    yukseklikO.WriteLine(parcaYuksekligi.Text);
                    yukseklikO.Close();
                    StreamWriter testerepayiO = new StreamWriter("testerepayi.txt");
                    testerepayiO.WriteLine(testerePayi.Text);
                    testerepayiO.Close();
                    dort45.sifre.Clear();


                    StreamWriter tcap30 = new StreamWriter("tcap30.txt");
                    tcap30.WriteLine(tcap3.Text);
                    tcap30.Close();
                    StreamWriter tcap35n = new StreamWriter("tcap35.txt");
                    tcap35n.WriteLine(tcap35.Text);
                    tcap35n.Close();
                    StreamWriter tcap40 = new StreamWriter("tcap40.txt");
                    tcap40.WriteLine(tcap4.Text);
                    tcap40.Close();





                    StreamWriter testerecapyaz = new StreamWriter("testerecapi.txt");
                    testerecapyaz.WriteLine(testerecap.Text);
                    testerecapyaz.Close();







                    this.Hide();
                }
                else
                {
                    MessageBox.Show("İPTAL EDİLDİ!");
                }
            }
        }

        private void testerecap_TextChanged(object sender, EventArgs e)
        {
            if (testerecap.Text == "300")
            {
                StreamReader sr = new StreamReader("testerexy300.txt");
                StreamReader ss = new StreamReader("zofsetkacigi300.txt");
                testerexy.Text = sr.ReadLine();
                zoffsetKacigi.Text = ss.ReadLine();
                sr.Close();
                ss.Close();
            }
            else if (testerecap.Text == "350")
            {
                StreamReader sr = new StreamReader("testerexy350.txt");
                StreamReader ss = new StreamReader("zofsetkacigi350.txt");
                testerexy.Text = sr.ReadLine();
                zoffsetKacigi.Text = ss.ReadLine();
                sr.Close();
                ss.Close();
            }
            else if (testerecap.Text == "400")
            {
                StreamReader sr = new StreamReader("testerexy400.txt");
                StreamReader ss = new StreamReader("zofsetkacigi400.txt");
                testerexy.Text = sr.ReadLine();
                zoffsetKacigi.Text = ss.ReadLine();
                sr.Close();
                ss.Close();
            }
            else
            {
                testerexy.Text = "0";
                zoffsetKacigi.Text = "0";
            }
        }

        private void xyKacikligi_TextChanged(object sender, EventArgs e)
        {

        }

        private void sifir45kesim_TextChanged(object sender, EventArgs e)
        {

        }

        private void sag45kacık_TextChanged(object sender, EventArgs e)
        {

        }

        private void kırkbes180kesimayarla_TextChanged(object sender, EventArgs e)
        {

        }

        private void sol45kesimkacik_TextChanged(object sender, EventArgs e)
        {

        }

        private void zKacikligi_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void yuzSeksenZsifir_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
