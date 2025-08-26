using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using System.Text.RegularExpressions;
using System.Diagnostics;

namespace ExtractWordsFromBook
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Context = this;
            IrregularVerbs = new List<string>();
            SimpleWords = new List<string>();
            AllWords = new List<string>();
            string[] Irregulars = { "arise", "awake", "be", "bear", "beat", "become", "begin", "bend", "bet", "bind", "bite", "bleed", "blow", "break", "breed", "bring", "broadcast", "build", "burn", "burst", "buy", "can", "catch", "choose", "cling", "come", "cost", "creep", "cut", "deal", "dig", "do", "draw", "dream", "drink", "drive", "eat", "fall", "feed", "feel", "fight", "find", "fly", "forbid", "forget", "forgive", "freeze", "get", "give", "go", "grind", "grow", "hang", "have", "hear", "hide", "hit", "hold", "hurt", "keep", "kneel", "know", "lay", "lead", "lean", "learn", "leave", "lend", "lie", "lie", "light", "lose", "make", "may", "mean", "meet", "mow", "must", "overtake", "pay", "put", "read", "ride", "ring", "rise", "run", "saw", "say", "see", "sell", "send", "set", "sew", "shake", "shall", "shed", "shine", "shoot", "show", "shrink", "shut", "sing", "sink", "sit", "sleep", "slide", "smell", "sow", "speak", "spell", "spend", "spill", "spit", "spread", "stand", "steal", "stick", "sting", "stink", "strike", "swear", "sweep", "swell", "swim", "swing", "take", "teach", "tear", "tell", "think", "throw", "understand", "wake", "wear", "weep", "will", "win", "wind", "write" };
            foreach (string s in Irregulars) IrregularVerbs.Add(s.Substring(0, 1).ToUpper() + s.Substring(1).ToLower());
            foreach (string s in Dictionary.SimpleWordsArray) SimpleWords.Add(s.Substring(0, 1).ToUpper() + s.Substring(1).ToLower());
            foreach (string s in Dictionary.AllWordsArray) AllWords.Add(s.Substring(0, 1).ToUpper() + s.Substring(1).ToLower());
            SimpleWords.Sort();
            IrregularVerbs.Sort();
        }
        public static Form1 Context;
        public static List<string> NewWords;
        public static List<string> SimpleWords;
        public static List<string> SaveWords;
        public static List<string> IrregularVerbs;
        public static List<string> AllWords;

        public static List<Compare> Files;
        public class Compare
        {
            public string Name = "";
            public List<string> OriginalWords;
            public List<string> TotallyNews;
            public List<string> CommonWords;
            public List<string> LessCommons;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            progressBar1.Width = Width - (858 - 806);
            btnFindWords.Width = progressBar1.Width;
            btnCompareFiles.Width = progressBar1.Width;
            btnSaveCompareResults.Width = progressBar1.Width;

        }

        private void btnFindWords_Click(object sender, EventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            op.Filter = "Text file|*.txt|All files|*.*";
            if (op.ShowDialog() == DialogResult.OK)
            {
                NewWords = new List<string>();
                var t = new Thread(() => FindWordsFromFile(op.FileName));
                t.IsBackground = true;
                t.Start();
            }
        }

        public static void FindWordsFromFile(string filename)
        {
            string[] Lines= File.ReadAllLines(filename);
            int lastpercent = -1;
            for(int l=0;l<Lines.Length;l++)
            {
                int percent = (1+l) * 100 / Lines.Length;
                if(percent!=lastpercent)
                {
                    lastpercent = percent;
                    UpdateProgress(percent);
                }
                Regex rgx = new Regex("[^a-zA-Z ']");
                Lines[l] = rgx.Replace(Lines[l], " ");
                string[] words = Lines[l].Split(' ');
                foreach(string word in words)
                {
                    if (word.Length > 2) AddWord(word);
                }
                words = null;
            }
            ExtractNoneRepeatedWords();
        }

        public static void UpdateProgress(int percent)
        {
            try
            {
                if (Context.InvokeRequired)
                {
                    Context.BeginInvoke((MethodInvoker)delegate
                    {
                        // Running on the UI thread
                        Context.progressBar1.Value = percent;
                        Context.progressBar1.Refresh();
                    });
                }
                else
                {
                    // Running on the UI thread
                    Context.progressBar1.Value = percent;
                    Context.progressBar1.Refresh();
                }
            }
            catch { }
        }
        public static void UpdateCounts()
        {
            try
            {
                if (Context.InvokeRequired)
                {
                    Context.BeginInvoke((MethodInvoker)delegate
                    {
                        // Running on the UI thread
                        Context.lblNew.Text = NewCount.ToString();
                        Context.lblRepeated.Text = RepeatedCount.ToString();
                    });
                }
                else
                {
                    // Running on the UI thread
                    Context.lblNew.Text = NewCount.ToString();
                    Context.lblRepeated.Text = RepeatedCount.ToString();
                }
            }
            catch { }
        }
        public static void UpdateCompareCounts()
        {
            try
            {
                if (Context.InvokeRequired)
                {
                    Context.BeginInvoke((MethodInvoker)delegate
                    {
                        // Running on the UI thread
                        Context.lblCompareResults.Text = CreateCompareCountsString();
                    });
                }
                else
                {
                    // Running on the UI thread
                    Context.lblCompareResults.Text = CreateCompareCountsString();
                }
            }
            catch { }
        }
        public static string CreateCompareCountsString()
        {
            string result = "Compare Results:\n";
            foreach(Compare compare in Files)
            {
                result += "  "+compare.Name + ":\n";
                result += "     > TotallyNews:" + compare.TotallyNews.Count.ToString("000000") + "     "+ "LessCommons:" + compare.LessCommons.Count.ToString("000000")+"     "+"CommonWords:" + compare.CommonWords.Count.ToString("000000")+"\n";
            }
            return result;
        }
        public static void AddWord(string Word)
        {
            try
            {
                if(Word.Length>1) if (Word.Substring(0, 1).Equals("'")) Word = Word.Substring(1);
                if (Word.Length > 1) if (Word.Substring(Word.Length-1, 1).Equals("'")) Word = Word.Substring(0,Word.Length-1);
                if (Word.Length > 2)
                {
                    string Newword = Word.Substring(0, 1).ToUpper() + Word.Substring(1).ToLower();
                    if (!NewWords.Contains(Newword))
                    {
                        //if (!Newword.Equals(Word))
                        //{
                        //    if (!AllWords.Contains(Newword))
                        //    {
                        //        string Simplest1 = MakeSimplestForm(Newword);
                        //        List<string> Similars1 = AllWords.Where(x => x.Contains(Simplest1)).ToList();
                        //        List<string> Similars2 = Similars1.Where(x => (EndsWithThings(x) || x.Equals(Simplest1) || x.Equals(Newword))).ToList();
                        //        if (Similars2.Count == 0) return;
                        //    }
                        //}
                        string Simplest = MakeSimplestForm(Newword);
                        List<string> Similars = SimpleWords.Where(x => x.Contains(Simplest) && (EndsWithThings(x) || x.Equals(Simplest) || x.Equals(Newword))).ToList();
                        if (Similars.Count == 0)
                        {
                            if (!NewWords.Contains(Newword)) NewWords.Add(Newword);
                        }
                        if (Context.InvokeRequired)
                        {
                            Context.BeginInvoke((MethodInvoker)delegate
                            {
                            // Running on the UI thread
                            Context.lblWordsCount.Text = "" + NewWords.Count;
                            });
                        }
                        else
                        {
                            // Running on the UI thread
                            Context.lblWordsCount.Text = "" + NewWords.Count;
                        }
                    }
                }
                
            }
            catch { }
        }

        private void btnSaveWords_Click(object sender, EventArgs e)
        {
            SaveList(ref SaveWords);
        }
        public static int NewCount=0, RepeatedCount=0;
        public static void ExtractNoneRepeatedWords()
        {
            NewCount = 0; RepeatedCount = 0;
            SaveWords = new List<string>();
            int k = 0, lastpercent = -1;
            int Count = NewWords.Count;
            foreach (string Word in NewWords)
            {
                string Simplest = MakeSimplestForm(Word);
              
                List<string> Similars = NewWords.Where(x => x.Contains(Simplest) && EndsWithThings(x)).ToList();
                if (Similars.Count > 0)
                {
                    string Smallest = Similars[0];
                    bool added = false;
                    foreach (string s in Similars)
                    {
                        if (Smallest.Length > s.Length)
                        {
                            List<string> Irregulars = IrregularVerbs.Where(x => x.Contains(s)).ToList();
                            if (Irregulars.Count == 0) Smallest = s;
                            else if (!SaveWords.Contains(s))
                            {
                                NewCount++; SaveWords.Add(s); added = true;
                            }
                        }
                    }

                    if (!SaveWords.Contains(Smallest)) { NewCount++; SaveWords.Add(Smallest); added = true; }
                    else if (added == false) { RepeatedCount++; }
                }else
                {
                    if (!SaveWords.Contains(Word))
                    {
                        NewCount++; SaveWords.Add(Word);
                    }
                }
                k++;
                int percent = k * 100 / Count;
                if (percent != lastpercent)
                {
                    lastpercent = percent;
                    UpdateProgress(percent);
                    UpdateCounts();
                }
            }
        }

        public static void SaveList(ref List<string> List)
        {
            // Running on the UI thread
            SaveFileDialog op = new SaveFileDialog();
            op.Filter = "Text file|*.txt|All files|*.*";
            //List.Sort();
            if (op.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(op.FileName, "");
                File.AppendAllLines(op.FileName, List);
            }
            MessageBox.Show("File saved successfully to " + op.FileName);
        }

        private static string MakeSimplestForm(string Word)
        {
            string Simplest = "";
            string Last1 = "", Last2 = "", Last3 = "", Body = "" ;
            if (Word.Length < 2) return Word;
            if (EndsWith(Word, "ed", ref Body, ref Last1, ref Last2, ref Last3))
            {
                if(Word.Equals("Abandoned"))
                {
                    int a = 0;
                    a++;
                }
                if (Word.Length < 4) Simplest = Word;
                else if (Last1.Equals("e") || Last1.Equals("o") || Last1.Equals("y"))
                {
                    Simplest = Body + "e";
                }
                else if (Last1.Equals("l") && Last2.Equals("l"))
                {
                    Simplest = Body.Substring(0, Body.Length - 1);
                }
                else if (Last1.Equals(Last2) && !IsVowel(Last1) && IsVowel(Last3))
                {
                    Simplest = Body.Substring(0, Body.Length - 1);
                }
                else if (Last1.Equals("k") && Last2.Equals("c"))
                {
                    Simplest = Body.Substring(0, Body.Length - 1);
                }
                else Simplest = Body;
            }
            else if (EndsWith(Word, "ing", ref Body, ref Last1, ref Last2, ref Last3))
            {
                if (Word.Length < 5) Simplest = Word;
                if (Last1.Equals("e")&&(Last2.Equals("e") || Last2.Equals("o") || Last2.Equals("y")))
                {
                    Simplest = Body;
                }
                else if (Last1.Equals("l") && Last2.Equals("l"))
                {
                    Simplest = Body.Substring(0, Body.Length - 1);
                }
                else if (Last1.Equals(Last2) && !IsVowel(Last1) && IsVowel(Last3))
                {
                    Simplest = Body.Substring(0, Body.Length - 1);
                }
                else if (Last1.Equals("k") && Last2.Equals("c"))
                {
                    Simplest = Body.Substring(0, Body.Length - 1);
                }
                else Simplest = Body;
            }
            else if (EndsWith(Word, "er", ref Body, ref Last1, ref Last2, ref Last3))
            {
                if (Word.Length < 4) Simplest = Word;
                if (Last1.Equals("k") && Last2.Equals("c"))
                {
                    Simplest = Body.Substring(0, Body.Length - 1);
                }
                else Simplest = Body;
            }
            else if (EndsWith(Word, "'s", ref Body, ref Last1, ref Last2, ref Last3))
            {
                if (Word.Length < 4) Simplest = Word;
                Simplest = Body;
            }
            else if (EndsWith(Word, "es", ref Body, ref Last1, ref Last2, ref Last3))
            {
                if (Word.Length < 4) Simplest = Word;
                if ((Last1.Equals("s") && Last2.Equals("s"))){
                    Body.Substring(0, Body.Length - 1);
                }
                else if ((Last1.Equals("s") && Last2.Equals("h")) || (Last1.Equals("c") && Last2.Equals("h")) )
                {
                    Simplest = Body;
                }
                else if(Last1.Equals("s")|| Last1.Equals("z") || Last1.Equals("x") )
                {
                    Simplest = Body;
                }
                Simplest = Body;
            }
            else if (EndsWith(Word, "ies", ref Body, ref Last1, ref Last2, ref Last3))
            {
                if (Word.Length < 5) Simplest = Word;
                Simplest = Body+"y";
            }
            else if (EndsWith(Word, "s", ref Body, ref Last1, ref Last2, ref Last3))
            {
                Simplest = Body;
            }
            else Simplest = Word;
            return Simplest.Substring(0, 1).ToUpper() + Simplest.Substring(1).ToLower();
        }

        private static bool EndsWithThings(string Word)
        {
            string Last1 = "", Last2 = "", Last3 = "", Body = "";
                 if (EndsWith(Word, "ment")) return true;
            else if (EndsWith(Word, "less")) return true;
            else if (EndsWith(Word, "ing")) return true;
            else if (EndsWith(Word, "ies")) return true;
            else if (EndsWith(Word, "est")) return true;
            else if (EndsWith(Word, "ion")) return true;
            else if (EndsWith(Word, "nes")) return true;
            else if (EndsWith(Word, "nes")) return true;
            else if (EndsWith(Word, "ed")) return true;
            else if (EndsWith(Word, "er")) return true;
            else if (EndsWith(Word, "'s")) return true;
            else if (EndsWith(Word, "es")) return true;
            else if (EndsWith(Word, "er")) return true;
            else if (EndsWith(Word, "ly")) return true;
            else if (EndsWith(Word, "s")) return true;
            else if (EndsWith(Word, "e")) return true;
            else return false;
            return true;
        }


        private static bool EndsWith(string Word,String Param,ref string Body,ref string Last1, ref string Last2, ref string Last3)
        {
            int w = Word.Length;
            int p = Param.Length;
            if (w > p)
            {
                if (Word.Substring(w - p).Equals(Param))
                {
                    Body= Word.Substring(0, w - p);
                    Last1 = Word.Substring(w - p - 1, 1);
                    if (w - p - 2 >= 0) Last2 = Word.Substring(w - p - 2, 1);
                    else Last2 = "";
                    if (w - p - 3>= 0) Last3 = Word.Substring(w - p - 3, 1);
                    else Last3 = "";
                    return true;
                }
            }
            return false;
        }
        private static bool EndsWith(string Word, String Param)
        {
            int w = Word.Length;
            int p = Param.Length;
            if (w > p)
            {
                if (Word.Substring(w - p).Equals(Param))
                {
                    return true;
                }
            }
            return false;
        }

        private void btnCompareFiles_Click(object sender, EventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            op.Filter = "Text file|*.txt|All files|*.*";
            op.Multiselect = true;
            Files = new List<Compare>();
            int cnt = 0;
            if (op.ShowDialog() == DialogResult.OK)
            {
                foreach(string address in op.FileNames)
                {
                    List<string> FileWords = new List<string>();
                    foreach (string line in File.ReadAllLines(address))
                    {
                        FileWords.Add(line);
                        cnt++;
                    }
                    Compare compare = new Compare();
                    compare.Name = new FileInfo(address).Name;
                    compare.OriginalWords = FileWords;
                    compare.CommonWords = new List<string>();
                    compare.TotallyNews = new List<string>();
                    compare.LessCommons = new List<string>();
                    Files.Add(compare);
                }
                if (chkCompareDictionary.Checked)
                {
                    Compare Dictionary = new Compare();
                    Dictionary.Name = "Dictionary.txt";
                    Dictionary.OriginalWords = new List<string>();
                    Dictionary.OriginalWords.AddRange(AllWords);
                    Dictionary.CommonWords = new List<string>();
                    Dictionary.TotallyNews = new List<string>();
                    Dictionary.LessCommons = new List<string>();
                    Files.Add(Dictionary);
                }
            }
            lblWordsCount.Text = cnt.ToString();
            var t = new Thread(() => ExtractNoneRepeatedWordsFromFiles());
            t.IsBackground = true;
            t.Start();
        }
        public static void ExtractNoneRepeatedWordsFromFiles()
        {
            NewCount = 0; RepeatedCount = 0;
            SaveWords = new List<string>();
            int k = 0, lastpercent = -1;
            int Count = 0; 
            foreach (Compare NewWords in Files)
            {
                if (!NewWords.Name.Equals("Dictionary.txt")) Count += NewWords.OriginalWords.Count; 
            }
            int n = 0;
            foreach (Compare NewWords in Files)
            {
                if (NewWords.Name.Equals("Dictionary.txt")) break;
                foreach (string Word in NewWords.OriginalWords)
                {
                    string Simplest = MakeSimplestForm(Word);
                    List<string>[]  Similars= new List<string>[Files.Count];
                    List<string> AllSimilars = new List<string>();
                    int i = 0;
                    if(Word.Equals("About"))
                    {
                        int a = 0;
                        a++;
                    }
                    foreach (Compare Compare in Files)
                    {
                        Similars[i] = new List<string>();
                        Similars[i].AddRange(Compare.OriginalWords.Where(x => x.Contains(Simplest) && (EndsWithThings(x) || x.Equals(Simplest) || x.Equals(Word))).ToList());
                        AllSimilars.AddRange(Similars[i]);
                        i++;
                    }
                    
                    bool TotallyNew = true;
                    bool CommonWord = true;
                    bool LessCommon = false;
                    for(int c=0;c<Files.Count;c++)
                    {
                        if (c != n) { if (Similars[c].Count > 0) TotallyNew = false; }
                        if (c != n) {
                            if (Similars[c].Count == 0)
                                CommonWord = false; }
                        if (c != n) { if (Similars[c].Count > 0) LessCommon = true; }
                    }
                    if (AllSimilars.Count > 0)
                    {
                        string Smallest = AllSimilars[0];
                        bool added = false;
                        foreach (string s in AllSimilars)
                        {
                            if (Smallest.Length > s.Length)
                            {
                                List<string> Irregulars = IrregularVerbs.Where(x => x.Contains(s)).ToList();
                                if (Irregulars.Count == 0) Smallest = s;
                                else
                                {
                                    if (TotallyNew) { if (!NewWords.TotallyNews.Contains(s)) { NewCount++; added = true; NewWords.TotallyNews.Add(s); } }
                                    else if (CommonWord) { if (!NewWords.CommonWords.Contains(s)) { NewCount++; added = true; NewWords.CommonWords.Add(s); } }
                                    else if (LessCommon) { if (!NewWords.LessCommons.Contains(s)) { NewCount++; added = true; NewWords.LessCommons.Add(s); } }
                                    if (!SaveWords.Contains(s)) SaveWords.Add(s);
                                }
                            }
                        }
                        if (TotallyNew) { if (!NewWords.TotallyNews.Contains(Smallest)) { NewCount++; added = true; NewWords.TotallyNews.Add(Smallest); } }
                        else if (CommonWord) { if (!NewWords.CommonWords.Contains(Smallest)) { NewCount++; added = true; NewWords.CommonWords.Add(Smallest); } }
                        else if (LessCommon) { if (!NewWords.LessCommons.Contains(Smallest)) { NewCount++; added = true; NewWords.LessCommons.Add(Smallest); } }
                        if (!SaveWords.Contains(Smallest)) SaveWords.Add(Smallest);
                        if (added == false) { RepeatedCount++; }
                    }
                    k++;
                    int percent = k * 100 / Count;
                    if (percent != lastpercent)
                    {
                        lastpercent = percent;
                        UpdateProgress(percent);
                        UpdateCompareCounts();
                    }
                }
                n++;
            }
        }

        private void btnSaveCompareResults_Click(object sender, EventArgs e)
        {
            SaveComparesList();
        }

        public static void SaveComparesList()
        {
            SaveFileDialog op = new SaveFileDialog();
            op.Filter = "Text file|*.txt|All files|*.*";
            if (op.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(op.FileName, Context.lblCompareResults.Text);
                FileInfo fi = new FileInfo(op.FileName);
                string dir = fi.Directory.FullName;
                foreach (Compare compare in Files)
                {
                    //compare.CommonWords.Sort();
                    File.WriteAllText(dir+"\\"+"CommonWords_"+compare.Name, "");
                    File.AppendAllLines(dir + "\\" + "CommonWords_" + compare.Name, compare.CommonWords);
                    //compare.TotallyNews.Sort();
                    File.WriteAllText(dir + "\\" + "NewWords_" + compare.Name, "");
                    File.AppendAllLines(dir + "\\" + "NewWords_" + compare.Name, compare.TotallyNews);
                    //compare.LessCommons.Sort();
                    File.WriteAllText(dir + "\\" + "LessCommons_" + compare.Name, "");
                    File.AppendAllLines(dir + "\\" + "LessCommons_" + compare.Name, compare.LessCommons);
                }
                //SaveWords.Sort();
                File.WriteAllText(dir + "\\" + "Merge_All.txt" , "");
                File.AppendAllLines(dir + "\\" + "Merge_All.txt", SaveWords);
                Process.Start(dir);
            }
            // Running on the UI thread
            
            
        }

        private void btnToUpperLower_Click(object sender, EventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            op.Filter = "Text file|*.txt|All files|*.*";
            if (op.ShowDialog() == DialogResult.OK)
            {
                NewWords = new List<string>();
                string[] Lines = File.ReadAllLines(op.FileName);
                File.WriteAllText(op.FileName + "2", "");
                for (int l = 0; l < Lines.Length; l++)
                {
                    string word = Lines[l];
                        string line="";
                    line = word[0].ToString().ToUpper() + word.Substring(1)+"\r\n";
                        File.AppendAllText(op.FileName + "2", line);

                    if (l % 500 == 0)
                    { progressBar1.Value = l * 100 / Lines.Length; progressBar1.Refresh(); }
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private static bool IsVowel(string c)
        {
            string Vowels = "aeiou";
            if (Vowels.Contains(c)) return true;
            return false;
        }
    }
}
