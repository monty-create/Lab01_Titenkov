string myName = "Титенков Михаил";
string groupName = "ИСП-252";
int courseNumber = 2;
double averageGrade = 4.6;
bool isBudget = true;

Console.WriteLine("Знакомство");
Console.WriteLine($"Студент: {myName}");
Console.WriteLine($"Группа: {groupName}");
Console.WriteLine($"Курс: {courseNumber}");
Console.WriteLine($"Средний балл: {averageGrade}");
Console.WriteLine($"Бюджетное место: {isBudget}");

Console.WriteLine();
Console.WriteLine("Ремонт: комната");

double roomWidth = 3.5;
double roomLength = 4.2;

double roomArea = roomWidth * roomLength;
double roomPerimeter = (roomWidth + roomLength) * 2;

Console.WriteLine($"Ширина: {roomWidth} м, длина: {roomLength} м");
Console.WriteLine($"Площадь: {roomArea} кв.м");
Console.WriteLine($"Периметр: {roomPerimeter} м");

Console.WriteLine();
Console.WriteLine("Покупка ноутбука в рассрочку");

int laptopPrice = 65000;
int monthsCount = 12;
double interestRate = 0.08;

double totalWithInterest = laptopPrice * (1 + interestRate);
double monthlyPayment = totalWithInterest / monthsCount;

Console.WriteLine($"Цена ноутбука: {laptopPrice} руб.");
Console.WriteLine($"Итого с процентами: {totalWithInterest} руб.");
Console.WriteLine($"Платёж в месяц: {monthlyPayment} руб.");

Console.WriteLine();
Console.WriteLine("Внимание: деление int");

int totalStudents = 25;
int groupsCount = 4;

int studentsPerGroupWrong = totalStudents / groupsCount;
double studentsPerGroupCorrect = (double)totalStudents / groupsCount;

Console.WriteLine($"25 / 4 как int:    {studentsPerGroupWrong}");
Console.WriteLine($"25 / 4 как double: {studentsPerGroupCorrect}");

Console.WriteLine();
Console.WriteLine("Способы собрать строку");

string firstName = "Анна";
string lastName = "Смирнова";

string fullNameConcat = firstName + " " + lastName;
string fullNameInterp = $"{firstName} {lastName}";
string fullNameConcatMethod = string.Concat(firstName, " ", lastName);

Console.WriteLine(fullNameConcat);
Console.WriteLine(fullNameInterp);
Console.WriteLine(fullNameConcatMethod);
Console.WriteLine($"Все три строки равны: {fullNameConcat == fullNameInterp && fullNameInterp == fullNameConcatMethod}");

Console.WriteLine();
Console.WriteLine("Константы");

const double VatRate = 0.20;
const string CollegeName = "ВФ ВолГУ";

double productPrice = 1000;
double priceWithVat = productPrice * (1 + VatRate);

Console.WriteLine($"Учебное заведение: {CollegeName}");
Console.WriteLine($"Цена без НДС: {productPrice}, с НДС ({VatRate:P0}): {priceWithVat}");


// Задание 1

Console.WriteLine();
Console.WriteLine("Бюджет студента");

int scholarship = 3000;
int monthlyExpenses = 2500;
const int MonthsInSemester = 4;

int leftPerMonth = scholarship - monthlyExpenses;
int leftPerSemester = leftPerMonth * MonthsInSemester;

Console.WriteLine($"Останется к концу месяца: {leftPerMonth} руб.");
Console.WriteLine($"За семестр ({MonthsInSemester} мес.): {leftPerSemester} руб.");


// Задание 3

Console.WriteLine();
Console.WriteLine("Занятия и остаток минут");

int totalMinutes = 500;
int minutesPerLesson = 45;

int fullLessons = totalMinutes / minutesPerLesson;
int restMinutes = totalMinutes % minutesPerLesson;

Console.WriteLine($"{totalMinutes} минут = {fullLessons} полных занятий + {restMinutes} минут");


// Визитка студента

const string VisitkaCollegeName = "ВФ ВолГУ";
const double MinGradeForScholarship = 4.0;

string fullName = "Титенков Михаил";
string visitkaGroup = "ИСП-252";
int visitkaCourse = 2;
string specialty = "09.02.07";
int grade1 = 4;
int grade2 = 5;
int grade3 = 4;
int weeksLeft = 16;

double visitkaAverage = (double)(grade1 + grade2 + grade3) / 3;
bool hasScholarship = visitkaAverage >= MinGradeForScholarship;

Console.WriteLine();
Console.WriteLine("==================================================");
Console.WriteLine("            ВИЗИТНАЯ КАРТОЧКА СТУДЕНТА");
Console.WriteLine("==================================================");
Console.WriteLine($"Учебное заведение: {VisitkaCollegeName}");
Console.WriteLine($"ФИО:               {fullName}");
Console.WriteLine($"Группа:            {visitkaGroup}");
Console.WriteLine($"Курс:              {visitkaCourse}");
Console.WriteLine($"Специальность:     {specialty}");
Console.WriteLine();
Console.WriteLine($"Средний балл за 3 работы: {visitkaAverage:F2}");
Console.WriteLine($"Стипендия положена (>= {MinGradeForScholarship}): {hasScholarship}");
Console.WriteLine();
Console.WriteLine($"Учебных недель осталось в семестре: {weeksLeft}");
Console.WriteLine("==================================================");


// Задание 2

const int FahrenheitShift = 32;
const double KelvinShift = 273.15;

double celsius = 23.5;

double fahrenheit = celsius * 9.0 / 5.0 + FahrenheitShift;
double kelvin = celsius + KelvinShift;

Console.WriteLine();
Console.WriteLine($"{celsius}°C = {fahrenheit}°F = {kelvin}K");
