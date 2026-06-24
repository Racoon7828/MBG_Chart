using HtmlAgilityPack;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        DataTable dt = new DataTable();

        MongoClient client = new MongoClient();
        IMongoDatabase db;
        IMongoCollection<Music> collection;

        //db에서 받아온 값을 List에 저장
        List<Music> melon_test = new List<Music>();
        List<Music> bugs_test = new List<Music>();
        List<Music> genie_test = new List<Music>();
        List<Music> temp_test = new List<Music>();
        List<Music> merge_test = new List<Music>();

        public Form1()
        {
            InitializeComponent();

            dt.Columns.Add("순위");
            dt.Columns.Add("곡정보");
            dt.Columns.Add("가수");

            //dataGridView 정렬막기
            dataGridView1.DataSource = dt;
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            this.dataGridView1.Columns["순위"].Frozen = true;

            client = new MongoClient();
            db = client.GetDatabase("Music");

            SetButtonsEnabled(false);
            this.Load += async (s, e) => await InitDataAsync();
        }

        private async Task InitDataAsync()
        {
            textBox1.Text = "로딩 중...";
            db.DropCollection("full");
            db.DropCollection("temp");
            db.DropCollection("last");
            try
            {
                await Task.Run(() => { Melon(); Bugs(); Genie(); Merge(); });
                textBox1.Text = "로딩 완료";
            }
            catch (Exception ex)
            {
                MessageBox.Show("데이터 로딩 실패: " + ex.Message);
                textBox1.Text = "로딩 실패";
            }
            finally
            {
                SetButtonsEnabled(true);
            }
        }

        private void SetButtonsEnabled(bool enabled)
        {
            IntegraBtn.Enabled = enabled;
            MelonBtn.Enabled = enabled;
            BugsBtn.Enabled = enabled;
            GnineBtn.Enabled = enabled;
        }

        private void IntegraBtn_Click(object sender, EventArgs e)
        {
            textBox1.Text = "통합순위차트";
            Viewer(merge_test, 100);
        }

        private void MelonBtn_Click(object sender, EventArgs e)
        {
            textBox1.Text = "멜론차트";
            Viewer(melon_test, melon_test.Count);
        }

        private void BugsBtn_Click(object sender, EventArgs e)
        {
            textBox1.Text = "벅스차트";
            Viewer(bugs_test, bugs_test.Count);
        }

        private void GenieBtn_Click(object sender, EventArgs e)
        {
            textBox1.Text = "지니차트";
            Viewer(genie_test, genie_test.Count);
        }

        private void MyListAddBtn_Click(object sender, EventArgs e) //myListDB에 추가하기
        {
            collection = db.GetCollection<Music>("MyList");

            if (dataGridView1.CurrentRow==null)
            {
                MessageBox.Show("노래를 선택해 주세요");
            }
            else
            {
                int rowIndex = dataGridView1.CurrentCell.RowIndex;

                Music program = new Music
                {
                    rank = dt.Rows[rowIndex][0].ToString(),
                    title = dt.Rows[rowIndex][1].ToString(),
                    singer = dt.Rows[rowIndex][2].ToString()
                };
                collection.InsertOne(program);
                MessageBox.Show("노래가 추가되었습니다.");
            }
        }

        private void MyListOpenBtn_Click(object sender, EventArgs e) //db정보를 넘겨 mylist Form2로 보내기
        {
            Form2 outForm = new Form2(db);
            outForm.Show();
        }

        private async void resetBtn_Click(object sender, EventArgs e) //데이터 테이블 전체 초기화 이후 다시 크롤링 해서 DB 저장하는 버튼
        {
            if (dataGridView1.DataSource != null)
                dataGridView1.DataSource = (dataGridView1.DataSource as DataTable).Clone();

            SetButtonsEnabled(false);
            textBox1.Text = "로딩 중...";
            db.DropCollection("full");
            db.DropCollection("temp");
            db.DropCollection("last");
            try
            {
                await Task.Run(() => { Melon(); Bugs(); Genie(); Merge(); });
                MessageBox.Show("성공적으로 초기화 되었습니다.");
                textBox1.Text = "로딩 완료";
            }
            catch (Exception ex)
            {
                MessageBox.Show("초기화 실패: " + ex.Message);
                textBox1.Text = "로딩 실패";
            }
            finally
            {
                SetButtonsEnabled(true);
            }
        }

        private void showVidBtn_Click(object sender, EventArgs e) //선택한 노래를 재생하는 버튼
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("노래를 선택해 주세요");
            }
            else
            {
                video takeVideoID = new video();
                string title = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                string singer = dataGridView1.CurrentRow.Cells[2].Value.ToString();

                string videoID = takeVideoID.takeVideoId(title, singer);
                if (string.IsNullOrEmpty(videoID))
                {
                    MessageBox.Show("영상을 찾을 수 없습니다.");
                    return;
                }
                Form3 outForm = new Form3(videoID);
                outForm.Show();
            }
        }

        private void infoBtn_Click(object sender, EventArgs e) //선택한 노래의 정보를 보여주는 버튼
        {

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("노래를 선택해 주세요");
            }
            else
            {
                int rowIndex = dataGridView1.CurrentCell.RowIndex;
                string title = dt.Rows[rowIndex][1].ToString();
                string singer = dt.Rows[rowIndex][2].ToString();

                Form4 outForm = new Form4(title, singer);
                outForm.Show();
            }
        }

        private void chartBtn_Click(object sender, EventArgs e) //선택한 노래의 통합 및 3사 순위표를 차트로 보여주는 버튼
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("노래를 선택해 주세요");
            }
            else
            {
                string selectSongTitle = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                Form5 outForm = new Form5(selectSongTitle);
                outForm.Show();
            }

        }

        private void Melon() //멜론크롤링
        {
            HtmlWeb web = new HtmlWeb();
            web.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
            HtmlAgilityPack.HtmlDocument doc = web.Load("https://www.melon.com/chart/index.htm");

            var rows = doc.DocumentNode.SelectNodes("//table//tr[.//a[contains(@href,'songId=')]]");
            if (rows == null) throw new Exception("멜론 파싱 실패 - XPath 확인 필요");

            db.DropCollection("Melon");
            collection = db.GetCollection<Music>("Melon");

            int rank = 1;
            foreach (var row in rows)
            {
                var titleNode = row.SelectSingleNode(".//a[contains(@href,'songId=')]");
                var singerNode = row.SelectSingleNode(".//a[contains(@href,'artistId=')]");
                if (titleNode == null || singerNode == null) continue;

                collection.InsertOne(new Music
                {
                    rank = rank.ToString(),
                    title = CleanText(titleNode.InnerText),
                    singer = singerNode.InnerText.Trim()
                });
                rank++;
            }

            melon_test = collection.AsQueryable().ToList<Music>();
        }

        private void Bugs() //벅스 크롤링
        {
            HtmlWeb web = new HtmlWeb();
            web.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
            HtmlAgilityPack.HtmlDocument doc = web.Load("https://music.bugs.co.kr/chart/track/realtime/total");

            var rows = doc.DocumentNode.SelectNodes("//tr[contains(@class,'list')]");
            if (rows == null) throw new Exception("벅스 파싱 실패 - XPath 확인 필요");

            db.DropCollection("Bugs");
            collection = db.GetCollection<Music>("Bugs");

            int rank = 1;
            foreach (var row in rows)
            {
                var titleNode = row.SelectSingleNode(".//p[@class='title']/a");
                var singerNode = row.SelectSingleNode(".//p[@class='artist']/a");
                if (titleNode == null || singerNode == null) continue;

                collection.InsertOne(new Music
                {
                    rank = rank.ToString(),
                    title = CleanText(titleNode.InnerText),
                    singer = singerNode.InnerText.Trim()
                });
                rank++;
            }

            bugs_test = collection.AsQueryable().ToList<Music>();
        }

        private void Genie() //지니 크롤링
        {
            db.DropCollection("Genie");
            collection = db.GetCollection<Music>("Genie");

            string dateStr = DateTime.Now.ToString("yyyyMMdd");
            string hour = DateTime.Now.Hour.ToString("D2");
            int rank = 1;

            for (int i = 1; i <= 2; i++)
            {
                string url = $"https://www.genie.co.kr/chart/top200?ditc=D&ymd={dateStr}&hh={hour}&rtm=Y&pg={i}";
                HtmlWeb web = new HtmlWeb();
                web.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
                HtmlAgilityPack.HtmlDocument doc = web.Load(url);

                var items = doc.DocumentNode.SelectNodes("//tbody/tr[@class='list']");
                if (items == null) continue;

                foreach (var item in items)
                {
                    var titleNode = item.SelectSingleNode(".//a[@class='title ellipsis']");
                    var singerNode = item.SelectSingleNode(".//td[@class='info']/a[2]");
                    if (titleNode == null || singerNode == null) continue;

                    collection.InsertOne(new Music
                    {
                        rank = rank.ToString(),
                        title = CleanText(titleNode.InnerText),
                        singer = singerNode.InnerText.Trim()
                    });
                    rank++;
                }
            }

            if (rank == 1) throw new Exception("지니 파싱 실패 - XPath 확인 필요");
            genie_test = collection.AsQueryable().ToList<Music>();
        }

        private string CleanText(string text)
        {
            return text.Trim().Replace("&#39;", "'").Replace("amp;", "").Replace("PROD. BY", "PROD.").ToUpper();
        }

        private void Viewer(List<Music> musics, int count) //dataGridView1에 보여주기위한 함수
        {
            dt.Rows.Clear();
            for (int i = 0; i < count; i++)
            {
                dt.Rows.Add(i + 1, musics[i].title.Replace("&#39;", "'").Replace("amp;", "").Replace("PROD. BY", "PROD."), musics[i].singer.Trim().Replace("&#39;", "'").Replace("amp;", "").Replace("#", ""));
            }

            dataGridView1.DataSource = dt;
        }

        private void Add_db(String platform, HtmlNodeCollection rankNode, HtmlNodeCollection titleNode, HtmlNodeCollection singerNode) //DB에 저장하기위한 함수
        {
            collection = db.GetCollection<Music>(platform);

            for (int i = 0; i < titleNode.Count; i++)
            {
                if (rankNode[i].InnerText.Length > 5)
                {
                    Music platform_music = new Music
                    {
                        rank = rankNode[i].InnerText.ToString().Substring(0,5).Trim(),
                        title = titleNode[i].InnerText.Trim().Replace("&#39;", "'").Replace("amp;", "").Replace("PROD. BY", "PROD.").ToUpper(),
                        singer = singerNode[i].InnerText,
                    };
                    collection.InsertOne(platform_music);
                }
                else
                {
                    Music platform_music = new Music
                    {
                        rank = rankNode[i].InnerText.ToString(),
                        title = titleNode[i].InnerText.Trim().Replace("&#39;", "'").Replace("amp;", "").Replace("PROD. BY", "PROD.").ToUpper(),
                        singer = singerNode[i].InnerText,
                    };
                    collection.InsertOne(platform_music);
                }
            }
        }

        private void full_db(List<Music> musics1, List<Music> musics2) //두개의 리스트를 하나의 리스트로 합치는 함수
        {
            db.DropCollection("full");
            collection = db.GetCollection<Music>("full");

            for (int i = 0; i < musics1.Count; i++)
            {

                if (musics1[i].rank.Length < 5) // if를 사용한 이유는 genie_test의 rank가 ex) 1               상승 이렇게 되어있기때문에 
                {                               // 그것을 제거하기 위함 if를 사용하지않으면 melon_test나 genie_test 같은경우 SubString 오류남
                    Music musics1_full = new Music
                    {
                        rank = musics1[i].rank.Trim(),
                        title = musics1[i].title.ToUpper().Replace("PROD. BY", "PROD.").Replace("&#39;", "'").Replace("amp;", ""),
                        singer = musics1[i].singer.ToUpper()
                    };
                    collection.InsertOne(musics1_full);
                }
                else
                {
                    Music musics1_full = new Music
                    {
                        rank = musics1[i].rank.Substring(0, 5).Trim(),
                        title = musics1[i].title.ToUpper().Replace("PROD. BY", "PROD.").Replace("&#39;", "'").Replace("amp;", ""),
                        singer = musics1[i].singer.ToUpper()
                    };
                    collection.InsertOne(musics1_full);
                }
            }

            for (int i = 0; i < musics2.Count; i++)
            {
                Music musics2_full = new Music
                {
                    rank = musics2[i].rank,
                    title = musics2[i].title.ToUpper().Replace("PROD. BY", "PROD.").Replace("&#39;", "'").Replace("amp;", ""),
                    singer = musics2[i].singer.ToUpper()
                };
                collection.InsertOne(musics2_full);
            }
        }

        private void distinct() //full_db함수를 사용하여 나온 하나의 통합리스트의 중복을 제거하는 함수
        {
            db.DropCollection("temp");
            collection = db.GetCollection<Music>("full");
            List<Music> musics = collection.AsQueryable().ToList<Music>();
            List<ObjectId> del_ID = new List<ObjectId>();

            for (int i = 0; i < 100; i++)
            {
                for (int j = 100; j < musics.Count; j++)
                {

                    if (musics[i].title == musics[j].title)
                    {
                        del_ID.Add(musics[i]._id);
                        del_ID.Add(musics[j]._id);

                        int a = int.Parse(musics[i].rank);
                        int b = int.Parse(musics[j].rank);

                        int add = (a + b) / 2;
                        string temp_rank = add.ToString();

                        Music temp = new Music
                        {
                            rank = temp_rank,
                            title = musics[i].title,
                            singer = musics[i].singer,
                        };
                        collection = db.GetCollection<Music>("temp");
                        collection.InsertOne(temp);
                        collection = db.GetCollection<Music>("full");
                    }
                }
            }

            for (int i = 0; i < del_ID.Count; i++)
            {
                var filter = Builders<Music>.Filter.Eq("_id", del_ID[i]);
                collection.DeleteOne(filter);
            }

            musics = collection.AsQueryable().ToList<Music>();

            for (int i = 0; i < musics.Count; i++)
            {
                Music temp2 = new Music
                {
                    rank = musics[i].rank,
                    title = musics[i].title,
                    singer = musics[i].singer,
                };
                collection = db.GetCollection<Music>("temp");
                collection.InsertOne(temp2);
                collection = db.GetCollection<Music>("full");
            }

            collection = db.GetCollection<Music>("temp");
            temp_test = collection.AsQueryable().ToList<Music>();
        }

        private void Merge() //통합순위db에 rank를 제대로 다시 할당하는 함수 ->최종 통합순위 db라고 보면됨
        {
            full_db(melon_test, bugs_test);
            distinct();

            full_db(genie_test, temp_test);
            distinct();

            int temp_rank;

            collection = db.GetCollection<Music>("temp");
            List<Music> musics = collection.AsQueryable().OrderBy(x => x.rank).ToList();
            db.DropCollection("last");
            collection = db.GetCollection<Music>("last");

            for (int i = 0; i < musics.Count; i++)
            {
                temp_rank = int.Parse(musics[i].rank);

                Music temp = new Music
                {
                    rank_int = temp_rank,
                    title = musics[i].title.ToUpper(),
                    singer = musics[i].singer.ToUpper()
                };
                collection.InsertOne(temp);
            }

            musics = collection.AsQueryable().OrderBy(x => x.rank_int).ToList();
            db.DropCollection("last");
            collection = db.GetCollection<Music>("last");
            for (int i = 0; i < 100; i++)
            {
                Music lastSort = new Music
                {
                    rank = (i + 1).ToString(),
                    title = musics[i].title.ToUpper(),
                    singer = musics[i].singer.ToUpper()
                };
                collection.InsertOne(lastSort);
            }

            merge_test = collection.AsQueryable().ToList<Music>();
        }
    }
}

