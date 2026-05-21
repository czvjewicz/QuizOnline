using Microsoft.AspNetCore.Mvc;
using QuizOnline.Models;
using QuizOnlineMVC.Models;
using System.Collections.Generic;

namespace QuizOnlineMVC.Controllers
{
    public class QuizController : Controller
    {
        public IActionResult Index()
        {
            // Pełna pula pytań
            var allQuestions = new List<Question>
            {
                new Question { Text = "Jaki jest największy ocean na Ziemi?", Options = new List<string>{ "Atlantycki","Spokojny","Indyjski","Arktyczny" }, CorrectIndex = 1 },
                new Question { Text = "Który kraj ma największą populację?", Options = new List<string>{ "Chiny","USA","Indie","Rosja" }, CorrectIndex = 0 },
                new Question { Text = "Która planeta jest najbliżej Słońca?", Options = new List<string>{ "Mars","Ziemia","Merkury","Wenus" }, CorrectIndex = 2 },
                new Question { Text = "Jaki jest symbol chemiczny wody?", Options = new List<string>{ "O2","H2O","CO2","HO" }, CorrectIndex = 1 },
                new Question { Text = "Które zwierzę jest ssakiem?", Options = new List<string>{ "Żaba","Rekin","Nietoperz","Krokodyl" }, CorrectIndex = 2 },
                new Question { Text = "W którym roku człowiek wylądował na Księżycu?", Options = new List<string>{ "1969","1975","1959","1980" }, CorrectIndex = 0 },
                new Question { Text = "Jaki jest największy kontynent?", Options = new List<string>{ "Afryka","Azja","Europa","Ameryka" }, CorrectIndex = 1 },
                new Question { Text = "Proces fotosyntezy zachodzi w:", Options = new List<string>{ "Korzeniu","Liściu","Łodydze","Kwiacie" }, CorrectIndex = 1 },
                new Question { Text = "Stolica Francji to:", Options = new List<string>{ "Berlin","Paryż","Rzym","Madryt" }, CorrectIndex = 1 },
                new Question { Text = "Który pierwiastek ma symbol Fe?", Options = new List<string>{ "Srebro","Żelazo","Miedź","Złoto" }, CorrectIndex = 1 },

                new Question { Text = "Stolicą Polski jest:", Options = new List<string>{ "Kraków","Warszawa","Poznań","Gdańsk" }, CorrectIndex = 1 },
                new Question { Text = "Ile kontynentów jest na Ziemi?", Options = new List<string>{ "5","6","7","8" }, CorrectIndex = 2 },
                new Question { Text = "Najwyższy szczyt świata to:", Options = new List<string>{ "K2","Everest","Makalu","Cho Oyu" }, CorrectIndex = 1 },
                new Question { Text = "Ile wynosi 5 + 7?", Options = new List<string>{ "10","11","12","13" }, CorrectIndex = 2 },
                new Question { Text = "Jaki jest największy ssak?", Options = new List<string>{ "Słoń","Wieloryb","Nosorożec","Rekin" }, CorrectIndex = 1 },
                new Question { Text = "Główna waluta w USA to:", Options = new List<string>{ "Euro","Funt","Dolar","Jen" }, CorrectIndex = 2 },
                new Question { Text = "Który organ jest odpowiedzialny za oddychanie?", Options = new List<string>{ "Serce","Płuca","Mózg","Wątroba" }, CorrectIndex = 1 },
                new Question { Text = "Największa pustynia świata to:", Options = new List<string>{ "Gobi","Sahara","Kalahari","Antarktyda" }, CorrectIndex = 3 },
                new Question { Text = "Pierwsza litera alfabetu to:", Options = new List<string>{ "A","B","C","D" }, CorrectIndex = 0 },
                new Question { Text = "Kolor nieba w słoneczny dzień to:", Options = new List<string>{ "Zielony","Niebieski","Czerwony","Żółty" }, CorrectIndex = 1 },

                new Question { Text = "W jakim kraju znajduje się Piramida Cheopsa?", Options = new List<string>{ "Meksyk","Chiny","Egipt","Indie" }, CorrectIndex = 2 },
                new Question { Text = "Jaki kształt ma piłka do koszykówki?", Options = new List<string>{ "Kwadrat","Trójkąt","Kolo","Prostokąt" }, CorrectIndex = 2 },
                new Question { Text = "Który język jest najczęściej używany na świecie?", Options = new List<string>{ "Angielski","Mandaryński","Hiszpański","Hindi" }, CorrectIndex = 1 },
                new Question { Text = "Jak nazywa się proces parowania woda → gaz?", Options = new List<string>{ "Skraplanie","Parowanie","Topnienie","Zamarzanie" }, CorrectIndex = 1 },
                new Question { Text = "Ile tygodni ma rok?", Options = new List<string>{ "52","48","50","45" }, CorrectIndex = 0 },
                new Question { Text = "Najmniejsza cyfra to:", Options = new List<string>{ "0","1","2","3" }, CorrectIndex = 0 },
                new Question { Text = "Serce człowieka ma ile komór?", Options = new List<string>{ "2","3","4","5" }, CorrectIndex = 2 },
                new Question { Text = "Flaga Polski jest:", Options = new List<string>{ "biało‑czerwona","czerwono‑biała","niebiesko‑biała","zielono‑żółta" }, CorrectIndex = 0 },
                new Question { Text = "Największe jezioro świata to:", Options = new List<string>{ "Wielkie Jezioro Słone","Wiktorii","Górne","Bajkał" }, CorrectIndex = 2 },
                new Question { Text = "Etap snu, w którym śnimy, to:", Options = new List<string>{ "REM","NREM","Głębokie","Płytkie" }, CorrectIndex = 0 },

                new Question { Text = "Instrument strunowy to:", Options = new List<string>{ "Trąbka","Flet","Gitara","Bęben" }, CorrectIndex = 2 },
                new Question { Text = "Jaki jest największy kraj na świecie?", Options = new List<string>{ "Kanada","Chiny","Rosja","USA" }, CorrectIndex = 2 },
                new Question { Text = "Ile minut ma godzina?", Options = new List<string>{ "50","55","60","65" }, CorrectIndex = 2 },
                new Question { Text = "Planety Układu Słonecznego jest:", Options = new List<string>{ "6","7","8","9" }, CorrectIndex = 2 },
                new Question { Text = "Składnikiem powietrza nie jest:", Options = new List<string>{ "Tlen","Azot","Hel","Dwutlenek węgla" }, CorrectIndex = 2 },
                new Question { Text = "Kolor mieszanki czerwonego i białego daje:", Options = new List<string>{ "Fiolet","Różowy","Pomarańcz","Brąz" }, CorrectIndex = 1 },
                new Question { Text = "Jaki sport gra się na lodzie?", Options = new List<string>{ "Koszykówka","Hokej","Siatkówka","Tenis" }, CorrectIndex = 1 },
                new Question { Text = "Który ssak potrafi latać?", Options = new List<string>{ "Orzeł","Nietoperz","Pingwin","Motyl" }, CorrectIndex = 1 },
                new Question { Text = "Jak nazywa się największa wyspa świata?", Options = new List<string>{ "Madagaskar","Borneo","Grenlandia","Islandia" }, CorrectIndex = 2 },
                new Question { Text = "Jaki jest najdłuższy dzień roku?", Options = new List<string>{ "21 marca","21 czerwca","21 grudnia","21 września" }, CorrectIndex = 1 }
            };

            // Losowanie 5 pytań
            var rnd = new Random();
            var selectedQuestions = new List<Question>();
            var indices = new HashSet<int>();
            while (selectedQuestions.Count < 5)
            {
                int index = rnd.Next(allQuestions.Count);
                if (!indices.Contains(index))
                {
                    indices.Add(index);
                    selectedQuestions.Add(allQuestions[index]);
                }
            }

            return View(selectedQuestions);
        }
    }
}