namespace Lab5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //прокси
            Console.WriteLine("покси");
            IPic p1 = new Picproxy("cat.jpg");
            IPic p2 = new Picproxy("dog.jpg");

            Console.WriteLine(Bigpic.loads);
            Console.WriteLine("oбъекты создал пока ничего не грузилось");
            p1.Show();
            Console.WriteLine(Bigpic.loads);
            p1.Show();
            Console.WriteLine(Bigpic.loads);
            p2.Show();
            Console.WriteLine(Bigpic.loads);

            //адаптер
            Console.WriteLine("адаптер");

            IReader reader = new Reader();
            Console.WriteLine(reader.Read("Анна Каренина"));      // читаю Анна Каренина

            IReader readerInLibrary = new Adapter(new Library());
            Console.WriteLine(readerInLibrary.Read("Война и мир")); // выдана книга №101

            //мост
            Console.WriteLine("мост");

            IDevice sam = new Samsung();
            IDevice lg = new LG();

            Remote r1 = new SimpleRemote(sam);
            Remote r2 = new SmartRemote(lg);

            r1.Power();
            r1.Switch(4);


            r2.Power();
            r2.Switch(6);
        }
    }
}


//proxy
interface IPic
{
    void Show();
}

class Bigpic : IPic
{
    protected string name;
    public static int loads = 0; // счетчик загрузок


    public Bigpic(string n)
    {
        name = n;

        Console.WriteLine("загружаем картинку " + name + "...");
        loads++;
    }

    public void Show()
    {
        Console.WriteLine("показываем " + name);
    }
}



class Picproxy : IPic
{
   private string name;
    private Bigpic realpic;

    public Picproxy(string n)
    {
        name = n;
    }


    public void Show()
    {
        if (realpic == null)
        {
            realpic = new Bigpic(name);
        }


        realpic.Show();
    }
}


//adapter

interface IReader
{
    string Read(string book); 
}
class Reader : IReader
{
    public string Read(string book)
    {
        return "читаю " + book; //книга по названию читается
    }
}
// Когда читатель говорит "прочитай такую-то книгу", переходник находит её номер в каталоге и просит библиотеку выдать по номеру.
class Library
{
    Dictionary<string, int> catalog = new()
    {
        ["Война и мир"] = 101,
        ["Преступление и наказание"] = 102
    };

    public string Nomer(int id) //принимает номер 
    {
        return "выдана книга №" + id;
    }
    public int Poisknomera(string title) 
    {
        return catalog[title]; //ищем номер по названию 
    }
}
// переходник 
class Adapter : IReader
{
    Library library;

    public Adapter(Library lib)
    {
        library = lib;
    }

    public string Read(string book)
    {
        int id = library.Poisknomera(book);  // название становится номером
        return library.Nomer(id); // выводим так как нашли под каким номером находится
    }
}



//bridge

//теливизоры 
interface IDevice
{
    void On();
    void SetCh(int ch);
}
// Samsung и LG ничего не знают о пультах. Они не зависят от Remote. Зависимость идёт только в одну сторону: пульт знает про IDevice, телевизор про пульт — нет.
class Samsung : IDevice
{
    public void On()
    {


        Console.WriteLine("самсунг включился ");
    }
    public void SetCh(int ch) 
    { 
        Console.WriteLine("самсунг канал " + ch);
    }
}

class LG : IDevice
{
    public void On()
    {
        Console.WriteLine("LG включился"); 
    }
    public void SetCh(int ch) 
    {

        Console.WriteLine("LG канал " + ch);
    }
}
// пульты
abstract class Remote
{
    protected IDevice dev; // мост 

    public Remote(IDevice d)
    {
        dev = d;
    }

    public abstract void Power();


    public abstract void Switch(int ch);
}


class SimpleRemote : Remote
{
    public SimpleRemote(IDevice d) : base(d)
    {

    }

    public override void Power()
    {
        Console.WriteLine("жму кнопку вкл на обычном пульте");
        dev.On();
    }

    public override void Switch(int ch)
    {
        Console.WriteLine("набираю канал" + ch);
        dev.SetCh(ch);
    }


}

class SmartRemote : Remote
{
    public SmartRemote(IDevice d) : base(d)
    {

    }

    public override void Power()
    {
        Console.WriteLine("говорю включись в умный пульт");
        dev.On();
    }


    public override void Switch(int ch)
    {
        Console.WriteLine("голосом ищу канал " + ch);
        dev.SetCh(ch);
    }


}
