using System;

public static class StringExtensions
{
	public static string[] Split(this string source, string separator)
	{
		return source.Split(new string[] { separator }, StringSplitOptions.None);
	}

	public static string[] Split(this string source, string separator, StringSplitOptions options)
	{
		return source.Split(new string[] { separator }, options);
	}
}