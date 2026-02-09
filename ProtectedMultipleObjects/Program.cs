using System.ComponentModel.Design;

namespace PrivateMultipleObjects
{
    class Music
    {
        protected int _Id;
        protected string _Title;
        protected string _Artist;
        protected string _Genre;

        public Music()
        {
            _Id = 0;
            _Title = string.Empty;
            _Artist = string.Empty;
            _Genre = string.Empty;
        }
        public Music(int id, string title, string artist, string genre)
        {
            _Id = id;
            _Title = title;
            _Artist = artist;
            _Genre = genre;
        }
        // GET
        public int getId()
        {
            return _Id;
        }
        public string getTitle()
        {
            return _Title;
        }
        public string getArtist()
        {
            return _Artist;
        }
        public string getGenre()
        {
            return _Genre;
        }
        // SET
        public void setId(int id)
        {
            _Id = id;
        }
        public void setTitle(string title)
        {
            _Title = title;
        }
        public void setArtist(string artist)
        {
            _Artist = artist;
        }
        public void setGenre(string genre)
        {
            _Genre = genre;
        }
        // ADD CHANGE
        public virtual void addChange()
        {
            Console.Write("Id=");
            _Id = int.Parse(Console.ReadLine());

            Console.Write("Title=");
            _Title = Console.ReadLine();

            Console.Write("Artist=");
            _Artist = Console.ReadLine();

            Console.Write("Genre=");
            _Genre = Console.ReadLine();
        }
        // VIRTUAL PRINT
        public virtual void print()
        {
            Console.WriteLine();
            Console.WriteLine($"ID: {_Id}");
            Console.WriteLine($"Title: {_Title}");
            Console.WriteLine($"Artist: {_Artist}");
            Console.WriteLine($"Genre: {_Genre}");
        }
    }
    // DERIVED CLASS
    class Album : Music
    {
        protected string _AlbumName;
        protected int _Year;
        // DEFAULT CONSTRUCTOR
        public Album() : base()
        {
            _AlbumName = string.Empty;
            _Year = 0;
        }
        // PARAMATERIZED CONS
        public Album(int id, string title, string artist, string genre, string albumName, int year) : base(id, title, artist, genre)
        {
            _AlbumName = albumName;
            _Year = year;
        }
        // GET 
        public string getAlbumName()
        {
            return _AlbumName;
        }
        public int getYear()
        {
            return _Year;
        }
        // SET
        public void setAlbumName(string albumName)
        {
            _AlbumName = albumName;
        }
        public void setYear(int year)
        {
            _Year = year;
        }
        // OVERRIDE ADD CHANGE
        public override void addChange()
        {
            base.addChange();

            Console.Write("Album Name= ");
            _AlbumName = Console.ReadLine();

            Console.Write("Year= ");
            _Year = int.Parse(Console.ReadLine());
        }
        // OVERRIDE PRINT
        public override void print()
        {
            base.print();
            Console.WriteLine($"Album: {_AlbumName}");
            Console.WriteLine($"Year: {_Year}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many songs do you want to enter?: ");
            int maxSongs;
            while (!int.TryParse(Console.ReadLine(), out maxSongs))
                Console.WriteLine("Please enter a whole number");

            Music[] songs = new Music[maxSongs];

            Console.WriteLine("How many albums do you want to enter?: ");
            int maxAlbums;
            while (!int.TryParse(Console.ReadLine(), out maxAlbums))
                Console.WriteLine("Please enter a whole number");

            Album[] albums = new Album[maxAlbums];

            int choice;
            int rec;
            int type;
            int songCounter = 0;
            int albumCounter = 0;

            choice = Menu();
            while (choice != 4)
            {
                Console.WriteLine("Enter 1 for Album: \nEnter 2 for Song: ");
                while (!int.TryParse(Console.ReadLine(), out type))
                    Console.WriteLine("1 for Album: \n2 for Song: ");

                try
                {
                    switch (choice)
                    {
                        case 1: // ADD
                            if (type == 1) // ALBUM
                            {
                                if (albumCounter < maxAlbums)
                                {
                                    albums[albumCounter] = new Album();
                                    albums[albumCounter].addChange();
                                    albumCounter++;
                                }
                                else
                                {
                                    Console.WriteLine("The max number of albums were added");
                                }
                            }
                            else // SONG
                            {
                                if (songCounter < maxSongs)
                                {
                                    songs[songCounter] = new Music();
                                    songs[songCounter].addChange();
                                    songCounter++;
                                }
                                else
                                    Console.WriteLine("The max number of songs were added");
                            }
                            break;

                        case 2: // CHANGE
                            Console.Write("Enter the record number you want to change: ");
                            while (!int.TryParse(Console.ReadLine(), out rec))
                                Console.WriteLine("Enter the record number you want to change: ");
                            rec--;

                            if (type == 1) // ALBUM
                            {
                                while (rec > albumCounter - 1 || rec < 0)
                                {
                                    Console.Write("The number entered is out of range");
                                    while (!int.TryParse(Console.ReadLine(), out rec))
                                        Console.WriteLine("Enter the record number you want to change");
                                    rec--;
                                }
                                albums[rec].addChange();
                            }
                            else // SONG
                            {
                                while (rec > songCounter - 1 || rec < 0)
                                {
                                    Console.Write("The number entered was out of range");
                                    while (!int.TryParse(Console.ReadLine(), out rec))
                                        Console.Write("Enter the record number you want to change: ");
                                    rec--;
                                }
                                songs[rec].addChange();
                            }
                            break;

                        case 3: // PRINT
                            if (type == 1)
                            {
                                for (int i = 0; i < albumCounter; i++)
                                    albums[i].print();
                            }
                            else // Song
                            {
                                for (int i = 0; i < songCounter; i++)
                                    songs[i].print();
                            }
                            break;

                        default:
                            Console.WriteLine("You made an invalid selection, please try again");
                            break;
                    }
                }
                catch (IndexOutOfRangeException e)
                {
                    Console.WriteLine(e.Message);
                }
                catch (FormatException e)
                {
                    Console.WriteLine(e.Message);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                choice = Menu();
            }
        }
        private static int Menu()
        {
            Console.WriteLine("Make a selection from the menu: ");
            Console.WriteLine("1: Add\n2: Change\n3: Print\n4: Quit");
            int selection = 0;

            while (selection < 1 || selection > 4)
                while (!int.TryParse(Console.ReadLine(), out selection))
                    Console.WriteLine("1: Add\n2: Change\n3: Print\n4: Quit");
            return selection;
        }

    }
}

