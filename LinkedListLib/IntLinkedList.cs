using System.Collections;

namespace LinkedListLib
{

    /// Односпрямований зв'язаний список цілих чисел.
    public class IntLinkedList : IEnumerable<int>
    {
        private Node? _head; // Вказівник на перший вузол списку
        /// Кількість елементів у списку.
        public int Count { get; private set; }

        /// Ініціалізуєм порожній список.
        public IntLinkedList()
        {
            _head = null;
            Count = 0;
        }

        // Addfirst (додавання першого елементу)
        public void AddFirst(int value)
        {
            Node newNode = new Node(value); // Створюємо новий вузол з заданим значенням
            newNode.Next = _head; //вказуємо на некст вузол, який був головою
            _head = newNode; //голова вказує на новий вузол
            Count++; //збільшуємо лічильник
        }

        // AddAfterFirst (додавання після першого елементу)
        public void AddAfterFirst(int value)
        {
            if (_head == null) //перевірка на порожній список, якщо так - додаємо як перший елемент
            {
                AddFirst(value); 
                return;
            }

            Node newNode = new Node(value);
            newNode.Next = _head.Next;
            _head.Next = newNode;
            Count++;
        }

    
        // Індексатор для доступу до елементів за індексом
        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= Count) // захист від помилки виходу за межі списку
                    throw new IndexOutOfRangeException($"Індекс {index} виходить за межі списку (розмір: {Count}).");

                Node? current = _head; //створюєм тимчасову змінну

                for (int i = 0; i < index; i++)
                    current = current!.Next; //переходимо до наступного вузла

                return current!.Value; //повертаємо значення знайденого вузла
            }
        }

        // Видалення   (RemoveAt) 
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= Count) //перевірка на помилки
                throw new IndexOutOfRangeException($"Індекс {index} виходить за межі списку (розмір: {Count}).");

            if (index == 0)
            {
                _head = _head!.Next; // Видаляємо перший елемент, оновлюючи голову
                Count--;
                return;
            }

            Node? current = _head; // Знаходимо вузол перед тим, який потрібно видалити
            for (int i = 0; i < index - 1; i++) 
                current = current!.Next;

            current!.Next = current.Next!.Next; // Перекидаємо посилання через вузол що видаляємо
            Count--;
        }

        // Операції над списком
        public int? FindFirstGreaterThan(int threshold) //повертає число або нулл якщо нічого не знайдено
        {
            Node? current = _head; //починаємо з першонго вузлп
            while (current != null) // йдемо до кінця списку
            {
                if (current.Value > threshold)// Якщо знайдено перший елемент, що більший за threshold, повертаємо його значення
                    return current.Value; 
                current = current.Next; 
            }
            return null;
        }

        public int SumLessThan(int threshold) // Підраховує суму елементів, менших за threshold
        {
            int sum = 0; //акумулятор суми (з нуля)
            Node? current = _head; // Проходимо по списку і додаємо до суми всі елементи, що менші за threshold

            while (current != null) // Проходимо по списку, поки не досягнемо кінця (null)
            {
                if (current.Value < threshold)
                    sum += current.Value; 
                current = current.Next; 
            }

            return sum; 
        }

        // Створює новий список зі значень елементів, більших за задане значення.
        public IntLinkedList GetListGreaterThan(int threshold)
        {
            IntLinkedList result = new IntLinkedList(); 
            Node? current = _head;

            // Збираємо значення у тимчасовий масив, щоб зберегти порядок
            List<int> values = new List<int>(); 

            //проходимо весь список і якщо елемент більший за threshold, додаємо його в тимчасовий масив
            while (current != null)
            {
                if (current.Value > threshold)
                    values.Add(current.Value);
                current = current.Next;
            }

            // Додаємо у зворотньому порядку через AddFirst, щоб зберегти оригінальний порядок
            for (int i = values.Count - 1; i >= 0; i--) // Додаємо елементи у новий список, починаючи з останнього, щоб зберегти порядок
                result.AddFirst(values[i]); 

            return result;
        }

        //видаляє всі елементи, розташовані після максимального елементу списку.
        public void RemoveAfterMax()
        {
            if (_head == null || _head.Next == null) 
                return;

            // Знаходимо вузол з максимальним значенням
            Node? maxNode = _head;
            Node? current = _head.Next;
            while (current != null)
            {
                if (current.Value > maxNode.Value)
                    maxNode = current;// Якщо знайдено вузол з більшим значенням, оновлюємо maxNode
                current = current.Next;
            }

            // Підраховуємо, скільки елементів видалимо
            int removedCount = 0;// Лічильник видалених елементів
            Node? temp = maxNode.Next;
            while (temp != null)
            {
                removedCount++;
                temp = temp.Next;
            }

            // розриваємо зв'язок між максимальним елементом і всіма наступними
            maxNode.Next = null;
            Count -= removedCount;//Зменшуємо лічильник на кількість видалених елементів
        }

        // Перебір (IEnumerable, foreach)
        public IEnumerator<int> GetEnumerator()   // Повертає перелічувач для перебору елементів списку.
        {
            Node? current = _head;
            while (current != null)
            {
                yield return current.Value;//віддає поточне значення в форіч
                current = current.Next;
            }
        }

        /// Повертає не-generic перелічувач (для сумісності з IEnumerable).
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// Повертає рядкове представлення списку у форматі: [a -> b -> c -> null].
        public override string ToString() // перетворюєм список на рядок
        {
            if (_head == null)
                return "[порожній список]";

            System.Text.StringBuilder sb = new System.Text.StringBuilder("["); // Використовуємо StringBuilder для ефективного формування рядка
            Node? current = _head;
            while (current != null)
            {
                sb.Append(current.Value);//додаємо значення поточного вузла до рядка
                if (current.Next != null)
                    sb.Append(" -> ");
                current = current.Next;
            }
            sb.Append(" -> null]");
            return sb.ToString();//повертаємо готовий рядок
        }
    }
}
