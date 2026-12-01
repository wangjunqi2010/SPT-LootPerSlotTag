using System;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020005C8 RID: 1480
public struct IntVec2
{
	// Token: 0x06003089 RID: 12425 RVA: 0x00333E90 File Offset: 0x00332090
	public static float Distance(IntVec2 a, IntVec2 b)
	{
		return (a - b).Length;
	}

	// Token: 0x0600308A RID: 12426 RVA: 0x00196CBF File Offset: 0x00194EBF
	public static IntVec2 operator +(IntVec2 a, IntVec2 b)
	{
		return new IntVec2(a.X + b.X, a.Y + b.Y);
	}

	// Token: 0x0600308B RID: 12427 RVA: 0x00196CE0 File Offset: 0x00194EE0
	public static IntVec2 operator -(IntVec2 a, IntVec2 b)
	{
		return new IntVec2(a.X - b.X, a.Y - b.Y);
	}

	// Token: 0x0600308C RID: 12428 RVA: 0x00196D01 File Offset: 0x00194F01
	public static IntVec2 operator -(IntVec2 a)
	{
		return new IntVec2(-a.X, -a.Y);
	}

	// Token: 0x0600308D RID: 12429 RVA: 0x00196D16 File Offset: 0x00194F16
	public static IntVec2 operator *(IntVec2 a, float d)
	{
		return new IntVec2((int)((float)a.X * d), (int)((float)a.Y * d));
	}

	// Token: 0x0600308E RID: 12430 RVA: 0x00196D31 File Offset: 0x00194F31
	public static IntVec2 operator *(IntVec2 a, int d)
	{
		return new IntVec2(a.X * d, a.Y * d);
	}

	// Token: 0x0600308F RID: 12431 RVA: 0x00196D48 File Offset: 0x00194F48
	public static IntVec2 operator *(float d, IntVec2 a)
	{
		return a * d;
	}

	// Token: 0x06003090 RID: 12432 RVA: 0x00196D51 File Offset: 0x00194F51
	public static IntVec2 operator *(int d, IntVec2 a)
	{
		return a * d;
	}

	// Token: 0x06003091 RID: 12433 RVA: 0x00196D5A File Offset: 0x00194F5A
	public static IntVec2 operator *(IntVec2 a, IntVec2 b)
	{
		return new IntVec2(a.X * b.X, a.Y * b.Y);
	}

	// Token: 0x06003092 RID: 12434 RVA: 0x00196D7B File Offset: 0x00194F7B
	public static IntVec2 operator /(IntVec2 a, float d)
	{
		return new IntVec2((int)((float)a.X / d), (int)((float)a.Y / d));
	}

	// Token: 0x06003093 RID: 12435 RVA: 0x00196D96 File Offset: 0x00194F96
	public static IntVec2 operator /(IntVec2 a, int d)
	{
		return new IntVec2(a.X / d, a.Y / d);
	}

	// Token: 0x06003094 RID: 12436 RVA: 0x00196DAD File Offset: 0x00194FAD
	public static bool operator ==(IntVec2 lhs, IntVec2 rhs)
	{
		return lhs.X == rhs.X && lhs.Y == rhs.Y;
	}

	// Token: 0x06003095 RID: 12437 RVA: 0x00196DCD File Offset: 0x00194FCD
	public static bool operator !=(IntVec2 lhs, IntVec2 rhs)
	{
		return lhs.X != rhs.X || lhs.Y != rhs.Y;
	}

	// Token: 0x17000820 RID: 2080
	// (get) Token: 0x06003096 RID: 12438 RVA: 0x00196DF0 File Offset: 0x00194FF0
	public float Length
	{
		get
		{
			return (float)Math.Sqrt((double)(this.X * this.X + this.Y * this.Y));
		}
	}

	// Token: 0x06003097 RID: 12439 RVA: 0x00196E14 File Offset: 0x00195014
	public IntVec2(int x, int y)
	{
		this.X = x;
		this.Y = y;
	}

	// Token: 0x06003098 RID: 12440 RVA: 0x00333EAC File Offset: 0x003320AC
	public override bool Equals([CanBeNull] object other)
	{
		if (!(other is IntVec2))
		{
			return false;
		}
		IntVec2 intVec = (IntVec2)other;
		return this.X.Equals(intVec.X) && this.Y.Equals(intVec.Y);
	}

	// Token: 0x06003099 RID: 12441 RVA: 0x00196E24 File Offset: 0x00195024
	public override int GetHashCode()
	{
		return this.X.GetHashCode() ^ (this.Y.GetHashCode() << 2);
	}

	// Token: 0x0600309A RID: 12442 RVA: 0x00196E3F File Offset: 0x0019503F
	public override string ToString()
	{
		return string.Format("({0}, {1})", this.X, this.Y);
	}

	// Token: 0x0600309B RID: 12443 RVA: 0x00196E61 File Offset: 0x00195061
	public string ToString(string format)
	{
		return string.Format("({0}, {1})", this.X.ToString(format), this.Y.ToString(format));
	}

	// Token: 0x0600309C RID: 12444 RVA: 0x00196E85 File Offset: 0x00195085
	public static implicit operator Vector2(IntVec2 intVec2)
	{
		return new Vector2((float)intVec2.X, (float)intVec2.Y);
	}

	// Token: 0x04002658 RID: 9816
	public int X;

	// Token: 0x04002659 RID: 9817
	public int Y;
}
