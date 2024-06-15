using BusinessLayer;
using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using EntityLayer.Singletons;
using PresentationLayerWPF.PDFHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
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
using static PresentationLayerWPF.MainFormContent.UserControlFood;

namespace PresentationLayerWPF.MainFormContent
{
    /// <summary>
    /// Interaction logic for UserControlFood.xaml
    /// </summary>
    public partial class UserControlFood : UserControl
    {
        private readonly FoodService foodService = new FoodService();
        private List<FoodModel> originalFoods = new List<FoodModel>();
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

        public UserControlFood() {
            InitializeComponent();
            SetAdminVisibility();
            SetFavoritesEnabled();
            LoadData();
            Loaded += UserControlFood_Loaded;
        }

        private void SetAdminVisibility() {
            if (LoggedUserSingleton.Instance.User.isAdmin) {
                btnVerification.Visibility = Visibility.Visible;
                btnDelete.Visibility = Visibility.Visible;
            }
        }

        private void SetFavoritesEnabled() {
            if (UserFavoritesExist()) {
                btnFavorites.IsEnabled = true;
            }
        }

        private void UserControlFood_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
        }

        private void LoadData()
        {
            dgFood.ItemsSource = GetFoodModels();
            LoadFirstVerifiedFood();
        }

        private List<FoodModel> GetFoodModels() {
            List<FoodModel> foodModels = new List<FoodModel>();
            try {
                foodModels = ConvertToFoodModels(foodService.GetAll());
            } catch (FoodServiceException ex) {
                MessageBox.Show($"An error occurred while retrieving food models. {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return foodModels;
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
            if (e.Key == Key.F1)
            {
                PdfFileManager.OpenPdf("MacrosManagerFood.pdf");
            }
        }

        private void btnAddNewFood_Click(object sender, RoutedEventArgs e)
        {
            MainFormGuiManager.SetMainFormContent(new UserControlAddFood());
        }

        private void btnAddToIntakeLog_Click(object sender, RoutedEventArgs e) {
            try {
                if (dgFood.SelectedItem is FoodModel selectedFood) {
                    if (double.TryParse(txtAmount.Text, out double amount) && amount > 0) {
                        AddFoodToIntakeLog(selectedFood, amount);
                        MessageBox.Show("Successfully added food to intake log.", "Food added to intake log", MessageBoxButton.OK, MessageBoxImage.Information);
                        txtAmount.Text = string.Empty;
                        LoadData();
                    } else {
                        MessageBox.Show("Please enter a valid positive number for the amount.", "Invalid Amount", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                } else {
                    MessageBox.Show("Please select a food item from the list.", "No Food Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            } catch (IntakeLogServiceException ex) {
                MessageBox.Show(ex.Message);
            }
        }

        private void AddFoodToIntakeLog(FoodModel selectedFood, double amount) {
            IntakeLogService intakeLogService = new IntakeLogService();
            var idUser = LoggedUserSingleton.Instance.User.id;
            IntakeLog intakeLogEntry = new IntakeLog {
                idFood = selectedFood.id,
                amount = (decimal)amount,
                idIntakeType = 1,
                idUser = idUser,
                intakeTime = DateTime.Now
            };

            intakeLogService.Add(intakeLogEntry);
        }

        private void btnVerification_Click(object sender, RoutedEventArgs e) {
            try {
                if (!(dgFood.SelectedItem is FoodModel selectedFood)) {
                    MessageBox.Show("Please select a food item from the list.", "No Food Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                UpdateVerificationStatus(selectedFood);

                MessageBox.Show("Successfully changed verification status.", "Verification status changed", MessageBoxButton.OK, MessageBoxImage.Information);
            } catch (FoodServiceException mess) {
                MessageBox.Show(mess.Message);
            } catch (Exception mess) {
                MessageBox.Show(mess.Message);
            }
        }

        private void UpdateVerificationStatus(FoodModel selectedFood)
        {
            var food = foodService.Get(selectedFood.id);
            if (food != null)
            {
                selectedFood.IsVerified = selectedFood.IsVerified == null || selectedFood.IsVerified == false;
                food.isverified = selectedFood.IsVerified;
                foodService.Update(food);
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e) {
            try {
                if (dgFood.SelectedItem is FoodModel selectedFood) {
                    DeleteFood(selectedFood);
                    LoadData();
                    MessageBox.Show("Successfully deleted selected food.", "Verification status changed", MessageBoxButton.OK, MessageBoxImage.Information);
                } else {
                    MessageBox.Show("Please select a food item from the list.", "No Food Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            } catch (FoodServiceException ex) {
                MessageBox.Show(ex.Message);
            } catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteFood(FoodModel selectedFood) {
            var food = foodService.Get(selectedFood.id);
            if (food != null) {
                foodService.Delete(food.id);
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            List<FoodModel> foods;

            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                foods = GetFoodModels();
            }
            else
            {
                string searchText = txtSearch.Text.ToLower();
                List<Food> filteredFoods = foodService.GetAllFoodsByFilter(searchText);
                foods = ConvertToFoodModels(filteredFoods);
            }
            LoadSearchedData(foods);
        }

        private void LoadSearchedData(List<FoodModel> foods)
        {
            dgFood.ItemsSource = foods;
        }

        private void btnAddFavorite_Click(object sender, RoutedEventArgs e)
        {
            FoodModel selectedFood = dgFood.SelectedItem as FoodModel ?? dgFoodRecommended.SelectedItem as FoodModel;
            if (selectedFood == null)
            {
                MessageBox.Show("Please select a food item from the list.", "No Food Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            UserFavoritesService userFavoritesService = new UserFavoritesService();
            var userFavorites = userFavoritesService.GetUserFavorites(LoggedUserSingleton.Instance.User.id);
            HandleFavorites(userFavoritesService, userFavorites, selectedFood.id);

            ToggleAddFavoriteButtonText();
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
            var isFoodInfavorites = userFavorites.Any(favorite => favorite.idFood == idFood);
            var message = isFoodInfavorites ? "Favorite Removed" : "Favorite Added";

            if (isFoodInfavorites)
            {
                var userFavoriteToRemove = userFavorites.FirstOrDefault(favorite => favorite.idFood == idFood);
                userFavoritesService.RemoveUserFavorite(userFavoriteToRemove);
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
            }
            MessageBox.Show($"Food {(isFoodInfavorites ? "removed from" : "added to")} the favorites", message, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SelectionChangedCommonLogic(object selectedItem)
        {
            if (selectedItem != null)
            {
                btnAddFavorite.IsEnabled = true;
                if (selectedItem is FoodModel selectedFood)
                {
                    var idFood = selectedFood.id;
                    UpdateAddFavoriteButtonContent(idFood);
                }
            }
        }
        private void CommonSelectionChangedLogic(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid != null && dataGrid.SelectedItem is FoodModel selectedFood)
            {
                UpdateAddFavoriteButtonContent(selectedFood.id);
            }
        }


        private void dgFoodRecommended_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SelectionChangedCommonLogic(dgFoodRecommended.SelectedItem);
            CommonSelectionChangedLogic(sender, e);
        }

        private void dgFood_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SelectionChangedCommonLogic(dgFood.SelectedItem);
            CommonSelectionChangedLogic(sender, e);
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
        private List<FoodModel> ConvertToFoodModels(List<Food> foods) {
            List<FoodModel> foodModels = new List<FoodModel>();
            foreach (var food in foods) {
                FoodModel foodModel = new FoodModel {
                    IsVerified = food.isverified,
                    id = food.id,
                    name = food.name,
                    isLiquid = food.isLiquid,
                    description = food.description
                };
                foodModels.Add(foodModel);
            }
            return foodModels;
        }
        private void LoadFirstVerifiedFood()
        {
            var firstVerifiedFood = GetFirstVerifiedFood();
            if (firstVerifiedFood != null)
            {
                dgFoodRecommended.ItemsSource = new List<FoodModel> { firstVerifiedFood };
            }
            else
            {
                dgFoodRecommended.ItemsSource = null;
            }
        }

        private FoodModel GetFirstVerifiedFood()
        {
            var food = GetFoodModels();
            return food.FirstOrDefault(f => f.IsVerified == true);
        }
    }
}