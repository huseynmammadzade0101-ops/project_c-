using System.Text.Json;
namespace Project_C
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public int Age { get; set; }
        public List<Notification> Notifications { get; set; }

        public User()
        {
            Username = ""; Password = ""; Role = ""; Name = ""; Surname = ""; City = ""; Phone = "";
            Notifications = new List<Notification>();
        }

        public User(int id, string username, string password, string name, string surname, string city, string phone, int age) : this()
        {
            Id = id;
            Username = username;
            Password = password;
            Name = name;
            Surname = surname;
            City = city;
            Phone = phone;
            Age = age;
        }

        public override string ToString()
        {
            return $"{Name} {Surname}, {City}, {Age} yaş";
        }
    }

    public class Worker : User
    {
        public List<CV> CVs { get; set; }

        public Worker()
        {
            Role = "Worker";
            CVs = new List<CV>();
        }

        public Worker(int id, string username, string password, string name, string surname, string city, string phone, int age)
            : base(id, username, password, name, surname, city, phone, age)
        {
            Role = "Worker";
            CVs = new List<CV>();
        }
    }

    public class Employer : User
    {
        public List<Vacancy> Vacancies { get; set; }

        public Employer()
        {
            Role = "Employer";
            Vacancies = new List<Vacancy>();
        }

        public Employer(int id, string username, string password, string name, string surname, string city, string phone, int age)
            : base(id, username, password, name, surname, city, phone, age)
        {
            Role = "Employer";
            Vacancies = new List<Vacancy>();
        }
    }

    public class Company
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public Company() { Name = ""; Position = ""; }
    }

    public class Language
    {
        public string Name { get; set; }
        public string Level { get; set; }
        public Language() { Name = ""; Level = ""; }
    }

    public class CV
    {
        public int Id { get; set; }
        public string Specialty { get; set; }
        public string School { get; set; }
        public double UniversityScore { get; set; }
        public List<string> Skills { get; set; }
        public List<Company> Companies { get; set; }
        public DateTime WorkStartDate { get; set; }
        public DateTime? WorkEndDate { get; set; }
        public List<Language> Languages { get; set; }
        public bool HasHonorDiploma { get; set; }
        public string GitLink { get; set; }
        public string LinkedIn { get; set; }

        public CV()
        {
            Specialty = ""; School = ""; GitLink = ""; LinkedIn = "";
            Skills = new List<string>();
            Companies = new List<Company>();
            Languages = new List<Language>();
        }
    }

    public class Vacancy
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string City { get; set; }
        public double Salary { get; set; }
        public int MinExperience { get; set; }
        public List<string> RequiredSkills { get; set; }
        public List<Language> Languages { get; set; }

        public Vacancy()
        {
            Title = ""; City = "";
            RequiredSkills = new List<string>();
            Languages = new List<Language>();
        }
    }

    public class Application
    {
        public int Id { get; set; }
        public int WorkerId { get; set; }
        public int CvId { get; set; }
        public int VacancyId { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }
        public Application() { Status = "Gozleyir"; Date = DateTime.Now; }
    }

    public class Notification
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public DateTime Date { get; set; }
        public bool IsRead { get; set; }
        public Notification() { Message = ""; Date = DateTime.Now; IsRead = false; }
    }

    public class AppData
    {
        public List<Worker> Workers { get; set; }
        public List<Employer> Employers { get; set; }
        public List<Application> Applications { get; set; }

        public AppData()
        {
            Workers = new List<Worker>();
            Employers = new List<Employer>();
            Applications = new List<Application>();
        }
    }

    internal class Program
    {
        static List<Worker> workers = new List<Worker>();
        static List<Employer> employers = new List<Employer>();
        static List<Application> applications = new List<Application>();
        static void SerializeJson()
        {
            try
            {
                AppData data = new AppData();
                data.Workers = workers;
                data.Employers = employers;
                data.Applications = applications;

                JsonSerializerOptions options = new JsonSerializerOptions();
                options.WriteIndented = true;
                File.WriteAllText("AppData.json", JsonSerializer.Serialize(data, options));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fayla yazılmadı: " + ex.Message);
            }
        }

        static AppData DeserializeJson()
        {
            try
            {
                if (!File.Exists("AppData.json")) return new AppData();

                AppData data = JsonSerializer.Deserialize<AppData>(File.ReadAllText("AppData.json"));
                if (data == null) return new AppData();
                return data;
            }
            catch (Exception)
            {
                Console.WriteLine("Fayl oxunmadı və ya korlanıb, boş başlayırıq.");
                return new AppData();
            }
        }
        static bool UsernameExists(string username)
        {
            foreach (Worker w in workers) if (w.Username == username) return true;
            foreach (Employer e in employers) if (e.Username == username) return true;
            return false;
        }

        static Worker FindWorker(int id)
        {
            foreach (Worker w in workers) if (w.Id == id) return w;
            return null;
        }

        static CV FindCV(Worker worker, int id)
        {
            foreach (CV cv in worker.CVs) if (cv.Id == id) return cv;
            return null;
        }

        static Vacancy FindVacancy(Employer employer, int id)
        {
            foreach (Vacancy v in employer.Vacancies) if (v.Id == id) return v;
            return null;
        }

        static Employer FindVacancyOwner(int vacancyId)
        {
            foreach (Employer e in employers)
                if (FindVacancy(e, vacancyId) != null) return e;
            return null;
        }

        static Application FindApplication(int id)
        {
            foreach (Application a in applications) if (a.Id == id) return a;
            return null;
        }

        static int GetNextVacancyId()
        {
            int lastId = 0;
            foreach (Employer e in employers)
                foreach (Vacancy v in e.Vacancies)
                    if (v.Id > lastId) lastId = v.Id;
            return lastId + 1;
        }

            static bool HasSkill(List<string> skills, string skill)
        {
            foreach (string s in skills)
            {
                if (s.Trim().Equals(skill.Trim(), StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        static int GetLanguageLevel(string level)
        {
            string[] levels = { "A1", "A2", "B1", "B2", "C1", "C2" };

            return Array.IndexOf(levels, level.Trim().ToUpper());
        }

        static bool HasLanguage(List<Language> languages, string name)
        {
            foreach (Language l in languages)
            {
                if (l.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        static bool HasLanguageLevel(List<Language> languages, string name, string level)
        {
            int requiredLevel = GetLanguageLevel(level);

            if (requiredLevel == -1)
                return false;

            foreach (Language l in languages)
            {
                if (l.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    int actualLevel = GetLanguageLevel(l.Level);

                    if (actualLevel >= requiredLevel && actualLevel != -1)
                        return true;
                }
            }

            return false;
        }
        static int ReadId(string label)
        {
            Console.Write(label);
            int id;
            if (!int.TryParse(Console.ReadLine(), out id)) return -1;
            return id;
        }
        static void Register()
        {
            Console.Write("1 Worker, 2 Employer: ");
            string role = Console.ReadLine();
            if (role != "1" && role != "2") { Console.WriteLine("Yanlış seçim."); return; }

            Console.Write("Username: ");
            string username = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();
            if (username == "" || password == "") { Console.WriteLine("Username və password boş ola bilməz."); return; }
            if (UsernameExists(username)) { Console.WriteLine("Bu username artıq var."); return; }

            Console.Write("Ad: ");
            string name = Console.ReadLine();
            Console.Write("Soyad: ");
            string surname = Console.ReadLine();
            Console.Write("Şəhər: ");
            string city = Console.ReadLine();
            Console.Write("Telefon: ");
            string phone = Console.ReadLine();
            Console.Write("Yaş: ");
            int age;
            if (!int.TryParse(Console.ReadLine(), out age)) { Console.WriteLine("Yaş rəqəm olmalıdır."); return; }

            int id = workers.Count + employers.Count + 1;

            if (role == "1")
            {
                workers.Add(new Worker(id, username, password, name, surname, city, phone, age));
            }
            else
            {
                employers.Add(new Employer(id, username, password, name, surname, city, phone, age));
            }

            Console.WriteLine("Qeydiyyat uğurludur.");
        }

        static void Login()
        {
            Console.Write("Username: ");
            string username = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            foreach (Worker w in workers)
            {
                if (w.Username == username && w.Password == password)
                {
                    Console.WriteLine("Xoş gəldin, " + w.Name + " (Worker)");
                    WorkerMenu(w);
                    return;
                }
            }

            foreach (Employer e in employers)
            {
                if (e.Username == username && e.Password == password)
                {
                    Console.WriteLine("Xoş gəldin, " + e.Name + " (Employer)");
                    EmployerMenu(e);
                    return;
                }
            }

            Console.WriteLine("Username və ya password səhvdir.");
        }
        static void WorkerMenu(Worker worker)
        {
            while (true)
            {
                Console.WriteLine("\n1 CV əlavə et, 2 CV-lərə bax, 3 CV sil, 4 Profil, 5 Vakansiya axtar, 9 CV dəyiş");
                Console.WriteLine("6 Müraciət et, 7 Müraciətlərim, 8 Bildirişlər (" + CountUnread(worker) + " yeni), 0 Logout");
                string choice = Console.ReadLine();

                if (choice == "0") return;
                else if (choice == "1") AddCV(worker);
                else if (choice == "2") ShowCVs(worker);
                else if (choice == "3") DeleteCV(worker);
                else if (choice == "4") Console.WriteLine(worker);
                else if (choice == "5") SearchVacancies();
                else if (choice == "6") Apply(worker);
                else if (choice == "7") ShowMyApplications(worker);
                else if (choice == "8") ShowNotifications(worker);
                else if (choice == "9") EditCV(worker);
                else Console.WriteLine("Səhv seçim.");

                SerializeJson();
            }
        }

        static void AddCV(Worker worker)
        {
            CV cv = new CV();
            foreach (CV c in worker.CVs) if (c.Id > cv.Id) cv.Id = c.Id;
            cv.Id++;

            Console.Write("İxtisas: ");
            cv.Specialty = Console.ReadLine();
            Console.Write("Oxuduğu məktəb: ");
            cv.School = Console.ReadLine();

            Console.Write("Uni qəbul balı (0-700): ");
            double score;
            while (!double.TryParse(Console.ReadLine(), out score) || score < 0 || score > 700)
                Console.Write("Səhv bal, yenidən yaz: ");
            cv.UniversityScore = score;

            while (true)
            {
                Console.Write("Skill (bitirmək üçün Enter): ");
                string skill = Console.ReadLine();

                if (skill == "")
                {
                    break;
                }

                cv.Skills.Add(skill);
            }

            while (true)
            {
                Console.Write("Şirkət adı (bitirmək üçün Enter): ");
                string companyName = Console.ReadLine();
                if (companyName == "") break;

                Company company = new Company();
                company.Name = companyName;
                Console.Write("Vəzifə: ");
                company.Position = Console.ReadLine();
                cv.Companies.Add(company);
            }

            Console.Write("İşə başlama tarixi (il-ay-gün): ");
            DateTime startDate;
            while (!DateTime.TryParse(Console.ReadLine(), out startDate))
                Console.Write("Səhv tarix, yenidən yaz: ");
            cv.WorkStartDate = startDate;

            while (true)
            {
                Console.Write("Bitirmə tarixi (hələ işləyirsənsə Enter): ");
                string text = Console.ReadLine();
                if (text == "") break;

                DateTime endDate;
                if (DateTime.TryParse(text, out endDate) && endDate >= startDate)
                {
                    cv.WorkEndDate = endDate;
                    break;
                }
                Console.WriteLine("Səhv tarix.");
            }

            while (true)
            {
                Console.Write("Xarici dil (bitirmək üçün Enter): ");
                string languageName = Console.ReadLine();

                if (languageName == "")
                {
                    break;
                }

                Console.Write("Səviyyə (A1-C2): ");
                string level = Console.ReadLine();

                Language language = new Language();
                language.Name = languageName;
                language.Level = level;
                cv.Languages.Add(language);
            }

            Console.Write("Fərqlənmə diplomu var? (he/yox): ");
            cv.HasHonorDiploma = Console.ReadLine() == "he";

            Console.Write("GitHub link: ");
            cv.GitLink = Console.ReadLine();
            Console.Write("LinkedIn: ");
            cv.LinkedIn = Console.ReadLine();

            worker.CVs.Add(cv);
            Console.WriteLine("CV əlavə olundu.");
        }

        static void ShowCVs(Worker worker)
        {
            if (worker.CVs.Count == 0) { Console.WriteLine("CV yoxdur."); return; }

            foreach (CV cv in worker.CVs)
            {
                Console.WriteLine("\nId: " + cv.Id + " | " + cv.Specialty + " | " + cv.School + " | bal: " + cv.UniversityScore);
                Console.WriteLine("Skills: " + string.Join(", ", cv.Skills));
                foreach (Company c in cv.Companies) Console.WriteLine("İş yeri: " + c.Name + " - " + c.Position);

                string end = "hələ işləyir";
                if (cv.WorkEndDate != null) end = cv.WorkEndDate.Value.ToString("dd.MM.yyyy");
                Console.WriteLine("İş tarixi: " + cv.WorkStartDate.ToString("dd.MM.yyyy") + " - " + end);

                foreach (Language l in cv.Languages) Console.WriteLine("Dil: " + l.Name + " (" + l.Level + ")");

                string diploma = "yoxdur";
                if (cv.HasHonorDiploma) diploma = "var";
                Console.WriteLine("Fərqlənmə diplomu: " + diploma);
                Console.WriteLine("GitHub: " + cv.GitLink + " | LinkedIn: " + cv.LinkedIn);
            }
        }

        static void EditCV(Worker worker)
        {
            CV cv = FindCV(worker, ReadId("Dəyişəcəyin CV-nin Id-si: "));
            if (cv == null) { Console.WriteLine("Belə CV tapılmadı."); return; }

            Console.WriteLine("Dəyişmək istəmədiyin yerdə Enter bas.");

            Console.Write("İxtisas (" + cv.Specialty + "): ");
            string s = Console.ReadLine();
            if (s != "") cv.Specialty = s;

            Console.Write("Məktəb (" + cv.School + "): ");
            s = Console.ReadLine();
            if (s != "") cv.School = s;

            Console.Write("Qəbul balı (" + cv.UniversityScore + "): ");
            double score;
            if (double.TryParse(Console.ReadLine(), out score) && score >= 0 && score <= 700) cv.UniversityScore = score;

            Console.Write("GitHub (" + cv.GitLink + "): ");
            s = Console.ReadLine();
            if (s != "") cv.GitLink = s;

            Console.Write("LinkedIn (" + cv.LinkedIn + "): ");
            s = Console.ReadLine();
            if (s != "") cv.LinkedIn = s;

            Console.WriteLine("CV dəyişdirildi.");
        }

        static void DeleteCV(Worker worker)
        {
            CV cv = FindCV(worker, ReadId("Silinəcək CV-nin Id-si: "));
            if (cv == null) { Console.WriteLine("Belə CV tapılmadı."); return; }

            worker.CVs.Remove(cv);
            Console.WriteLine("CV silindi.");
        }
        static void EmployerMenu(Employer employer)
        {
            while (true)
            {
                Console.WriteLine("\n1 Vakansiya əlavə et, 2 Vakansiyalara bax, 3 Vakansiya dəyiş, 4 Vakansiya sil, 5 Profil");
                Console.WriteLine("6 CV axtar, 7 Müraciətlərə bax, 8 Bildirişlər (" + CountUnread(employer) + " yeni), 0 Logout");
                string choice = Console.ReadLine();

                if (choice == "0") return;
                else if (choice == "1") AddVacancy(employer);
                else if (choice == "2") ShowVacancies(employer);
                else if (choice == "3") EditVacancy(employer);
                else if (choice == "4") DeleteVacancy(employer);
                else if (choice == "5") Console.WriteLine(employer);
                else if (choice == "6") SearchCVs();
                else if (choice == "7") ReviewApplications(employer);
                else if (choice == "8") ShowNotifications(employer);
                else Console.WriteLine("Səhv seçim.");

                SerializeJson();
            }
        }

        static void AddVacancy(Employer employer)
        {
            Vacancy vacancy = new Vacancy();
            vacancy.Id = GetNextVacancyId();

            Console.Write("Vəzifə adı: ");
            vacancy.Title = Console.ReadLine();
            Console.Write("Şəhər: ");
            vacancy.City = Console.ReadLine();

            Console.Write("Maaş: ");
            double salary;
            while (!double.TryParse(Console.ReadLine(), out salary) || salary < 0)
                Console.Write("Səhv maaş, yenidən yaz: ");
            vacancy.Salary = salary;

            Console.Write("Minimum təcrübə (il): ");
            int experience;
            while (!int.TryParse(Console.ReadLine(), out experience) || experience < 0 || experience > 60)
                Console.Write("Səhv rəqəm, yenidən yaz: ");
            vacancy.MinExperience = experience;

            while (true)
            {
                Console.Write("Tələb olunan skill (bitirmək üçün Enter): ");
                string skill = Console.ReadLine();

                if (skill == "")
                {
                    break;
                }

                vacancy.RequiredSkills.Add(skill);
            }

            while (true)
            {
                Console.Write("Tələb olunan dil (bitirmək üçün Enter): ");
                string languageName = Console.ReadLine();

                if (languageName == "")
                {
                    break;
                }

                Console.Write("Səviyyə (A1-C2): ");
                string level = Console.ReadLine();

                Language language = new Language();
                language.Name = languageName;
                language.Level = level;
                vacancy.Languages.Add(language);
            }

            employer.Vacancies.Add(vacancy);
            Console.WriteLine("Vakansiya əlavə olundu.");
        }

        static void ShowVacancies(Employer employer)
        {
            if (employer.Vacancies.Count == 0) { Console.WriteLine("Vakansiya yoxdur."); return; }

            foreach (Vacancy v in employer.Vacancies)
            {
                Console.WriteLine("\nId: " + v.Id + " | " + v.Title + " | " + v.City + " | maaş: " + v.Salary + " | təcrübə: " + v.MinExperience + " il");
                Console.WriteLine("Skills: " + string.Join(", ", v.RequiredSkills));
                foreach (Language l in v.Languages) Console.WriteLine("Dil: " + l.Name + " (" + l.Level + ")");
            }
        }

        static void EditVacancy(Employer employer)
        {
            Vacancy v = FindVacancy(employer, ReadId("Dəyişəcəyin vakansiyanın Id-si: "));
            if (v == null) { Console.WriteLine("Belə vakansiya tapılmadı."); return; }

            Console.WriteLine("Dəyişmək istəmədiyin yerdə Enter bas.");

            Console.Write("Vəzifə adı (" + v.Title + "): ");
            string s = Console.ReadLine();
            if (s != "") v.Title = s;

            Console.Write("Şəhər (" + v.City + "): ");
            s = Console.ReadLine();
            if (s != "") v.City = s;

            Console.Write("Maaş (" + v.Salary + "): ");
            double salary;
            if (double.TryParse(Console.ReadLine(), out salary) && salary >= 0) v.Salary = salary;

            Console.Write("Minimum təcrübə (" + v.MinExperience + "): ");
            int experience;
            if (int.TryParse(Console.ReadLine(), out experience) && experience >= 0 && experience <= 60) v.MinExperience = experience;

            Console.WriteLine("Vakansiya dəyişdirildi.");
        }

        static void DeleteVacancy(Employer employer)
        {
            Vacancy v = FindVacancy(employer, ReadId("Silinəcək vakansiyanın Id-si: "));
            if (v == null) { Console.WriteLine("Belə vakansiya tapılmadı."); return; }

            employer.Vacancies.Remove(v);
            Console.WriteLine("Vakansiya silindi.");
        }
        static void SearchVacancies()
{
    Console.WriteLine("\n--- VAKANSİYA AXTARIŞI ---");
    Console.WriteLine("İstəmədiyin filteri Enter ilə keç.");

    Console.Write("Şəhər: ");
    string city = Console.ReadLine().Trim();

    Console.Write("Skill: ");
    string skill = Console.ReadLine().Trim();

    Console.Write("Dil: ");
    string language = Console.ReadLine().Trim();

    string level = "";

    if (language != "")
    {
        Console.Write("Dil səviyyən (A1-C2): ");
        level = Console.ReadLine().Trim().ToUpper();

        if (level != "" && GetLanguageLevel(level) == -1)
        {
            Console.WriteLine("Yanlış dil səviyyəsi.");
            return;
        }
    }

    Console.Write("Minimum maaş: ");
    string salaryText = Console.ReadLine();

    double minSalary = 0;

    if (salaryText != "" && !double.TryParse(salaryText, out minSalary))
    {
        Console.WriteLine("Maaş düzgün daxil edilməyib.");
        return;
    }

    Console.Write("Təcrübən (il): ");
    string experienceText = Console.ReadLine();

    int experience = 0;

    if (experienceText != "" &&
        (!int.TryParse(experienceText, out experience) || experience < 0))
    {
        Console.WriteLine("Təcrübə düzgün daxil edilməyib.");
        return;
    }

    bool found = false;

    foreach (Employer e in employers)
    {
        foreach (Vacancy v in e.Vacancies)
        {
            if (city != "" &&
                !v.City.ToLower().Contains(city.ToLower()))
                continue;

            if (skill != "" && !HasSkill(v.RequiredSkills, skill))
                continue;

            if (language != "")
            {
                if (level == "")
                {
                    if (!HasLanguage(v.Languages, language))
                        continue;
                }
                else
                {

                    bool languageMatch = false;

                    foreach (Language l in v.Languages)
                    {
                        if (l.Name.Equals(language, StringComparison.OrdinalIgnoreCase))
                        {
                            int userLevel = GetLanguageLevel(level);
                            int requiredLevel = GetLanguageLevel(l.Level);

                            if (requiredLevel != -1 && userLevel >= requiredLevel)
                                languageMatch = true;
                        }
                    }

                    if (!languageMatch)
                        continue;
                }
            }

            if (salaryText != "" && v.Salary < minSalary)
                continue;

            if (experienceText != "" && v.MinExperience > experience)
                continue;

            found = true;

            Console.WriteLine("\n--------------------------");
            Console.WriteLine("Id: " + v.Id);
            Console.WriteLine("Vəzifə: " + v.Title);
            Console.WriteLine("Şəhər: " + v.City);
            Console.WriteLine("Maaş: " + v.Salary);
            Console.WriteLine("Təcrübə: " + v.MinExperience + " il");
            Console.WriteLine("Skills: " + string.Join(", ", v.RequiredSkills));

            foreach (Language l in v.Languages)
                Console.WriteLine("Dil: " + l.Name + " (" + l.Level + ")");
        }
    }

    if (!found)
        Console.WriteLine("Heç bir vakansiya tapılmadı.");
}

       static void SearchCVs()
{
            Console.WriteLine("\n--- CV AXTARIŞI ---");

    Console.Write("İxtisas: ");
    string specialty = Console.ReadLine().Trim();

    Console.Write("Şəhər: ");
    string city = Console.ReadLine().Trim();

    Console.Write("Skill: ");
    string skill = Console.ReadLine().Trim();

    Console.Write("Dil: ");
    string language = Console.ReadLine().Trim();

    string level = "";

    if (language != "")
    {
        Console.Write("Tələb olunan dil səviyyəsi (A1-C2): ");
        level = Console.ReadLine().Trim().ToUpper();

        if (level != "" && GetLanguageLevel(level) == -1)
        {
            Console.WriteLine("Yanlış dil səviyyəsi.");
            return;
        }
    }

    Console.Write("Fərqlənmə diplomu (he/yox): ");
    string diploma = Console.ReadLine().Trim().ToLower();

    if (diploma != "" && diploma != "he" && diploma != "yox")
    {
        Console.WriteLine("Yanlış seçim.");
        return;
    }

    Console.Write("Minimum qəbul balı: ");
    string scoreText = Console.ReadLine();

    double minScore = 0;

    if (scoreText != "" &&
        (!double.TryParse(scoreText, out minScore) || minScore < 0 || minScore > 700))
    {
        Console.WriteLine("Qəbul balı düzgün deyil.");
        return;
    }

    bool found = false;

    foreach (Worker w in workers)
    {
        foreach (CV cv in w.CVs)
        {
            if (specialty != "" &&
                !cv.Specialty.ToLower().Contains(specialty.ToLower()))
                continue;

            if (city != "" &&
                !w.City.ToLower().Contains(city.ToLower()))
                continue;

            if (skill != "" && !HasSkill(cv.Skills, skill))
                continue;

            if (language != "")
            {
                if (level == "")
                {
                    if (!HasLanguage(cv.Languages, language))
                        continue;
                }
                else
                {
                    if (!HasLanguageLevel(cv.Languages, language, level))
                        continue;
                }
            }

            if (diploma == "he" && !cv.HasHonorDiploma)
                continue;

            if (diploma == "yox" && cv.HasHonorDiploma)
                continue;

            if (scoreText != "" && cv.UniversityScore < minScore)
                continue;

            found = true;

            Console.WriteLine("\n--------------------------");
            Console.WriteLine("Ad: " + w.Name + " " + w.Surname);
            Console.WriteLine("Şəhər: " + w.City);
            Console.WriteLine("Telefon: " + w.Phone);
            Console.WriteLine("CV Id: " + cv.Id);
            Console.WriteLine("İxtisas: " + cv.Specialty);
            Console.WriteLine("Məktəb: " + cv.School);
            Console.WriteLine("Qəbul balı: " + cv.UniversityScore);
            Console.WriteLine("Skills: " + string.Join(", ", cv.Skills));

            foreach (Language l in cv.Languages)
                Console.WriteLine("Dil: " + l.Name + " (" + l.Level + ")");

            Console.WriteLine("Fərqlənmə diplomu: " +
                (cv.HasHonorDiploma ? "Var" : "Yoxdur"));

            Console.WriteLine("GitHub: " + cv.GitLink);
            Console.WriteLine("LinkedIn: " + cv.LinkedIn);
        }
    }

    if (!found)
        Console.WriteLine("Heç bir CV tapılmadı.");
}
        static void SendNotification(User receiver, string message)
        {
            Notification n = new Notification();
            n.Id = receiver.Notifications.Count + 1;
            n.Message = message;
            receiver.Notifications.Add(n);
        }

        static int CountUnread(User user)
        {
            int count = 0;
            foreach (Notification n in user.Notifications) if (!n.IsRead) count++;
            return count;
        }

        static void ShowNotifications(User user)
        {
            if (user.Notifications.Count == 0) { Console.WriteLine("Bildiriş yoxdur."); return; }

            for (int i = user.Notifications.Count - 1; i >= 0; i--)
            {
                Notification n = user.Notifications[i];
                string mark = "";
                if (!n.IsRead) mark = " (yeni)";
                Console.WriteLine(n.Date.ToString("dd.MM.yyyy HH:mm") + " - " + n.Message + mark);
                n.IsRead = true;
            }
        }
        static void Apply(Worker worker)
        {
            if (worker.CVs.Count == 0) { Console.WriteLine("Əvvəlcə CV əlavə et."); return; }

            int vacancyId = ReadId("Vakansiyanın Id-si (axtarışdan bax): ");
            Employer owner = FindVacancyOwner(vacancyId);
            if (owner == null) { Console.WriteLine("Belə vakansiya tapılmadı."); return; }

            foreach (CV c in worker.CVs) Console.WriteLine("CV Id: " + c.Id + " | " + c.Specialty);
            int cvId = ReadId("Hansı CV ilə müraciət edirsən (Id): ");
            if (FindCV(worker, cvId) == null) { Console.WriteLine("Belə CV yoxdur."); return; }

            foreach (Application a in applications)
            {
                if (a.WorkerId == worker.Id && a.VacancyId == vacancyId)
                {
                    Console.WriteLine("Bu vakansiyaya artıq müraciət etmisən.");
                    return;
                }
            }

            Application app = new Application();
            app.Id = applications.Count + 1;
            app.WorkerId = worker.Id;
            app.CvId = cvId;
            app.VacancyId = vacancyId;
            applications.Add(app);

            Vacancy vacancy = FindVacancy(owner, vacancyId);
            SendNotification(owner, worker.Name + " " + worker.Surname + " '" + vacancy.Title + "' vakansiyasına müraciət etdi.");
            Console.WriteLine("Müraciət göndərildi.");
        }

        static void ShowMyApplications(Worker worker)
        {
            bool found = false;
            foreach (Application a in applications)
            {
                if (a.WorkerId != worker.Id) continue;

                string title = "silinib";
                Employer owner = FindVacancyOwner(a.VacancyId);
                if (owner != null) title = FindVacancy(owner, a.VacancyId).Title;

                found = true;
                Console.WriteLine(a.Date.ToString("dd.MM.yyyy") + " | " + title + " | CV Id: " + a.CvId + " | " + a.Status);
            }

            if (!found) Console.WriteLine("Müraciətin yoxdur.");
        }

        static void ReviewApplications(Employer employer)
        {
            bool found = false;
            foreach (Application a in applications)
            {
                Vacancy vacancy = FindVacancy(employer, a.VacancyId);
                if (vacancy == null || a.Status != "Gozleyir") continue;

                Worker w = FindWorker(a.WorkerId);
                found = true;
                Console.WriteLine("Müraciət Id: " + a.Id + " | " + w.Name + " " + w.Surname + " | " + vacancy.Title + " | CV Id: " + a.CvId);
            }

            if (!found) { Console.WriteLine("Gözləyən müraciət yoxdur."); return; }

            Application app = FindApplication(ReadId("Cavab veriləcək müraciətin Id-si: "));
            if (app == null || app.Status != "Gozleyir" || FindVacancy(employer, app.VacancyId) == null)
            {
                Console.WriteLine("Belə müraciət tapılmadı.");
                return;
            }

            Worker applicant = FindWorker(app.WorkerId);
            Vacancy vac = FindVacancy(employer, app.VacancyId);

            Console.Write("1 Qəbul et, 2 Rədd et: ");
            string answer = Console.ReadLine();

            if (answer == "1")
            {
                app.Status = "Qebul edildi";
                SendNotification(applicant, "'" + vac.Title + "' vakansiyasına müraciətin qəbul edildi.");
                Console.WriteLine("Qəbul edildi.");
            }
            else if (answer == "2")
            {
                app.Status = "Redd edildi";
                SendNotification(applicant, "'" + vac.Title + "' vakansiyasına müraciətin rədd edildi.");
                Console.WriteLine("Rədd edildi.");
            }
            else Console.WriteLine("Səhv seçim.");
        }
        static void Main(string[] args)
        {
            AppData data = DeserializeJson();
            workers = data.Workers;
            employers = data.Employers;
            applications = data.Applications;

            while (true)
            {
                try
                {
                    Console.WriteLine("\n1 Register, 2 Login, 0 Çıxış");
                    string choice = Console.ReadLine();

                    if (choice == "0") break;
                    else if (choice == "1") { Register(); SerializeJson(); }
                    else if (choice == "2") Login();
                    else Console.WriteLine("Yanlış seçim.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Xəta baş verdi: " + ex.Message);
                }
            }

            SerializeJson();
        }
    }
}
