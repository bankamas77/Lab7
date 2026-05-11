    using LinkedListLib;

    class Program
    {
        /// Точка входу програми.
        static void Main()
        {
            //виводимо заголовок та інформацію про лабораторну роботу
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Лабораторна робота 7. Варіант 4 ===");
            Console.WriteLine("    Односпрямований зв'язаний список (int)\n");

            // Створення списків та наповнення
            IntLinkedList list1 = new IntLinkedList();
            IntLinkedList list2 = new IntLinkedList();

            // Список 1: додавання після першого елементу
            int[] valuesToAdd1 = { 10, 30, 20, 50, 5, 40, 15 };
            list1.AddFirst(valuesToAdd1[0]);
            for (int i = 1; i < valuesToAdd1.Length; i++)
                list1.AddAfterFirst(valuesToAdd1[i]);

            Console.WriteLine("--- Список 1 ---");
            Console.WriteLine($"Список після наповнення: {list1}");
            Console.WriteLine($"Кількість елементів: {list1.Count}\n");

            // Список 2: менший для демонстрації
            int[] valuesToAdd2 = { 7, 3, 9, 1, 6 };
            list2.AddFirst(valuesToAdd2[0]);
            for (int i = 1; i < valuesToAdd2.Length; i++)
                list2.AddAfterFirst(valuesToAdd2[i]);

            Console.WriteLine("--- Список 2 ---");
            Console.WriteLine($"Список після наповнення: {list2}");
            Console.WriteLine($"Кількість елементів: {list2.Count}\n");

            // Демонстрація foreach та індексації
            Console.WriteLine("--- Перебір через foreach (Список 1) ---");
            foreach (int val in list1)
                Console.Write($"{val} ");
            Console.WriteLine("\n");

            Console.WriteLine("--- Індексація (Список 1) ---");
            Console.WriteLine($"list1[0] = {list1[0]}");
            Console.WriteLine($"list1[2] = {list1[2]}");
            Console.WriteLine($"list1[{list1.Count - 1}] = {list1[list1.Count - 1]}\n");

            // Демонстрація видалення за номером
            IntLinkedList listForDelete = new IntLinkedList();
            int[] deleteVals = { 100, 200, 300, 400, 500 };
            listForDelete.AddFirst(deleteVals[0]);
            for (int i = 1; i < deleteVals.Length; i++)
                listForDelete.AddAfterFirst(deleteVals[i]);

            Console.WriteLine("--- Видалення за номером ---");
            Console.WriteLine($"До видалення:    {listForDelete}");
            listForDelete.RemoveAt(2);
            Console.WriteLine($"Після RemoveAt(2): {listForDelete}\n");

            // Операція 1: Перше входження > threshold
            int threshold1 = 25;// Задаємо поріг для пошуку

            Console.WriteLine($"=== Операція 1: Перше значення > {threshold1} (Список 1) ===");
            Console.WriteLine($"Список: {list1}");

            int? found = list1.FindFirstGreaterThan(threshold1);
            if (found.HasValue)
                Console.WriteLine($"Перший елемент > {threshold1}: {found.Value}");
            else
                Console.WriteLine($"Елементів > {threshold1} не знайдено.");
            Console.WriteLine();

            // Операція 2: Сума елементів < threshold
            int threshold2 = 20;// Задаємо поріг для суми
            Console.WriteLine($"=== Операція 2: Сума елементів < {threshold2} (Список 1) ===");
            Console.WriteLine($"Список: {list1}");
            int sum = list1.SumLessThan(threshold2);
            Console.WriteLine($"Сума елементів < {threshold2}: {sum}");
            Console.WriteLine();

    // Операція 3: Новий список з елементів > threshold
            int threshold3 = 15; // Задаємо поріг для фільтрації
            Console.WriteLine($"=== Операція 3: Новий список з елементів > {threshold3} (Список 1) ===");
            Console.WriteLine($"Вихідний список: {list1}");
            IntLinkedList filteredList = list1.GetListGreaterThan(threshold3);// Створюємо новий список з елементів, більших за threshold
            Console.WriteLine($"Новий список:    {filteredList}");
            Console.WriteLine($"Кількість елементів: {filteredList.Count}");
            Console.WriteLine();

        
            // Операція 4: Видалення елементів після максимального
            // Створюємо окремий список, щоб не псувати list1
            IntLinkedList listForMax = new IntLinkedList();
            int[] maxVals = { 10, 30, 20, 50, 5, 40, 15 };
            listForMax.AddFirst(maxVals[0]);
            for (int i = 1; i < maxVals.Length; i++)
                listForMax.AddAfterFirst(maxVals[i]);

            Console.WriteLine("=== Операція 4: Видалення елементів після максимального ===");
            Console.WriteLine($"До операції:   {listForMax}");
            listForMax.RemoveAfterMax();
            Console.WriteLine($"Після операції: {listForMax}");
            Console.WriteLine($"Кількість елементів після видалення: {listForMax.Count}");
            Console.WriteLine();

    
            // Демонстрація на Списку 2
            Console.WriteLine("=== Демонстрація операцій на Списку 2 ===");
            Console.WriteLine($"Список 2: {list2}");

            int? found2 = list2.FindFirstGreaterThan(5);// Шукаємо перший елемент > 5
            Console.WriteLine($"Перший елемент > 5: {(found2.HasValue ? found2.Value.ToString() : "не знайдено")}");

            int sum2 = list2.SumLessThan(7);
            Console.WriteLine($"Сума елементів < 7: {sum2}");

            IntLinkedList filtered2 = list2.GetListGreaterThan(4);
            Console.WriteLine($"Елементи > 4: {filtered2}");

            Console.WriteLine($"\nСписок 2 до видалення після max: {list2}");
            list2.RemoveAfterMax();
            Console.WriteLine($"Список 2 після видалення: {list2}");

            Console.WriteLine("\n=== Програму завершено ===");
        }
    }
