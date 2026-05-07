using System.Diagnostics.Metrics;

namespace backend_lab18.Metrics
{
    public class AppMetrics
    {
        public const string MeterName = "backend_lab18";

        private readonly Meter _meter;

        // счетчик запросов
        private readonly Counter<long> _requestCounter;

        private int _productCount;
        private readonly ObservableGauge<int> _productCountGauge;

        private readonly Histogram<double> _requestDurationHistogram;  // для обработки запроса в мс

        public AppMetrics()
        {
            _meter = new Meter(MeterName, "1.0.0");

            _requestCounter =_meter.CreateCounter<long>(
                name: "products_requests_total",
                unit: "{requests}",
                description: "общее количество запросов к апи продуктов"
                );

            _productCountGauge = _meter.CreateObservableGauge<int>(
                name: "products_count_current",
                observeValue: () => _productCount,
                unit: "{products}",
                description: "текущее количество продуктов");

            _requestDurationHistogram = _meter.CreateHistogram<double>(
                name: "request_duration_ms",
                unit: "ms",
                description: "время обработки мс");
        }

        public void IncrementRequestCount() => _requestCounter.Add(1);

        public void SetProductCount(int count) => _productCount = count;

        public void RecordDuration(double ms) => _requestDurationHistogram.Record(ms);
    }
}
