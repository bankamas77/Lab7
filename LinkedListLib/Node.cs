namespace LinkedListLib
{
    /// Вузол односпрямованого зв'язаного списку.
    public class Node
    {
     
        public int Value { get; set; }// властивість для зберігання цілого числа

        // Посилання на наступний вузол.
        public Node? Next { get; set; } 

        /// Ініціалізує новий вузол із заданим значенням.
        public Node(int value)
        {
            Value = value;
            Next = null;
        }
    }
}
