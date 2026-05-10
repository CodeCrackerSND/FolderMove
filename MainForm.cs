/*
 * Created by SharpDevelop.
 * User: Bogdan
 * Date: 27.03.2026
 * Time: 21:29
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace FolderMOVE
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void Button2Click(object sender, EventArgs e)
		{

			using(var fbd = new FolderBrowserDialog())
			{
				DialogResult result = fbd.ShowDialog();

				if (result == DialogResult.OK && !string.IsNullOrEmpty(fbd.SelectedPath))
				{
					textBox1.Text = fbd.SelectedPath;}
			}
		}
		

		
		void TextBox1DragEnter(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
				e.Effect = DragDropEffects.Copy;
			else
				e.Effect = DragDropEffects.None;
			

		}
		
		string DirectoryName;
		
		void TextBox1DragDrop(object sender, DragEventArgs e)
		{
			try
			{
				Array a = (Array) e.Data.GetData(DataFormats.FileDrop);
				if (a != null)
				{
					string s = a.GetValue(0).ToString();
					if (Directory.Exists(s))
					{
						this.Activate();
						textBox1.Text = s;
						int lastslash = s.LastIndexOf("\\");
						if (lastslash!=-1) DirectoryName = s.Remove(lastslash,s.Length-lastslash);
						if (DirectoryName.Length==2) DirectoryName=DirectoryName+"\\";
					}
				}
			}
			catch
			{

			}
		}
		
		int MovedCount = 0;
		void Button1Click(object sender, EventArgs e)
		{
			MovedCount = 0;
			if (string.IsNullOrEmpty(textBox1.Text))
			{
				
				label1.ForeColor=Color.Red;
				label1.Text="Input Directory is null or empty!";
				return;
			}
			
			if (!Directory.Exists(textBox1.Text))
			{
				label1.ForeColor=Color.Red;
				label1.Text="Input Directory doesn't exist!";
				return;
			}
			
			string htmlPath = Path.Combine(textBox1.Text, "html");
			if (!Directory.Exists(htmlPath))
				Directory.CreateDirectory(htmlPath);
			
			DirectoryMove(textBox1.Text, htmlPath);
			
			label1.ForeColor=Color.Blue;
			label1.Text=MovedCount.ToString()+" directories moved!";
			
		}
		
		
		// https://stackoverflow.com/questions/12332451/list-all-files-and-directories-in-a-directory-subdirectories
		public void DirectoryMove(string srcdir, string destdir)
		{
			
			try
			{
				foreach (string file in Directory.GetFiles(srcdir))
				{
					string fname = Path.GetFileName(file);
					//string lastdirname = Path.GetFileName(fileName);[
					File.Move(file, Path.Combine(destdir, fname));
					MovedCount++;
				}
				foreach (string dir in Directory.GetDirectories(srcdir))
				{
					string lastdirname = new DirectoryInfo(dir).Name;
					if (lastdirname=="html")
						continue;
					
					try
					{
						Directory.Move(dir, Path.Combine(destdir, lastdirname));
						MovedCount++;
					}
					catch (Exception e)
					{
						label1.ForeColor=Color.Red;
						label1.Text=e.Message;
					}
					
				}
			}
			catch (System.Exception ex)
			{
				
				label1.ForeColor=Color.Red;
				label1.Text=ex.Message;
			}
		}
	}
}
