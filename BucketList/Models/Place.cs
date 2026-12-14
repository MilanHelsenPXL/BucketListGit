using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BucketList.Models
{
    class Place
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Description { get; set; }
        public bool IsVisited { get; set; }
        public string ImageSource { get; set; } //of BitMapImage?

        public override string ToString()
        {
            return Name;
        }
    }
}
