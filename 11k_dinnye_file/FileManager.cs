using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11k_dinnye_file
{
    public class FileManager
    {
        public static List<Dinnye> ReadFile(string fileName)
        {
            List<Dinnye> list = new();
            try
            {
                foreach (string item in File.ReadAllLines(fileName, Encoding.UTF8).Skip(1))
                {
                    list.Add(new Dinnye(item.Split(';')));
                }
            }
            catch (Exception error)
            {
                Console.WriteLine(error.Message);
            }
            return list;
        }
    }
}
