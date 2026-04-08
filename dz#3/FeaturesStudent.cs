using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_3
{
    public class FeaturesStudent
    {
        public string FullName { get; set; }
        public int GroupNumber { get; private set; }
        public int RecordBookNumber { get; private set; }
        public string Snils { get; private set; }

        public string Information
        {
            get { return $"ФИО: {FullName}, Группа: {GroupNumber}, Зачетка: {RecordBookNumber}, СНИЛС: {Snils}"; }
        }

        public FeaturesStudent(string fullName, int groupNumber, int recordBookNumber, string snils)
        {
            FullName = fullName;
            GroupNumber = groupNumber;
            RecordBookNumber = recordBookNumber;
            Snils = snils;
        }
    }
}
