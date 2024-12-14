using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.General
{
    public class TabSetting
    {
        public string SecretKey { get; set; } = "sk_test_XKokBfNWv6FIYuTMg5sLPjhJ";
        public string PublishableKey { get; set; } = "pk_test_EtHFV4BuPQokJT6jiROls87Y";
        public string ChargeLink { get; set; } = "https://api.tap.company/v2/charges";
    }
}
