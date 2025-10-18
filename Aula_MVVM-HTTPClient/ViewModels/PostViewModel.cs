using Aula_MVVM_HTTPClient.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;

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

        public ICommand GetPostsCommand => new Command(async () => await LoadPostsAsync());
        public ICommand SendPostCommand => new Command(async () => await SendPostAsync());

        private async Task SendPostAsync()
        {
            var url = $"{baseUrl}posts";

            try
            {
                Post postagem = new Post();
                postagem.UserId = _UserId;
                postagem.Title = _Title;
                postagem.Body = _Body;

                string jsonString = JsonSerializer.Serialize(postagem);
                HttpContent httpContent = new StringContent(jsonString);

                var response = await client.PostAsync(url, httpContent);

                if(response.StatusCode == System.Net.HttpStatusCode.Created)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    Post postEnviado = JsonSerializer.Deserialize<Post>(content, _serializerOptions);
                    Posts.Add(postEnviado);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);                
            }
        }

        private async Task LoadPostsAsync()
        {
            var url = $"{baseUrl}posts";
            //Concatenação --> https://jsonplaceholder.typicode.com/posts

            try
            {
                if (_Id != 0)
                    url = $"{url}/{_Id}";

                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();

                    if (_Id != 0)
                    {
                        Posts.Clear();
                        Post postFiltrado = JsonSerializer.Deserialize<Post>(content, _serializerOptions);
                        Posts.Add(postFiltrado);
                    }
                    else
                    {
                        Posts = JsonSerializer.Deserialize<ObservableCollection<Post>>(content, _serializerOptions);
                    }
                    
                    //OnPropertyChanged(nameof(Posts));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }


    }
}
