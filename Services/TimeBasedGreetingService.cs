using System;
using HomeWork6.Interfaces;

namespace HomeWork6.Services
{
    public class TimeBasedGreetingService : IGreetingService
    {
        public string GetGreeting()
        {
            var currentTime = DateTime.Now.TimeOfDay;

            if (currentTime >= TimeSpan.FromHours(6) && currentTime <= TimeSpan.FromHours(11).Add(TimeSpan.FromMinutes(59)))
            {
                return "Доброе утро!";
            }
            else if (currentTime >= TimeSpan.FromHours(12) && currentTime <= TimeSpan.FromHours(17).Add(TimeSpan.FromMinutes(59)))
            {
                return "Добрый день!";
            }
            else if (currentTime >= TimeSpan.FromHours(18) && currentTime <= TimeSpan.FromHours(23).Add(TimeSpan.FromMinutes(59)))
            {
                return "Добрый вечер!";
            }
            else
            {
                return "Доброй ночи!";
            }
        }
    }
}