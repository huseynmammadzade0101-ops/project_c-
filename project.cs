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
            Username = "";
            Password = "";
            Role = "";
            Name = "";
            Surname = "";
            City = "";
            Phone = "";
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

        public Company()
        {
            Name = "";
            Position = "";
        }
    }

    public class Language
    {
        public string Name { get; set; }
        public string Level { get; set; }

        public Language()
        {
            Name = "";
            Level = "";
        }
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
            Specialty = "";
            School = "";
            GitLink = "";
            LinkedIn = "";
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
            Title = "";
            City = "";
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

        public Application()
        {
            Status = "Gozleyir";
            Date = DateTime.Now;
        }
    }

    public class Notification
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public DateTime Date { get; set; }
        public bool IsRead { get; set; }

        public Notification()
        {
            Message = "";
            Date = DateTime.Now;
            IsRead = false;
        }
    }

    internal class Program
    {
        static List<Worker> workers = new List<Worker>();
        static List<Employer> employers = new List<Employer>();
        static List<Application> applications = new List<Application>();


        static bool UsernameExists(string username)
        {
            foreach (Worker w in workers)
            {
                if (w.Username == username)
                {
                    return true;
                }
            }

            foreach (Employer e in employers)
            {
                if (e.Username == username)
                {
                    return true;
                }
            }

            return false;
        }

        static Worker FindWorkerById(int id)
        {
            foreach (Worker w in workers)
            {
                if (w.Id == id)
                {
                    return w;
                }
            }
            return null;
        }

        static CV FindCV(Worker worker, int id)
        {
            foreach (CV cv in worker.CVs)
            {
                if (cv.Id == id)
                {
                    return cv;
                }
            }
            return null;
        }

        static Vacancy FindVacancy(Employer employer, int id)
        {
            foreach (Vacancy v in employer.Vacancies)
            {
                if (v.Id == id)
                {
                    return v;
                }
            }
            return null;
        }

        static Employer FindVacancyOwner(int vacancyId)
        {
            foreach (Employer e in employers)
            {
                foreach (Vacancy v in e.Vacancies)
                {
                    if (v.Id == vacancyId)
                    {
                        return e;
                    }
                }
            }
            return null;
        }

        static Application FindApplication(int id)
        {
            foreach (Application a in applications)
            {
                if (a.Id == id)
                {
                    return a;
                }
            }
            return null;
        }

        static int GetNextVacancyId()
        {
            int lastId = 0;
            foreach (Employer e in employers)
            {
                foreach (Vacancy v in e.Vacancies)
                {
                    if (v.Id > lastId)
                    {
                        lastId = v.Id;
                    }
                }
            }
            return lastId + 1;
        }

        static bool HasSkill(List<string> skills, string skill)
        {
            foreach (string s in skills)
            {
                if (s.ToLower() == skill)
                {
                    return true;
                }
            }
            return false;
        }

        static bool HasLanguage(List<Language> languages, string name)
        {
            foreach (Language l in languages)
            {
                if (l.Name.ToLower() == name)
                {
                    return true;
                }
            }
            return false;
        }


        static void Register()
        {
            Console.Write("1 Worker, 2 Employer: ");
            string role = Console.ReadLine();
            if (role != "1" && role != "2")
            {
                Console.WriteLine("Yanlış seçim.");
                return;
            }

            Console.Write("Username: ");
            string username = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            if (username == "" || password == "")
            {
                Console.WriteLine("Username və password boş ola bilməz.");
                return;
            }
            if (UsernameExists(username))
            {
                Console.WriteLine("Bu username artıq var.");
                return;
            }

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
            if (!int.TryParse(Console.ReadLine(), out age))
            {
                Console.WriteLine("Yaş rəqəm olmalıdır.");
                return;
            }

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

            Worker foundWorker = null;
            foreach (Worker w in workers)
            {
                if (w.Username == username && w.Password == password)
                {
                    foundWorker = w;
                }
            }

            Employer foundEmployer = null;
            foreach (Employer e in employers)
            {
                if (e.Username == username && e.Password == password)
                {
                    foundEmployer = e;
                }
            }

            if (foundWorker != null)
            {
                Console.WriteLine("Xoş gəldin, " + foundWorker.Name + " (Worker)");
                WorkerMenu(foundWorker);
            }
            else if (foundEmployer != null)
            {
                Console.WriteLine("Xoş gəldin, " + foundEmployer.Name + " (Employer)");
                EmployerMenu(foundEmployer);
            }
            else
            {
                Console.WriteLine("Username və ya password səhvdir.");
            }
        }


        static void WorkerMenu(Worker worker)
        {
            while (true)
            {
                Console.WriteLine("\n1 CV əlavə et, 2 CV-lərə bax, 3 CV sil, 4 Profil, 5 Vakansiya axtar");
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
                else Console.WriteLine("Səhv seçim.");
            }
        }

        static void AddCV(Worker worker)
        {
            CV cv = new CV();

            int lastId = 0;
            foreach (CV c in worker.CVs)
            {
                if (c.Id > lastId)
                {
                    lastId = c.Id;
                }
            }
            cv.Id = lastId + 1;

            Console.Write("İxtisas: ");
            cv.Specialty = Console.ReadLine();

            Console.Write("Oxuduğu məktəb: ");
            cv.School = Console.ReadLine();

            Console.Write("Uni qəbul balı (0-700): ");
            double score;
            while (!double.TryParse(Console.ReadLine(), out score) || score < 0 || score > 700)
            {
                Console.Write("Səhv bal, yenidən yaz: ");
            }
            cv.UniversityScore = score;

            while (true)
            {
                Console.Write("Skill : ");
                string skill = Console.ReadLine();

                if (skill == "")
                {
                    break;
                }

                cv.Skills.Add(skill);
            }

            while (true)
            {
                Console.Write("Şirkət adı: ");
                string companyName = Console.ReadLine();

                if (companyName == "")
                {
                    break;
                }

                Console.Write("Vəzifə: ");
                string position = Console.ReadLine();

                Company company = new Company();
                company.Name = companyName;
                company.Position = position;
                cv.Companies.Add(company);
            }

            while (true)
            {
                Console.Write("İşə başlama tarixi (il-ay-gün): ");
                string text = Console.ReadLine();

                DateTime startDate;
                if (DateTime.TryParse(text, out startDate))
                {
                    cv.WorkStartDate = startDate;
                    break;
                }
                Console.WriteLine("Səhv tarix.");
            }

            while (true)
            {
                Console.Write("Bitirmə tarixi : ");
                string text = Console.ReadLine();

                if (text == "")
                {
                    break;
                }

                DateTime endDate;
                if (DateTime.TryParse(text, out endDate) && endDate >= cv.WorkStartDate)
                {
                    cv.WorkEndDate = endDate;
                    break;
                }
                Console.WriteLine("Səhv tarix.");
            }

            while (true)
            {
                Console.Write("Xarici dil : ");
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
            string answer = Console.ReadLine();

            if (answer == "he")
            {
                cv.HasHonorDiploma = true;
            }
            else
            {
                cv.HasHonorDiploma = false;
            }

            Console.Write("GitHub link: ");
            cv.GitLink = Console.ReadLine();

            Console.Write("LinkedIn: ");
            cv.LinkedIn = Console.ReadLine();

            worker.CVs.Add(cv);
            Console.WriteLine("CV əlavə olundu.");
        }

        static void ShowCVs(Worker worker)
        {
            if (worker.CVs.Count == 0)
            {
                Console.WriteLine("CV yoxdur.");
                return;
            }

            foreach (CV cv in worker.CVs)
            {
                Console.WriteLine("\nId: " + cv.Id);
                Console.WriteLine("İxtisas: " + cv.Specialty);
                Console.WriteLine("Məktəb: " + cv.School);
                Console.WriteLine("Qəbul balı: " + cv.UniversityScore);
                Console.WriteLine("Skills: " + string.Join(", ", cv.Skills));

                foreach (Company company in cv.Companies)
                {
                    Console.WriteLine("İş yeri: " + company.Name + " - " + company.Position);
                }

                Console.WriteLine("İşə başlama: " + cv.WorkStartDate.ToString("dd.MM.yyyy"));
                if (cv.WorkEndDate == null)
                {
                    Console.WriteLine("İşdən çıxma: hələ işləyir");
                }
                else
                {
                    Console.WriteLine("İşdən çıxma: " + cv.WorkEndDate.Value.ToString("dd.MM.yyyy"));
                }

                foreach (Language language in cv.Languages)
                {
                    Console.WriteLine("Dil: " + language.Name + " (" + language.Level + ")");
                }

                if (cv.HasHonorDiploma)
                {
                    Console.WriteLine("Fərqlənmə diplomu: var");
                }
                else
                {
                    Console.WriteLine("Fərqlənmə diplomu: yoxdur");
                }

                Console.WriteLine("GitHub: " + cv.GitLink);
                Console.WriteLine("LinkedIn: " + cv.LinkedIn);
            }
        }

        static void DeleteCV(Worker worker)
        {
            if (worker.CVs.Count == 0)
            {
                Console.WriteLine("CV yoxdur.");
                return;
            }

            Console.Write("Silinəcək CV-nin Id-si: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Id rəqəm olmalıdır.");
                return;
            }

            CV cv = FindCV(worker, id);
            if (cv == null)
            {
                Console.WriteLine("Belə CV tapılmadı.");
                return;
            }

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
            {
                Console.Write("Səhv maaş, yenidən yaz: ");
            }
            vacancy.Salary = salary;

            Console.Write("Minimum təcrübə (il): ");
            int experience;
            while (!int.TryParse(Console.ReadLine(), out experience) || experience < 0 || experience > 60)
            {
                Console.Write("Səhv rəqəm, yenidən yaz: ");
            }
            vacancy.MinExperience = experience;

            while (true)
            {
                Console.Write("Tələb olunan skill : ");
                string skill = Console.ReadLine();

                if (skill == "")
                {
                    break;
                }

                vacancy.RequiredSkills.Add(skill);
            }

            while (true)
            {
                Console.Write("Tələb olunan dil : ");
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
            if (employer.Vacancies.Count == 0)
            {
                Console.WriteLine("Vakansiya yoxdur.");
                return;
            }

            foreach (Vacancy vacancy in employer.Vacancies)
            {
                Console.WriteLine("\nId: " + vacancy.Id);
                Console.WriteLine("Vəzifə: " + vacancy.Title);
                Console.WriteLine("Şəhər: " + vacancy.City);
                Console.WriteLine("Maaş: " + vacancy.Salary);
                Console.WriteLine("Minimum təcrübə: " + vacancy.MinExperience + " il");
                Console.WriteLine("Skills: " + string.Join(", ", vacancy.RequiredSkills));

                foreach (Language language in vacancy.Languages)
                {
                    Console.WriteLine("Dil: " + language.Name + " (" + language.Level + ")");
                }
            }
        }

        static void EditVacancy(Employer employer)
        {
            if (employer.Vacancies.Count == 0)
            {
                Console.WriteLine("Vakansiya yoxdur.");
                return;
            }

            Console.Write("Dəyişəcəyin vakansiyanın Id-si: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Id rəqəm olmalıdır.");
                return;
            }

            Vacancy vacancy = FindVacancy(employer, id);
            if (vacancy == null)
            {
                Console.WriteLine("Belə vakansiya tapılmadı.");
                return;
            }


            Console.Write("Vəzifə adı (" + vacancy.Title + "): ");
            string title = Console.ReadLine();
            if (title != "")
            {
                vacancy.Title = title;
            }

            Console.Write("Şəhər (" + vacancy.City + "): ");
            string city = Console.ReadLine();
            if (city != "")
            {
                vacancy.City = city;
            }

            Console.Write("Maaş (" + vacancy.Salary + "): ");
            string salaryText = Console.ReadLine();
            if (salaryText != "")
            {
                double salary;
                if (double.TryParse(salaryText, out salary) && salary >= 0)
                {
                    vacancy.Salary = salary;
                }
                else
                {
                    Console.WriteLine("Səhv maaş, köhnəsi qaldı.");
                }
            }

            Console.Write("Minimum təcrübə (" + vacancy.MinExperience + "): ");
            string experienceText = Console.ReadLine();
            if (experienceText != "")
            {
                int experience;
                if (int.TryParse(experienceText, out experience) && experience >= 0 && experience <= 60)
                {
                    vacancy.MinExperience = experience;
                }
                else
                {
                    Console.WriteLine("Səhv rəqəm, köhnəsi qaldı.");
                }
            }

            Console.WriteLine("Vakansiya dəyişdirildi.");
        }

        static void DeleteVacancy(Employer employer)
        {
            if (employer.Vacancies.Count == 0)
            {
                Console.WriteLine("Vakansiya yoxdur.");
                return;
            }

            Console.Write("Silinəcək vakansiyanın Id-si: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Id rəqəm olmalıdır.");
                return;
            }

            Vacancy vacancy = FindVacancy(employer, id);
            if (vacancy == null)
            {
                Console.WriteLine("Belə vakansiya tapılmadı.");
                return;
            }

            employer.Vacancies.Remove(vacancy);
            Console.WriteLine("Vakansiya silindi.");
        }


        static void SearchVacancies()
        {
            Console.WriteLine("İstəmədiyin filteri Enter ilə keç.");

            Console.Write("Şəhər: ");
            string city = Console.ReadLine();
            city = city.Trim().ToLower();

            Console.Write("Skill: ");
            string skill = Console.ReadLine();
            skill = skill.Trim().ToLower();

            Console.Write("Dil: ");
            string language = Console.ReadLine();
            language = language.Trim().ToLower();

            Console.Write("Minimum maaş: ");
            string salaryText = Console.ReadLine();
            salaryText = salaryText.Trim();

            Console.Write("Təcrübən (il): ");
            string expText = Console.ReadLine();
            expText = expText.Trim();

            double minSalary = 0;
            bool hasSalary = false;
            if (salaryText != "")
            {
                if (double.TryParse(salaryText, out minSalary))
                {
                    hasSalary = true;
                }
                else
                {
                    Console.WriteLine("Maaş rəqəm olmalıdır, bu filter keçildi.");
                }
            }

            int experience = 0;
            bool hasExperience = false;
            if (expText != "")
            {
                if (int.TryParse(expText, out experience))
                {
                    hasExperience = true;
                }
                else
                {
                    Console.WriteLine("Təcrübə rəqəm olmalıdır, bu filter keçildi.");
                }
            }

            bool found = false;

            foreach (Employer employer in employers)
            {
                foreach (Vacancy v in employer.Vacancies)
                {
                    if (city != "" && v.City.ToLower() != city)
                    {
                        continue;
                    }

                    if (skill != "" && !HasSkill(v.RequiredSkills, skill))
                    {
                        continue;
                    }

                    if (language != "" && !HasLanguage(v.Languages, language))
                    {
                        continue;
                    }

                    if (hasSalary && v.Salary < minSalary)
                    {
                        continue;
                    }

                    if (hasExperience && v.MinExperience > experience)
                    {
                        continue;
                    }

                    found = true;
                    Console.WriteLine("Id: " + v.Id + " | " + v.Title + " | " + v.City + " | " + v.Salary + " | təcrübə: " + v.MinExperience + " il | " + string.Join(", ", v.RequiredSkills));
                }
            }

            if (!found)
            {
                Console.WriteLine("Heç nə tapılmadı.");
            }
        }

        static void SearchCVs()
        {
            Console.Write("İxtisas: ");
            string specialty = Console.ReadLine();
            specialty = specialty.Trim().ToLower();

            Console.Write("Şəhər: ");
            string city = Console.ReadLine();
            city = city.Trim().ToLower();

            Console.Write("Skill: ");
            string skill = Console.ReadLine();
            skill = skill.Trim().ToLower();

            Console.Write("Dil: ");
            string language = Console.ReadLine();
            language = language.Trim().ToLower();

            Console.Write("Fərqlənmə diplomu (he/yox): ");
            string diploma = Console.ReadLine();
            diploma = diploma.Trim().ToLower();

            Console.Write("Minimum qəbul balı: ");
            string scoreText = Console.ReadLine();
            scoreText = scoreText.Trim();

            double minScore = 0;
            bool hasScore = false;
            if (scoreText != "")
            {
                if (double.TryParse(scoreText, out minScore))
                {
                    hasScore = true;
                }
                else
                {
                    Console.WriteLine("Bal rəqəm olmalıdır, bu filter keçildi.");
                }
            }

            bool found = false;

            foreach (Worker worker in workers)
            {
                foreach (CV cv in worker.CVs)
                {
                    if (specialty != "" && !cv.Specialty.ToLower().Contains(specialty))
                    {
                        continue;
                    }

                    if (city != "" && worker.City.ToLower() != city)
                    {
                        continue;
                    }

                    if (skill != "" && !HasSkill(cv.Skills, skill))
                    {
                        continue;
                    }

                    if (language != "" && !HasLanguage(cv.Languages, language))
                    {
                        continue;
                    }

                    if (diploma != "")
                    {
                        bool wantsDiploma = false;
                        if (diploma == "he")
                        {
                            wantsDiploma = true;
                        }

                        if (cv.HasHonorDiploma != wantsDiploma)
                        {
                            continue;
                        }
                    }

                    if (hasScore && cv.UniversityScore < minScore)
                    {
                        continue;
                    }

                    found = true;
                    Console.WriteLine(worker.Name + " " + worker.Surname + " (" + worker.City + ") | CV Id: " + cv.Id + " | " + cv.Specialty + " | bal: " + cv.UniversityScore + " | " + string.Join(", ", cv.Skills));
                }
            }

            if (!found)
            {
                Console.WriteLine("Heç nə tapılmadı.");
            }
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

            foreach (Notification n in user.Notifications)
            {
                if (n.IsRead == false)
                {
                    count++;
                }
            }

            return count;
        }

        static void ShowNotifications(User user)
        {
            if (user.Notifications.Count == 0)
            {
                Console.WriteLine("Bildiriş yoxdur.");
                return;
            }

            for (int i = user.Notifications.Count - 1; i >= 0; i--)
            {
                Notification n = user.Notifications[i];
                string mark = "";
                if (n.IsRead == false)
                {
                    mark = " (yeni)";
                }

                Console.WriteLine(n.Date.ToString("dd.MM.yyyy HH:mm") + " - " + n.Message + mark);
                n.IsRead = true;
            }
        }

        static void Apply(Worker worker)
        {
            if (worker.CVs.Count == 0)
            {
                Console.WriteLine("Əvvəlcə CV əlavə et.");
                return;
            }

            Console.Write("Vakansiyanın Id-si (axtarışdan bax): ");
            int vacancyId;
            if (!int.TryParse(Console.ReadLine(), out vacancyId))
            {
                Console.WriteLine("Id rəqəm olmalıdır.");
                return;
            }

            Employer owner = FindVacancyOwner(vacancyId);
            if (owner == null)
            {
                Console.WriteLine("Belə vakansiya tapılmadı.");
                return;
            }
            Vacancy vacancy = FindVacancy(owner, vacancyId);

            foreach (CV c in worker.CVs)
            {
                Console.WriteLine("CV Id: " + c.Id + " | " + c.Specialty);
            }

            Console.Write("Hansı CV ilə müraciət edirsən (Id): ");
            int cvId;
            if (!int.TryParse(Console.ReadLine(), out cvId))
            {
                Console.WriteLine("Id rəqəm olmalıdır.");
                return;
            }

            if (FindCV(worker, cvId) == null)
            {
                Console.WriteLine("Belə CV yoxdur.");
                return;
            }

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

            SendNotification(owner, worker.Name + " " + worker.Surname + " '" + vacancy.Title + "' vakansiyasına müraciət etdi.");
            Console.WriteLine("Müraciət göndərildi.");
        }

        static void ShowMyApplications(Worker worker)
        {
            bool found = false;

            foreach (Application a in applications)
            {
                if (a.WorkerId != worker.Id)
                {
                    continue;
                }

                string title = "silinib";
                Employer owner = FindVacancyOwner(a.VacancyId);
                if (owner != null)
                {
                    title = FindVacancy(owner, a.VacancyId).Title;
                }

                found = true;
                Console.WriteLine(a.Date.ToString("dd.MM.yyyy") + " | " + title + " | CV Id: " + a.CvId + " | " + a.Status);
            }

            if (!found)
            {
                Console.WriteLine("Müraciətin yoxdur.");
            }
        }

        static void ReviewApplications(Employer employer)
        {
            bool found = false;

            foreach (Application a in applications)
            {
                Vacancy vacancy = FindVacancy(employer, a.VacancyId);
                if (vacancy == null || a.Status != "Gozleyir")
                {
                    continue;
                }

                Worker worker = FindWorkerById(a.WorkerId);
                found = true;
                Console.WriteLine("Müraciət Id: " + a.Id + " | " + worker.Name + " " + worker.Surname + " | " + vacancy.Title + " | CV Id: " + a.CvId);
            }

            if (!found)
            {
                Console.WriteLine("Gözləyən müraciət yoxdur.");
                return;
            }

            Console.Write("Cavab veriləcək müraciətin Id-si (Enter - çıx): ");
            string text = Console.ReadLine();
            if (text == "")
            {
                return;
            }

            int id;
            if (!int.TryParse(text, out id))
            {
                Console.WriteLine("Id rəqəm olmalıdır.");
                return;
            }

            Application app = FindApplication(id);
            if (app == null || app.Status != "Gozleyir" || FindVacancy(employer, app.VacancyId) == null)
            {
                Console.WriteLine("Belə müraciət tapılmadı.");
                return;
            }

            Worker applicant = FindWorkerById(app.WorkerId);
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
            else
            {
                Console.WriteLine("Səhv seçim.");
            }
        }

        static void Main(string[] args)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\n1 Register, 2 Login, 0 Çıxış");
                    string choice = Console.ReadLine();

                    if (choice == "0") break;
                    else if (choice == "1") Register();
                    else if (choice == "2") Login();
                    else Console.WriteLine("Yanlış seçim.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Xəta baş verdi: " + ex.Message);
                }
            }
        }
    }
}
