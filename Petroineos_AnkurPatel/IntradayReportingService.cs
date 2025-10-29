using System.ServiceProcess;
using System.Configuration;

namespace Petroineos_AnkurPatel
{
    public partial class IntradayReportingService : ServiceBase
    {
        private readonly IntradayReportingServiceHelper _helper;
        public IntradayReportingService(IntradayReportingServiceHelper helper)
        {
            InitializeComponent();
            _helper = helper;
        }

        protected override void OnStart(string[] args)
        {
            _helper.Start(args);
        }

        protected override void OnStop()
        {
            _helper.Dispose();
        }
    }
}
