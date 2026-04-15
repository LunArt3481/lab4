static void Task(int num)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\nПункт {num}");
    Console.ForegroundColor = ConsoleColor.White;
}

//for (int i = 0; i < task.Length; i++)
//{
//    Console.WriteLine($"{i} = {task}");
//}

//task 1 - victory
Task(1);
double[] task_1x = { 2, -2 };
double[] task_2y = { 4, -3 };

for (int i = 0; i < task_1x.Length; i++)
{
    double task1 = (Math.Pow(task_1x[i], 2) * Math.Pow(task_2y[i], 2))
                 + (3 * task_1x[i] * Math.Pow(task_2y[i], 2))
                 - (5 * task_2y[i] * Math.Pow(task_1x[i], 2))
                 + Math.Pow(task_1x[i], 2)
                 - (2 * Math.Pow(task_2y[i], 2))
                 + (4 * task_1x[i] * task_2y[i])
                 - task_1x[i] + task_2y[i];

    Console.WriteLine($"Y{i} = {task1}");
}

//task 2 - ?
Task(2);
double[] task2_a = { 1, 2, -2, 3, 4 };

for (int i = 0; i < task2_a.Length; i++)
{
    double task2_B = task2_a[i] + 2;
    double task2_C = (task2_a[i] + 3) / (task2_a[i] + 2);
    double task2_D = (task2_a[i] + 4) / (task2_a[i] + 3);
    double task2_E = (task2_a[i] + 5) / (task2_a[i] + 4);
    Console.WriteLine($"B{i} = {task2_B:F4}; C{i} = {task2_C:F4}; D{i} = {task2_D:F4}; E{i} = {task2_E:F4}");
}

//task 3 - ?
Task(3);
double[] task3_x = { 0, 1, 2, -2, 4 };

for (int i = 0; i < task3_x.Length; i++)
{
    double task3_z = (task3_x[i] + 2)
                   * (Math.Pow((task3_x[i] + 2), 2) + 3)
                   / (Math.Pow((task3_x[i] + 2), 4)
                   + Math.Pow((task3_x[i] + 2), 2) + 3);

    Console.WriteLine($"Z{i} = {task3_z:F2}");
}

//task 4 - ?
Task(4);
double[] task4_a = { 8, -2, 3, -5 };

for (int i = 0; i < task4_a.Length; i++)
{
    double b = Math.Sin(task4_a[i]);
    double c = Math.Log10(Math.Abs(task4_a[i]));
    double d = Math.Pow(Math.E, task4_a[i]);
    double e = Math.Abs(task4_a[i]);

    double task4_s = (task4_a[i] + b)
                   * (task4_a[i] + b + c)
                   * (task4_a[i] + b + c + d)
                   * (task4_a[i] + b + c + d + e);

    Console.WriteLine($"B{i} = {b:F2}; C{i} = {c:F2}; D{i} = {d:F2}; E{i} = {e:F2}; S{i} = {task4_s:F2}");
}

//task 24 - ?
Task(24);
double[] task24_x = { 0.001, 0.1, -1, 1, 4 };

for (int i = 0; i < task24_x.Length; i++)
{
    double task24_y = (1
                    - (Math.Sqrt(Math.Abs(Math.Log(task24_x[i], 2))))
                    + (25 * Math.Pow(10, -5) * Math.Log10(task24_x[i])))
                    / (Math.Log(task24_x[1], 2)
                    + (0.00025
                    * Math.Log10(task24_x[i])));

    Console.WriteLine($"Y{i} = {task24_y:F4}");
}

//task 27 - victory 
Task(27);
double[] task_27x = { 0.001, 0.1, 1, 4 };
double a_27 = 2;

for (int i = 0; i < task_27x.Length; ++i)
{


    double task27 = ((Math.Pow(a_27, Math.Pow(task_27x[i], a_27)))
                  * (Math.Pow(task_27x[i], Math.Pow(a_27, a_27 * task_27x[i]))))
                  / (Math.Pow(a_27, a_27 * task_27x[i]) + Math.Pow(task_27x[i], a_27 * task_27x[i]));
    // (Math.Pow(a,Math.Pow(x,a)))
    //((Math.Pow(a,Math.Pow(x,a))) * (Math.Pow(x,Math.Pow(a,a*x))))
    //(Math.Pow(a,a*x)) + (Math.Pow(x, a*x))
    Console.WriteLine($"Y{i} = {task27}");
}



Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("\n\nНажмите для завершения. . .");
Console.ReadKey();
Console.ForegroundColor = ConsoleColor.White;