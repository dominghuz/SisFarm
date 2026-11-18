namespace Dados
{
    // Uma linha de uma venda: que produto, quantas unidades e a que preço.
    // É um primeiro passo para trabalhar com objectos em vez de parâmetros soltos ou DataTable.
    public class ItemVenda
    {
        public int ProdutoID { get; set; }
        public string NomeProduto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }

        // Propriedade calculada: não se guarda, calcula-se sempre a partir das outras.
        public decimal TotalItem => Quantidade * PrecoUnitario;
    }
}
