using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Var_6
{
    public class SubjectIndex
    {
        private class Entry
        {
            public string Word;
            public ArrayList Pages;
        }

        private ArrayList index;

        public SubjectIndex()
        {
            index = new ArrayList();
        }

        public void AddWord(string word, ArrayList pages)
        {
            Entry entry = new Entry();
            entry.Word = word;
            entry.Pages = pages;
            index.Add(entry);
        }

        public void CreateFromFile(string fileName)
        {
            index.Clear();
            string[] lines = File.ReadAllLines(fileName);

            foreach (string line in lines)
            {
                if (line == "") continue;

                string[] parts = line.Split('|');
                string word = parts[0];
                string[] nums = parts[1].Split(',');

                ArrayList pages = new ArrayList();
                foreach (string n in nums)
                {
                    pages.Add(int.Parse(n.Trim()));
                }

                AddWord(word, pages);
            }
        }

        public string[] GetDisplayLines()
        {
            if (index.Count == 0)
                return new string[] { "Указатель пуст" };

            string[] lines = new string[index.Count];
            for (int i = 0; i < index.Count; i++)
            {
                Entry e = (Entry)index[i];
                string pages = "";
                for (int j = 0; j < e.Pages.Count; j++)
                {
                    pages += e.Pages[j];
                    if (j < e.Pages.Count - 1) pages += ", ";
                }
                lines[i] = e.Word + ": " + pages;
            }
            return lines;
        }

        public string GetPagesByWord(string word)
        {
            foreach (Entry e in index)
            {
                if (e.Word.ToLower() == word.ToLower())
                {
                    string pages = "";
                    for (int i = 0; i < e.Pages.Count; i++)
                    {
                        pages += e.Pages[i];
                        if (i < e.Pages.Count - 1) pages += ", ";
                    }
                    return pages;
                }
            }
            return null;
        }

        public bool RemoveWord(string word)
        {
            for (int i = 0; i < index.Count; i++)
            {
                Entry e = (Entry)index[i];
                if (e.Word.ToLower() == word.ToLower())
                {
                    index.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }
    }
}
