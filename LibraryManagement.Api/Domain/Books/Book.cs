using Newtonsoft.Json;
using System.Collections.Generic;

namespace LibraryManagement.Api.Domain.Books
{
    public class Book : ValueObject
    {
        [JsonProperty] public string Title { get; }
        [JsonProperty] public string Author { get; }
        [JsonProperty] public string Isbn { get; }
        [JsonProperty] public string Category { get; }
        [JsonProperty] public bool IsAvailable { get; }
        [JsonProperty] public int PublicationYear { get; }
        [JsonProperty] public double FineAmount { get; }

        public Book(string title, string author, string isbn, string category, bool isAvailable, int publicationYear, double fineAmount)
        {
            Title = title;
            Author = author;
            Isbn = isbn;
            Category = category;
            IsAvailable = isAvailable;
            PublicationYear = publicationYear;
            FineAmount = fineAmount;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Title;
            yield return Author;
            yield return Isbn;
            yield return Category;
            yield return IsAvailable;
            yield return PublicationYear;
            yield return FineAmount;
        }
    }
}
