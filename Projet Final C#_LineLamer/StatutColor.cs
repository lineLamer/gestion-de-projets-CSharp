using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using System.Reflection.Metadata;
using System.Windows.Controls;
using MaLibrairie;


namespace Projet_Final_CSharp_LineLamer
{

    public class StatutColor : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length != 2 || !(values[0] is DateTime) || !(values[1] is DateTime))
                return Brushes.Black;  

            DateTime dateDebut = (DateTime)values[0];
            DateTime dateFin = (DateTime)values[1];
            DateTime aujourdHui = DateTime.Now;
            DateTime debutMois = new DateTime(aujourdHui.Year, aujourdHui.Month, 1);
            DateTime finMois = debutMois.AddMonths(1).AddDays(-1);

            if (dateFin.Date == aujourdHui.Date)
            {
                return new SolidColorBrush(Color.FromRgb(255, 179, 179));
            }
            else if (dateDebut > aujourdHui)
            {
                return new SolidColorBrush(Color.FromRgb(173, 216, 230)); 
            }
            else if (debutMois <= dateFin && dateFin <= finMois)
            {
                return new SolidColorBrush(Color.FromRgb(255, 165, 0)); 
            }
            else if (dateFin < aujourdHui)
            {
                return Brushes.Red; 
            }

            return Brushes.Orange; 
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
