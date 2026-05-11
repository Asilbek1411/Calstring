Console.WriteLine("Arifmetik amalni kiriting: ");
string numbersOperation = Console.ReadLine();

int count = 0;
int number = 0;
char sign = '+';
int summa = 0;

while (count < numbersOperation.Length) // while sharti (true) bo'lsa ishlaydi
{
    if (count % 2 == 0)
    {
        number = int.Parse(numbersOperation[count].ToString());
        
        switch (sign)
        {
            case '+':
                {
                    summa += number;
                    break;
                }
            case '-':
                {
                    summa -= number;
                    Console.WriteLine(summa);
                    break;
                }
        }
    }
    else 
    {
        sign = numbersOperation[count];
    }

    count ++;
}

Console.WriteLine($"Yig'indisi: {summa}");


