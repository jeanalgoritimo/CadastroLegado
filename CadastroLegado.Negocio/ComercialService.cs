using System; using System.Data; using System.Data.SqlClient; using System.Collections.Generic; using System.Globalization; using System.Net.Mail; using CadastroLegado.Dados;
namespace CadastroLegado.Negocio {
 public class ComercialService {
 private readonly ComercialRepository repo=new ComercialRepository();
 private static void Autorizar(string autor) { if(!new AutorizacaoService().EhAdministrador(autor)) throw new UnauthorizedAccessException(); }
 public DataTable Listar(string modulo,string filtro,int pagina,string autor) { Autorizar(autor); if(pagina<0 || pagina>1000000) throw new ArgumentException(); string sql; switch(modulo) {
case "Categorias": sql="SELECT t.* FROM dbo.Categorias t WHERE CHARINDEX(@f,t.Nome)>0 OR @f='' ORDER BY t.Id DESC OFFSET @o ROWS FETCH NEXT 21 ROWS ONLY"; break;
case "Clientes": sql="SELECT t.* FROM dbo.Clientes t WHERE CHARINDEX(@f,t.Nome)>0 OR @f='' ORDER BY t.Id DESC OFFSET @o ROWS FETCH NEXT 21 ROWS ONLY"; break;
case "Fornecedores": sql="SELECT t.* FROM dbo.Fornecedores t WHERE CHARINDEX(@f,t.RazaoSocial)>0 OR @f='' ORDER BY t.Id DESC OFFSET @o ROWS FETCH NEXT 21 ROWS ONLY"; break;
case "Modelos": sql="SELECT t.*, c.Nome AS Categoria FROM dbo.Modelos t JOIN dbo.Categorias c ON c.Id=t.CategoriaId WHERE CHARINDEX(@f,t.Nome)>0 OR @f='' ORDER BY t.Id DESC OFFSET @o ROWS FETCH NEXT 21 ROWS ONLY"; break;
case "Produtos": sql="SELECT t.*, m.Nome AS Modelo, f.RazaoSocial AS Fornecedor, c.Nome AS Categoria FROM dbo.Produtos t JOIN dbo.Modelos m ON m.Id=t.ModeloId JOIN dbo.Categorias c ON c.Id=m.CategoriaId JOIN dbo.Fornecedores f ON f.Id=t.FornecedorId WHERE CHARINDEX(@f,t.Nome)>0 OR @f='' ORDER BY t.Id DESC OFFSET @o ROWS FETCH NEXT 21 ROWS ONLY"; break;
default: throw new ArgumentException(); } return repo.Consultar(sql,new SqlParameter("@f",SqlDbType.NVarChar,150){Value=(filtro??"").Trim()},new SqlParameter("@o",pagina*20)); }
 public DataTable Obter(string modulo,int id,string autor) { Autorizar(autor); return repo.Consultar("SELECT * FROM dbo."+Tabela(modulo)+" WHERE Id=@id",new SqlParameter("@id",id)); }
 private static string Tabela(string modulo) { switch(modulo) { case "Categorias": return "Categorias"; case "Clientes": return "Clientes"; case "Fornecedores": return "Fornecedores"; case "Modelos": return "Modelos"; case "Produtos": return "Produtos"; default: throw new ArgumentException(); } }
 public DataTable Opcoes(string tipo,int categoria,string autor) { Autorizar(autor); switch(tipo) { case "CategoriaId": return repo.Consultar("SELECT Id,Nome FROM dbo.Categorias ORDER BY Nome"); case "ModeloId": return repo.Consultar("SELECT Id,Nome FROM dbo.Modelos WHERE CategoriaId=@c ORDER BY Nome",new SqlParameter("@c",categoria)); case "FornecedorId": return repo.Consultar("SELECT Id,RazaoSocial AS Nome FROM dbo.Fornecedores ORDER BY RazaoSocial"); default: throw new ArgumentException(); } }
 public DataTable Indicadores(string autor) { Autorizar(autor); return repo.Consultar("SELECT (SELECT COUNT(*) FROM dbo.Clientes) Clientes,(SELECT COUNT(*) FROM dbo.Categorias) Categorias,(SELECT COUNT(*) FROM dbo.Modelos) Modelos,(SELECT COUNT(*) FROM dbo.Fornecedores) Fornecedores,(SELECT COUNT(*) FROM dbo.Produtos) Produtos,(SELECT COUNT(*) FROM dbo.Usuarios) Usuarios,(SELECT COUNT(*) FROM dbo.AuditoriaAutenticacao) Auditorias,(SELECT COUNT(*) FROM dbo.ControleTentativasLogin WHERE BloqueadoAteUtc>SYSUTCDATETIME()) Bloqueios"); }
 public DataTable Bloqueios(string autor) { Autorizar(autor); return repo.Consultar("SELECT TOP 500 Id,Login,Tentativas,PrimeiraTentativaUtc,BloqueadoAteUtc FROM dbo.ControleTentativasLogin ORDER BY BloqueadoAteUtc DESC,Id DESC"); }
 public void Desbloquear(int id,string autor,string ip) { Autorizar(autor); repo.Gravar("DELETE dbo.ControleTentativasLogin WHERE Id=@id",new[]{new SqlParameter("@id",id)},autor,"LOGIN_DESBLOQUEADO","Controle ID "+id,ip); }
 public void Excluir(string modulo,int id,string autor,string ip) { Autorizar(autor); if(id<=0) throw new ArgumentException(); repo.Gravar(modulo=="Produtos"?"UPDATE dbo.Produtos SET Ativo=0 WHERE Id=@id":"DELETE dbo."+Tabela(modulo)+" WHERE Id=@id",new[]{new SqlParameter("@id",id)},autor,"CADASTRO_EXCLUSAO",modulo+" ID "+id,ip); }
 private static SqlParameter Texto(string nome,string valor,int max,bool obrigatorio,bool email=false) { valor=(valor??"").Trim(); if(valor.Length>max || (obrigatorio && valor.Length==0)) throw new ArgumentException("Verifique "+nome); if(email && valor.Length>0) { try { if(new MailAddress(valor).Address!=valor) throw new FormatException(); } catch(FormatException) { throw new ArgumentException("E-mail inválido."); } } return new SqlParameter("@"+nome,SqlDbType.NVarChar,max){Value=valor.Length==0?(object)DBNull.Value:valor}; }
 private static SqlParameter Numero(string nome,string valor,bool positivo) { int x; if(!int.TryParse(valor,out x)||x<(positivo?1:0)) throw new ArgumentException("Verifique "+nome); return new SqlParameter("@"+nome,x); }
 private static SqlParameter Preco(string valor) { decimal x; if(!decimal.TryParse(valor,NumberStyles.AllowDecimalPoint,CultureInfo.GetCultureInfo("pt-BR"),out x)||x<0||x>9999999999999999.99m||decimal.Round(x,2)!=x) throw new ArgumentException("Preço inválido. Use vírgula e até duas casas."); return new SqlParameter("@Preco",SqlDbType.Decimal){Precision=18,Scale=2,Value=x}; }
 public void Salvar(string modulo,int id,Dictionary<string,string> v,string autor,string ip) { Autorizar(autor); if(id<0) throw new ArgumentException(); var p=new List<SqlParameter>(); string insert,update; switch(modulo) {
case "Categorias":
p.Add(Texto("Nome",v["Nome"],100,true,false));
p.Add(Texto("Descricao",v["Descricao"],300,false,false));
insert="INSERT dbo.Categorias (Nome,Descricao) VALUES (@Nome,@Descricao)"; update="UPDATE dbo.Categorias SET Nome=@Nome,Descricao=@Descricao WHERE Id=@id"; break;
case "Clientes":
p.Add(Texto("Nome",v["Nome"],150,true,false));
p.Add(Texto("Email",v["Email"],150,false,true));
p.Add(Texto("Telefone",v["Telefone"],20,false,false));
p.Add(Texto("Documento",v["Documento"],20,false,false));
insert="INSERT dbo.Clientes (Nome,Email,Telefone,Documento) VALUES (@Nome,@Email,@Telefone,@Documento)"; update="UPDATE dbo.Clientes SET Nome=@Nome,Email=@Email,Telefone=@Telefone,Documento=@Documento WHERE Id=@id"; break;
case "Fornecedores":
p.Add(Texto("RazaoSocial",v["RazaoSocial"],150,true,false));
p.Add(Texto("Cnpj",v["Cnpj"],18,false,false));
p.Add(Texto("Email",v["Email"],150,false,true));
p.Add(Texto("Telefone",v["Telefone"],20,false,false));
insert="INSERT dbo.Fornecedores (RazaoSocial,Cnpj,Email,Telefone) VALUES (@RazaoSocial,@Cnpj,@Email,@Telefone)"; update="UPDATE dbo.Fornecedores SET RazaoSocial=@RazaoSocial,Cnpj=@Cnpj,Email=@Email,Telefone=@Telefone WHERE Id=@id"; break;
case "Modelos":
p.Add(Numero("CategoriaId",v["CategoriaId"],true));
p.Add(Texto("Nome",v["Nome"],100,true,false));
insert="INSERT dbo.Modelos (CategoriaId,Nome) VALUES (@CategoriaId,@Nome)"; update="UPDATE dbo.Modelos SET CategoriaId=@CategoriaId,Nome=@Nome WHERE Id=@id"; break;
case "Produtos":
p.Add(Texto("Nome",v["Nome"],150,true,false));
p.Add(Numero("ModeloId",v["ModeloId"],true));
p.Add(Numero("FornecedorId",v["FornecedorId"],true));
p.Add(Preco(v["Preco"]));
p.Add(Numero("Estoque",v["Estoque"],false));
p.Add(new SqlParameter("@Ativo",SqlDbType.Bit){Value=bool.Parse(v["Ativo"])});
insert="INSERT dbo.Produtos (Nome,ModeloId,FornecedorId,Preco,Estoque,Ativo) VALUES (@Nome,@ModeloId,@FornecedorId,@Preco,@Estoque,@Ativo)"; update="UPDATE dbo.Produtos SET Nome=@Nome,ModeloId=@ModeloId,FornecedorId=@FornecedorId,Preco=@Preco,Estoque=@Estoque,Ativo=@Ativo WHERE Id=@id"; break;
default: throw new ArgumentException(); } if(id>0) p.Add(new SqlParameter("@id",id)); repo.Gravar(id==0?insert:update,p.ToArray(),autor,id==0?"CADASTRO_INCLUSAO":"CADASTRO_EDICAO",modulo+" ID "+id,ip); }
 }
}