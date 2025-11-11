namespace Practice10
{
    public class Book
    {
        private string title;
        private int pages;

        public string Title
        {
            get => title;
            set => title = value;
        }

        public int Pages
        {
            get => pages;
            set
            {
                if (value < 1 || value > 5000)
                    Console.WriteLine("Страниц должно быть от 1 до 5000!");
                else
                    pages = value;
            }
        }

        public Book(string title, int pages)
        {
            Title = title;
            Pages = pages;
        }

        public Book(string title) : this(title, 100) { }

        public Book() : this("Без названия", 1) { }

        public void Read()
        {
            Console.WriteLine($"Читаю книгу \"{Title}\", страниц: {Pages}.");
        }
    }
}
