using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.RegularExpressions;

namespace AOM_RC_TO_VDF
{
	class Program
	{
		static void Main(string[] args)
		{
			string[] arguments = Environment.GetCommandLineArgs();

			if (String.IsNullOrEmpty(arguments[1]))
			{
				Console.WriteLine("Drag an rc file on the exe in order to convert");
				System.Threading.Thread.Sleep(4000);

			}
			else
			{
				if (Path.GetExtension(arguments[1]).ToLower() == ".rc")
				{
					Console.WriteLine("Converting rc to vdf...");
					string text = File.ReadAllText(arguments[1]);
					text = text.Replace("  ", string.Empty);
					text = text.Replace(", 	", " ");
					text = Regex.Replace(text, @"^\s*$[\r\n]*", string.Empty, RegexOptions.Multiline);
					if (text.Contains("GERMAN"))
					{
						text = text.Replace("}" + System.Environment.NewLine + "STRINGTABLE" + System.Environment.NewLine + "LANGUAGE LANG_GERMAN, SUBLANG_GERMAN" + System.Environment.NewLine + "{" + System.Environment.NewLine, string.Empty);
						text = text.Replace("LANGUAGE LANG_NEUTRAL, SUBLANG_NEUTRAL" + System.Environment.NewLine + "STRINGTABLE" + System.Environment.NewLine + "LANGUAGE LANG_GERMAN, SUBLANG_GERMAN" + System.Environment.NewLine + "{", "STRINGTABLE" + System.Environment.NewLine + "BEGIN");
					}
					if (text.Contains("ENGLISH_US"))
					{
						text = text.Replace("}" + System.Environment.NewLine + "STRINGTABLE" + System.Environment.NewLine + "LANGUAGE LANG_ENGLISH, SUBLANG_ENGLISH_US" + System.Environment.NewLine + "{" + System.Environment.NewLine, string.Empty);
						text = text.Replace("LANGUAGE LANG_NEUTRAL, SUBLANG_NEUTRAL" + System.Environment.NewLine + "STRINGTABLE" + System.Environment.NewLine + "LANGUAGE LANG_ENGLISH, SUBLANG_ENGLISH_US" + System.Environment.NewLine + "{", "STRINGTABLE" + System.Environment.NewLine + "BEGIN");
					}
					if (text.Contains("SPANISH"))
					{
						text = text.Replace("}" + System.Environment.NewLine + "STRINGTABLE" + System.Environment.NewLine + "LANGUAGE LANG_SPANISH, SUBLANG_SPANISH" + System.Environment.NewLine + "{" + System.Environment.NewLine, string.Empty);
						text = text.Replace("LANGUAGE LANG_NEUTRAL, SUBLANG_NEUTRAL" + System.Environment.NewLine + "STRINGTABLE" + System.Environment.NewLine + "LANGUAGE LANG_SPANISH, SUBLANG_SPANISH" + System.Environment.NewLine + "{", "STRINGTABLE" + System.Environment.NewLine + "BEGIN");
					}
					text = text.Replace("}", "END");
					string newpath = Path.GetFileNameWithoutExtension(arguments[1]).ToString() + ".vdf";

					File.WriteAllText(newpath, text);
					Console.WriteLine("Finished!");
					System.Threading.Thread.Sleep(4000);
				}
				else
				{
					Console.WriteLine("The file is not an valid rc file.");
					System.Threading.Thread.Sleep(4000);
				}
			}



			

		}
	}
}
