using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_3
{
    public class MethodStudent
    {
        private string fullName;
        private int groupNumber;
        private int recordBookNumber;
        private string snils;

        public MethodStudent(string fullName, int groupNumber, int recordBookNumber, string snils)
        {
            this.fullName = fullName;
            this.groupNumber = groupNumber;
            this.recordBookNumber = recordBookNumber;
            this.snils = snils;
        }

        public void SetFullName(string fullName) { this.fullName = fullName; }
        public string GetFullName() { return fullName; }
        public int GetGroupNumber() { return groupNumber; }
        public int GetRecordBookNumber() { return recordBookNumber; }
        public string GetSnils() { return snils; }

        public string GetInfo()
        {
            return $"ФИО: {fullName}, Группа: {groupNumber}, Зачетка: {recordBookNumber}, СНИЛС: {snils}";
        }
    }
}
