using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp10.Models;

namespace WpfApp10
{
    public class BaseDbServices
    {

        private BaseDbServices()
        {
            context = new TreniaContext();
        }

        public static BaseDbServices instance;

        public static BaseDbServices Instance
        {
            get
            {
                if (instance == null)
                    instance = new BaseDbServices();
                return instance;
            }
        }

        public TreniaContext context;

        private TreniaContext Context => context;
    }
}
