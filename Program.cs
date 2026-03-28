using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configura o Banco de Dados (SQLite)
builder.Services.AddDbContext<LojaContext>(opt => opt.UseSqlite("Data Source=loja.db"));

var app = builder.Build();

// 2. Rota para Listar do Banco
app.MapGet("/api/produtos", async (LojaContext db) => 
    await db.Produtos.ToListAsync());

// 3. Rota para Adicionar Novo Produto (O "POST" do Express)
app.MapPost("/api/produtos", async (LojaContext db, Produto novo) => {
    db.Produtos.Add(novo);
    await db.SaveChangesAsync();
    return Results.Created($"/api/produtos/{novo.Id}", novo);
});

app.Run();

// Estrutura da Tabela
public class Produto {
    public int Id { get; set; } // O EF Core entende que o 'Id' é a Chave Primária automática
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
}

// O Contexto do Banco (A ponte entre o C# e o SQL)
class LojaContext : DbContext {
    public LojaContext(DbContextOptions<LojaContext> options) : base(options) { }
    public DbSet<Produto> Produtos => Set<Produto>();
}