
using System;

namespace ConsoleApp34
{
    class ForeignPassport
    {
        private string passportNumber;
        private string surname;
        private string name;
        private string patronymic;
        private DateTime issueDate;
        private DateTime expiryDate;
        private string authority;

        public string PassportNumber
        {
            get { return passportNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Номер паспорта не може бути порожнім.");

                if (value.Length != 9)
                    throw new Exception("Номер паспорта повинен містити 9 символів.");

                passportNumber = value;
            }
        }

        public string Surname
        {
            get { return surname; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Прізвище не може бути порожнім.");

                surname = value;
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Ім'я не може бути порожнім.");

                name = value;
            }
        }

        public string Patronymic
        {
            get { return patronymic; }
            set
            {
                patronymic = value;
            }
        }

        public DateTime IssueDate
        {
            get { return issueDate; }
            set
            {
                if (value > DateTime.Today)
                    throw new Exception("Дата видачі не може бути майбутньою.");

                issueDate = value;
            }
        }

        public DateTime ExpiryDate
        {
            get { return expiryDate; }
            set
            {
                if (value <= IssueDate)
                    throw new Exception("Дата закінчення повинна бути пізніше дати видачі.");

                expiryDate = value;
            }
        }

        public string Authority
        {
            get { return authority; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Орган видачі не може бути порожнім.");

                authority = value;
            }
        }

        public ForeignPassport(
            string passportNumber,
            string surname,
            string name,
            string patronymic,
            DateTime issueDate,
            DateTime expiryDate,
            string authority)
        {
            PassportNumber = passportNumber;
            Surname = surname;
            Name = name;
            Patronymic = patronymic;
            IssueDate = issueDate;
            ExpiryDate = expiryDate;
            Authority = authority;
        }

        public override string ToString()
        {
            return "ІНФОРМАЦІЯ ПРО ЗАКОРДОННИЙ ПАСПОРТ" +
                   "\nНомер паспорта: " + PassportNumber +
                   "\nПрізвище: " + Surname +
                   "\nІм'я: " + Name +
                   "\nПо батькові: " + Patronymic +
                   "\nДата видачі: " + IssueDate.ToShortDateString() +
                   "\nДата закінчення: " + ExpiryDate.ToShortDateString() +
                   "\nОрган видачі: " + Authority;
        }
    }

    internal class Program2
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Введіть номер паспорта (9 символів): ");
                string number = Console.ReadLine();

                Console.Write("Введіть прізвище: ");
                string surname = Console.ReadLine();

                Console.Write("Введіть ім'я: ");
                string name = Console.ReadLine();

                Console.Write("Введіть по батькові: ");
                string patronymic = Console.ReadLine();

                Console.Write("Введіть дату видачі (дд.мм.рррр): ");
                DateTime issueDate = DateTime.Parse(Console.ReadLine());

                Console.Write("Введіть дату закінчення (дд.мм.рррр): ");
                DateTime expiryDate = DateTime.Parse(Console.ReadLine());

                Console.Write("Введіть орган видачі: ");
                string authority = Console.ReadLine();

                ForeignPassport passport = new ForeignPassport(
                    number,
                    surname,
                    name,
                    patronymic,
                    issueDate,
                    expiryDate,
                    authority
                );

                Console.WriteLine();
                Console.WriteLine(passport);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }
    }
}
