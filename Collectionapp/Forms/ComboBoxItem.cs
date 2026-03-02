namespace CollectionApp.Forms
{
    // Этот класс нужен для ComboBox - чтобы показывать текст, 
    // но хранить внутри число или другой объект
    public class ComboBoxItem
    {
        // Текст который видит пользователь
        public string Text { get; }

        // Значение которое хранится внутри (число, строка и т.д.)
        public object Value { get; }

        public ComboBoxItem(string text, object value)
        {
            Text = text;
            Value = value;
        }

        // Когда ComboBox показывает элемент, он вызывает ToString()
        public override string ToString() => Text;
    }
}