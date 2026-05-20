using System.Text.RegularExpressions;

namespace homework3
{
    internal class Program
    {
        //добавляет проблемы в строки,выравниваяя
        public static string[] addprobtoarr(string[] a)
        {
            int m = 0;
            foreach (var s in a)
            {
                if (s.Length % 2 == 0) throw new ArgumentException("err");
                if (s.Length > m) m = s.Length;
            }

            string[] r = new string[a.Length];
            for (int i = 0; i < a.Length; i++)
            {
                int spaces = (m - a[i].Length) / 2;
                string sp = new string(' ', spaces);
                r[i] = sp + a[i] + sp;
            }
            return r;
        }
        //текст без запрещенных слов
        public static string newtext(string[] w, string t)
        {
            foreach (var s in w)
            {
                t = t.Replace(s, new string('*', s.Length));
            }
            return t;
        }
        //возвращать массив, состоящий из самых длинных слов в каждой строке, отсортированный по возрастанию их длин
        public static string[] texttoarr(string[] a)
        {
            char[] p = { ' ', '.', ',', '!', '?' };
            string[] r = new string[a.Length];

            for (int i = 0; i < a.Length; i++)
            {
                string[] words = a[i].Split(p, StringSplitOptions.RemoveEmptyEntries);
                string maxW = "";
                foreach (var w in words)
                {
                    if (w.Length > maxW.Length) maxW = w;
                }
                r[i] = maxW;
            }
            return r;
        }
        //возвращать массив слов, приведённых к нижнему регистру
        public static string[] texttolowarr(string t)
        {
            char[] p = { ' ', '.', ',', ':', ';', '-', '!', '?', '\n' };
            string[] w = t.Split(p, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < w.Length; i++)
            {
                w[i] = w[i].ToLower();
            }
            return w;
        }
        //определяет сколько в тексте почтовых индексов
        public static int countind(string t)
        {
            string[] w = t.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int c = 0;

            foreach (var s in w)
            {
                if (s.Length == 6)
                {
                    bool isDig = true;
                    foreach (char ch in s)
                    {
                        if (ch < '0' || ch > '9')
                        {
                            isDig = false;
                            break;
                        }
                    }
                    if (isDig == true) c+=1;
                }
            }

            return c;
        }
        //определяет сколько в тексте почтовых индексов  с регулярками
        public static int countind2(string t)
        {
            return Regex.Matches(t, @"\b\d{6}\b").Count;
        }
        static void Main(string[] args)
        {
            //task1
            string[] s = { "abc", "abcde", "a", "abcdefg", "abcdefghi" };
            string[] s1 = addprobtoarr(s);
            foreach (var i in s1) Console.WriteLine(i + "\n");
            //task2
            string[] b = { "abc", "qwerty", "fsdof", "sdfsdf" };
            string text = "hello abc user, sdfsdf qwerty please fsdof do hw";
            Console.WriteLine(" ");
            Console.WriteLine(newtext(b, text));
            //task3
            string[] s3 = { "sssss s, longer text!", "worSFd", "eeeeeeee bieewfawf hefwEFre." };
            Console.WriteLine(" ");
            texttoarr(s3);
            foreach (var i in s3) Console.Write(i + " ");
            //task4
            Console.WriteLine(" ");
            Console.WriteLine(" ");
            string s4 = "Hello, Woadsd!\nNew line: tEst; stqweQng.";
            var s5 = texttolowarr(s4);
            foreach (var i in s5) Console.Write(i + " ");
            //task5-6
            string ss5 = "code 123456 test 9876543 000000abc 111222 fake 555";
            Console.WriteLine(" ");
            Console.WriteLine($"Без регулярок: {countind(ss5)}");
            Console.WriteLine(" ");
            Console.WriteLine($"С регулярками: {countind2(ss5)}");

        }
    }
}
