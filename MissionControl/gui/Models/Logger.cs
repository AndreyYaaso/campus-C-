using System.Collections.Generic;
using System;
using System.IO;

namespace Travelling
{
    public class Logger<T>
    {
        private List<T> ourfile = new List<T>();

        public void Add(T entry)
        {
            ourfile.Add(entry);
        }

        public void Flush(string filePath)
        {
            foreach (T item in ourfile)
            {
                File.AppendAllText(filePath, item.ToString());
                File.AppendAllText(filePath, "\n");
            }
            ourfile.Clear();
        }

    }
}
