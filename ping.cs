//#!/usr/local/share/dotnet/dotnet run
#:package Humanizer@2.14.1

using System.Diagnostics;
using Humanizer;

var url = args[0];
var http = new HttpClient();
var sw = Stopwatch.StartNew();

var response = await http.GetAsync(url);
sw.Stop();

Console.WriteLine($"{(int)response.StatusCode} in {sw.Elapsed.Humanize(2)}");