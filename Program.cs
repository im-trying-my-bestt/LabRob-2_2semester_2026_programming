using System;
using System.Text;

namespace Практична_робота_2
{
    class Program
    {
        static void DoBlock_1()
        {
            Console.WriteLine("Варіант 13");
            Console.WriteLine("Для кожного рядка знайти найменший елемент та його індекси.\n");

            int[,] arr = ChooseInputMethod();
            int[] smol=new int [arr.GetLength(0)];

            for(int i=0;i< arr.GetLength(0); i++)
            {
                smol[i] = arr[i, 0];
                for (int j = 1; j < arr.GetLength(1); j++)
                    if (smol[i] > arr[i, j])
                        smol[i] = arr[i, j];

                Console.Write($"Найменший елемент {i+1}-го рядка має значення: {smol[i]} та має такі індекси:");
                for (int p = 0; p < arr.GetLength(1); p++)
                    if (arr[i, p] == smol[i])
                        Console.Write($"[{i+1},{p+1}] ");
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        static void DoBlock_2()
        {
            Console.WriteLine("Варіант 14");
            Console.WriteLine("Обміняти місцями відповідні елементи першої (технічно 0-ої) колонки і побічної");
            Console.WriteLine("діагоналі; вважати, що матриця гарантовано квадратна.\n");

            int[,] arr = ChooseInputMethod();

            for (int i = 0; i < arr.GetLength(0)-1; i++)
            {
                var temp = arr[i, 0];
                arr[i,0] = arr[i, arr.GetLength(0)-i-1];
                arr[i, arr.GetLength(0) - i-1]=temp;
            }

            Console.WriteLine("Результат виконання програми.");
            WriteArr(arr);
        }

        static void DoBlock_3()
        {
            Console.WriteLine("Варіант 7");
            Console.WriteLine("Упорядкувати за незростанням рядок з максимальним елементом матриці (якщо");
            Console.WriteLine("однакові максимальні елементи матриці є в різних рядках, то впорядкувати кожен з");
            Console.WriteLine("них).\n");

            int[,] arr = ChooseInputMethod();
            int max=int.MinValue;

            foreach (int x in arr)
                if (x > max)
                    max = x;

            for (int i = 0; i < arr.GetLength(0); i++)
            {
                bool hasMax = false;
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    if (arr[i, j] == max)
                    {
                        hasMax = true;
                        break;
                    }
                }
                if (hasMax)
                    InsSort(ref arr, i);
            }
            Console.WriteLine($"Максимальний елемент матриці: {max}\nРезультат виконання програми.");
            WriteArr(arr);
        }
        
        static void DoBlock_4()
        {
            Console.WriteLine("Варіант 3");
            Console.WriteLine("Упорядкувати стовпчики матриці за неспаданням мінімального елемента.\n");
            
            int[,] arr = ChooseInputMethod();
            int []count = new int [arr.GetLength(1)];

            for (int i = 0; i < arr.GetLength(1); i++)
            {
                count[i] = arr[0,i];
                for (int j = 1; j < arr.GetLength(0); j++)
                    if (arr[j,i] < count[i])
                        count[i] = arr[j, i];
            }
            ChoiceSort(count, arr);

            Console.WriteLine("Результат виконання програми.");
            WriteArr(arr);
        }
        static void InsSort(ref int[,]arr,int i)
        {
            for (int k = 1; k < arr.GetLength(1); k++)
            {
                var key = arr[i, k];
                int q = k - 1;

                while (q >= 0 && arr[i, q] < key)
                {
                    arr[i, q + 1] = arr[i, q];
                    q--;
                }

                arr[i, q + 1] = key;
            }
        }
        static void ChoiceSort(int[] count, int[,] arr)
        {
            for (int i = 0;i< count.Length-1;i++)
            {
                int smallest = i;
                for (int j= i+1;j< count.Length;j++)
                    if (count[smallest] > count[j])
                        smallest = j;
                int temp = count[i];
                count[i] = count[smallest];
                count[smallest] = temp;

                Swap(arr, i, smallest);
            }
        }
        static void Swap(int [,] arr,int i,int j)
        {
            for(int k = 0; k < arr.GetLength(0); k++)
            {
                var temp = arr[k,i];
                arr[k,i]=arr[k,j];
                arr[k,j]=temp;
            }
        }
        static void WriteArr(int [,]arr)
        {
            Console.WriteLine("Ваш масив:");

            for (int i = 0; i < arr.GetLength(0); ++i)
            {
                for (int j = 0; j < arr.GetLength(1); ++j)

                    Console.Write("\t" + arr[i, j]);

                Console.WriteLine();
            }
        }
        static int[,] ChooseInputMethod()
        {
            int textchoice;
            int[,] arr = null;
            do
            {
                Console.WriteLine("Оберіть метод введення масиву:");
                Console.WriteLine("Вручну: введіть 1");
                Console.WriteLine("Випадково: введіть 2");
                textchoice = int.Parse(Console.ReadLine());
                switch (textchoice)
                {
                    case 1:
                        Console.WriteLine("Вводимо значення власноруч");
                        arr = NonRanInput();
                        break;
                    case 2:
                        Console.WriteLine("Вводимо випадково згенеровані значення");
                        arr = RanInput();
                        break;
                    default:
                        Console.WriteLine("Команда ``{0}'' не розпізнана. Зробіть, будь ласка, вибір із 1, 2.", textchoice);
                        break;
                }
            } while (textchoice != 1 && textchoice != 2);
            return arr;
        }

        static int[,] NonRanInput()
        {
            Console.WriteLine("Введіть кількість рядків двовимірного масиву:");
            int i = int.Parse(Console.ReadLine());
            Console.WriteLine("Введіть кількість стовпців двовимірного масиву:");
            int j = int.Parse(Console.ReadLine());
            int[,] arr = new int[i, j];

            Console.WriteLine("Введіть елементи двовимірного масиву:");
            for (int k = 0; k < i; k++)
            {
                int[] onedim = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
                for (int q = 0; q < j; q++)
                    arr[k, q] = onedim[q];
            }
            WriteArr(arr);
            return arr;
        }

        static int[,] RanInput()
        {
            Console.WriteLine("Ваша кількість рядків випадкова чи введена власноруч?");
            Console.WriteLine("Власноруч: введіть 1 та кількість рядків і стовпців");
            Console.WriteLine("Випадкова: введіть 2 та межі можливих значень (мінімальне та макcимальне)");
            Random rndGen = new Random();
            int[] userinput = Console.ReadLine().Split().Select(int.Parse).ToArray();
            
            if (userinput[0] != 1)
            {
                int minVal = userinput[1], maxVal = userinput[2];
                userinput[1] = rndGen.Next(minVal, maxVal + 1);
                userinput[2] = rndGen.Next(minVal, maxVal + 1);
                Console.WriteLine($"Випадково згенерована кількість рядків та стовпців дорівнює: {userinput[1]} рядків та {userinput[2]} стовпців");
            }
            int[,] arr = new int[userinput[1], userinput[2]];

            Console.WriteLine("Введіть межі можливих випадкових значень");
            int[] num = Console.ReadLine().Split().Select(int.Parse).ToArray();

            for (int i = 0; i < userinput[1]; i++)
            {
                for (int j = 0; j < userinput[2]; j++)
                    arr[i,j] = rndGen.Next(num[0], num[1] + 1);
            }
            WriteArr(arr);
            return arr;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int choice;
            do
            {
                Console.WriteLine("Для виконання блоку 1 (варіант 13) введіть 1");
                Console.WriteLine("Для виконання блоку 2 (варіант 14) введіть 2");
                Console.WriteLine("Для виконання блоку 3 (варіант 7) введіть 3");
                Console.WriteLine("Для виконання блоку 4 (варіант 3) введіть 4");
                Console.WriteLine("Для виходу з програми введіть 0");
                choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Виконую блок 1\n");
                        DoBlock_1();
                        break;
                    case 2:
                        Console.WriteLine("Виконую блок 2\n");
                        DoBlock_2();
                        break;
                    case 3:
                        Console.WriteLine("Виконую блок 3\n");
                        DoBlock_3();
                        break;
                    case 4:
                        Console.WriteLine("Виконую блок 4\n");
                        DoBlock_4();
                        break;
                    case 0:
                        Console.WriteLine("Зараз завершимо, тільки натисніть будь ласка ще раз Enter");
                        Console.ReadLine();
                        break;
                    default:
                        Console.WriteLine("Команда ``{0}'' не розпізнана. Зробіть, будь ласка, вибір із 1, 2, 3, 4, 0.", choice);
                        break;
                }
            } while (choice != 0);
        }
    }
}
