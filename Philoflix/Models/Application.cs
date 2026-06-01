using LanguageExt.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Philoflix.Models
{
    public class Application
    {
        public int id { get; set; }
        public IList<Video> video_results { get; set; }

    }
}
