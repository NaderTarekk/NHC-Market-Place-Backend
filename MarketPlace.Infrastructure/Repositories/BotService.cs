using MarketPlace.Application.Interfaces;

namespace MarketPlace.Infrastructure.Repositories
{
    public class BotService : IBotService
    {
        private readonly Dictionary<string[], string> _faqResponses = new()
        {
            { new[] { "شحن", "توصيل", "delivery", "shipping" },
              "🚚 نوفر خدمة التوصيل لجميع المناطق. التوصيل داخل المدينة خلال 1-2 يوم، وخارجها 3-5 أيام." },

            { new[] { "ارجاع", "استرجاع", "return", "refund" },
              "↩️ يمكنك إرجاع المنتج خلال 14 يوم من الاستلام بشرط أن يكون بحالته الأصلية." },

            { new[] { "دفع", "payment", "pay", "فيزا", "visa", "مدى" },
              "💳 نقبل الدفع عند الاستلام، بطاقات فيزا/ماستركارد، ومدى." },

            { new[] { "طلب", "order", "حالة", "status", "تتبع", "track" },
              "📦 لمتابعة طلبك، اذهب إلى 'طلباتي' في حسابك أو تواصل مع الدعم الفني." },

            { new[] { "تواصل", "contact", "اتصال", "رقم", "phone" },
              "📞 يمكنك التواصل معنا عبر: واتساب: 05xxxxxxxx أو البريد: support@marketplace.com" },

            { new[] { "دوام", "ساعات", "hours", "مواعيد", "time" },
              "🕐 نعمل من الأحد إلى الخميس، من 9 صباحاً حتى 9 مساءً." },

            { new[] { "بائع", "تاجر", "vendor", "sell", "اسجل", "merchant" },
              "🏪 لتصبح بائعاً، اضغط على 'كن تاجراً' في الصفحة الرئيسية واملأ البيانات المطلوبة." },

            { new[] { "حساب", "account", "password", "كلمة مرور", "تسجيل" },
              "👤 لمشاكل الحساب، اضغط 'نسيت كلمة المرور' أو تواصل مع الدعم." },

            { new[] { "هلا", "مرحبا", "hi", "hello", "السلام", "اهلا" },
              "مرحباً بك! 👋 أنا المساعد الآلي. كيف يمكنني مساعدتك؟" }
        };

        public string GetBotResponse(string message)
        {
            var lowerMessage = message.ToLower().Trim();

            foreach (var faq in _faqResponses)
            {
                if (faq.Key.Any(keyword => lowerMessage.Contains(keyword)))
                {
                    return faq.Value;
                }
            }

            return "🤔 عذراً، لم أفهم سؤالك. يمكنك:\n" +
                   "• كتابة 'شحن' للسؤال عن التوصيل\n" +
                   "• كتابة 'ارجاع' للسؤال عن الاستبدال\n" +
                   "• كتابة 'دفع' لمعرفة طرق الدفع\n" +
                   "• أو اختيار 'تحدث مع موظف' للتحدث مع الدعم الفني.";
        }

        public List<BotFaqItem> GetFaqList()
        {
            return new List<BotFaqItem>
            {
                new("كيف أتتبع طلبي؟", "طلب"),
                new("ما هي طرق الدفع؟", "دفع"),
                new("ما هي سياسة الإرجاع؟", "ارجاع"),
                new("كم يستغرق التوصيل؟", "شحن"),
                new("كيف أصبح بائعاً؟", "بائع"),
                new("كيف أتواصل معكم؟", "تواصل")
            };
        }
    }

}
