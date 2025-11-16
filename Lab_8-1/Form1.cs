using System;
using System.Drawing;
using System.Windows.Forms;
namespace Lab_8_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Клас для TextBox футбольного клубу з підтримкою ICloneable
        class FootballClubBox : TextBox, ICloneable
        {
            public string ClubName { get; set; }
            public string City { get; set; }
            public int FoundedYear { get; set; }
            public int TitlesWon { get; set; }

            // Конструктор для швидкого створення об'єкта
            public FootballClubBox(string name, string city, int year, int titles)
            {
                ClubName = name;
                City = city;
                FoundedYear = year;
                TitlesWon = titles;

                this.Text = $"{ClubName} ({City}) - {FoundedYear}, Титули: {TitlesWon}";
                this.Size = new Size(300, 30);
                this.BackColor = Color.LightYellow;
            }

            // Метод Clone з використанням MemberwiseClone
            public object Clone()
            {
                return this.MemberwiseClone();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Дані футбольних клубів: Назва, Місто, Рік заснування, Кількість титулів
            var clubsData = new (string Name, string City, int Year, int Titles)[]
            {
                ("Реал Мадрид", "Мадрид", 1902, 35),
                ("Барселона", "Барселона", 1899, 26),
                ("Баварія", "Мюнхен", 1900, 31),
                ("Мілан", "Мілан", 1899, 18),
                ("Манчестер Сіті", "Манчестер", 1880, 9),
                ("ПСЖ", "Париж", 1970, 10),
                ("Інтер", "Мілан", 1908, 19),
                ("Ювентус", "Турин", 1897, 36)
            };

            int yPosition = 50; // координата Y для першої колонки
            foreach (var club in clubsData)
            {
                // Створюємо оригінальний TextBox
                FootballClubBox tb = new FootballClubBox(club.Name, club.City, club.Year, club.Titles);
                tb.Location = new Point(50, yPosition);

                // Клонування об'єкта
                FootballClubBox clonedTB = (FootballClubBox)tb.Clone();
                clonedTB.Location = new Point(400, yPosition); // права колонка
                clonedTB.BackColor = Color.LightBlue; // відрізняємо колір

                // Додаємо обидва TextBox на форму
                this.Controls.Add(tb);
                this.Controls.Add(clonedTB);

                yPosition += 40; // зсув для наступного рядка
            }
        }
    }
}
