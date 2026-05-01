using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace Lab08.Models
{
    // Абстрактний базовий клас замовлення
    public abstract class Order
    {
        public string OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItem> Items { get; set; }

        protected Order()
        {
            OrderId = Guid.NewGuid().ToString().Substring(0, 8);
            OrderDate = DateTime.Now;
            Items = new List<OrderItem>();
        }

        public abstract void CalculateTotal();
        public abstract string GetOrderType();
        public abstract string GetCalculationDetails();
    }

    public class StandardOrder : Order
    {
        public override void CalculateTotal()
        {
            TotalAmount = Items.Sum(item => item.Price * item.Quantity);
        }

        public override string GetOrderType() => "Стандартне";
        public override string GetCalculationDetails() => "Без націнок та знижок";
    }

    public class ExpressOrder : Order
    {
        private const decimal EXPRESS_FEE = 50.0m;

        public override void CalculateTotal()
        {
            decimal itemsTotal = Items.Sum(item => item.Price * item.Quantity);
            TotalAmount = itemsTotal + EXPRESS_FEE;
        }

        public override string GetOrderType() => "Експрес";
        public override string GetCalculationDetails() => $"+{EXPRESS_FEE} грн за терміновість";
    }

    public class WholesaleOrder : Order
    {
        private const decimal DISCOUNT_THRESHOLD = 1000m;
        private const decimal DISCOUNT_RATE = 0.10m;

        public override void CalculateTotal()
        {
            decimal itemsTotal = Items.Sum(item => item.Price * item.Quantity);

            // Знижка при сумі понад 1000 грн
            if (itemsTotal >= DISCOUNT_THRESHOLD)
                TotalAmount = itemsTotal * (1 - DISCOUNT_RATE);
            else
                TotalAmount = itemsTotal;
        }

        public override string GetOrderType() => "Оптове";
        public override string GetCalculationDetails() =>
            $"Знижка {DISCOUNT_RATE:P0} при сумі від {DISCOUNT_THRESHOLD} грн";
    }

    public class GiftOrder : Order
    {
        private const decimal GIFT_WRAP_RATE = 0.15m;

        public override void CalculateTotal()
        {
            decimal itemsTotal = Items.Sum(item => item.Price * item.Quantity);
            TotalAmount = itemsTotal * (1 + GIFT_WRAP_RATE);
        }

        public override string GetOrderType() => "Подарункове";
        public override string GetCalculationDetails() =>
            $"+{GIFT_WRAP_RATE:P0} за подарункове упакування";
    }
}
