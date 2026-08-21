using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCasinoGame
{
    internal class Guy
    {
        public string Name;
        public int Cash;

        /// <summary>
        /// Виводить значення полів Name і Cash даного об'єкту Guy на консоль.
        /// </summary>
        public void WriteMyInfo()
        {
            Console.WriteLine(Name + " has " + Cash + " bucks.");
        }

        /// <summary>
        /// Видає частину моїх грошей, видаляючи їх з карману
        /// (або виводить на консоль повідомлення про те, що грошей недостатньо).
        /// </summary>
        /// <param name="amount">Сума, яку потрібно видати.</param>
        /// <returns>
        /// Сума грошей, взята з карману, або 0, якщо грошей недостатньо
        /// (або якщо сума недійсна).
        /// </returns>
        public int GiveCash(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine(Name + " says: " + amount + " isn't a valid amount");
                return 0;
            }
            if (amount > Cash)
            {
                Console.WriteLine(Name + " says: I don't have enough cash to give you " + amount);
                return 0;
            }
            Cash -= amount;
            return amount;
        }

        /// <summary>
        /// Отримує гроші, додаючи їх в мій карман
        /// (або виводить повідомлення на консоль, якщо сума недійсна).
        /// </summary>
        /// <param name="amount">Отримувана сума.</param>
        public void ReceiveCash(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine(Name + " says: " + amount + " isn't an amount I'll take");
            }
            else
            {
                Cash += amount;
            }
        }
    }
}
