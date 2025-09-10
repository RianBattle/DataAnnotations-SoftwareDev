using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HtmlAgilityPack;

string documentUrl = "https://docs.google.com/document/d/e/2PACX-1vRPzbNQcx5UriHSbZ-9vmsTow_R6RRe7eyAU60xIF9Dlz-vaHiHNO2TKgDi7jy4ZpTpNqM7EvEcfr_p/pub";
await ProcessDocument(documentUrl);

async Task ProcessDocument(string documentUrl)
{
  try
  {
    HtmlDocument htmlDocument = await LoadDocument(documentUrl);
    List<List<TableCell>> grid = ParseDocument(htmlDocument);

    foreach (List<TableCell> row in grid)
    {
      foreach (TableCell cell in row)
      {
        Console.Write(cell.Value);
      }
      Console.Write('\n');
    }
  }
  catch (Exception ex)
  {
    Console.WriteLine($"Error parsing document: ${ex}");
  }
}

async Task<HtmlDocument> LoadDocument(string documentUrl)
{
  using HttpClient client = new HttpClient();
  string html = await client.GetStringAsync(documentUrl);

  HtmlDocument htmlDocument = new HtmlDocument();
  htmlDocument.LoadHtml(html);

  return htmlDocument;
}

List<List<TableCell>> ParseDocument(HtmlDocument htmlDocument)
{

  List<TableCell> tableCells = ReadHtmlTable(htmlDocument);
  List<List<TableCell>> grid = LoadGridData(tableCells);

  return grid;
}

List<TableCell> ReadHtmlTable(HtmlDocument htmlDocument)
{
  HtmlNode tableElement = htmlDocument.DocumentNode.SelectNodes("//table").First();
  HtmlNodeCollection cellElements = tableElement.SelectNodes(".//tr//td");

  List<TableCell> tableCells = new List<TableCell>();
  TableCell currentRow = new TableCell(0, 0);
  for (int i = 3; i < cellElements.Count; i++)
  {
    if (i % 3 == 0)
    {
      currentRow.X = int.Parse(cellElements[i].InnerText);
    }
    else if (i % 3 == 1)
    {
      currentRow.Value = cellElements[i].InnerText;
    }
    else if (i % 3 == 2)
    {
      currentRow.Y = int.Parse(cellElements[i].InnerText);
      tableCells.Add(currentRow);
      currentRow = new TableCell(0, 0);
    }
  }

  return tableCells;
}

List<List<TableCell>> LoadGridData(List<TableCell> tableCells)
{
  int maxX = tableCells.Max(c => c.X);
  int maxY = tableCells.Max(c => c.Y);

  var grid = new List<List<TableCell>>();
  for (int y = 0; y <= maxY + 1; y++)
  {
    grid.Add(new List<TableCell>());

    for (int x = 0; x <= maxX + 1; x++)
    {
      int cellIndex = tableCells.FindIndex(c => c.X == x && c.Y == y);
      if (cellIndex < 0)
      {
        grid[y].Add(new TableCell(x, y));
      }
      else
      {
        grid[y].Add(tableCells[cellIndex]);
      }
    }
  }

  return grid;
}

class TableCell
{
  public int X { get; set; } = 0;
  public int Y { get; set; } = 0;
  public string Value { get; set; } = " ";

  public TableCell(int x, int y, string value = " ")
  {
    this.X = x;
    this.Y = y;
    this.Value = value;
  }
}