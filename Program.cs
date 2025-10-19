using System;
using System.Collections.Generic;

namespace Homework7
{
    

    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    
    public class Light
    {
        public void On() => Console.WriteLine(" Свет включен.");
        public void Off() => Console.WriteLine(" Свет выключен.");
    }

    public class LightOnCommand : ICommand
    {
        private Light _light;
        public LightOnCommand(Light light) { _light = light; }
        public void Execute() => _light.On();
        public void Undo() => _light.Off();
    }

    public class LightOffCommand : ICommand
    {
        private Light _light;
        public LightOffCommand(Light light) { _light = light; }
        public void Execute() => _light.Off();
        public void Undo() => _light.On();
    }

    
    public class Television
    {
        public void On() => Console.WriteLine(" Телевизор включен.");
        public void Off() => Console.WriteLine(" Телевизор выключен.");
    }

    public class TelevisionOnCommand : ICommand
    {
        private Television _tv;
        public TelevisionOnCommand(Television tv) { _tv = tv; }
        public void Execute() => _tv.On();
        public void Undo() => _tv.Off();
    }

    public class TelevisionOffCommand : ICommand
    {
        private Television _tv;
        public TelevisionOffCommand(Television tv) { _tv = tv; }
        public void Execute() => _tv.Off();
        public void Undo() => _tv.On();
    }

    
    public class RemoteControl
    {
        private ICommand _onCommand;
        private ICommand _offCommand;
        private Stack<ICommand> _history = new Stack<ICommand>();

        public void SetCommands(ICommand onCommand, ICommand offCommand)
        {
            _onCommand = onCommand;
            _offCommand = offCommand;
        }

        public void PressOnButton()
        {
            _onCommand.Execute();
            _history.Push(_onCommand);
        }

        public void PressOffButton()
        {
            _offCommand.Execute();
            _history.Push(_offCommand);
        }

        public void PressUndoButton()
        {
            if (_history.Count > 0)
            {
                ICommand lastCommand = _history.Pop();
                Console.Write(" Отмена: ");
                lastCommand.Undo();
            }
            else
            {
                Console.WriteLine("❌ Нет команд для отмены.");
            }
        }
    }

   

    public abstract class Beverage
    {
        public void PrepareRecipe()
        {
            BoilWater();
            Brew();
            PourInCup();
            AddCondiments();
        }

        private void BoilWater() => Console.WriteLine(" Кипячение воды...");
        private void PourInCup() => Console.WriteLine(" Наливание в чашку...");

        protected abstract void Brew();
        protected abstract void AddCondiments();
    }

    public class Tea : Beverage
    {
        protected override void Brew() => Console.WriteLine(" Заваривание чая...");
        protected override void AddCondiments() => Console.WriteLine(" Добавление лимона...");
    }

    public class Coffee : Beverage
    {
        protected override void Brew() => Console.WriteLine(" Заваривание кофе...");
        protected override void AddCondiments() => Console.WriteLine("Добавление сахара и молока...");
    }

    

    public interface IMediator
    {
        void SendMessage(string message, Colleague colleague);
    }

    public abstract class Colleague
    {
        protected IMediator _mediator;
        public string Name { get; }

        public Colleague(IMediator mediator, string name)
        {
            _mediator = mediator;
            Name = name;
        }

        public abstract void ReceiveMessage(string message);
    }

    public class ChatMediator : IMediator
    {
        private List<Colleague> _colleagues = new List<Colleague>();

        public void RegisterColleague(Colleague colleague)
        {
            _colleagues.Add(colleague);
            Console.WriteLine($" {colleague.Name} присоединился к чату.");
        }

        public void SendMessage(string message, Colleague sender)
        {
            foreach (var colleague in _colleagues)
            {
                if (colleague != sender)
                    colleague.ReceiveMessage($"{sender.Name}: {message}");
            }
        }
    }

    public class User : Colleague
    {
        public User(IMediator mediator, string name) : base(mediator, name) { }

        public void Send(string message)
        {
            Console.WriteLine($" {Name} отправляет сообщение: {message}");
            _mediator.SendMessage(message, this);
        }

        public override void ReceiveMessage(string message)
        {
            Console.WriteLine($" {Name} получил сообщение: {message}");
        }
    }

    

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Модуль 07: Паттерны поведения ===\n");

            
            Console.WriteLine(" ПАТТЕРН 'Команда' — управление умным домом:\n");
            var light = new Light();
            var tv = new Television();
            var remote = new RemoteControl();

            var lightOn = new LightOnCommand(light);
            var lightOff = new LightOffCommand(light);
            var tvOn = new TelevisionOnCommand(tv);
            var tvOff = new TelevisionOffCommand(tv);

            remote.SetCommands(lightOn, lightOff);
            remote.PressOnButton();
            remote.PressOffButton();
            remote.PressUndoButton();

            Console.WriteLine();
            remote.SetCommands(tvOn, tvOff);
            remote.PressOnButton();
            remote.PressOffButton();
            remote.PressUndoButton();

            Console.WriteLine("\n--------------------------------------\n");

            
            Console.WriteLine(" ПАТТЕРН 'Шаблонный метод' — приготовление напитков:\n");
            Beverage tea = new Tea();
            Beverage coffee = new Coffee();

            Console.WriteLine(" Приготовление чая:");
            tea.PrepareRecipe();
            Console.WriteLine();

            Console.WriteLine(" Приготовление кофе:");
            coffee.PrepareRecipe();

            Console.WriteLine("\n--------------------------------------\n");

            
            Console.WriteLine("🔹 ПАТТЕРН 'Посредник' — чат участников:\n");

            ChatMediator chat = new ChatMediator();
            User user1 = new User(chat, "Каролина");
            User user2 = new User(chat, "Боб");
            User user3 = new User(chat, "Чарли");

            chat.RegisterColleague(user1);
            chat.RegisterColleague(user2);
            chat.RegisterColleague(user3);

            Console.WriteLine();
            user1.Send("Привет всем!");
            user2.Send("Привет, Каролина!");
            user3.Send("Всем привет!");

            Console.WriteLine("\n=== Конец демонстрации ===");
        }
    }
}

