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
        }
    }
}
