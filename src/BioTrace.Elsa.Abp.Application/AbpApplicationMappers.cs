using BioTrace.Elsa.Abp.Books;
using BioTrace.Elsa.Abp.Readers;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace BioTrace.Elsa.Abp;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class AbpApplicationMappers : MapperBase<Author, AuthorDto>
{
    public override partial AuthorDto Map(Author source);

    public override partial void Map(Author source, AuthorDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class CategoryMappers : MapperBase<Category, CategoryDto>
{
    public override partial CategoryDto Map(Category source);

    public override partial void Map(Category source, CategoryDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class BookMappers : MapperBase<Book, BookDto>
{
    public override partial BookDto Map(Book source);

    public override partial void Map(Book source, BookDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class ReaderMappers : MapperBase<Reader, ReaderDto>
{
    public override partial ReaderDto Map(Reader source);

    public override partial void Map(Reader source, ReaderDto destination);
}
