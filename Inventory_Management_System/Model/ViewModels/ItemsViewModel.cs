using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory_Management_System.Model.ViewModels
{
    public class ItemsViewModel: BaseViewModel
    {
        public string _name;
        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));

            }
        }

        public string _details;
        public string Details
        {
            get { return _details; }
            set
            {
                _details = value;
                OnPropertyChanged(nameof(Details));

            }
        }

        public string _price;
        public string Price
        {
            get { return _price; }
            set
            {
                _price = value;
                OnPropertyChanged(nameof(Price));
            }
        }

        public string _measuringUnit;
        public string MeasureUnit
        {
            get { return _measuringUnit; }
            set
            {
                _measuringUnit = value;
                OnPropertyChanged(nameof(MeasureUnit));
            }
        }

        public double _reOrderLeverl;
        public double ReOrderLeverl
        {
            get { return (double)_reOrderLeverl; }
            set
            {
                _reOrderLeverl = value;
            }
        }

        public ItemsViewModel()
        {

        }
    }
}
