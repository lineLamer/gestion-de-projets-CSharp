using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MaLibrairie;
using Microsoft.Win32;
using System.IO;

namespace Projet_Final_CSharp_LineLamer
{
    /// <summary>
    /// Interaction logic for ListEmployee.xaml
    /// </summary>
    public partial class ListEmployee : Window
    {
        private int _idMembre { get; set; }
        private string _nomMembre { get; set; }
        private string _prenomMembre { get; set; }
        private string _fonctionMembre { get; set; }
        private MaLibrairie.Image _imageMembre { get; set; }


        public MyData Data { get; set; }

        public ListEmployee()
        {
            InitializeComponent();

            RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("SOFTWARE\\HEPL\\TestRegistry")!;

            if (registryKey2 != null)
            {
                this.Left = (int)registryKey2.GetValue("XPosition", 0);
                this.Top = (int)registryKey2.GetValue("YPosition", 0);
            }

            if (File.Exists("d:\\testjson.json"))
            {
                JsonSerializerOptions options = new()
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true
                };

                Data = JsonSerializer.Deserialize<MyData>(File.ReadAllText("d:\\testjson.json"), options)!;
            }
            else
            {
                Data = new MyData();
            }

            DataContext = Data;
        }


        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*";
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

            if (openFileDialog.ShowDialog() == true)
            {
                _imageMembre = new MaLibrairie.Image(openFileDialog.FileName);
            }
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton radioButton = sender as RadioButton;

            if (radioButton != null && radioButton.IsChecked == true)
            {

                if (radioButton == RadioButtonStakeholders)
                {
                    _fonctionMembre = "Stake holders";
                }
                else if (radioButton == RadioButtonProductOwner)
                {
                    _fonctionMembre = "Product Owner";
                }
                else if (radioButton == RadioButtonScrumMasterr)
                {
                    _fonctionMembre = "Scrum Masterr";
                }
                else if (radioButton == RadioButtonÉquipedeDéveloppement)
                {
                    _fonctionMembre = "Équipe de Développement";
                }
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _nomMembre = TextBoxNomMembre.Text.ToString();
            _prenomMembre = TextBoxPrenomMembre.Text.ToString();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {

            Membre newEmployee = new Membre
            {
                
                Nom = _nomMembre,
                Prenom = _prenomMembre,
                Role = _fonctionMembre,
                Photo = _imageMembre 
            };

            Data.ListEmployee.Add(newEmployee);


            _idMembre = 0;
            _nomMembre = string.Empty;
            _prenomMembre = string.Empty;
            _fonctionMembre = string.Empty;
            _imageMembre = null;

            MessageBox.Show("ajouté avec succes");
            TextBoxNomMembre.Text = "";
            TextBoxPrenomMembre.Text = "";
            RadioButtonStakeholders.IsChecked = false;
            RadioButtonScrumMasterr.IsChecked = false;
            RadioButtonProductOwner.IsChecked = false;
            RadioButtonÉquipedeDéveloppement.IsChecked = false;
           
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
         
            if (Data.CurrentEmployee != null)
            {
               
                Membre selectedEmployee = Data.CurrentEmployee;

                Data.ListEmployee.Remove(selectedEmployee);

                _idMembre = 0;
                _nomMembre = string.Empty;
                _prenomMembre = string.Empty;
                _fonctionMembre = string.Empty;
                _imageMembre = null;
            }
            else
                MessageBox.Show("veuillez selectionner une ligne");
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var result = MessageBox.Show("Voullez-vous sauvegarder les modification ?", "Sauvegarder ?", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.No)
            {
              ;

                RegistryKey registryKey1 = Registry.CurrentUser.CreateSubKey("SOFTWARE\\HEPL\\TestRegistry");

                if (registryKey1 != null)
                {
                    registryKey1.SetValue("XPosition", (int)this.Left);
                    registryKey1.SetValue("YPosition", (int)this.Top);
                }
            }
            else
            {
                RegistryKey registryKey1 = Registry.CurrentUser.CreateSubKey("SOFTWARE\\HEPL\\TestRegistry");

                if (registryKey1 != null)
                {
                    registryKey1.SetValue("XPosition", (int)this.Left);
                    registryKey1.SetValue("YPosition", (int)this.Top);
                    jSaveToJson();
                }
            }
        }

        private void jSaveToJson()
        {
            JsonSerializerOptions options = new()
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            };
            File.WriteAllText("d:\\testjson.json", JsonSerializer.Serialize(Data, options));
        }
        private bool EnsureDetailsDisplayed()
        {
            if (Data.CurrentEmployee != null)
            {
                idMembre.Text = Data.CurrentEmployee.IdMembre.ToString();
                TextBoxNomMembre.Text = Data.CurrentEmployee.Nom;
                TextBoxPrenomMembre.Text = Data.CurrentEmployee.Prenom;

                switch (Data.CurrentEmployee.Role)
                {
                    case "Stake holders":
                        RadioButtonStakeholders.IsChecked = true;
                        _fonctionMembre = "Stake holders";
                        break;
                    case "Product Owner":
                        RadioButtonProductOwner.IsChecked = true;
                        _fonctionMembre = "Product Owner";
                        break;
                    case "Scrum Masterr":
                        RadioButtonScrumMasterr.IsChecked = true;
                        _fonctionMembre = "Scrum Masterr";
                        break;
                    case "Équipe de Développement":
                        RadioButtonÉquipedeDéveloppement.IsChecked = true;
                        _fonctionMembre = "Équipe de Développement";
                        break;
                    default:
                        RadioButtonStakeholders.IsChecked = false;
                        RadioButtonProductOwner.IsChecked = false;
                        RadioButtonScrumMasterr.IsChecked = false;
                        RadioButtonÉquipedeDéveloppement.IsChecked = false;
                        break;
                }

                string img = null;
                img = Data.CurrentEmployee.Photo.ImagePath;
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(img, UriKind.RelativeOrAbsolute); 
                bitmap.EndInit();

                ImageAvatar.Source = bitmap;

                if (Data.CurrentEmployee.Photo == null)
                {
                    ImageAvatar.Source = null;
                }
                return true;

            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un employé pour afficher ses détails.");
                return false; 
            }
        }

        private void Button_Modifier(object sender, RoutedEventArgs e)
        {
            if (Data.CurrentEmployee != null)
            {
                
                    Data.CurrentEmployee.Nom = TextBoxNomMembre.Text;
                    Data.CurrentEmployee.Prenom = TextBoxPrenomMembre.Text;
                    Data.CurrentEmployee.Role = DetermineRole(); 
                    if (_imageMembre != null)
                    {
                        Data.CurrentEmployee.Photo.ImagePath = _imageMembre.ImagePath; 
                    }

                    MessageBox.Show("Modification effectuée avec succès !");
                
            }
            else
                MessageBox.Show("Veuillez d'abord afficher les détails de l'employé.");
            
        }
        private string DetermineRole()
        {
            if (RadioButtonStakeholders.IsChecked == true)
                return "Stake holders";
            if (RadioButtonProductOwner.IsChecked == true)
                return "Product Owner";
            if (RadioButtonScrumMasterr.IsChecked == true)
                return "Scrum Master";
            if (RadioButtonÉquipedeDéveloppement.IsChecked == true)
                return "Équipe de Développement";

            return ""; 
        }

        private void ButtonSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (Data.CurrentEmployee != null)
            {
                Data.ListEmployee.Remove(Data.CurrentEmployee);

                MessageBox.Show("la ligne a été supprimé avec succès");
            }
        }

        private void ButtonAfficher_Click(object sender, RoutedEventArgs e)
        {
            EnsureDetailsDisplayed();
        }
    }
}
