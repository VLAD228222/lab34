namespace WindowsFormsApp18
{
    class Student
    {
        string name;
        int year;
        double rating;

        public Student()
        {
            name = "New";
            year = 2018;
            rating = 90.5;
        }

        public Student(string n, int y, double r)
        {
            name = n;
            year = y;
            rating = r;
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Year
        {
            get { return year; }
            set { year = value; }
        }

        public double Rating
        {
            get { return rating; }
            set { rating = value; }
        }
    }
}
