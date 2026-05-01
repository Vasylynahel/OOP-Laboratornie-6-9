using System;
using Lab08.Models;

namespace Lab08.Factory
{
    // Фабрика замовлень (Factory Method)
    public class OrderFactory
    {
        public enum OrderType
        {
            Standard,
            Express,
            Wholesale,
            Gift
        }

        public Order CreateOrder(OrderType type)
        {
            switch (type)
            {
                case OrderType.Standard:
                    return new StandardOrder();
                case OrderType.Express:
                    return new ExpressOrder();
                case OrderType.Wholesale:
                    return new WholesaleOrder();
                case OrderType.Gift:
                    return new GiftOrder();
                default:
                    throw new ArgumentException($"Невідомий тип замовлення: {type}");
            }
        }

        public static string GetTypeDisplayName(OrderType type)
        {
            switch (type)
            {
                case OrderType.Standard: return "Стандартне";
                case OrderType.Express: return "Експрес (+50 грн)";
                case OrderType.Wholesale: return "Оптове (знижка 10% від 1000 грн)";
                case OrderType.Gift: return "Подарункове (+15% за упакування)";
                default: return type.ToString();
            }
        }
    }
}
