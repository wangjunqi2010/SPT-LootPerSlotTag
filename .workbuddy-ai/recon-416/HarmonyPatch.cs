using System;
using System.Collections.Generic;

namespace HarmonyLib
{
	/// <summary>Annotation to define targets of your Harmony patch methods</summary>
	// Token: 0x0200001D RID: 29
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Delegate, AllowMultiple = true)]
	public class HarmonyPatch : HarmonyAttribute
	{
		/// <summary>An empty annotation can be used together with TargetMethod(s)</summary>
		// Token: 0x06000068 RID: 104 RVA: 0x00004023 File Offset: 0x00002223
		public HarmonyPatch()
		{
		}

		/// <summary>An annotation that specifies a class to patch</summary>
		/// <param name="declaringType">The declaring class/type</param>
		// Token: 0x06000069 RID: 105 RVA: 0x0000402B File Offset: 0x0000222B
		public HarmonyPatch(Type declaringType)
		{
			this.info.declaringType = declaringType;
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="declaringType">The declaring class/type</param>
		/// <param name="argumentTypes">The argument types of the method or constructor to patch</param>
		// Token: 0x0600006A RID: 106 RVA: 0x0000403F File Offset: 0x0000223F
		public HarmonyPatch(Type declaringType, Type[] argumentTypes)
		{
			this.info.declaringType = declaringType;
			this.info.argumentTypes = argumentTypes;
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="declaringType">The declaring class/type</param>
		/// <param name="methodName">The name of the method, property or constructor to patch</param>
		// Token: 0x0600006B RID: 107 RVA: 0x0000405F File Offset: 0x0000225F
		public HarmonyPatch(Type declaringType, string methodName)
		{
			this.info.declaringType = declaringType;
			this.info.methodName = methodName;
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="declaringType">The declaring class/type</param>
		/// <param name="methodName">The name of the method, property or constructor to patch</param>
		/// <param name="argumentTypes">An array of argument types to target overloads</param>
		// Token: 0x0600006C RID: 108 RVA: 0x0000407F File Offset: 0x0000227F
		public HarmonyPatch(Type declaringType, string methodName, params Type[] argumentTypes)
		{
			this.info.declaringType = declaringType;
			this.info.methodName = methodName;
			this.info.argumentTypes = argumentTypes;
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="declaringType">The declaring class/type</param>
		/// <param name="methodName">The name of the method, property or constructor to patch</param>
		/// <param name="argumentTypes">An array of argument types to target overloads</param>
		/// <param name="argumentVariations">Array of <see cref="T:HarmonyLib.ArgumentType" /></param>
		// Token: 0x0600006D RID: 109 RVA: 0x000040AB File Offset: 0x000022AB
		public HarmonyPatch(Type declaringType, string methodName, Type[] argumentTypes, ArgumentType[] argumentVariations)
		{
			this.info.declaringType = declaringType;
			this.info.methodName = methodName;
			this.ParseSpecialArguments(argumentTypes, argumentVariations);
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="assemblyQualifiedDeclaringType">Assembly-qualified name of the declaring class/type</param>
		/// <param name="methodName">The name of the method, property or constructor to patch</param>
		// Token: 0x0600006E RID: 110 RVA: 0x000040D4 File Offset: 0x000022D4
		public HarmonyPatch(string assemblyQualifiedDeclaringType, string methodName)
		{
			this.info.assemblyQualifiedDeclaringTypeName = assemblyQualifiedDeclaringType;
			this.info.methodName = methodName;
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="assemblyQualifiedDeclaringType">Assembly-qualified name of the declaring class/type</param>
		/// <param name="methodName">The name of the method, property or constructor to patch</param>
		/// <param name="methodType">The <see cref="T:HarmonyLib.MethodType" /></param>
		/// <param name="argumentTypes">An array of argument types to target overloads</param>
		/// <param name="argumentVariations">Array of <see cref="T:HarmonyLib.ArgumentType" /></param>
		// Token: 0x0600006F RID: 111 RVA: 0x000040F4 File Offset: 0x000022F4
		public HarmonyPatch(string assemblyQualifiedDeclaringType, string methodName, MethodType methodType, Type[] argumentTypes = null, ArgumentType[] argumentVariations = null)
		{
			this.info.assemblyQualifiedDeclaringTypeName = assemblyQualifiedDeclaringType;
			this.info.methodName = methodName;
			this.info.methodType = new MethodType?(methodType);
			if (argumentTypes != null)
			{
				this.ParseSpecialArguments(argumentTypes, argumentVariations);
			}
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="declaringType">The declaring class/type</param>
		/// <param name="methodType">The <see cref="T:HarmonyLib.MethodType" /></param>
		// Token: 0x06000070 RID: 112 RVA: 0x00004133 File Offset: 0x00002333
		public HarmonyPatch(Type declaringType, MethodType methodType)
		{
			this.info.declaringType = declaringType;
			this.info.methodType = new MethodType?(methodType);
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="declaringType">The declaring class/type</param>
		/// <param name="methodType">The <see cref="T:HarmonyLib.MethodType" /></param>
		/// <param name="argumentTypes">An array of argument types to target overloads</param>
		// Token: 0x06000071 RID: 113 RVA: 0x00004158 File Offset: 0x00002358
		public HarmonyPatch(Type declaringType, MethodType methodType, params Type[] argumentTypes)
		{
			this.info.declaringType = declaringType;
			this.info.methodType = new MethodType?(methodType);
			this.info.argumentTypes = argumentTypes;
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="declaringType">The declaring class/type</param>
		/// <param name="methodType">The <see cref="T:HarmonyLib.MethodType" /></param>
		/// <param name="argumentTypes">An array of argument types to target overloads</param>
		/// <param name="argumentVariations">Array of <see cref="T:HarmonyLib.ArgumentType" /></param>
		// Token: 0x06000072 RID: 114 RVA: 0x00004189 File Offset: 0x00002389
		public HarmonyPatch(Type declaringType, MethodType methodType, Type[] argumentTypes, ArgumentType[] argumentVariations)
		{
			this.info.declaringType = declaringType;
			this.info.methodType = new MethodType?(methodType);
			this.ParseSpecialArguments(argumentTypes, argumentVariations);
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="declaringType">The declaring class/type</param>
		/// <param name="methodName">The name of the method, property or constructor to patch</param>
		/// <param name="methodType">The <see cref="T:HarmonyLib.MethodType" /></param>
		// Token: 0x06000073 RID: 115 RVA: 0x000041B7 File Offset: 0x000023B7
		public HarmonyPatch(Type declaringType, string methodName, MethodType methodType)
		{
			this.info.declaringType = declaringType;
			this.info.methodName = methodName;
			this.info.methodType = new MethodType?(methodType);
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="methodName">The name of the method, property or constructor to patch</param>
		// Token: 0x06000074 RID: 116 RVA: 0x000041E8 File Offset: 0x000023E8
		public HarmonyPatch(string methodName)
		{
			this.info.methodName = methodName;
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="methodName">The name of the method, property or constructor to patch</param>
		/// <param name="argumentTypes">An array of argument types to target overloads</param>
		// Token: 0x06000075 RID: 117 RVA: 0x000041FC File Offset: 0x000023FC
		public HarmonyPatch(string methodName, params Type[] argumentTypes)
		{
			this.info.methodName = methodName;
			this.info.argumentTypes = argumentTypes;
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="methodName">The name of the method, property or constructor to patch</param>
		/// <param name="argumentTypes">An array of argument types to target overloads</param>
		/// <param name="argumentVariations">An array of <see cref="T:HarmonyLib.ArgumentType" /></param>
		// Token: 0x06000076 RID: 118 RVA: 0x0000421C File Offset: 0x0000241C
		public HarmonyPatch(string methodName, Type[] argumentTypes, ArgumentType[] argumentVariations)
		{
			this.info.methodName = methodName;
			this.ParseSpecialArguments(argumentTypes, argumentVariations);
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="methodName">The name of the method, property or constructor to patch</param>
		/// <param name="methodType">The <see cref="T:HarmonyLib.MethodType" /></param>
		// Token: 0x06000077 RID: 119 RVA: 0x00004238 File Offset: 0x00002438
		public HarmonyPatch(string methodName, MethodType methodType)
		{
			this.info.methodName = methodName;
			this.info.methodType = new MethodType?(methodType);
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="methodType">The <see cref="T:HarmonyLib.MethodType" /></param>
		// Token: 0x06000078 RID: 120 RVA: 0x0000425D File Offset: 0x0000245D
		public HarmonyPatch(MethodType methodType)
		{
			this.info.methodType = new MethodType?(methodType);
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="methodType">The <see cref="T:HarmonyLib.MethodType" /></param>
		/// <param name="argumentTypes">An array of argument types to target overloads</param>
		// Token: 0x06000079 RID: 121 RVA: 0x00004276 File Offset: 0x00002476
		public HarmonyPatch(MethodType methodType, params Type[] argumentTypes)
		{
			this.info.methodType = new MethodType?(methodType);
			this.info.argumentTypes = argumentTypes;
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="methodType">The <see cref="T:HarmonyLib.MethodType" /></param>
		/// <param name="argumentTypes">An array of argument types to target overloads</param>
		/// <param name="argumentVariations">An array of <see cref="T:HarmonyLib.ArgumentType" /></param>
		// Token: 0x0600007A RID: 122 RVA: 0x0000429B File Offset: 0x0000249B
		public HarmonyPatch(MethodType methodType, Type[] argumentTypes, ArgumentType[] argumentVariations)
		{
			this.info.methodType = new MethodType?(methodType);
			this.ParseSpecialArguments(argumentTypes, argumentVariations);
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="argumentTypes">An array of argument types to target overloads</param>
		// Token: 0x0600007B RID: 123 RVA: 0x000042BC File Offset: 0x000024BC
		public HarmonyPatch(Type[] argumentTypes)
		{
			this.info.argumentTypes = argumentTypes;
		}

		/// <summary>An annotation that specifies a method, property or constructor to patch</summary>
		/// <param name="argumentTypes">An array of argument types to target overloads</param>
		/// <param name="argumentVariations">An array of <see cref="T:HarmonyLib.ArgumentType" /></param>
		// Token: 0x0600007C RID: 124 RVA: 0x000042D0 File Offset: 0x000024D0
		public HarmonyPatch(Type[] argumentTypes, ArgumentType[] argumentVariations)
		{
			this.ParseSpecialArguments(argumentTypes, argumentVariations);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000042E0 File Offset: 0x000024E0
		private void ParseSpecialArguments(Type[] argumentTypes, ArgumentType[] argumentVariations)
		{
			if (argumentVariations == null || argumentVariations.Length == 0)
			{
				this.info.argumentTypes = argumentTypes;
				return;
			}
			if (argumentTypes.Length < argumentVariations.Length)
			{
				throw new ArgumentException("argumentVariations contains more elements than argumentTypes", "argumentVariations");
			}
			List<Type> list = new List<Type>();
			for (int i = 0; i < argumentTypes.Length; i++)
			{
				Type type = argumentTypes[i];
				switch (argumentVariations[i])
				{
				case ArgumentType.Ref:
				case ArgumentType.Out:
					type = type.MakeByRefType();
					break;
				case ArgumentType.Pointer:
					type = type.MakePointerType();
					break;
				}
				list.Add(type);
			}
			this.info.argumentTypes = list.ToArray();
		}
	}
}
