using BusinessLayer;
using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using EntityLayer.Singletons;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PresentationLayerWPF.MainFormContent
{
    /// <summary>
    /// Interaction logic for UserControlFood.xaml
    /// </summary>
    public partial class UserControlFood : UserControl
    {
        private readonly FoodService foodService = new FoodService();
        private readonly UserFavoritesService userFavoritesService1 = new UserFavoritesService();
        private List<FoodModel> originalFoods;

        public class FoodModel : INotifyPropertyChanged
        {
            private bool? _isVerified;

            public bool? IsVerified
            {
                get { return _isVerified; }
                set
                {
                    if (_isVerified != value)
                    {
                        _isVerified = value;
                        OnPropertyChanged(nameof(IsVerified));
                    }
                }
            }

            public int id { get; set; }
            public string name { get; set; }
            public bool isLiquid { get; set; }
            public string description { get; set; }

            public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public UserControlFood()
        {
            InitializeComponent();
            if (LoggedUserSingleton.Instance.User.isAdmin)
            {
                btnVerification.Visibility = Visibility.Visible;
                btnDelete.Visibility = Visibility.Visible;
            }
            if (UserFavoritesExist())
            {
                btnFavorites.IsEnabled = true;
            }

            originalFoods = foodService.GetAll().Select(food => new FoodModel
            {
                IsVerified = food.isverified,
                id = food.id,
                name = food.name,
                isLiquid = food.isLiquid,
                description = food.description
            }).ToList();

            if (LoggedUserSingleton.Instance.User.isAdmin)
            {
                btnVerification.Visibility = Visibility.Visible;
                btnDelete.Visibility = Visibility.Visible;
            }
            if (UserFavoritesExist())
            {
                btnFavorites.IsEnabled = true;
            }

            LoadData();
            Loaded += UserControlFood_Loaded;
        }

        private void UserControlFood_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
        }

        private void LoadData()
        {
            List<FoodModel> foods = new List<FoodModel>();
            //foods = foodService.GetAllFoods();
            //TODO napravi da dgFood sakriva IntakeLogs i NutrientFoodAssociations
            foods = foodService.GetAll().Select(food => new FoodModel
            {
                IsVerified = food.isverified,
                id = food.id,
                name = food.name,
                isLiquid = food.isLiquid,
                description = food.description
            }).ToList();

            dgFood.ItemsSource = foods;
        }

        private void dgFood_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "IntakeLogs" || e.PropertyName == "NutrientFoodAssociations" || e.PropertyName == "id")
            {
                e.Cancel = true;
                DataGridTextColumn column = new DataGridTextColumn
                {
                    Header = e.Column.Header,
                    Binding = new Binding(e.PropertyName),
                    Visibility = Visibility.Collapsed
                };
                dgFood.Columns.Add(column);
            }
        }

        private void UserControlFood_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            //TODO
        }

        private void btnAddNewFood_Click(object sender, RoutedEventArgs e)
        {
            MainFormGuiManager.SetMainFormContent(new UserControlAddFood());
        }

        private void btnAddToIntakeLog_Click(object sender, RoutedEventArgs e)
        {
            bool success = true;
            try
            {
                if (dgFood.SelectedItem is FoodModel selectedFood)
                {
                    if (double.TryParse(txtAmount.Text, out double amount) && amount > 0)
                    {
                        IntakeLogService intakeLogService = new IntakeLogService();
                        var idUser = LoggedUserSingleton.Instance.User.id;
                        IntakeLog intakeLogEntry = new IntakeLog
                        {
                            idFood = selectedFood.id,
                            amount = (decimal)amount,
                            idIntakeType = 1,
                            idUser = idUser,
                            intakeTime = DateTime.Now
                        };

                        intakeLogService.Add(intakeLogEntry);

                        txtAmount.Text = string.Empty;
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid positive number for the amount.", "Invalid Amount", MessageBoxButton.OK, MessageBoxImage.Warning);
                        success = false;
                    }
                }
                else
                {
                    MessageBox.Show("Please select a food item from the list.", "No Food Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                    success = false;
                }
                if (success)
                    MessageBox.Show("Successfully added food to intake log.", "Food added to intake log", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (IntakeLogServiceException mess)
            {
                MessageBox.Show(mess.Message);
            }
            catch (Exception mess)
            {
                MessageBox.Show(mess.Message);
            }
            if (success)
            {
                LoadData();
            }
        }

        private void btnVerification_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgFood.SelectedItem is FoodModel selectedFood)
                {
                    var food = foodService.Get(selectedFood.id);
                    if (food != null)
                    {
                        if (selectedFood.IsVerified == null || selectedFood.IsVerified == false)
                        {
                            selectedFood.IsVerified = true;
                        }
                        else
                        {
                            selectedFood.IsVerified = false;
                        }

                        food.isverified = selectedFood.IsVerified;
                        foodService.Update(food);
                        LoadData();
                    }
                }
                else
                {
                    MessageBox.Show("Please select a food item from the list.", "No Food Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                MessageBox.Show("Successfully changed verification status.", "Verification status changed", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (FoodServiceException mess)
            {
                MessageBox.Show(mess.Message);
            }
            catch (Exception mess)
            {
                MessageBox.Show(mess.Message);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgFood.SelectedItem is FoodModel selectedFood)
                {
                    var food = foodService.Get(selectedFood.id);
                    if (food != null)
                    {
                        foodService.Delete(food.id);
                        LoadData();
                    }
                }
                else
                {
                    MessageBox.Show("Please select a food item from the list.", "No Food Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                MessageBox.Show("Successfully deleted selected food.", "Verification status changed", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (FoodServiceException mess)
            {
                MessageBox.Show(mess.Message);
            }
            catch (Exception mess)
            {
                MessageBox.Show(mess.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            List<FoodModel> foods;

            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                foods = foodService.GetAll().Select(food => new FoodModel
                {
                    IsVerified = food.isverified,
                    id = food.id,
                    name = food.name,
                    isLiquid = food.isLiquid,
                    description = food.description
                }).ToList();
            }
            else
            {
                string searchText = txtSearch.Text.ToLower();
                foods = foodService.GetAll().Where(food => food.name.ToLower().Contains(searchText)).Select(food => new FoodModel
                {
                    IsVerified = food.isverified,
                    id = food.id,
                    name = food.name,
                    isLiquid = food.isLiquid,
                    description = food.description
                }).ToList();
            }

            LoadSearchedData(foods);
        }

        private void LoadSearchedData(List<FoodModel> foods)
        {
            dgFood.ItemsSource = foods;
        }

        private void btnAddFavorite_Click(object sender, RoutedEventArgs e)
        {
            UserFavoritesService userFavoritesService = new UserFavoritesService();
            if (dgFood.SelectedItem != null)
            {
                if (dgFood.SelectedItem is FoodModel selectedFood)
                {
                    var idFood = selectedFood.id;

                    bool isFoodInFavorites = userFavoritesService.GetUserFavorites(LoggedUserSingleton.Instance.User.id)
                        .Any(favorite => favorite.idFood == idFood);

                    HandleFavorites(userFavoritesService, userFavoritesService.GetUserFavorites(LoggedUserSingleton.Instance.User.id), idFood);

                    ToggleAddFavoriteButtonText();
                }
            }
            if (UserFavoritesExist())
            {
                btnFavorites.IsEnabled = true;
            }
        }

        private void UpdateAddFavoriteButtonContent(int idFood)
        {
            UserFavoritesService userFavoritesService = new UserFavoritesService();
            var userFavorites = userFavoritesService.GetUserFavorites(LoggedUserSingleton.Instance.User.id);

            if (userFavorites.Any(favorite => favorite.idFood == idFood))
            {
                btnAddFavorite.Content = "Remove selected from Favorites";
            }
            else
            {
                btnAddFavorite.Content = "Add selected to Favorites";
            }
        }

        private void HandleFavorites(UserFavoritesService userFavoritesService, List<UserFavorite> userFavorites, int idFood)
        {
            if (userFavorites.Any(favorite => favorite.idFood == idFood))
            {
                var userFavoriteToRemove = userFavorites.FirstOrDefault(favorite => favorite.idFood == idFood);
                userFavoritesService.RemoveUserFavorite(userFavoriteToRemove);
                MessageBox.Show("Food removed from the favorites.", "Favorite Removed", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                UserFavorite userFavorite = new UserFavorite()
                {
                    idUser = LoggedUserSingleton.Instance.User.id,
                    idFood = idFood,
                    dateAdded = DateTime.Now,
                };

                userFavoritesService.AddUserFavorite(userFavorite);
                MessageBox.Show("Food added to the favorites.", "Favorite Added", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void dgFood_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgFood.SelectedItem != null)
            {
                btnAddFavorite.IsEnabled = true;
                if (dgFood.SelectedItem is FoodModel selectedFood)
                {
                    var idFood = selectedFood.id;
                    UpdateAddFavoriteButtonContent(idFood);
                }
            }
        }

        private void ToggleAddFavoriteButtonText()
        {
            if (btnAddFavorite.Content.ToString() == "Add selected to Favorites")
            {
                btnAddFavorite.Content = "Remove selected from Favorites";
            }
            else
            {
                btnAddFavorite.Content = "Add selected to Favorites";
            }
        }

        private void btnFavorites_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (UserFavoritesExist())
                {
                    UserFavoritesService userFavoritesService = new UserFavoritesService();
                    var userFavorites = userFavoritesService.GetUserFavorites(LoggedUserSingleton.Instance.User.id);

                    if (userFavorites != null && userFavorites.Any())
                    {
                        var favoriteFoods = originalFoods.Where(food => userFavorites.Any(favorite => favorite.idFood == food.id)).ToList();
                        LoadSearchedData(favoriteFoods);
                    }
                    else
                    {
                        MessageBox.Show("You have no favorite foods.", "No Favorites", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show("You have no favorite foods.", "No Favorites", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool UserFavoritesExist()
        {
            UserFavoritesService userFavoritesService = new UserFavoritesService();

            var userFavorites = userFavoritesService.GetUserFavorites(LoggedUserSingleton.Instance.User.id);
            return userFavorites != null && userFavorites.Any();
        }

        private void btnClearFilter_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            txtSearch.Text = string.Empty;
        }
    }
}