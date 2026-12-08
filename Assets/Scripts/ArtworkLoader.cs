using UnityEngine;

public class ArtworkLoader : MonoBehaviour
{
    struct Data
    {
        public string title, artist, description;
        public Data(string t, string a, string d) { title = t; artist = a; description = d; }
    }

    static readonly Data[] items =
    {
        new Data("Mona Lisa", "Leonardo da Vinci, c. 1503-1519", "A portrait of Lisa Gherardini, famous for its soft shading and mysterious smile. It hangs in the Louvre in Paris."),
        new Data("The Last Supper", "Leonardo da Vinci, c. 1495-1498", "A huge wall painting in Milan showing the moment Jesus tells his apostles that one of them will betray him."),
        new Data("Vitruvian Man", "Leonardo da Vinci, c. 1490", "A pen-and-ink drawing of a man inside a circle and a square, studying the ideal proportions of the human body."),
        new Data("Lady with an Ermine", "Leonardo da Vinci, c. 1489-1491", "A portrait of Cecilia Gallerani holding an ermine, painted at the court of Milan and kept in Krakow."),
        new Data("Virgin of the Rocks", "Leonardo da Vinci, c. 1483-1486", "Mary, the infant Jesus, the young John the Baptist and an angel sit in a rocky cave, painted with deep shadows."),
        new Data("Ginevra de' Benci", "Leonardo da Vinci, c. 1474-1478", "An early portrait of a young Florentine woman, and the only painting by Leonardo in the Americas."),
        new Data("Saint John the Baptist", "Leonardo da Vinci, c. 1513-1516", "One of Leonardo's last paintings, showing Saint John pointing upward with a gentle smile."),
        new Data("The Starry Night", "Vincent van Gogh, 1889", "A swirling night sky over a quiet village, painted from the window of the asylum where Van Gogh was staying in Saint-Remy."),
        new Data("Sunflowers", "Vincent van Gogh, 1888", "A vase of sunflowers painted in bright yellows to decorate the room of his friend Paul Gauguin in Arles."),
        new Data("Cafe Terrace at Night", "Vincent van Gogh, 1888", "A lively cafe terrace in Arles lit by gas lamps under a starry blue sky, painted without using black."),
        new Data("The Bedroom", "Vincent van Gogh, 1888", "Van Gogh's own bedroom in Arles, painted in flat, bold colors to express rest and peace."),
        new Data("Wheatfield with Crows", "Vincent van Gogh, 1890", "A stormy sky above a wheat field, painted in Auvers-sur-Oise in the last weeks of his life."),
        new Data("Irises", "Vincent van Gogh, 1889", "A close-up of blue irises painted in the garden of the asylum at Saint-Remy, influenced by Japanese prints."),
        new Data("The Potato Eaters", "Vincent van Gogh, 1885", "A dark, early painting of a peasant family sharing a meal, meant to show the honest life of working people."),
        new Data("Guernica", "Pablo Picasso, 1937", "A large black-and-white painting about the bombing of the Basque town of Guernica during the Spanish Civil War."),
        new Data("Les Demoiselles d'Avignon", "Pablo Picasso, 1907", "Five figures painted with sharp, angular shapes, often seen as the beginning of Cubism."),
        new Data("The Old Guitarist", "Pablo Picasso, 1903-1904", "A thin blind musician bent over his guitar, painted in cold blues during Picasso's Blue Period."),
        new Data("Weeping Woman", "Pablo Picasso, 1937", "A cubist portrait of a woman in tears, painted with sharp colors and linked to the suffering of war."),
        new Data("Girl before a Mirror", "Pablo Picasso, 1932", "A woman looks at her reflection, painted with bright colors and curved shapes that show two sides of the same person."),
        new Data("Three Musicians", "Pablo Picasso, 1921", "Three masked musicians made of flat, colorful shapes, a famous example of Synthetic Cubism.")
    };

    public float maxWidth = 2f;
    public float maxHeight = 1.5f;

    void Start()
    {
        for (int i = 0; i < items.Length; i++)
        {
            Transform frame = transform.Find("Artwork_" + (i + 1));
            if (frame == null) continue;

            var info = frame.GetComponent<ArtworkInfo>();
            if (info != null)
            {
                info.title = items[i].title;
                info.artist = items[i].artist;
                info.description = items[i].description;
            }

            Texture2D tex = Resources.Load<Texture2D>("Artworks/" + (i + 1).ToString("00"));
            Transform picture = frame.Find("Picture");
            if (tex == null || picture == null) continue;

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit == null) unlit = Shader.Find("Unlit/Texture");
            var mat = new Material(unlit);
            mat.mainTexture = tex;
            mat.color = new Color(0.96f, 0.96f, 0.96f);
            picture.GetComponent<Renderer>().material = mat;

            // keep the painting's real proportions
            float aspect = (float)tex.width / tex.height;
            float w = maxWidth, h = maxWidth / aspect;
            if (h > maxHeight) { h = maxHeight; w = maxHeight * aspect; }
            picture.localScale = new Vector3(w, h, 1f);

            Transform border = frame.Find("Border");
            if (border != null) border.localScale = new Vector3(w + 0.2f, h + 0.2f, 0.1f);
        }
    }
}