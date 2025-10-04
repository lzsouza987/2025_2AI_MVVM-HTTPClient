using Aula_MVVM_HTTPClient.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Aula_MVVM_HTTPClient.ViewModels
{
    public partial class PostViewModel : ObservableObject
    {
        //ctor + TAB
        public PostViewModel()
        {
            client = new HttpClient();
            _posts = new ObservableCollection<Post>();
            _serializerOptions = 
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        HttpClient client;
        JsonSerializerOptions _serializerOptions;
        string baseUrl = "https://jsonplaceholder.typicode.com/";
        
        [ObservableProperty]
        public int _UserId;

        [ObservableProperty]
        public int _Id;

        [ObservableProperty]
        public string _Title = string.Empty;

        [ObservableProperty]
        public string _Body = string.Empty;

        [ObservableProperty]
        public ObservableCollection<Post> _posts;

        
    }
}
