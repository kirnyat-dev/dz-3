namespace dz_3
{
    internal class Program
    {
        static void Main(string[] args)
        {            
            Console.Write("Введите модель ноутбука: ");
            string model = Console.ReadLine();
            Console.Write("Введите тактовую частоту процессора (ГГц): ");
            double cpuFreq = double.Parse(Console.ReadLine());
            Console.Write("Введите объем ОЗУ (ГБ): ");
            int ram = int.Parse(Console.ReadLine());
            Console.Write("Введите объем жесткого диска (ГБ): ");
            int hdd = int.Parse(Console.ReadLine());
            Console.Write("Введите массу (кг): ");
            double weight = double.Parse(Console.ReadLine());

            Notebook userNotebook = new Notebook(model, cpuFreq, ram, hdd, weight);
            Notebook progNotebook = new Notebook("Dell XPS 15", 2.6, 16, 512, 1.8);

            Console.WriteLine("\nПервый ноутбук:");
            Console.WriteLine(userNotebook.Info());
            Console.WriteLine("\nВторой ноутбук:");
            Console.WriteLine(progNotebook.Info());

            FeaturesStudent[] featuresStudents = new FeaturesStudent[3];
            MethodStudent[] methodStudents = new MethodStudent[3];

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nВведите данные для {i + 1}-го студента:");
                Console.Write("ФИО: ");
                string fullName = Console.ReadLine();
                Console.Write("Номер группы: ");
                int group = int.Parse(Console.ReadLine());
                Console.Write("Номер зачетной книжки: ");
                int record = int.Parse(Console.ReadLine());
                Console.Write("СНИЛС: ");
                string snils = Console.ReadLine();

                featuresStudents[i] = new FeaturesStudent(fullName, group, record, snils);
                methodStudents[i] = new MethodStudent(fullName, group, record, snils);
            }

            Console.WriteLine("\nРезультаты для FeaturesStudent");
            foreach (var st in featuresStudents)
            {
                Console.WriteLine(st.Information);
            }

            Console.WriteLine("\nРезультаты для MethodStudent");
            foreach (var st in methodStudents)
            {
                Console.WriteLine(st.GetInfo());
            }

            Console.Write("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
