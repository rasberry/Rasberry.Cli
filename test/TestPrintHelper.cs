using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rasberry.Cli.Tests;

[TestClass]
public class TestPrintHelper
{
	[TestInitialize]
	public void Init()
	{
		PrintHelper.DescriptionColumn = 10;
		PrintHelper.OutputWidth = 20;
	}

	[TestMethod]
	public void TestCountNL()
	{
		var sb = new StringBuilder();
		Assert.AreEqual(4, CountNL(new StringBuilder("\n\n\n\n")));
		Assert.AreEqual(4, CountNL(new StringBuilder("\r\r\r\r")));
		Assert.AreEqual(2, CountNL(new StringBuilder("\r\n\r\n")));
		Assert.AreEqual(2, CountNL(new StringBuilder("\n\r\n\r")));
		Assert.AreEqual(3, CountNL(new StringBuilder("\n\r\n\n")));
		Assert.AreEqual(3, CountNL(new StringBuilder("\r\n\n\n")));
		Assert.AreEqual(3, CountNL(new StringBuilder("\n\n\r\n")));
		Assert.AreEqual(3, CountNL(new StringBuilder("\n\n\n\r")));
		Assert.AreEqual(4, CountNL(new StringBuilder("a\nb\nc\nd\r")));
		Assert.AreEqual(4, CountNL(new StringBuilder("\nb\nc\nd\re")));
		Assert.AreEqual(4, CountNL(new StringBuilder("a\nb\nc\nd\re")));
	}

	[TestMethod]
	public void TestNDZero()
	{
		var sb = new StringBuilder();
		PrintHelper.ND(sb, 0, "-w", "desc");
		Assert.AreEqual(1, CountNL(sb));
		Assert.AreEqual("-w        desc", Fix(sb).ToString());
	}

	[TestMethod]
	public void TestNDZeroNoDesc()
	{
		var sb = new StringBuilder();
		PrintHelper.ND(sb, 0, "-w");
		Assert.AreEqual(1, CountNL(sb));
		Assert.AreEqual("-w", Fix(sb).ToString());
	}

	[TestMethod]
	public void TestNDZeroDescWS()
	{
		var sb = new StringBuilder();
		PrintHelper.ND(sb, 0, "-w", "   ");
		Assert.AreEqual(1, CountNL(sb));
		Assert.AreEqual("-w", Fix(sb).ToString());
	}

	[TestMethod]
	public void TestNDOne()
	{
		var sb = new StringBuilder();
		PrintHelper.ND(sb, 1, "-w", "desc");
		Assert.AreEqual(1, CountNL(sb));
		Assert.AreEqual(" -w       desc", Fix(sb).ToString());
	}

	[TestMethod]
	public void TestNDOneNullName()
	{
		var sb = new StringBuilder();
		Assert.Throws<NullReferenceException>(() => {
			PrintHelper.ND(sb, 1, null, "desc");
		});
	}

	[TestMethod]
	public void TestWTText()
	{
		var sb = new StringBuilder();
		PrintHelper.WT(sb, 1, "test");
		Assert.AreEqual(1, CountNL(sb));
		Assert.AreEqual(" test", Fix(sb).ToString());
	}

	[TestMethod]
	public void TestWTText2Lines()
	{
		var sb = new StringBuilder();
		PrintHelper.WT(sb, 1, "test abcdefghijklmnopqrstuvwxyz");
		Assert.AreEqual(2, CountNL(sb));
		Assert.AreEqual(" test abcdefghijklm nopqrstuvwxyz", Fix(sb).ToString());
	}

	[TestMethod]
	public void TestWTText4Lines()
	{
		var sb = new StringBuilder();
		PrintHelper.WT(sb, 2, "test abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ");
		Assert.AreEqual(4, CountNL(sb));
		Assert.AreEqual("  test abcdefghijkl  mnopqrstuvwxyzABC  DEFGHIJKLMNOPQRST  UVWXYZ", Fix(sb).ToString());
	}

	[TestMethod]
	public void TestEnumAll()
	{
		var list = PrintHelper.EnumAll<FoodStuff>();
		var expected = new List<FoodStuff> {
			FoodStuff.Donut,
			FoodStuff.Milk,
			FoodStuff.Fish,
			FoodStuff.Bread,
			FoodStuff.BonBons,
			FoodStuff.Dumplings
		};
		var val = new List<FoodStuff>(list);
		CollectionAssert.AreEqual(expected, val);
	}

	[TestMethod]
	public void TestEnumAllNoZero()
	{
		var list = PrintHelper.EnumAll<FoodStuff>(true);
		var expected = new List<FoodStuff> {
			FoodStuff.Milk,
			FoodStuff.Fish,
			FoodStuff.Bread,
			FoodStuff.BonBons,
			FoodStuff.Dumplings
		};
		var val = new List<FoodStuff>(list);
		CollectionAssert.AreEqual(expected, val);
	}

	[TestMethod]
	public void TestPrintEnum()
	{
		var sb = new StringBuilder();
		PrintHelper.PrintEnum<FoodStuff>(sb, 1);
		Assert.AreEqual(6, CountNL(sb));
		Assert.AreEqual(" 0. Donut 2. Milk 3. Fish 4. Bread 5. BonBons 6. Dumplings", Fix(sb).ToString());
	}

	[TestMethod]
	public void TestPrintEnumNoZero()
	{
		var sb = new StringBuilder();
		PrintHelper.PrintEnum<FoodStuff>(sb, 1, excludeZero: true);
		Assert.AreEqual(5, CountNL(sb));
		Assert.AreEqual(" 2. Milk 3. Fish 4. Bread 5. BonBons 6. Dumplings", Fix(sb).ToString());
	}

	[TestMethod]
	public void TestPrintEnumDMap()
	{
		var sb = new StringBuilder();
		PrintHelper.PrintEnum(sb, 1, (FoodStuff f) => {
			if(f == FoodStuff.Milk) {
				return "nutrient-rich liquid";
			}
			return "";
		});

		string expected = ""
			+ " 0. Donut"
			+ " 2. Milk  nutrient-"
			+ "          rich liqu"
			+ "          id"
			+ " 3. Fish"
			+ " 4. Bread"
			+ " 5. BonBons"
			+ " 6. Dumplings"
		;
		Assert.AreEqual(8, CountNL(sb));
		Assert.AreEqual(expected, Fix(sb).ToString());
	}

	[TestMethod]
	public void TestPrintEnumNMap()
	{
		var sb = new StringBuilder();
		PrintHelper.PrintEnum(sb, 1, null, (FoodStuff f) => {
			if(f == FoodStuff.BonBons) {
				return "NumNums";
			}
			return f.ToString();
		}, true);
		Assert.AreEqual(" 2. Milk 3. Fish 4. Bread 5. NumNums 6. Dumplings", Fix(sb).ToString());
	}

	// remove new lines so the test strings are easier to write
	static StringBuilder Fix(StringBuilder sb)
	{
		sb
			.Replace("\n", "")
			.Replace("\r", "")
		;
		return sb;
	}

	static int CountNL(StringBuilder sb)
	{
		int count = 0;
		char lastc = '\0';
		for(int c = 0; c < sb.Length; c++) {
			char cc = sb[c];
			if(cc == '\n' || cc == '\r') {
				//skip the count if the last character was the other NL
				bool skip = false
					|| lastc == '\n' && cc == '\r'
					|| lastc == '\r' && cc == '\n';
				if(!skip) { count++; }
				lastc = skip ? '\0' : cc; //don't skip consecutive NLs
			}
			else {
				lastc = cc;
			}
		}
		return count;
	}
}
