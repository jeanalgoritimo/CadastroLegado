using System;
using System.Data;
using CadastroLegado.Dados;
namespace CadastroLegado.Negocio {
 public class UsuarioService {
  private readonly UsuarioRepository repo = new UsuarioRepository();
  private void Autorizar(string autor) { if (!new AutorizacaoService().EhAdministrador(autor)) throw new UnauthorizedAccessException(); }
  public DataTable Listar(string filtro,string autor) { Autorizar(autor); return repo.Listar((filtro ?? "").Trim()); }
  public void Salvar(int id,string nome,string login,string perfil,bool ativo,string senha,string autor,string ip) {
   Autorizar(autor); nome=(nome??"").Trim(); login=(login??"").Trim();
   if(id<0 || nome.Length==0 || nome.Length>120 || login.Length==0 || login.Length>80 || (perfil!="Administrador" && perfil!="Usuario")) throw new ArgumentException("Dados invalidos.");
   string hash = id==0 || !string.IsNullOrEmpty(senha) ? AutenticacaoService.GerarHash(senha) : null;
   repo.SalvarAdministrativo(id,nome,login,perfil,ativo,hash,autor,ip);
  }
 }
}