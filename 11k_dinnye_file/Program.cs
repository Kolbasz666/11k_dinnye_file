namespace _11k_dinnye_file
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Dinnye> list = FileManager.ReadFile("dinnye.csv");

            foreach (Dinnye item in list)
            {
                Console.WriteLine(item);
            }
            //legnehezbb dinnye
            //legkönnyebb dinnye

            Dinnye heavy = list.First();
            foreach (Dinnye item in list)
            {
                if (item.weight > heavy.weight) heavy = item;
            }

            //átlag dinnye súly

            Console.ReadKey();
        }
    }
}
