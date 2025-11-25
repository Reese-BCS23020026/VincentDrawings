using Microsoft.Maui;
using System.Collections.Generic; // Needed for List

namespace VincentDrawings;

// 1. Define a simple class to hold data
public class Artwork
{
    public string Title { get; set; }
    public string Price { get; set; }
    public string ImageName { get; set; }
}

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        LoadData();
    }

    // 2. Create the data list and assign it to the CollectionView
    private void LoadData()
    {
        var drawings = new List<Artwork>
        {
            new Artwork { Title = "Peach Tree in Blossom", Price = "$950,000", ImageName = "drawone.jpeg" },
            new Artwork { Title = "Cafe Terrace at Night", Price = "$1,920,000", ImageName = "drawtwo.jpeg" },
            new Artwork { Title = "Starry Night", Price = "$2,500,000", ImageName = "drawthree.jpeg" },
            new Artwork { Title = "Sunflowers", Price = "$1,200,000", ImageName = "drawfour.jpeg" },
            new Artwork { Title = "The Bedroom", Price = "$850,000", ImageName = "drawfive.jpeg" },
            new Artwork { Title = "Portrait of Dr. Gachet", Price = "$3,100,000", ImageName = "drawsix.jpeg" },
            new Artwork { Title = "Irises", Price = "$1,100,000", ImageName = "drawseven.jpeg" }
        };

        // Set the source directly using the x:Name "ArtworksCollection"
        ArtworksCollection.ItemsSource = drawings;
    }

    // 3. Handle the "Read More" tap event manually
    private void OnReadMoreTapped(object sender, TappedEventArgs e)
    {
        if (BioLabel.MaxLines == 2)
        {
            // Expand
            BioLabel.MaxLines = 100;
            ReadMoreLabel.Text = "Read Less";
        }
        else
        {
            // Collapse
            BioLabel.MaxLines = 2;
            ReadMoreLabel.Text = "Read More";
        }
    }
}