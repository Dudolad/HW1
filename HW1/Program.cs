namespace HW1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1.Завдання про швидкість руху: Створіть змінні distance(відстань у кілометрах)
            //та time(час у годинах), щоб обчислити середню швидкість руху автомобіля.

            double distance = 150;
            double time = 2.5;

            double speed = distance / time;

            Console.WriteLine("Average speed is " + speed + " km/h\n");

            //2.Завдання про кредит: Створіть змінні loanAmount(сума кредиту),
            //annualInterestRate(річна процентна ставка) і loanTerm(термін кредиту в роках).
            //Обчисліть щомісячний платіж за кредитом.

            double loanAmount = 100000;
            double annualInterestRate = 10;
            int loanTerm = 5;

            double totalInterest = loanAmount * (annualInterestRate / 100) * loanTerm; 
            double totalAmount = loanAmount + totalInterest; 
            double monthlyPayment = totalAmount / (loanTerm * 12);

            Console.WriteLine("Total amount to pay: " + totalAmount + " UAH");
            Console.WriteLine("Monthly payment: " + monthlyPayment + " UAH\n");

            //3.Завдання про бонуси: Створіть змінні salary(зарплата)
            //та bonusPercentage(відсоток бонусу), щоб обчислити суму бонусу до зарплати.

            double salary = 20000;
            double bonusPercentage = 15;

            double bonus = salary * (bonusPercentage / 100);

            double totalIncome = salary + bonus;

            Console.WriteLine("Bonus: " + bonus + " UAH");
            Console.WriteLine("Total income with bonus: " + totalIncome + " UAH\n");

            //4.Завдання про площу трикутника: Створіть змінні base(основа трикутника)
            //і height(висота трикутника), щоб обчислити площу трикутника.

            double triangleBase = 6;
            double height = 10;

            double area = (triangleBase * height) / 2;

            Console.WriteLine("Triangle area: " + area + " square units\n");

            //5.Завдання про податок на дохід: Створіть змінну income(дохід)
            //та taxRate(ставка податку), щоб обчислити суму податку, яку необхідно сплатити.

            double income = 30000;     
            double taxRate = 18;      

            double taxAmount = income * (taxRate / 100);

            Console.WriteLine("Income: " + income + " UAH");
            Console.WriteLine("Tax rate: " + taxRate + "%");
            Console.WriteLine("Tax amount to pay: " + taxAmount + " UAH\n");

            //6.Завдання про середню швидкість руху: Створіть змінні distance1
            //та time1 для першого етапу руху та distance2 та time2 для другого етапу руху.
            //Обчисліть середню швидкість кожного етапу і середню загальну швидкість.

            double distance1 = 100; 
            double time1 = 2;      
            double distance2 = 150;
            double time2 = 3;      

            double speed1 = distance1 / time1;
            double speed2 = distance2 / time2;

            double totalDistance = distance1 + distance2;
            double totalTime = time1 + time2;
            double overallSpeed = totalDistance / totalTime;

            Console.WriteLine("Stage 1 average speed: " + speed1 + " km/h");
            Console.WriteLine("Stage 2 average speed: " + speed2 + " km/h");
            Console.WriteLine("Overall average speed: " + overallSpeed + " km/h\n");

            //7.Завдання про паливо для автомобіля: Створіть змінні fuelTankCapacity
            //(ємність бензобака), currentFuelLevel(поточний рівень палива) та
            //fuelConsumption(витрата палива на 100 км), щоб обчислити,
            //скільки кілометрів можна проїхати на наявному паливі.

            double fuelTankCapacity = 50;
            double currentFuelLevel = 20;
            double fuelConsumption = 8;

            double possibleDistance = (currentFuelLevel / fuelConsumption) * 100;

            Console.WriteLine("Fuel tank capacity: " + fuelTankCapacity + " liters");
            Console.WriteLine("Current fuel level: " + currentFuelLevel + " liters");
            Console.WriteLine("Fuel consumption: " + fuelConsumption + " L/100 km");
            Console.WriteLine("Possible distance: " + possibleDistance + " km\n");

            //8.Завдання про знижку на товар: Створіть змінні originalPrice
            //(початкова ціна товару) та discountPercentage(відсоток знижки),
            //щоб обчислити суму знижки та остаточну ціну.

            double originalPrice = 120;
            double discountPercentage = 10;

            double DiscountConvert = discountPercentage * (originalPrice / 100);
            double FinishPrice = originalPrice - DiscountConvert;

            Console.WriteLine("Original price: " + originalPrice + " UAH");
            Console.WriteLine("Discount: " + discountPercentage + " %");
            Console.WriteLine("Price with discount: " + FinishPrice + " UAH\n");

            //9.Завдання про частку у відсотках: Створіть змінні part(частина)
            //і whole(ціле), щоб обчислити відсоткове ставлення частини до цілого.

            double part = 25;   
            double whole = 200;  

            double percentage = (part / whole) * 100;

            Console.WriteLine("Part: " + part);
            Console.WriteLine("Whole: " + whole);
            Console.WriteLine("Percentage: " + percentage + " %\n");

            //10.Завдання про середню оцінку: Створіть змінні score1,
            //score2 та score3(оцінки) та обчисліть середню оцінку за тести.

            int score1 = 10;
            int score2 = 12;
            int score3 = 8;

            int averageScore = (score1 + score2 + score3) / 3;

            Console.WriteLine("Average score: " + averageScore + "\n");
        }
    }
}
