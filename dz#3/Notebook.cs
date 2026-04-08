using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_3
{
    public class Notebook
    {
        private string model;
        private double cpuFrequency;
        private int ramSize;
        private int hddSize;
        private double weight;

        public Notebook()
        {
            model = "Unknown";
            cpuFrequency = 0;
            ramSize = 0;
            hddSize = 0;
            weight = 0;
        }

        public Notebook(string model, double cpuFrequency, int ramSize, int hddSize, double weight)
        {
            this.model = model;
            this.cpuFrequency = cpuFrequency;
            this.ramSize = ramSize;
            this.hddSize = hddSize;
            this.weight = weight;
        }

        public string Info()
        {
            return $"Ноутбук: {model}, Процессор: {cpuFrequency} ГГц, ОЗУ: {ramSize} ГБ, Жесткий диск: {hddSize} ГБ, Масса: {weight} кг";
        }
    }
}
