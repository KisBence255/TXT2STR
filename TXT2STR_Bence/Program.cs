using System.Text;
using System.Text.Unicode;
using Txt2srt;
const string path = "..\\..\\..\\documents\\feliratok.txt";

const string menteshelye = "..\\..\\..\\documents\\felirat.srt";

List<IdozitettFelirat> feliratok = new List<IdozitettFelirat>();

StreamReader sr = new StreamReader(path, Encoding.UTF8);
while (!sr.EndOfStream)
{
    feliratok.Add(new IdozitettFelirat(sr.ReadLine(), sr.ReadLine()));
}

int db = feliratok.Count();
Console.WriteLine($"5.Feladat: A feliratok száma:" + db);


feliratok = feliratok.OrderByDescending(x => x.szavakszama()).ToList();
Console.WriteLine($"A legtöbb szóból álló felirat: {feliratok[0].felirat}");


using StreamWriter sw = new StreamWriter(menteshelye, false, Encoding.UTF8);


for (int i = 0; i < feliratok.Count; i++)
{
    sw.WriteLine(i + 1);
    sw.WriteLine(feliratok[i].SrtIdozites());
    sw.WriteLine(feliratok[i].felirat);
    sw.WriteLine();

}



