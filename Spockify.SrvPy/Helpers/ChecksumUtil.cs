using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.SrvPy.Helpers
{
	public static class ChecksumUtil
	{
		public static string GetChecksum(HashingAlgoTypes hashingAlgoType, string filename)
		{
			using (var hasher = (System.Security.Cryptography.HashAlgorithm)(hashingAlgoType switch
			{
				HashingAlgoTypes.MD5 => System.Security.Cryptography.MD5.Create(),
				HashingAlgoTypes.SHA1 => System.Security.Cryptography.SHA1.Create(),
				HashingAlgoTypes.SHA256 => System.Security.Cryptography.SHA256.Create(),
				HashingAlgoTypes.SHA384 => System.Security.Cryptography.SHA384.Create(),
				HashingAlgoTypes.SHA512 => System.Security.Cryptography.SHA512.Create(),
				_ => throw new ArgumentException("Unknown hashing algorithm", nameof(hashingAlgoType))
			}))
			{
				using (var stream = System.IO.File.OpenRead(filename))
				{
					var hash = hasher.ComputeHash(stream);
					return BitConverter.ToString(hash).Replace("-", "");
				}
			}
		}

	}
	public enum HashingAlgoTypes
	{
		MD5,
		SHA1,
		SHA256,
		SHA384,
		SHA512
	}
}
