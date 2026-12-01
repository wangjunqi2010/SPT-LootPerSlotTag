using System;
using System.ComponentModel;
using System.IO;
using BitPacking;
using EFT.BinarySerialization;
using Mirror;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001054 RID: 4180
	[JsonConverter(typeof(MongoIDConverter))]
	[TypeConverter(typeof(MongoIdTypeConverter))]
	[BinaryReaderCompatible("ReadMongoId", "WriteMongoId")]
	[Serializable]
	public readonly struct MongoID : IComparable<MongoID>, IEquatable<MongoID>
	{
		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x060083C5 RID: 33733 RVA: 0x001CFAD5 File Offset: 0x001CDCD5
		public static uint TimeStamp
		{
			get
			{
				return Convert.ToUInt32(DateTimeExtensions.UtcNowUnixInt);
			}
		}

		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x060083C6 RID: 33734 RVA: 0x001CFAE1 File Offset: 0x001CDCE1
		public static ulong NewProcessId
		{
			get
			{
				return (ulong)(((long)MongoID._random.Next(0, int.MaxValue) << 8) ^ (long)MongoID._random.Next(0, int.MaxValue));
			}
		}

		// Token: 0x060083C7 RID: 33735 RVA: 0x001CFB08 File Offset: 0x001CDD08
		public static MongoID Generate(bool newProcessId = true)
		{
			return new MongoID(newProcessId);
		}

		// Token: 0x060083C8 RID: 33736 RVA: 0x001CFB10 File Offset: 0x001CDD10
		public static string ConvertToString(uint timeStamp, ulong counter)
		{
			return timeStamp.ToString("X8").ToLower() + counter.ToString("X16").ToLower();
		}

		// Token: 0x060083C9 RID: 33737 RVA: 0x001CFB39 File Offset: 0x001CDD39
		public static uint ConvertTimeStamp(string id)
		{
			return Convert.ToUInt32(id.Substring(0, 8), 16);
		}

		// Token: 0x060083CA RID: 33738 RVA: 0x001CFB4A File Offset: 0x001CDD4A
		public static ulong ConvertCounter(string id)
		{
			return Convert.ToUInt64(id.Substring(8, 16), 16);
		}

		// Token: 0x060083CB RID: 33739 RVA: 0x00486ED4 File Offset: 0x004850D4
		[JsonConstructor]
		public MongoID([JsonProperty("$value")] string id)
		{
			if (id == null || id.Length != 24)
			{
				throw new ArgumentOutOfRangeException("Critical MongoId error: incorrect length. Id: " + id);
			}
			this._timeStamp = MongoID.ConvertTimeStamp(id);
			this._counter = MongoID.ConvertCounter(id);
			this._stringID = id;
			this.Init();
		}

		// Token: 0x060083CC RID: 33740 RVA: 0x001CFB5C File Offset: 0x001CDD5C
		public MongoID(uint timeStamp, ulong counter)
		{
			this._timeStamp = timeStamp;
			this._counter = counter;
			this._stringID = null;
			this._stringID = this.ConvertToString();
			this.Init();
		}

		// Token: 0x060083CD RID: 33741 RVA: 0x001CFB85 File Offset: 0x001CDD85
		public MongoID(NetworkReader reader)
		{
			this._timeStamp = reader.ReadUInt();
			this._counter = reader.ReadULong();
			this._stringID = null;
			this._stringID = this.ConvertToString();
			this.Init();
		}

		// Token: 0x060083CE RID: 33742 RVA: 0x001CFBB8 File Offset: 0x001CDDB8
		public MongoID(BinaryReader reader)
		{
			this._timeStamp = reader.ReadUInt32();
			this._counter = reader.ReadUInt64();
			this._stringID = null;
			this._stringID = this.ConvertToString();
			this.Init();
		}

		// Token: 0x060083CF RID: 33743 RVA: 0x00486F2C File Offset: 0x0048512C
		public MongoID(bool newProcessId)
		{
			this._timeStamp = 0U;
			this._stringID = null;
			if (newProcessId)
			{
				this._counter = MongoID.NewProcessId << 24;
			}
			else
			{
				MongoID._newIdCounter += 1U;
				this._counter = (MongoID._processId << 24) + (ulong)MongoID._newIdCounter;
			}
			this._timeStamp = MongoID.TimeStamp;
			this._stringID = this.ConvertToString();
		}

		// Token: 0x060083D0 RID: 33744 RVA: 0x00486F94 File Offset: 0x00485194
		public MongoID(Profile profile)
		{
			this._stringID = null;
			this._timeStamp = MongoID.TimeStamp;
			uint num = Convert.ToUInt32(profile.AccountId);
			uint num2 = Convert.ToUInt32(MongoID._random.Next(0, 16777215));
			this._counter = 4294967296UL | (ulong)num;
			this._counter <<= 24;
			this._counter |= (ulong)num2;
			this._stringID = this.ConvertToString();
		}

		// Token: 0x060083D1 RID: 33745 RVA: 0x00487014 File Offset: 0x00485214
		public MongoID(MongoID source, int increment, bool newTimestamp)
		{
			this._timeStamp = (newTimestamp ? MongoID.TimeStamp : source._timeStamp);
			this._counter = ((increment > 0) ? (source._counter + (ulong)Convert.ToUInt32(increment)) : (source._counter - (ulong)Convert.ToUInt32(Mathf.Abs(increment))));
			this._stringID = null;
			this._stringID = this.ConvertToString();
		}

		// Token: 0x060083D2 RID: 33746 RVA: 0x00487078 File Offset: 0x00485278
		public MongoID(IBitStream stream)
		{
			if (stream.StreamMode == EBitStreamMode.Writing)
			{
				throw new Exception("Trying to read from a writing stream.");
			}
			this._timeStamp = 0U;
			this._counter = 0UL;
			stream.Serialize(ref this._timeStamp);
			stream.Serialize(ref this._counter);
			this._stringID = null;
			this._stringID = this.ConvertToString();
			this.Init();
		}

		// Token: 0x060083D3 RID: 33747 RVA: 0x004870E0 File Offset: 0x004852E0
		public void Init()
		{
			ulong num = Convert.ToUInt64(this._counter >> 24);
			if (MongoID._processId != num)
			{
				return;
			}
			uint num2 = Convert.ToUInt32(this._counter << 40 >> 40);
			MongoID._newIdCounter = Math.Max(MongoID._newIdCounter, num2);
		}

		// Token: 0x060083D4 RID: 33748 RVA: 0x001CFBEB File Offset: 0x001CDDEB
		public MongoID Next()
		{
			return new MongoID(this, 1, true);
		}

		// Token: 0x060083D5 RID: 33749 RVA: 0x001CFBFA File Offset: 0x001CDDFA
		public MongoID Add(int increment)
		{
			return new MongoID(this, increment, false);
		}

		// Token: 0x060083D6 RID: 33750 RVA: 0x00487128 File Offset: 0x00485328
		public MongoID Combine(MongoID id)
		{
			uint num = this._timeStamp ^ id._timeStamp;
			ulong num2 = this._counter ^ id._counter;
			return new MongoID(num, num2);
		}

		// Token: 0x060083D7 RID: 33751 RVA: 0x001CFC09 File Offset: 0x001CDE09
		public static MongoID Read(IBitStream stream)
		{
			return new MongoID(stream);
		}

		// Token: 0x060083D8 RID: 33752 RVA: 0x001CFC11 File Offset: 0x001CDE11
		public static MongoID Read(NetworkReader reader)
		{
			return new MongoID(reader);
		}

		// Token: 0x060083D9 RID: 33753 RVA: 0x001CFC19 File Offset: 0x001CDE19
		public static MongoID Read(BinaryReader reader)
		{
			return new MongoID(reader);
		}

		// Token: 0x060083DA RID: 33754 RVA: 0x001CFC21 File Offset: 0x001CDE21
		public void Write(BinaryWriter writer)
		{
			writer.Write(this._timeStamp);
			writer.Write(this._counter);
		}

		// Token: 0x060083DB RID: 33755 RVA: 0x00487158 File Offset: 0x00485358
		public void Write(IBitStream stream)
		{
			if (stream.StreamMode == EBitStreamMode.Reading)
			{
				throw new Exception("Trying to write into a reading stream.");
			}
			uint timeStamp = this._timeStamp;
			ulong counter = this._counter;
			stream.Serialize(ref timeStamp);
			stream.Serialize(ref counter);
		}

		// Token: 0x060083DC RID: 33756 RVA: 0x001CFC3B File Offset: 0x001CDE3B
		public void Write(NetworkWriter writer)
		{
			writer.WriteUInt(this._timeStamp);
			writer.WriteULong(this._counter);
		}

		// Token: 0x060083DD RID: 33757 RVA: 0x001CFC55 File Offset: 0x001CDE55
		public bool Equals(MongoID other)
		{
			return this._timeStamp == other._timeStamp && this._counter == other._counter;
		}

		// Token: 0x060083DE RID: 33758 RVA: 0x001CFC75 File Offset: 0x001CDE75
		public int CompareTo(MongoID other)
		{
			if (this == other)
			{
				return 0;
			}
			if (this > other)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x060083DF RID: 33759 RVA: 0x001CFC98 File Offset: 0x001CDE98
		public string ConvertToString()
		{
			return MongoID.ConvertToString(this._timeStamp, this._counter);
		}

		// Token: 0x060083E0 RID: 33760 RVA: 0x001CFCAB File Offset: 0x001CDEAB
		public override string ToString()
		{
			return this._stringID ?? string.Empty;
		}

		// Token: 0x060083E1 RID: 33761 RVA: 0x00487198 File Offset: 0x00485398
		public byte[] ToBytes()
		{
			byte[] array = new byte[12];
			for (int i = 0; i < 4; i++)
			{
				array[i] = (byte)(this._timeStamp >> (3 - i) * 8);
			}
			for (int j = 0; j < 8; j++)
			{
				array[j + 4] = (byte)(this._counter >> (7 - j) * 8);
			}
			return array;
		}

		// Token: 0x060083E2 RID: 33762 RVA: 0x004871F0 File Offset: 0x004853F0
		public override bool Equals(object obj)
		{
			if (obj is MongoID)
			{
				MongoID mongoID = (MongoID)obj;
				return mongoID == this;
			}
			string text = obj as string;
			return text != null && this.EqualsToString(text);
		}

		// Token: 0x060083E3 RID: 33763 RVA: 0x001CFCBC File Offset: 0x001CDEBC
		public bool EqualsToString(string str)
		{
			return str.Equals(this.ToString(), StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x060083E4 RID: 33764 RVA: 0x0048722C File Offset: 0x0048542C
		public override int GetHashCode()
		{
			uint num = Convert.ToUInt32(this._counter >> 32) * 3637U;
			uint num2 = Convert.ToUInt32(this._counter << 32 >> 32) * 5807U;
			return (int)(this._timeStamp ^ num ^ num2);
		}

		// Token: 0x060083E5 RID: 33765 RVA: 0x001CFCD1 File Offset: 0x001CDED1
		public static implicit operator string(MongoID mongoId)
		{
			return mongoId.ToString();
		}

		// Token: 0x060083E6 RID: 33766 RVA: 0x001CFCE0 File Offset: 0x001CDEE0
		public static implicit operator MongoID(string id)
		{
			return new MongoID(id);
		}

		// Token: 0x060083E7 RID: 33767 RVA: 0x001CFCE8 File Offset: 0x001CDEE8
		public static implicit operator MongoID?(string id)
		{
			return new MongoID?(string.IsNullOrEmpty(id) ? null : new MongoID(id));
		}

		// Token: 0x060083E8 RID: 33768 RVA: 0x001CFD05 File Offset: 0x001CDF05
		public static MongoID operator ++(MongoID id)
		{
			return new MongoID(id, 1, false);
		}

		// Token: 0x060083E9 RID: 33769 RVA: 0x001CFD0F File Offset: 0x001CDF0F
		public static MongoID operator --(MongoID id)
		{
			return new MongoID(id, -1, false);
		}

		// Token: 0x060083EA RID: 33770 RVA: 0x001CFD19 File Offset: 0x001CDF19
		public static bool operator ==(MongoID a, MongoID b)
		{
			return a.Equals(b);
		}

		// Token: 0x060083EB RID: 33771 RVA: 0x001CFD23 File Offset: 0x001CDF23
		public static bool operator !=(MongoID a, MongoID b)
		{
			return !a.Equals(b);
		}

		// Token: 0x060083EC RID: 33772 RVA: 0x001CFD30 File Offset: 0x001CDF30
		public static bool operator >(MongoID a, MongoID b)
		{
			return a._timeStamp > b._timeStamp || (a._timeStamp == b._timeStamp && a._counter > b._counter);
		}

		// Token: 0x060083ED RID: 33773 RVA: 0x001CFD60 File Offset: 0x001CDF60
		public static bool operator <(MongoID a, MongoID b)
		{
			return a._timeStamp < b._timeStamp || (a._timeStamp == b._timeStamp && a._counter < b._counter);
		}

		// Token: 0x060083EE RID: 33774 RVA: 0x001CFD90 File Offset: 0x001CDF90
		public static bool operator >=(MongoID a, MongoID b)
		{
			return a == b || a > b;
		}

		// Token: 0x060083EF RID: 33775 RVA: 0x001CFDA4 File Offset: 0x001CDFA4
		public static bool operator <=(MongoID a, MongoID b)
		{
			return a == b || a < b;
		}

		// Token: 0x04006E61 RID: 28257
		[NonSerialized]
		public static global::System.Random _random = new global::System.Random();

		// Token: 0x04006E62 RID: 28258
		[NonSerialized]
		public static ulong _processId = MongoID.NewProcessId;

		// Token: 0x04006E63 RID: 28259
		[NonSerialized]
		public static uint _newIdCounter;

		// Token: 0x04006E64 RID: 28260
		[NonSerialized]
		public uint _timeStamp;

		// Token: 0x04006E65 RID: 28261
		[NonSerialized]
		public ulong _counter;

		// Token: 0x04006E66 RID: 28262
		[NonSerialized]
		public string _stringID;
	}
}
