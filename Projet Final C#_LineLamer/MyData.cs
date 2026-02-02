using System;
using MaLibrairie;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Shapes;

namespace Projet_Final_CSharp_LineLamer
{
    public class MyData : INotifyPropertyChanged
    {
        private ObservableCollection<Membre> _listEmployee;
        private ObservableCollection<Tache> _listTache;
        private ObservableCollection<Projet> _listProjet;
      
        
        public ObservableCollection<Membre> ListEmployee
        {
            get { return _listEmployee; }
            set
            {
                if (_listEmployee != value)
                {
                    _listEmployee = value;
                    NotifyPropertyChanged();
                }
            }
        }
        
        public ObservableCollection<Tache> ListTache
        {
            get { return _listTache; }
            set
            {
                if (_listTache != value)
                {
                    _listTache = value;
                    NotifyPropertyChanged();
                }
            }
        }
        
        public ObservableCollection<Projet> ListProjet
        {
            get { return _listProjet; }
            set
            {
                if (_listProjet != value)
                {
                    _listProjet = value;
                    NotifyPropertyChanged();
                }
            }
        }

        
        private Tache _currentTache;
        public Tache CurrentTache
        {
            get { return this._currentTache; }
            set
            {
                if (_currentTache != value)
                {
                    _currentTache = value;
                    NotifyPropertyChanged();
                }
            }
        }
        private Membre _currentEmployee;
        public Membre CurrentEmployee
        {
            get { return _currentEmployee; }
            set
            {
                if (_currentEmployee != value)
                {
                    _currentEmployee = value;
                    NotifyPropertyChanged();
                }
            }
        }

        private Projet _currentProjet;
        public Projet CurrentProjet
        {
            get { return _currentProjet; }
            set
            {
                if (_currentProjet != value)
                {
                    _currentProjet = value;
                    NotifyPropertyChanged();
                }
            }
        }

        public MyData()
        {

            ListEmployee = new ObservableCollection<Membre>();              

            ListProjet = new ObservableCollection<Projet>();        
            
            ListTache = new ObservableCollection<Tache>();
            

        }


        #region INotifyPropertyChanged implementation

        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        #endregion
    }


   
}
