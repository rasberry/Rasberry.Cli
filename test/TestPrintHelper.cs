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
	// this is suprisingly hard to get right..
	public void TestCountNL()
	{
		Assert.AreEqual(0,CountNL(new StringBuilder("none")));
		Assert.AreEqual(1,CountNL(new StringBuilder("none\n")));
		Assert.AreEqual(1,CountNL(new StringBuilder("none\r\n")));
		Assert.AreEqual(1,CountNL(new StringBuilder("\rnone")));
		Assert.AreEqual(1,CountNL(new StringBuilder("\r\nnone")));
		Assert.AreEqual(1,CountNL(new StringBuilder("\nnone")));
		Assert.AreEqual(2,CountNL(new StringBuilder("\nnone\n")));
		Assert.AreEqual(2,CountNL(new StringBuilder("\nnone\r\n")));
		Assert.AreEqual(2,CountNL(new StringBuilder("\nnone\n\r")));
		Assert.AreEqual(2,CountNL(new StringBuilder("\rnone\n\r")));
		Assert.AreEqual(2,CountNL(new StringBuilder("\r\nnone\n\rmore")));
		Assert.AreEqual(2,CountNL(new StringBuilder("\n\rnone\n\rmore")));
		Assert.AreEqual(2,CountNL(new StringBuilder("none\n\r\r\n")));
		Assert.AreEqual(2,CountNL(new StringBuilder("none\n\r\n\r")));
		Assert.AreEqual(3,CountNL(new StringBuilder("\nnone\n\r\n\rmore")));
		Assert.AreEqual(3,CountNL(new StringBuilder("\nnone\n\n")));
		Assert.AreEqual(3,CountNL(new StringBuilder("\nnone\n\r\r")));
		Assert.AreEqual(3,CountNL(new StringBuilder("\nnone\n\r\n")));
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

	static StringBuilder Fix(StringBuilder sb)
	{
		sb
			.Replace("\n", "")
			.Replace("\r", "")
		;
		return sb;
	}

	// static int CountNL1(StringBuilder sb)
	// {
	// 	if (sb == null || sb.Length == 0) { return 0; }
	// 	int count = 0;
	// 	for(int c = 0; c < sb.Length; c++) {
	// 		char c1 = sb[c];
	// 		if(c1 == '\n' || c1 == '\r') {
	// 			count++;

	// 			//check if there's a new line char immediately following it
	// 			if (c + 1 >= sb.Length) { continue; } //unless we're at the end
	// 			var c2 = sb[c+1];
	// 			if(c1 != c2 && (c2 == '\n' || c2 == '\r')) {
	// 				c++; //eat the extra
	// 			}
	// 		}
	// 	}
	// 	return count;
	// }

	static int CountNL(StringBuilder sb)
	{
		if (sb == null || sb.Length == 0) { return 0; }

		string content = sb.ToString();
		//check for consecutive different new line chars, and then single ones
		string pattern = @"(\r\n|\n\r|\r|\n)";

		return System.Text.RegularExpressions.Regex.Matches(content, pattern).Count;
	}
}
