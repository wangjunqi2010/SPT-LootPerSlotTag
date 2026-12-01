using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Threading;
using HarmonyLib.Tools;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.Utils;

namespace HarmonyLib
{
	/// <summary>A helper class for reflection related functions</summary>
	// Token: 0x02000046 RID: 70
	public static class AccessTools
	{
		/// <summary>Enumerates all assemblies in the current app domain, excluding visual studio assemblies</summary>
		/// <returns>An enumeration of <see cref="T:System.Reflection.Assembly" /></returns>
		// Token: 0x0600016C RID: 364 RVA: 0x00007AA1 File Offset: 0x00005CA1
		public static IEnumerable<Assembly> AllAssemblies()
		{
			return from a in AppDomain.CurrentDomain.GetAssemblies()
				where !a.FullName.StartsWith("Microsoft.VisualStudio")
				select a;
		}

		/// <summary>Gets a type by name. Prefers a full name with namespace but falls back to the first type matching the name otherwise</summary>
		/// <param name="name">The name</param>
		/// <returns>A type or null if not found</returns>
		// Token: 0x0600016D RID: 365 RVA: 0x00007AD4 File Offset: 0x00005CD4
		public static Type TypeByName(string name)
		{
			Type type = Type.GetType(name, false);
			if (type == null)
			{
				type = AccessTools.AllTypes().FirstOrDefault<Type>((Type t) => t.FullName == name);
			}
			if (type == null)
			{
				type = AccessTools.AllTypes().FirstOrDefault<Type>((Type t) => t.Name == name);
			}
			if (type == null)
			{
				Logger.Log(Logger.LogChannel.Warn, () => "AccessTools.TypeByName: Could not find type named " + name, false);
			}
			return type;
		}

		/// <summary>Gets all successfully loaded types from a given assembly</summary>
		/// <param name="assembly">The assembly</param>
		/// <returns>An array of types</returns>
		/// <remarks>
		///        This calls and returns <see cref="M:System.Reflection.Assembly.GetTypes" />, while catching any thrown <see cref="T:System.Reflection.ReflectionTypeLoadException" />.
		///        If such an exception is thrown, returns the successfully loaded types (<see cref="P:System.Reflection.ReflectionTypeLoadException.Types" />,
		///        filtered for non-null values).
		///        </remarks>
		// Token: 0x0600016E RID: 366 RVA: 0x00007B48 File Offset: 0x00005D48
		public static Type[] GetTypesFromAssembly(Assembly assembly)
		{
			Type[] array;
			try
			{
				array = assembly.GetTypes();
			}
			catch (ReflectionTypeLoadException ex)
			{
				ReflectionTypeLoadException ex2;
				ex = ex2;
				Logger.Log(Logger.LogChannel.Warn, () => string.Format("AccessTools.GetTypesFromAssembly: assembly {0} => {1}", assembly, ex), false);
				array = ex.Types.Where<Type>((Type type) => type != null).ToArray<Type>();
			}
			return array;
		}

		/// <summary>Enumerates all successfully loaded types in the current app domain, excluding visual studio assemblies</summary>
		/// <returns>An enumeration of all <see cref="T:System.Type" /> in all assemblies, excluding visual studio assemblies</returns>
		// Token: 0x0600016F RID: 367 RVA: 0x00007BD4 File Offset: 0x00005DD4
		public static IEnumerable<Type> AllTypes()
		{
			return AccessTools.AllAssemblies().SelectMany<Assembly, Type>((Assembly a) => AccessTools.GetTypesFromAssembly(a));
		}

		/// <summary>Applies a function going up the type hierarchy and stops at the first non-<c>null</c> result</summary>
		/// <typeparam name="T">Result type of func()</typeparam>
		/// <param name="type">The class/type to start with</param>
		/// <param name="func">The evaluation function returning T</param>
		/// <returns>The first non-<c>null</c> result, or <c>null</c> if no match</returns>
		/// <remarks>
		///        The type hierarchy of a class or value type (including struct) does NOT include implemented interfaces,
		///        and the type hierarchy of an interface is only itself (regardless of whether that interface implements other interfaces).
		///        The top-most type in the type hierarchy of all non-interface types (including value types) is <see cref="T:System.Object" />.
		///        </remarks>
		// Token: 0x06000170 RID: 368 RVA: 0x00007C00 File Offset: 0x00005E00
		public static T FindIncludingBaseTypes<T>(Type type, Func<Type, T> func) where T : class
		{
			T t;
			for (;;)
			{
				t = func(type);
				if (t != null)
				{
					break;
				}
				type = type.BaseType;
				if (type == null)
				{
					goto Block_1;
				}
			}
			return t;
			Block_1:
			return default(T);
		}

		/// <summary>Applies a function going into inner types and stops at the first non-<c>null</c> result</summary>
		/// <typeparam name="T">Generic type parameter</typeparam>
		/// <param name="type">The class/type to start with</param>
		/// <param name="func">The evaluation function returning T</param>
		/// <returns>The first non-<c>null</c> result, or <c>null</c> if no match</returns>
		// Token: 0x06000171 RID: 369 RVA: 0x00007C34 File Offset: 0x00005E34
		public static T FindIncludingInnerTypes<T>(Type type, Func<Type, T> func) where T : class
		{
			T t = func(type);
			if (t != null)
			{
				return t;
			}
			Type[] nestedTypes = type.GetNestedTypes(AccessTools.all);
			for (int i = 0; i < nestedTypes.Length; i++)
			{
				t = AccessTools.FindIncludingInnerTypes<T>(nestedTypes[i], func);
				if (t != null)
				{
					break;
				}
			}
			return t;
		}

		/// <summary>Gets the reflection information for a directly declared field</summary>
		/// <param name="type">The class/type where the field is defined</param>
		/// <param name="name">The name of the field</param>
		/// <returns>A field or null when type/name is null or when the field cannot be found</returns>
		// Token: 0x06000172 RID: 370 RVA: 0x00007C80 File Offset: 0x00005E80
		public static FieldInfo DeclaredField(Type type, string name)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.DeclaredField: type is null", false);
				return null;
			}
			if (name == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.DeclaredField: name is null", false);
				return null;
			}
			FieldInfo field = type.GetField(name, AccessTools.allDeclared);
			if (field == null)
			{
				Logger.Log(Logger.LogChannel.Warn, () => string.Format("AccessTools.DeclaredField: Could not find field for type {0} and name {1}", type, name), false);
			}
			return field;
		}

		/// <summary>Gets the reflection information for a field by searching the type and all its super types</summary>
		/// <param name="type">The class/type where the field is defined</param>
		/// <param name="name">The name of the field (case sensitive)</param>
		/// <returns>A field or null when type/name is null or when the field cannot be found</returns>
		// Token: 0x06000173 RID: 371 RVA: 0x00007CFC File Offset: 0x00005EFC
		public static FieldInfo Field(Type type, string name)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.Field: type is null", false);
				return null;
			}
			if (name == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.Field: name is null", false);
				return null;
			}
			FieldInfo fieldInfo = AccessTools.FindIncludingBaseTypes<FieldInfo>(type, (Type t) => t.GetField(name, AccessTools.all));
			if (fieldInfo == null)
			{
				Logger.Log(Logger.LogChannel.Warn, () => string.Format("AccessTools.Field: Could not find field for type {0} and name {1}", type, name), false);
			}
			return fieldInfo;
		}

		/// <summary>Gets the reflection information for a field</summary>
		/// <param name="type">The class/type where the field is declared</param>
		/// <param name="idx">The zero-based index of the field inside the class definition</param>
		/// <returns>A field or null when type is null or when the field cannot be found</returns>
		// Token: 0x06000174 RID: 372 RVA: 0x00007D78 File Offset: 0x00005F78
		public static FieldInfo DeclaredField(Type type, int idx)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.DeclaredField: type is null", false);
				return null;
			}
			FieldInfo fieldInfo = AccessTools.GetDeclaredFields(type).ElementAtOrDefault<FieldInfo>(idx);
			if (fieldInfo == null)
			{
				Logger.Log(Logger.LogChannel.Warn, () => string.Format("AccessTools.DeclaredField: Could not find field for type {0} and idx {1}", type, idx), false);
			}
			return fieldInfo;
		}

		/// <summary>Gets the reflection information for a directly declared property</summary>
		/// <param name="type">The class/type where the property is declared</param>
		/// <param name="name">The name of the property (case sensitive)</param>
		/// <returns>A property or null when type/name is null or when the property cannot be found</returns>
		// Token: 0x06000175 RID: 373 RVA: 0x00007DDC File Offset: 0x00005FDC
		public static PropertyInfo DeclaredProperty(Type type, string name)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.DeclaredProperty: type is null", false);
				return null;
			}
			if (name == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.DeclaredProperty: name is null", false);
				return null;
			}
			PropertyInfo property = type.GetProperty(name, AccessTools.allDeclared);
			if (property == null)
			{
				Logger.Log(Logger.LogChannel.Warn, () => string.Format("AccessTools.DeclaredProperty: Could not find property for type {0} and name {1}", type, name), false);
			}
			return property;
		}

		/// <summary>Gets the reflection information for the getter method of a directly declared property</summary>
		/// <param name="type">The class/type where the property is declared</param>
		/// <param name="name">The name of the property (case sensitive)</param>
		/// <returns>A method or null when type/name is null or when the property cannot be found</returns>
		// Token: 0x06000176 RID: 374 RVA: 0x00007E55 File Offset: 0x00006055
		public static MethodInfo DeclaredPropertyGetter(Type type, string name)
		{
			PropertyInfo propertyInfo = AccessTools.DeclaredProperty(type, name);
			if (propertyInfo == null)
			{
				return null;
			}
			return propertyInfo.GetGetMethod(true);
		}

		/// <summary>Gets the reflection information for the setter method of a directly declared property</summary>
		/// <param name="type">The class/type where the property is declared</param>
		/// <param name="name">The name of the property (case sensitive)</param>
		/// <returns>A method or null when type/name is null or when the property cannot be found</returns>
		// Token: 0x06000177 RID: 375 RVA: 0x00007E6A File Offset: 0x0000606A
		public static MethodInfo DeclaredPropertySetter(Type type, string name)
		{
			PropertyInfo propertyInfo = AccessTools.DeclaredProperty(type, name);
			if (propertyInfo == null)
			{
				return null;
			}
			return propertyInfo.GetSetMethod(true);
		}

		/// <summary>Gets the reflection information for a property by searching the type and all its super types</summary>
		/// <param name="type">The class/type</param>
		/// <param name="name">The name</param>
		/// <returns>A property or null when type/name is null or when the property cannot be found</returns>
		// Token: 0x06000178 RID: 376 RVA: 0x00007E80 File Offset: 0x00006080
		public static PropertyInfo Property(Type type, string name)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.Property: type is null", false);
				return null;
			}
			if (name == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.Property: name is null", false);
				return null;
			}
			PropertyInfo propertyInfo = AccessTools.FindIncludingBaseTypes<PropertyInfo>(type, (Type t) => t.GetProperty(name, AccessTools.all));
			if (propertyInfo == null)
			{
				Logger.Log(Logger.LogChannel.Warn, () => string.Format("AccessTools.Property: Could not find property for type {0} and name {1}", type, name), false);
			}
			return propertyInfo;
		}

		/// <summary>Gets the reflection information for the getter method of a property by searching the type and all its super types</summary>
		/// <param name="type">The class/type</param>
		/// <param name="name">The name</param>
		/// <returns>A method or null when type/name is null or when the property cannot be found</returns>
		// Token: 0x06000179 RID: 377 RVA: 0x00007EFA File Offset: 0x000060FA
		public static MethodInfo PropertyGetter(Type type, string name)
		{
			PropertyInfo propertyInfo = AccessTools.Property(type, name);
			if (propertyInfo == null)
			{
				return null;
			}
			return propertyInfo.GetGetMethod(true);
		}

		/// <summary>Gets the reflection information for the setter method of a property by searching the type and all its super types</summary>
		/// <param name="type">The class/type</param>
		/// <param name="name">The name</param>
		/// <returns>A method or null when type/name is null or when the property cannot be found</returns>
		// Token: 0x0600017A RID: 378 RVA: 0x00007F0F File Offset: 0x0000610F
		public static MethodInfo PropertySetter(Type type, string name)
		{
			PropertyInfo propertyInfo = AccessTools.Property(type, name);
			if (propertyInfo == null)
			{
				return null;
			}
			return propertyInfo.GetSetMethod(true);
		}

		/// <summary>Gets the reflection information for a directly declared method</summary>
		/// <param name="type">The class/type where the method is declared</param>
		/// <param name="name">The name of the method (case sensitive)</param>
		/// <param name="parameters">Optional parameters to target a specific overload of the method</param>
		/// <param name="generics">Optional list of types that define the generic version of the method</param>
		/// <returns>A method or null when type/name is null or when the method cannot be found</returns>
		// Token: 0x0600017B RID: 379 RVA: 0x00007F24 File Offset: 0x00006124
		public static MethodInfo DeclaredMethod(Type type, string name, Type[] parameters = null, Type[] generics = null)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.DeclaredMethod: type is null", false);
				return null;
			}
			if (name == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.DeclaredMethod: name is null", false);
				return null;
			}
			ParameterModifier[] array = new ParameterModifier[0];
			MethodInfo methodInfo;
			if (parameters == null)
			{
				methodInfo = type.GetMethod(name, AccessTools.allDeclared);
			}
			else
			{
				methodInfo = type.GetMethod(name, AccessTools.allDeclared, null, parameters, array);
			}
			if (methodInfo == null)
			{
				Logger.Log(Logger.LogChannel.Warn, delegate
				{
					string text = "AccessTools.DeclaredMethod: Could not find method for type {0} and name {1} and parameters {2}";
					object type2 = type;
					object name2 = name;
					Type[] parameters2 = parameters;
					return string.Format(text, type2, name2, (parameters2 != null) ? parameters2.Description() : null);
				}, false);
				return null;
			}
			if (generics != null)
			{
				methodInfo = methodInfo.MakeGenericMethod(generics);
			}
			return methodInfo;
		}

		/// <summary>Gets the reflection information for a method by searching the type and all its super types</summary>
		/// <param name="type">The class/type where the method is declared</param>
		/// <param name="name">The name of the method (case sensitive)</param>
		/// <param name="parameters">Optional parameters to target a specific overload of the method</param>
		/// <param name="generics">Optional list of types that define the generic version of the method</param>
		/// <returns>A method or null when type/name is null or when the method cannot be found</returns>
		// Token: 0x0600017C RID: 380 RVA: 0x00007FE4 File Offset: 0x000061E4
		public static MethodInfo Method(Type type, string name, Type[] parameters = null, Type[] generics = null)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.Method: type is null", false);
				return null;
			}
			if (name == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.Method: name is null", false);
				return null;
			}
			ParameterModifier[] modifiers = new ParameterModifier[0];
			MethodInfo methodInfo;
			if (parameters == null)
			{
				try
				{
					methodInfo = AccessTools.FindIncludingBaseTypes<MethodInfo>(type, (Type t) => t.GetMethod(name, AccessTools.all));
					goto IL_00C8;
				}
				catch (AmbiguousMatchException ex)
				{
					methodInfo = AccessTools.FindIncludingBaseTypes<MethodInfo>(type, (Type t) => t.GetMethod(name, AccessTools.all, null, new Type[0], modifiers));
					if (methodInfo == null)
					{
						throw new AmbiguousMatchException(string.Format("Ambiguous match in Harmony patch for {0}:{1}", type, name), ex);
					}
					goto IL_00C8;
				}
			}
			methodInfo = AccessTools.FindIncludingBaseTypes<MethodInfo>(type, (Type t) => t.GetMethod(name, AccessTools.all, null, parameters, modifiers));
			IL_00C8:
			if (methodInfo == null)
			{
				Logger.Log(Logger.LogChannel.Warn, delegate
				{
					string text = "AccessTools.Method: Could not find method for type {0} and name {1} and parameters {2}";
					object type2 = type;
					object name2 = name;
					Type[] parameters2 = parameters;
					return string.Format(text, type2, name2, (parameters2 != null) ? parameters2.Description() : null);
				}, false);
				return null;
			}
			if (generics != null)
			{
				methodInfo = methodInfo.MakeGenericMethod(generics);
			}
			return methodInfo;
		}

		/// <summary>Gets the reflection information for a method by searching the type and all its super types</summary>
		/// <param name="typeColonMethodname">The target method in the form <c>TypeFullName:MethodName</c>, where the type name matches a form recognized by <a href="https://docs.microsoft.com/en-us/dotnet/api/system.type.gettype">Type.GetType</a> like <c>Some.Namespace.Type</c>.</param>
		/// <param name="parameters">Optional parameters to target a specific overload of the method</param>
		/// <param name="generics">Optional list of types that define the generic version of the method</param>
		/// <returns>A method or null when type/name is null or when the method cannot be found</returns>
		// Token: 0x0600017D RID: 381 RVA: 0x000080F0 File Offset: 0x000062F0
		public static MethodInfo Method(string typeColonMethodname, Type[] parameters = null, Type[] generics = null)
		{
			if (typeColonMethodname == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.Method: typeColonMethodname is null", false);
				return null;
			}
			string[] array = typeColonMethodname.Split(new char[] { ':' });
			if (array.Length != 2)
			{
				throw new ArgumentException("Method must be specified as 'Namespace.Type1.Type2:MethodName", "typeColonMethodname");
			}
			return AccessTools.DeclaredMethod(AccessTools.TypeByName(array[0]), array[1], parameters, generics);
		}

		/// <summary>Gets <see cref="M:System.Collections.IEnumerator.MoveNext" /> method of an enumerator method.</summary>
		/// <param name="enumerator">Enumerator method from which to get its <see cref="M:System.Collections.IEnumerator.MoveNext" />
		/// </param>
		/// <returns>
		///   <see cref="M:System.Collections.IEnumerator.MoveNext" /> of the enumerator or <b>null</b> if no valid enumerator is detected</returns>
		// Token: 0x0600017E RID: 382 RVA: 0x00008148 File Offset: 0x00006348
		public static MethodInfo EnumeratorMoveNext(MethodBase enumerator)
		{
			AccessTools.<>c__DisplayClass20_0 CS$<>8__locals1 = new AccessTools.<>c__DisplayClass20_0();
			CS$<>8__locals1.enumerator = enumerator;
			if (CS$<>8__locals1.enumerator == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "EnumeratorMoveNext.Method: enumerator is null", false);
				return null;
			}
			ILContext ilcontext = new ILContext(new DynamicMethodDefinition(CS$<>8__locals1.enumerator).Definition);
			ILCursor ilcursor = new ILCursor(ilcontext);
			if (ilcontext.Method.ReturnType.Name.StartsWith("UniTask"))
			{
				AccessTools.<>c__DisplayClass20_1 CS$<>8__locals2 = new AccessTools.<>c__DisplayClass20_1();
				CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
				AccessTools.<>c__DisplayClass20_1 CS$<>8__locals3 = CS$<>8__locals2;
				VariableDefinition variableDefinition = ilcontext.Body.Variables.FirstOrDefault<VariableDefinition>();
				CS$<>8__locals3.firstVar = ((variableDefinition != null) ? variableDefinition.VariableType : null);
				if (CS$<>8__locals2.firstVar != null && !CS$<>8__locals2.firstVar.Name.Contains(CS$<>8__locals2.CS$<>8__locals1.enumerator.Name))
				{
					Logger.Log(Logger.LogChannel.Warn, () => "EnumeratorMoveNext.Method: Unexpected type name " + CS$<>8__locals2.firstVar.Name + ", should contain " + CS$<>8__locals2.CS$<>8__locals1.enumerator.Name, false);
					return null;
				}
				CS$<>8__locals2.CS$<>8__locals1.enumeratorType = CS$<>8__locals2.firstVar.ResolveReflection();
			}
			else
			{
				MethodReference enumeratorCtor = null;
				ilcursor.GotoNext(new Func<Instruction, bool>[]
				{
					(Instruction i) => i.MatchNewobj(out enumeratorCtor)
				});
				if (enumeratorCtor == null)
				{
					Logger.Log(Logger.LogChannel.Warn, () => "EnumeratorMoveNext.Method: " + CS$<>8__locals1.enumerator.FullDescription() + " does not create enumerators", false);
					return null;
				}
				if (enumeratorCtor.Name != ".ctor")
				{
					Logger.Log(Logger.LogChannel.Warn, () => string.Concat(new string[]
					{
						"EnumeratorMoveNext.Method: ",
						CS$<>8__locals1.enumerator.FullDescription(),
						" does not create an enumerator (got ",
						enumeratorCtor.GetID(null, null, true, true),
						")"
					}), false);
					return null;
				}
				CS$<>8__locals1.enumeratorType = enumeratorCtor.DeclaringType.ResolveReflection();
			}
			MethodInfo methodInfo = AccessTools.Method(CS$<>8__locals1.enumeratorType, "MoveNext", null, null);
			if (methodInfo == null)
			{
				Logger.Log(Logger.LogChannel.Warn, () => string.Concat(new string[]
				{
					"EnumeratorMoveNext.Method: ",
					CS$<>8__locals1.enumerator.FullDescription(),
					" creates an object ",
					CS$<>8__locals1.enumeratorType.FullDescription(),
					" but it doesn't have MoveNext"
				}), false);
				return null;
			}
			return methodInfo;
		}

		/// <summary>Gets the names of all method that are declared in a type</summary>
		/// <param name="type">The declaring class/type</param>
		/// <returns>A list of method names</returns>
		// Token: 0x0600017F RID: 383 RVA: 0x00008318 File Offset: 0x00006518
		public static List<string> GetMethodNames(Type type)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.GetMethodNames: type is null", false);
				return new List<string>();
			}
			return (from m in AccessTools.GetDeclaredMethods(type)
				select m.Name).ToList<string>();
		}

		/// <summary>Gets the names of all method that are declared in the type of the instance</summary>
		/// <param name="instance">An instance of the type to search in</param>
		/// <returns>A list of method names</returns>
		// Token: 0x06000180 RID: 384 RVA: 0x00008369 File Offset: 0x00006569
		public static List<string> GetMethodNames(object instance)
		{
			if (instance == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.GetMethodNames: instance is null", false);
				return new List<string>();
			}
			return AccessTools.GetMethodNames(instance.GetType());
		}

		/// <summary>Gets the names of all fields that are declared in a type</summary>
		/// <param name="type">The declaring class/type</param>
		/// <returns>A list of field names</returns>
		// Token: 0x06000181 RID: 385 RVA: 0x0000838C File Offset: 0x0000658C
		public static List<string> GetFieldNames(Type type)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.GetFieldNames: type is null", false);
				return new List<string>();
			}
			return (from f in AccessTools.GetDeclaredFields(type)
				select f.Name).ToList<string>();
		}

		/// <summary>Gets the names of all fields that are declared in the type of the instance</summary>
		/// <param name="instance">An instance of the type to search in</param>
		/// <returns>A list of field names</returns>
		// Token: 0x06000182 RID: 386 RVA: 0x000083DD File Offset: 0x000065DD
		public static List<string> GetFieldNames(object instance)
		{
			if (instance == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.GetFieldNames: instance is null", false);
				return new List<string>();
			}
			return AccessTools.GetFieldNames(instance.GetType());
		}

		/// <summary>Gets the names of all properties that are declared in a type</summary>
		/// <param name="type">The declaring class/type</param>
		/// <returns>A list of property names</returns>
		// Token: 0x06000183 RID: 387 RVA: 0x00008400 File Offset: 0x00006600
		public static List<string> GetPropertyNames(Type type)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.GetPropertyNames: type is null", false);
				return new List<string>();
			}
			return (from f in AccessTools.GetDeclaredProperties(type)
				select f.Name).ToList<string>();
		}

		/// <summary>Gets the names of all properties that are declared in the type of the instance</summary>
		/// <param name="instance">An instance of the type to search in</param>
		/// <returns>A list of property names</returns>
		// Token: 0x06000184 RID: 388 RVA: 0x00008451 File Offset: 0x00006651
		public static List<string> GetPropertyNames(object instance)
		{
			if (instance == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.GetPropertyNames: instance is null", false);
				return new List<string>();
			}
			return AccessTools.GetPropertyNames(instance.GetType());
		}

		/// <summary>Gets the type of any class member of</summary>
		/// <param name="member">A member</param>
		/// <returns>The class/type of this member</returns>
		// Token: 0x06000185 RID: 389 RVA: 0x00008474 File Offset: 0x00006674
		public static Type GetUnderlyingType(this MemberInfo member)
		{
			MemberTypes memberType = member.MemberType;
			if (memberType <= MemberTypes.Field)
			{
				if (memberType == MemberTypes.Event)
				{
					return ((EventInfo)member).EventHandlerType;
				}
				if (memberType == MemberTypes.Field)
				{
					return ((FieldInfo)member).FieldType;
				}
			}
			else
			{
				if (memberType == MemberTypes.Method)
				{
					return ((MethodInfo)member).ReturnType;
				}
				if (memberType == MemberTypes.Property)
				{
					return ((PropertyInfo)member).PropertyType;
				}
			}
			throw new ArgumentException("Member must be of type EventInfo, FieldInfo, MethodInfo, or PropertyInfo");
		}

		/// <summary>Test if a class member is actually an concrete implementation</summary>
		/// <param name="member">A member</param>
		/// <returns>True if the member is a declared</returns>
		// Token: 0x06000186 RID: 390 RVA: 0x000084E5 File Offset: 0x000066E5
		public static bool IsDeclaredMember<T>(this T member) where T : MemberInfo
		{
			return member.DeclaringType == member.ReflectedType;
		}

		/// <summary>Gets the real implementation of a class member</summary>
		/// <param name="member">A member</param>
		/// <returns>The member itself if its declared. Otherwise the member that is actually implemented in some base type</returns>
		// Token: 0x06000187 RID: 391 RVA: 0x00008500 File Offset: 0x00006700
		public static T GetDeclaredMember<T>(this T member) where T : MemberInfo
		{
			if (member.DeclaringType == null || member.IsDeclaredMember<T>())
			{
				return member;
			}
			int metadataToken = member.MetadataToken;
			Type declaringType = member.DeclaringType;
			foreach (MemberInfo memberInfo in ((declaringType != null) ? declaringType.GetMembers(AccessTools.all) : null) ?? new MemberInfo[0])
			{
				if (memberInfo.MetadataToken == metadataToken)
				{
					return (T)((object)memberInfo);
				}
			}
			return member;
		}

		/// <summary>Gets the reflection information for a directly declared constructor</summary>
		/// <param name="type">The class/type where the constructor is declared</param>
		/// <param name="parameters">Optional parameters to target a specific overload of the constructor</param>
		/// <param name="searchForStatic">Optional parameters to only consider static constructors</param>
		/// <returns>A constructor info or null when type is null or when the constructor cannot be found</returns>
		// Token: 0x06000188 RID: 392 RVA: 0x0000857C File Offset: 0x0000677C
		public static ConstructorInfo DeclaredConstructor(Type type, Type[] parameters = null, bool searchForStatic = false)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.DeclaredConstructor: type is null", false);
				return null;
			}
			if (parameters == null)
			{
				parameters = new Type[0];
			}
			BindingFlags bindingFlags = (searchForStatic ? (AccessTools.allDeclared & ~BindingFlags.Instance) : (AccessTools.allDeclared & ~BindingFlags.Static));
			return type.GetConstructor(bindingFlags, null, parameters, new ParameterModifier[0]);
		}

		/// <summary>Gets the reflection information for a constructor by searching the type and all its super types</summary>
		/// <param name="type">The class/type where the constructor is declared</param>
		/// <param name="parameters">Optional parameters to target a specific overload of the method</param>
		/// <param name="searchForStatic">Optional parameters to only consider static constructors</param>
		/// <returns>A constructor info or null when type is null or when the method cannot be found</returns>
		// Token: 0x06000189 RID: 393 RVA: 0x000085CC File Offset: 0x000067CC
		public static ConstructorInfo Constructor(Type type, Type[] parameters = null, bool searchForStatic = false)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.ConstructorInfo: type is null", false);
				return null;
			}
			if (parameters == null)
			{
				parameters = new Type[0];
			}
			BindingFlags flags = (searchForStatic ? (AccessTools.all & ~BindingFlags.Instance) : (AccessTools.all & ~BindingFlags.Static));
			return AccessTools.FindIncludingBaseTypes<ConstructorInfo>(type, (Type t) => t.GetConstructor(flags, null, parameters, new ParameterModifier[0]));
		}

		/// <summary>Gets reflection information for all declared constructors</summary>
		/// <param name="type">The class/type where the constructors are declared</param>
		/// <param name="searchForStatic">Optional parameters to only consider static constructors</param>
		/// <returns>A list of constructor infos</returns>
		// Token: 0x0600018A RID: 394 RVA: 0x00008638 File Offset: 0x00006838
		public static List<ConstructorInfo> GetDeclaredConstructors(Type type, bool? searchForStatic = null)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.GetDeclaredConstructors: type is null", false);
				return new List<ConstructorInfo>();
			}
			BindingFlags bindingFlags = AccessTools.allDeclared;
			if (searchForStatic != null)
			{
				bindingFlags = (searchForStatic.Value ? (bindingFlags & ~BindingFlags.Instance) : (bindingFlags & ~BindingFlags.Static));
			}
			return (from method in type.GetConstructors(bindingFlags)
				where method.DeclaringType == type
				select method).ToList<ConstructorInfo>();
		}

		/// <summary>Gets reflection information for all declared methods</summary>
		/// <param name="type">The class/type where the methods are declared</param>
		/// <returns>A list of methods</returns>
		// Token: 0x0600018B RID: 395 RVA: 0x000086B1 File Offset: 0x000068B1
		public static List<MethodInfo> GetDeclaredMethods(Type type)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.GetDeclaredMethods: type is null", false);
				return new List<MethodInfo>();
			}
			return type.GetMethods(AccessTools.allDeclared).ToList<MethodInfo>();
		}

		/// <summary>Gets reflection information for all declared properties</summary>
		/// <param name="type">The class/type where the properties are declared</param>
		/// <returns>A list of properties</returns>
		// Token: 0x0600018C RID: 396 RVA: 0x000086D8 File Offset: 0x000068D8
		public static List<PropertyInfo> GetDeclaredProperties(Type type)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.GetDeclaredProperties: type is null", false);
				return new List<PropertyInfo>();
			}
			return type.GetProperties(AccessTools.allDeclared).ToList<PropertyInfo>();
		}

		/// <summary>Gets reflection information for all declared fields</summary>
		/// <param name="type">The class/type where the fields are declared</param>
		/// <returns>A list of fields</returns>
		// Token: 0x0600018D RID: 397 RVA: 0x000086FF File Offset: 0x000068FF
		public static List<FieldInfo> GetDeclaredFields(Type type)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.GetDeclaredFields: type is null", false);
				return new List<FieldInfo>();
			}
			return type.GetFields(AccessTools.allDeclared).ToList<FieldInfo>();
		}

		/// <summary>Gets the return type of a method or constructor</summary>
		/// <param name="methodOrConstructor">The method/constructor</param>
		/// <returns>The return type</returns>
		// Token: 0x0600018E RID: 398 RVA: 0x00008726 File Offset: 0x00006926
		public static Type GetReturnedType(MethodBase methodOrConstructor)
		{
			if (methodOrConstructor == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.GetReturnedType: methodOrConstructor is null", false);
				return null;
			}
			if (methodOrConstructor is ConstructorInfo)
			{
				return typeof(void);
			}
			return ((MethodInfo)methodOrConstructor).ReturnType;
		}

		/// <summary>Given a type, returns the first inner type matching a recursive search by name</summary>
		/// <param name="type">The class/type to start searching at</param>
		/// <param name="name">The name of the inner type (case sensitive)</param>
		/// <returns>The inner type or null if type/name is null or if a type with that name cannot be found</returns>
		// Token: 0x0600018F RID: 399 RVA: 0x00008758 File Offset: 0x00006958
		public static Type Inner(Type type, string name)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.Inner: type is null", false);
				return null;
			}
			if (name == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.Inner: name is null", false);
				return null;
			}
			return AccessTools.FindIncludingBaseTypes<Type>(type, (Type t) => t.GetNestedType(name, AccessTools.all));
		}

		/// <summary>Given a type, returns the first inner type matching a recursive search with a predicate</summary>
		/// <param name="type">The class/type to start searching at</param>
		/// <param name="predicate">The predicate to search with</param>
		/// <returns>The inner type or null if type/predicate is null or if a type with that name cannot be found</returns>
		// Token: 0x06000190 RID: 400 RVA: 0x000087AC File Offset: 0x000069AC
		public static Type FirstInner(Type type, Func<Type, bool> predicate)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.FirstInner: type is null", false);
				return null;
			}
			if (predicate == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.FirstInner: predicate is null", false);
				return null;
			}
			return type.GetNestedTypes(AccessTools.all).FirstOrDefault<Type>((Type subType) => predicate(subType));
		}

		/// <summary>Given a type, returns the first method matching a predicate</summary>
		/// <param name="type">The class/type to start searching at</param>
		/// <param name="predicate">The predicate to search with</param>
		/// <returns>The method or null if type/predicate is null or if a type with that name cannot be found</returns>
		// Token: 0x06000191 RID: 401 RVA: 0x0000880C File Offset: 0x00006A0C
		public static MethodInfo FirstMethod(Type type, Func<MethodInfo, bool> predicate)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.FirstMethod: type is null", false);
				return null;
			}
			if (predicate == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.FirstMethod: predicate is null", false);
				return null;
			}
			return type.GetMethods(AccessTools.allDeclared).FirstOrDefault<MethodInfo>((MethodInfo method) => predicate(method));
		}

		/// <summary>Given a type, returns the first constructor matching a predicate</summary>
		/// <param name="type">The class/type to start searching at</param>
		/// <param name="predicate">The predicate to search with</param>
		/// <returns>The constructor info or null if type/predicate is null or if a type with that name cannot be found</returns>
		// Token: 0x06000192 RID: 402 RVA: 0x0000886C File Offset: 0x00006A6C
		public static ConstructorInfo FirstConstructor(Type type, Func<ConstructorInfo, bool> predicate)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.FirstConstructor: type is null", false);
				return null;
			}
			if (predicate == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.FirstConstructor: predicate is null", false);
				return null;
			}
			return type.GetConstructors(AccessTools.allDeclared).FirstOrDefault<ConstructorInfo>((ConstructorInfo constructor) => predicate(constructor));
		}

		/// <summary>Given a type, returns the first property matching a predicate</summary>
		/// <param name="type">The class/type to start searching at</param>
		/// <param name="predicate">The predicate to search with</param>
		/// <returns>The property or null if type/predicate is null or if a type with that name cannot be found</returns>
		// Token: 0x06000193 RID: 403 RVA: 0x000088CC File Offset: 0x00006ACC
		public static PropertyInfo FirstProperty(Type type, Func<PropertyInfo, bool> predicate)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.FirstProperty: type is null", false);
				return null;
			}
			if (predicate == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.FirstProperty: predicate is null", false);
				return null;
			}
			return type.GetProperties(AccessTools.allDeclared).FirstOrDefault<PropertyInfo>((PropertyInfo property) => predicate(property));
		}

		/// <summary>Returns an array containing the type of each object in the given array</summary>
		/// <param name="parameters">An array of objects</param>
		/// <returns>An array of types or an empty array if parameters is null (if an object is null, the type for it will be object)</returns>
		// Token: 0x06000194 RID: 404 RVA: 0x00008929 File Offset: 0x00006B29
		public static Type[] GetTypes(object[] parameters)
		{
			if (parameters == null)
			{
				return new Type[0];
			}
			return parameters.Select<object, Type>(delegate(object p)
			{
				if (p != null)
				{
					return p.GetType();
				}
				return typeof(object);
			}).ToArray<Type>();
		}

		/// <summary>Creates an array of input parameters for a given method and a given set of potential inputs</summary>
		/// <param name="method">The method/constructor you are planing to call</param>
		/// <param name="inputs"> The possible input parameters in any order</param>
		/// <returns>An object array matching the method signature</returns>
		// Token: 0x06000195 RID: 405 RVA: 0x00008960 File Offset: 0x00006B60
		public static object[] ActualParameters(MethodBase method, object[] inputs)
		{
			List<Type> inputTypes = inputs.Select<object, Type>(delegate(object obj)
			{
				if (obj == null)
				{
					return null;
				}
				return obj.GetType();
			}).ToList<Type>();
			return (from p in method.GetParameters()
				select p.ParameterType).Select<Type, object>(delegate(Type pType)
			{
				int num = inputTypes.FindIndex((Type inType) => inType != null && pType.IsAssignableFrom(inType));
				if (num >= 0)
				{
					return inputs[num];
				}
				return AccessTools.GetDefaultValue(pType);
			}).ToArray<object>();
		}

		/// <summary>Creates a field reference delegate for an instance field of a class</summary>
		/// <typeparam name="T">The class that defines the instance field, or derived class of this type</typeparam>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="fieldName">The name of the field</param>
		/// <returns>A readable/assignable <see cref="T:HarmonyLib.AccessTools.FieldRef`2" /> delegate</returns>
		/// <remarks>
		///   <para>
		///        For backwards compatibility, there is no class constraint on <typeparamref name="T" />.
		///        Instead, the non-value-type check is done at runtime within the method.
		///        </para>
		/// </remarks>
		// Token: 0x06000196 RID: 406 RVA: 0x000089F0 File Offset: 0x00006BF0
		public static AccessTools.FieldRef<T, F> FieldRefAccess<T, F>(string fieldName)
		{
			if (fieldName == null)
			{
				throw new ArgumentNullException("fieldName");
			}
			AccessTools.FieldRef<T, F> fieldRef;
			try
			{
				Type typeFromHandle = typeof(T);
				if (typeFromHandle.IsValueType)
				{
					throw new ArgumentException("T (FieldRefAccess instance type) must not be a value type");
				}
				fieldRef = AccessTools.FieldRefAccessInternal<T, F>(AccessTools.GetInstanceField(typeFromHandle, fieldName), false);
			}
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("FieldRefAccess<{0}, {1}> for {2} caused an exception", typeof(T), typeof(F), fieldName), ex);
			}
			return fieldRef;
		}

		/// <summary>Creates an instance field reference for a specific instance of a class</summary>
		/// <typeparam name="T">The class that defines the instance field, or derived class of this type</typeparam>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="instance">The instance</param>
		/// <param name="fieldName">The name of the field</param>
		/// <returns>A readable/assignable reference to the field</returns>
		/// <remarks>
		///   <para>
		///        This method is meant for one-off access to a field's value for a single instance.
		///        If you need to access a field's value for potentially multiple instances, use <see cref="M:HarmonyLib.AccessTools.FieldRefAccess``2(System.String)" /> instead.
		///        <c>FieldRefAccess&lt;T, F&gt;(instance, fieldName)</c> is functionally equivalent to <c>FieldRefAccess&lt;T, F&gt;(fieldName)(instance)</c>.
		///        </para>
		///   <para>
		///        For backwards compatibility, there is no class constraint on <typeparamref name="T" />.
		///        Instead, the non-value-type check is done at runtime within the method.
		///        </para>
		/// </remarks>
		// Token: 0x06000197 RID: 407 RVA: 0x00008A70 File Offset: 0x00006C70
		public static ref F FieldRefAccess<T, F>(T instance, string fieldName)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			if (fieldName == null)
			{
				throw new ArgumentNullException("fieldName");
			}
			ref F ptr;
			try
			{
				Type typeFromHandle = typeof(T);
				if (typeFromHandle.IsValueType)
				{
					throw new ArgumentException("T (FieldRefAccess instance type) must not be a value type");
				}
				ptr = AccessTools.FieldRefAccessInternal<T, F>(AccessTools.GetInstanceField(typeFromHandle, fieldName), false)(instance);
			}
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("FieldRefAccess<{0}, {1}> for {2}, {3} caused an exception", new object[]
				{
					typeof(T),
					typeof(F),
					instance,
					fieldName
				}), ex);
			}
			return ref ptr;
		}

		/// <summary>Creates a field reference delegate for an instance field of a class or static field (NOT an instance field of a struct)</summary>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="type">
		///        The type that defines the field, or derived class of this type; must not be a struct type unless the field is static
		///        </param>
		/// <param name="fieldName">The name of the field</param>
		/// <returns>
		///        A readable/assignable <see cref="T:HarmonyLib.AccessTools.FieldRef`2" /> delegate with <c>T=object</c>
		///        (for static fields, the <c>instance</c> delegate parameter is ignored)
		///        </returns>
		/// <remarks>
		///   <para>
		///        This method is meant for cases where the given type is only known at runtime and thus can't be used as a type parameter <c>T</c>
		///        in e.g. <see cref="M:HarmonyLib.AccessTools.FieldRefAccess``2(System.String)" />.
		///        </para>
		///   <para>
		///        This method supports static fields, even those defined in structs, for legacy reasons.
		///        Consider using <see cref="M:HarmonyLib.AccessTools.StaticFieldRefAccess``1(System.Type,System.String)" /> (and other overloads) instead for static fields.
		///        </para>
		/// </remarks>
		// Token: 0x06000198 RID: 408 RVA: 0x00008B24 File Offset: 0x00006D24
		public static AccessTools.FieldRef<object, F> FieldRefAccess<F>(Type type, string fieldName)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (fieldName == null)
			{
				throw new ArgumentNullException("fieldName");
			}
			AccessTools.FieldRef<object, F> fieldRef;
			try
			{
				FieldInfo fieldInfo = AccessTools.Field(type, fieldName);
				if (fieldInfo == null)
				{
					throw new MissingFieldException(type.Name, fieldName);
				}
				if (!fieldInfo.IsStatic)
				{
					Type declaringType = fieldInfo.DeclaringType;
					if (declaringType != null && declaringType.IsValueType)
					{
						throw new ArgumentException("Either FieldDeclaringType must be a class or field must be static");
					}
				}
				fieldRef = AccessTools.FieldRefAccessInternal<object, F>(fieldInfo, true);
			}
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("FieldRefAccess<{0}> for {1}, {2} caused an exception", typeof(F), type, fieldName), ex);
			}
			return fieldRef;
		}

		/// <summary>Creates a field reference delegate for an instance field of a class or static field (NOT an instance field of a struct)</summary>
		/// <typeparam name="T">
		///        An arbitrary type if the field is static; otherwise the class that defines the field, or a parent class (including <see cref="T:System.Object" />),
		///        implemented interface, or derived class of this type ("<c>instanceOfT is FieldDeclaringType</c>" must be possible)
		///        </typeparam>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="fieldInfo">The field</param>
		/// <returns>A readable/assignable <see cref="T:HarmonyLib.AccessTools.FieldRef`2" /> delegate</returns>
		/// <remarks>
		///   <para>
		///        This method is meant for cases where the field has already been obtained, avoiding the field searching cost in
		///        e.g. <see cref="M:HarmonyLib.AccessTools.FieldRefAccess``2(System.String)" />.
		///        </para>
		///   <para>
		///        This method supports static fields, even those defined in structs, for legacy reasons.
		///        For such static fields, <typeparamref name="T" /> is effectively ignored.
		///        Consider using <see cref="M:HarmonyLib.AccessTools.StaticFieldRefAccess``2(System.Reflection.FieldInfo)" /> (and other overloads) instead for static fields.
		///        </para>
		///   <para>
		///        For backwards compatibility, there is no class constraint on <typeparamref name="T" />.
		///        Instead, the non-value-type check is done at runtime within the method.
		///        </para>
		/// </remarks>
		// Token: 0x06000199 RID: 409 RVA: 0x00008BC4 File Offset: 0x00006DC4
		public static AccessTools.FieldRef<T, F> FieldRefAccess<T, F>(FieldInfo fieldInfo)
		{
			if (fieldInfo == null)
			{
				throw new ArgumentNullException("fieldInfo");
			}
			AccessTools.FieldRef<T, F> fieldRef;
			try
			{
				Type typeFromHandle = typeof(T);
				if (typeFromHandle.IsValueType)
				{
					throw new ArgumentException("T (FieldRefAccess instance type) must not be a value type");
				}
				bool flag = false;
				if (!fieldInfo.IsStatic)
				{
					Type declaringType = fieldInfo.DeclaringType;
					if (declaringType != null)
					{
						if (declaringType.IsValueType)
						{
							throw new ArgumentException("Either FieldDeclaringType must be a class or field must be static");
						}
						flag = AccessTools.FieldRefNeedsClasscast(typeFromHandle, declaringType);
					}
				}
				fieldRef = AccessTools.FieldRefAccessInternal<T, F>(fieldInfo, flag);
			}
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("FieldRefAccess<{0}, {1}> for {2} caused an exception", typeof(T), typeof(F), fieldInfo), ex);
			}
			return fieldRef;
		}

		/// <summary>Creates a field reference for an instance field of a class</summary>
		/// <typeparam name="T">
		///        The type that defines the field; or a parent class (including <see cref="T:System.Object" />), implemented interface, or derived class of this type
		///        ("<c>instanceOfT is FieldDeclaringType</c>" must be possible)
		///        </typeparam>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="instance">The instance</param>
		/// <param name="fieldInfo">The field</param>
		/// <returns>A readable/assignable reference to the field</returns>
		/// <remarks>
		///   <para>
		///        This method is meant for one-off access to a field's value for a single instance and where the field has already been obtained.
		///        If you need to access a field's value for potentially multiple instances, use <see cref="M:HarmonyLib.AccessTools.FieldRefAccess``2(System.Reflection.FieldInfo)" /> instead.
		///        <c>FieldRefAccess&lt;T, F&gt;(instance, fieldInfo)</c> is functionally equivalent to <c>FieldRefAccess&lt;T, F&gt;(fieldInfo)(instance)</c>.
		///        </para>
		///   <para>
		///        For backwards compatibility, there is no class constraint on <typeparamref name="T" />.
		///        Instead, the non-value-type check is done at runtime within the method.
		///        </para>
		/// </remarks>
		// Token: 0x0600019A RID: 410 RVA: 0x00008C74 File Offset: 0x00006E74
		public static ref F FieldRefAccess<T, F>(T instance, FieldInfo fieldInfo)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			if (fieldInfo == null)
			{
				throw new ArgumentNullException("fieldInfo");
			}
			ref F ptr;
			try
			{
				Type typeFromHandle = typeof(T);
				if (typeFromHandle.IsValueType)
				{
					throw new ArgumentException("T (FieldRefAccess instance type) must not be a value type");
				}
				if (fieldInfo.IsStatic)
				{
					throw new ArgumentException("Field must not be static");
				}
				bool flag = false;
				Type declaringType = fieldInfo.DeclaringType;
				if (declaringType != null)
				{
					if (declaringType.IsValueType)
					{
						throw new ArgumentException("FieldDeclaringType must be a class");
					}
					flag = AccessTools.FieldRefNeedsClasscast(typeFromHandle, declaringType);
				}
				ptr = AccessTools.FieldRefAccessInternal<T, F>(fieldInfo, flag)(instance);
			}
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("FieldRefAccess<{0}, {1}> for {2}, {3} caused an exception", new object[]
				{
					typeof(T),
					typeof(F),
					instance,
					fieldInfo
				}), ex);
			}
			return ref ptr;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00008D60 File Offset: 0x00006F60
		private static AccessTools.FieldRef<T, F> FieldRefAccessInternal<T, F>(FieldInfo fieldInfo, bool needCastclass)
		{
			AccessTools.ValidateFieldType<F>(fieldInfo);
			Type typeFromHandle = typeof(T);
			Type declaringType = fieldInfo.DeclaringType;
			DynamicMethodDefinition dynamicMethodDefinition = new DynamicMethodDefinition("__refget_" + typeFromHandle.Name + "_fi_" + fieldInfo.Name, typeof(F).MakeByRefType(), new Type[] { typeFromHandle });
			ILGenerator ilgenerator = dynamicMethodDefinition.GetILGenerator();
			if (fieldInfo.IsStatic)
			{
				ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Ldsflda, fieldInfo);
			}
			else
			{
				ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Ldarg_0);
				if (needCastclass)
				{
					ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Castclass, declaringType);
				}
				ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Ldflda, fieldInfo);
			}
			ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Ret);
			return (AccessTools.FieldRef<T, F>)dynamicMethodDefinition.Generate().CreateDelegate(typeof(AccessTools.FieldRef<T, F>));
		}

		/// <summary>Creates a field reference delegate for an instance field of a struct</summary>
		/// <typeparam name="T">The struct that defines the instance field</typeparam>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="fieldName">The name of the field</param>
		/// <returns>A readable/assignable <see cref="T:HarmonyLib.AccessTools.StructFieldRef`2" /> delegate</returns>
		// Token: 0x0600019C RID: 412 RVA: 0x00008E28 File Offset: 0x00007028
		public static AccessTools.StructFieldRef<T, F> StructFieldRefAccess<T, F>(string fieldName) where T : struct
		{
			if (fieldName == null)
			{
				throw new ArgumentNullException("fieldName");
			}
			AccessTools.StructFieldRef<T, F> structFieldRef;
			try
			{
				structFieldRef = AccessTools.StructFieldRefAccessInternal<T, F>(AccessTools.GetInstanceField(typeof(T), fieldName));
			}
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("StructFieldRefAccess<{0}, {1}> for {2} caused an exception", typeof(T), typeof(F), fieldName), ex);
			}
			return structFieldRef;
		}

		/// <summary>Creates an instance field reference for a specific instance of a struct</summary>
		/// <typeparam name="T">The struct that defines the instance field</typeparam>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="instance">The instance</param>
		/// <param name="fieldName">The name of the field</param>
		/// <returns>A readable/assignable reference to the field</returns>
		/// <remarks>
		///   <para>
		///        This method is meant for one-off access to a field's value for a single instance.
		///        If you need to access a field's value for potentially multiple instances, use <see cref="M:HarmonyLib.AccessTools.StructFieldRefAccess``2(System.String)" /> instead.
		///        <c>StructFieldRefAccess&lt;T, F&gt;(ref instance, fieldName)</c> is functionally equivalent to <c>StructFieldRefAccess&lt;T, F&gt;(fieldName)(ref instance)</c>.
		///        </para>
		/// </remarks>
		// Token: 0x0600019D RID: 413 RVA: 0x00008E94 File Offset: 0x00007094
		public static ref F StructFieldRefAccess<T, F>(ref T instance, string fieldName) where T : struct
		{
			if (fieldName == null)
			{
				throw new ArgumentNullException("fieldName");
			}
			ref F ptr;
			try
			{
				ptr = AccessTools.StructFieldRefAccessInternal<T, F>(AccessTools.GetInstanceField(typeof(T), fieldName))(ref instance);
			}
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("StructFieldRefAccess<{0}, {1}> for {2}, {3} caused an exception", new object[]
				{
					typeof(T),
					typeof(F),
					instance,
					fieldName
				}), ex);
			}
			return ref ptr;
		}

		/// <summary>Creates a field reference delegate for an instance field of a struct</summary>
		/// <typeparam name="T">The struct that defines the instance field</typeparam>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="fieldInfo">The field</param>
		/// <returns>A readable/assignable <see cref="T:HarmonyLib.AccessTools.StructFieldRef`2" /> delegate</returns>
		/// <remarks>
		///   <para>
		///        This method is meant for cases where the field has already been obtained, avoiding the field searching cost in
		///        e.g. <see cref="M:HarmonyLib.AccessTools.StructFieldRefAccess``2(System.String)" />.
		///        </para>
		/// </remarks>
		// Token: 0x0600019E RID: 414 RVA: 0x00008F24 File Offset: 0x00007124
		public static AccessTools.StructFieldRef<T, F> StructFieldRefAccess<T, F>(FieldInfo fieldInfo) where T : struct
		{
			if (fieldInfo == null)
			{
				throw new ArgumentNullException("fieldInfo");
			}
			AccessTools.StructFieldRef<T, F> structFieldRef;
			try
			{
				AccessTools.ValidateStructField<T, F>(fieldInfo);
				structFieldRef = AccessTools.StructFieldRefAccessInternal<T, F>(fieldInfo);
			}
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("StructFieldRefAccess<{0}, {1}> for {2} caused an exception", typeof(T), typeof(F), fieldInfo), ex);
			}
			return structFieldRef;
		}

		/// <summary>Creates a field reference for an instance field of a struct</summary>
		/// <typeparam name="T">The struct that defines the instance field</typeparam>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="instance">The instance</param>
		/// <param name="fieldInfo">The field</param>
		/// <returns>A readable/assignable reference to the field</returns>
		/// <remarks>
		///   <para>
		///        This method is meant for one-off access to a field's value for a single instance and where the field has already been obtained.
		///        If you need to access a field's value for potentially multiple instances, use <see cref="M:HarmonyLib.AccessTools.StructFieldRefAccess``2(System.Reflection.FieldInfo)" /> instead.
		///        <c>StructFieldRefAccess&lt;T, F&gt;(ref instance, fieldInfo)</c> is functionally equivalent to <c>StructFieldRefAccess&lt;T, F&gt;(fieldInfo)(ref instance)</c>.
		///        </para>
		/// </remarks>
		// Token: 0x0600019F RID: 415 RVA: 0x00008F88 File Offset: 0x00007188
		public static ref F StructFieldRefAccess<T, F>(ref T instance, FieldInfo fieldInfo) where T : struct
		{
			if (fieldInfo == null)
			{
				throw new ArgumentNullException("fieldInfo");
			}
			ref F ptr;
			try
			{
				AccessTools.ValidateStructField<T, F>(fieldInfo);
				ptr = AccessTools.StructFieldRefAccessInternal<T, F>(fieldInfo)(ref instance);
			}
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("StructFieldRefAccess<{0}, {1}> for {2}, {3} caused an exception", new object[]
				{
					typeof(T),
					typeof(F),
					instance,
					fieldInfo
				}), ex);
			}
			return ref ptr;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00009010 File Offset: 0x00007210
		private static AccessTools.StructFieldRef<T, F> StructFieldRefAccessInternal<T, F>(FieldInfo fieldInfo) where T : struct
		{
			AccessTools.ValidateFieldType<F>(fieldInfo);
			DynamicMethodDefinition dynamicMethodDefinition = new DynamicMethodDefinition("__refget_" + typeof(T).Name + "_struct_fi_" + fieldInfo.Name, typeof(F).MakeByRefType(), new Type[] { typeof(T).MakeByRefType() });
			ILGenerator ilgenerator = dynamicMethodDefinition.GetILGenerator();
			ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Ldarg_0);
			ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Ldflda, fieldInfo);
			ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Ret);
			return (AccessTools.StructFieldRef<T, F>)dynamicMethodDefinition.Generate().CreateDelegate(typeof(AccessTools.StructFieldRef<T, F>));
		}

		/// <summary>Creates a static field reference</summary>
		/// <typeparam name="T">The type (can be class or struct) the field is defined in</typeparam>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="fieldName">The name of the field</param>
		/// <returns>A readable/assignable reference to the field</returns>
		// Token: 0x060001A1 RID: 417 RVA: 0x000090B3 File Offset: 0x000072B3
		public static ref F StaticFieldRefAccess<T, F>(string fieldName)
		{
			return AccessTools.StaticFieldRefAccess<F>(typeof(T), fieldName);
		}

		/// <summary>Creates a static field reference</summary>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="type">The type (can be class or struct) the field is defined in</param>
		/// <param name="fieldName">The name of the field</param>
		/// <returns>A readable/assignable reference to the field</returns>
		// Token: 0x060001A2 RID: 418 RVA: 0x000090C8 File Offset: 0x000072C8
		public static ref F StaticFieldRefAccess<F>(Type type, string fieldName)
		{
			ref F ptr;
			try
			{
				FieldInfo fieldInfo = AccessTools.Field(type, fieldName);
				if (fieldInfo == null)
				{
					throw new MissingFieldException(type.Name, fieldName);
				}
				ptr = AccessTools.StaticFieldRefAccessInternal<F>(fieldInfo)();
			}
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("StaticFieldRefAccess<{0}> for {1}, {2} caused an exception", typeof(F), type, fieldName), ex);
			}
			return ref ptr;
		}

		/// <summary>Creates a static field reference</summary>
		/// <typeparam name="T">An arbitrary type (by convention, the type the field is defined in)</typeparam>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="fieldInfo">The field</param>
		/// <returns>A readable/assignable reference to the field</returns>
		/// <remarks>
		///        The type parameter <typeparamref name="T" /> is only used in exception messaging and to distinguish between this method overload
		///        and the <see cref="M:HarmonyLib.AccessTools.StaticFieldRefAccess``1(System.Reflection.FieldInfo)" /> overload (which returns a <see cref="T:HarmonyLib.AccessTools.FieldRef`1" /> rather than a reference).
		///        </remarks>
		// Token: 0x060001A3 RID: 419 RVA: 0x00009128 File Offset: 0x00007328
		public static ref F StaticFieldRefAccess<T, F>(FieldInfo fieldInfo)
		{
			if (fieldInfo == null)
			{
				throw new ArgumentNullException("fieldInfo");
			}
			ref F ptr;
			try
			{
				ptr = AccessTools.StaticFieldRefAccessInternal<F>(fieldInfo)();
			}
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("StaticFieldRefAccess<{0}, {1}> for {2} caused an exception", typeof(T), typeof(F), fieldInfo), ex);
			}
			return ref ptr;
		}

		/// <summary>Creates a static field reference delegate</summary>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="fieldInfo">The field</param>
		/// <returns>A readable/assignable <see cref="T:HarmonyLib.AccessTools.FieldRef`1" /> delegate</returns>
		// Token: 0x060001A4 RID: 420 RVA: 0x0000918C File Offset: 0x0000738C
		public static AccessTools.FieldRef<F> StaticFieldRefAccess<F>(FieldInfo fieldInfo)
		{
			if (fieldInfo == null)
			{
				throw new ArgumentNullException("fieldInfo");
			}
			AccessTools.FieldRef<F> fieldRef;
			try
			{
				fieldRef = AccessTools.StaticFieldRefAccessInternal<F>(fieldInfo);
			}
			catch (Exception ex)
			{
				throw new ArgumentException(string.Format("StaticFieldRefAccess<{0}> for {1} caused an exception", typeof(F), fieldInfo), ex);
			}
			return fieldRef;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x000091E0 File Offset: 0x000073E0
		private static AccessTools.FieldRef<F> StaticFieldRefAccessInternal<F>(FieldInfo fieldInfo)
		{
			if (!fieldInfo.IsStatic)
			{
				throw new ArgumentException("Field must be static");
			}
			AccessTools.ValidateFieldType<F>(fieldInfo);
			string text = "__refget_";
			Type declaringType = fieldInfo.DeclaringType;
			DynamicMethodDefinition dynamicMethodDefinition = new DynamicMethodDefinition(text + (((declaringType != null) ? declaringType.Name : null) ?? "null") + "_static_fi_" + fieldInfo.Name, typeof(F).MakeByRefType(), new Type[0]);
			ILGenerator ilgenerator = dynamicMethodDefinition.GetILGenerator();
			ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Ldsflda, fieldInfo);
			ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Ret);
			return (AccessTools.FieldRef<F>)dynamicMethodDefinition.Generate().CreateDelegate(typeof(AccessTools.FieldRef<F>));
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00009285 File Offset: 0x00007485
		private static FieldInfo GetInstanceField(Type type, string fieldName)
		{
			FieldInfo fieldInfo = AccessTools.Field(type, fieldName);
			if (fieldInfo == null)
			{
				throw new MissingFieldException(type.Name, fieldName);
			}
			if (fieldInfo.IsStatic)
			{
				throw new ArgumentException("Field must not be static");
			}
			return fieldInfo;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000092B4 File Offset: 0x000074B4
		private static bool FieldRefNeedsClasscast(Type delegateInstanceType, Type declaringType)
		{
			bool flag = false;
			if (delegateInstanceType != declaringType)
			{
				flag = delegateInstanceType.IsAssignableFrom(declaringType);
				if (!flag && !declaringType.IsAssignableFrom(delegateInstanceType))
				{
					throw new ArgumentException("FieldDeclaringType must be assignable from or to T (FieldRefAccess instance type) - \"instanceOfT is FieldDeclaringType\" must be possible");
				}
			}
			return flag;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000092E7 File Offset: 0x000074E7
		private static void ValidateStructField<T, F>(FieldInfo fieldInfo) where T : struct
		{
			if (fieldInfo.IsStatic)
			{
				throw new ArgumentException("Field must not be static");
			}
			if (fieldInfo.DeclaringType != typeof(T))
			{
				throw new ArgumentException("FieldDeclaringType must be T (StructFieldRefAccess instance type)");
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000931C File Offset: 0x0000751C
		private static void ValidateFieldType<F>(FieldInfo fieldInfo)
		{
			Type typeFromHandle = typeof(F);
			Type fieldType = fieldInfo.FieldType;
			if (typeFromHandle == fieldType)
			{
				return;
			}
			if (fieldType.IsEnum)
			{
				Type underlyingType = Enum.GetUnderlyingType(fieldType);
				if (typeFromHandle != underlyingType)
				{
					throw new ArgumentException("FieldRefAccess return type must be the same as FieldType or " + string.Format("FieldType's underlying integral type ({0}) for enum types", underlyingType));
				}
			}
			else
			{
				if (fieldType.IsValueType)
				{
					throw new ArgumentException("FieldRefAccess return type must be the same as FieldType for value types");
				}
				if (!typeFromHandle.IsAssignableFrom(fieldType))
				{
					throw new ArgumentException("FieldRefAccess return type must be assignable from FieldType for reference types");
				}
			}
		}

		/// <summary>Creates a delegate to a given method</summary>
		/// <typeparam name="DelegateType">The delegate Type</typeparam>
		/// <param name="method">The method to create a delegate from.</param>
		/// <param name="instance">
		///        Only applies for instance methods. If <c>null</c> (default), returned delegate is an open (a.k.a. unbound) instance delegate
		///        where an instance is supplied as the first argument to the delegate invocation; else, delegate is a closed (a.k.a. bound)
		///        instance delegate where the delegate invocation always applies to the given <paramref name="instance" />.
		///        </param>
		/// <param name="virtualCall">
		///        Only applies for instance methods. If <c>true</c> (default) and <paramref name="method" /> is virtual, invocation of the delegate
		///        calls the instance method virtually (the instance type's most-derived/overriden implementation of the method is called);
		///        else, invocation of the delegate calls the exact specified <paramref name="method" /> (this is useful for calling base class methods)
		///        Note: if <c>false</c> and <paramref name="method" /> is an interface method, an ArgumentException is thrown.
		///        </param>
		/// <returns>A delegate of given <typeparamref name="DelegateType" /> to given <paramref name="method" />
		/// </returns>
		/// <remarks>
		///   <para>
		///        Delegate invocation is more performant and more convenient to use than <see cref="M:System.Reflection.MethodBase.Invoke(System.Object,System.Object[])" />
		///        at a one-time setup cost.
		///        </para>
		///   <para>
		///        Works for both type of static and instance methods, both open and closed (a.k.a. unbound and bound) instance methods,
		///        and both class and struct methods.
		///        </para>
		/// </remarks>
		// Token: 0x060001AA RID: 426 RVA: 0x00009398 File Offset: 0x00007598
		public static DelegateType MethodDelegate<DelegateType>(MethodInfo method, object instance = null, bool virtualCall = true) where DelegateType : Delegate
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			Type typeFromHandle = typeof(DelegateType);
			if (method.IsStatic)
			{
				return (DelegateType)((object)Delegate.CreateDelegate(typeFromHandle, method));
			}
			Type type = method.DeclaringType;
			if (type != null && type.IsInterface && !virtualCall)
			{
				throw new ArgumentException("Interface methods must be called virtually");
			}
			if (instance == null)
			{
				ParameterInfo[] parameters = typeFromHandle.GetMethod("Invoke").GetParameters();
				if (parameters.Length == 0)
				{
					Delegate.CreateDelegate(typeof(DelegateType), method);
					throw new ArgumentException("Invalid delegate type");
				}
				Type parameterType = parameters[0].ParameterType;
				if (type != null && type.IsInterface && parameterType.IsValueType)
				{
					InterfaceMapping interfaceMap = parameterType.GetInterfaceMap(type);
					method = interfaceMap.TargetMethods[Array.IndexOf<MethodInfo>(interfaceMap.InterfaceMethods, method)];
					type = parameterType;
				}
				if (type != null && virtualCall)
				{
					if (type.IsInterface)
					{
						return (DelegateType)((object)Delegate.CreateDelegate(typeFromHandle, method));
					}
					if (parameterType.IsInterface)
					{
						InterfaceMapping interfaceMap2 = type.GetInterfaceMap(parameterType);
						MethodInfo methodInfo = interfaceMap2.InterfaceMethods[Array.IndexOf<MethodInfo>(interfaceMap2.TargetMethods, method)];
						return (DelegateType)((object)Delegate.CreateDelegate(typeFromHandle, methodInfo));
					}
					if (!type.IsValueType)
					{
						return (DelegateType)((object)Delegate.CreateDelegate(typeFromHandle, method.GetBaseDefinition()));
					}
				}
				ParameterInfo[] parameters2 = method.GetParameters();
				int num = parameters2.Length;
				Type[] array = new Type[num + 1];
				array[0] = type;
				for (int i = 0; i < num; i++)
				{
					array[i + 1] = parameters2[i].ParameterType;
				}
				DynamicMethodDefinition dynamicMethodDefinition = new DynamicMethodDefinition("OpenInstanceDelegate_" + method.Name, method.ReturnType, array)
				{
					OwnerType = type
				};
				ILGenerator ilgenerator = dynamicMethodDefinition.GetILGenerator();
				if (type != null && type.IsValueType)
				{
					ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Ldarga_S, 0);
				}
				else
				{
					ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Ldarg_0);
				}
				for (int j = 1; j < array.Length; j++)
				{
					ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Ldarg, j);
				}
				ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Call, method);
				ilgenerator.Emit(global::System.Reflection.Emit.OpCodes.Ret);
				return (DelegateType)((object)dynamicMethodDefinition.Generate().CreateDelegate(typeFromHandle));
			}
			else
			{
				if (virtualCall)
				{
					return (DelegateType)((object)Delegate.CreateDelegate(typeFromHandle, instance, method.GetBaseDefinition()));
				}
				if (type != null && !type.IsInstanceOfType(instance))
				{
					Delegate.CreateDelegate(typeof(DelegateType), instance, method);
					throw new ArgumentException("Invalid delegate type");
				}
				if (AccessTools.IsMonoRuntime)
				{
					DynamicMethodDefinition dynamicMethodDefinition2 = new DynamicMethodDefinition("LdftnDelegate_" + method.Name, typeFromHandle, new Type[] { typeof(object) })
					{
						OwnerType = typeFromHandle
					};
					ILGenerator ilgenerator2 = dynamicMethodDefinition2.GetILGenerator();
					ilgenerator2.Emit(global::System.Reflection.Emit.OpCodes.Ldarg_0);
					ilgenerator2.Emit(global::System.Reflection.Emit.OpCodes.Ldftn, method);
					ilgenerator2.Emit(global::System.Reflection.Emit.OpCodes.Newobj, typeFromHandle.GetConstructor(new Type[]
					{
						typeof(object),
						typeof(IntPtr)
					}));
					ilgenerator2.Emit(global::System.Reflection.Emit.OpCodes.Ret);
					return (DelegateType)((object)dynamicMethodDefinition2.Generate().Invoke(null, new object[] { instance }));
				}
				return (DelegateType)((object)Activator.CreateInstance(typeFromHandle, new object[]
				{
					instance,
					method.MethodHandle.GetFunctionPointer()
				}));
			}
		}

		/// <summary>Creates a delegate for a given delegate definition, attributed with [<see cref="T:HarmonyLib.HarmonyDelegate" />]</summary>
		/// <typeparam name="DelegateType">The delegate Type, attributed with [<see cref="T:HarmonyLib.HarmonyDelegate" />]</typeparam>
		/// <param name="instance">
		///        Only applies for instance methods. If <c>null</c> (default), returned delegate is an open (a.k.a. unbound) instance delegate
		///        where an instance is supplied as the first argument to the delegate invocation; else, delegate is a closed (a.k.a. bound)
		///        instance delegate where the delegate invocation always applies to the given <paramref name="instance" />.
		///        </param>
		/// <returns>A delegate of given <typeparamref name="DelegateType" /> to the method specified via [<see cref="T:HarmonyLib.HarmonyDelegate" />]
		///        attributes on <typeparamref name="DelegateType" />
		/// </returns>
		/// <remarks>
		///        This calls <see cref="M:HarmonyLib.AccessTools.MethodDelegate``1(System.Reflection.MethodInfo,System.Object,System.Boolean)" /> with the <c>method</c> and <c>virtualCall</c> arguments
		///        determined from the [<see cref="T:HarmonyLib.HarmonyDelegate" />] attributes on <typeparamref name="DelegateType" />,
		///        and the given <paramref name="instance" /> (for closed instance delegates).
		///        </remarks>
		// Token: 0x060001AB RID: 427 RVA: 0x000096D8 File Offset: 0x000078D8
		public static DelegateType HarmonyDelegate<DelegateType>(object instance = null) where DelegateType : Delegate
		{
			HarmonyMethod mergedFromType = HarmonyMethodExtensions.GetMergedFromType(typeof(DelegateType));
			MethodType? methodType = mergedFromType.methodType;
			if (methodType == null)
			{
				mergedFromType.methodType = new MethodType?(MethodType.Normal);
			}
			MethodInfo methodInfo = mergedFromType.GetOriginalMethod() as MethodInfo;
			if (methodInfo == null)
			{
				throw new NullReferenceException(string.Format("Delegate {0} has no defined original method", typeof(DelegateType)));
			}
			return AccessTools.MethodDelegate<DelegateType>(methodInfo, instance, !mergedFromType.nonVirtualDelegate);
		}

		/// <summary>Returns who called the current method</summary>
		/// <returns>The calling method/constructor (excluding the caller)</returns>
		// Token: 0x060001AC RID: 428 RVA: 0x00009748 File Offset: 0x00007948
		public static MethodBase GetOutsideCaller()
		{
			StackFrame[] frames = new StackTrace(true).GetFrames();
			for (int i = 0; i < frames.Length; i++)
			{
				MethodBase method = frames[i].GetMethod();
				Type declaringType = method.DeclaringType;
				if (((declaringType != null) ? declaringType.Namespace : null) != typeof(Harmony).Namespace)
				{
					return method;
				}
			}
			throw new Exception("Unexpected end of stack trace");
		}

		/// <summary>Rethrows an exception while preserving its stack trace (throw statement typically clobbers existing stack traces)</summary>
		/// <param name="exception">The exception to rethrow</param>
		// Token: 0x060001AD RID: 429 RVA: 0x000097AC File Offset: 0x000079AC
		public static void RethrowException(Exception exception)
		{
			AccessTools.PrepForRemoting(exception, new object[0]);
			throw exception;
		}

		/// <summary>True if the current runtime is based on Mono, false otherwise (.NET)</summary>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060001AE RID: 430 RVA: 0x000097C1 File Offset: 0x000079C1
		public static bool IsMonoRuntime { get; } = Type.GetType("Mono.Runtime") != null;

		/// <summary>True if the current runtime is .NET Framework, false otherwise (.NET Core or Mono, although latter isn't guaranteed)</summary>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060001AF RID: 431 RVA: 0x000097C8 File Offset: 0x000079C8
		public static bool IsNetFrameworkRuntime { get; }

		/// <summary>True if the current runtime is .NET Core, false otherwise (Mono or .NET Framework)</summary>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x000097CF File Offset: 0x000079CF
		public static bool IsNetCoreRuntime { get; }

		/// <summary>Throws a missing member runtime exception</summary>
		/// <param name="type">The type that is involved</param>
		/// <param name="names">A list of names</param>
		// Token: 0x060001B1 RID: 433 RVA: 0x000097D8 File Offset: 0x000079D8
		public static void ThrowMissingMemberException(Type type, params string[] names)
		{
			string text = string.Join(",", AccessTools.GetFieldNames(type).ToArray());
			string text2 = string.Join(",", AccessTools.GetPropertyNames(type).ToArray());
			throw new MissingMemberException(string.Concat(new string[]
			{
				string.Join(",", names),
				"; available fields: ",
				text,
				"; available properties: ",
				text2
			}));
		}

		/// <summary>Gets default value for a specific type</summary>
		/// <param name="type">The class/type</param>
		/// <returns>The default value</returns>
		// Token: 0x060001B2 RID: 434 RVA: 0x00009847 File Offset: 0x00007A47
		public static object GetDefaultValue(Type type)
		{
			if (type == null)
			{
				Logger.LogText(Logger.LogChannel.Warn, "AccessTools.GetDefaultValue: type is null", false);
				return null;
			}
			if (type == typeof(void))
			{
				return null;
			}
			if (type.IsValueType)
			{
				return Activator.CreateInstance(type);
			}
			return null;
		}

		/// <summary>Creates an (possibly uninitialized) instance of a given type</summary>
		/// <param name="type">The class/type</param>
		/// <returns>The new instance</returns>
		// Token: 0x060001B3 RID: 435 RVA: 0x0000987C File Offset: 0x00007A7C
		public static object CreateInstance(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, CallingConventions.Any, new Type[0], null);
			if (constructor != null)
			{
				return constructor.Invoke(null);
			}
			return FormatterServices.GetUninitializedObject(type);
		}

		/// <summary>Creates an (possibly uninitialized) instance of a given type</summary>
		/// <typeparam name="T">The class/type</typeparam>
		/// <returns>The new instance</returns>
		// Token: 0x060001B4 RID: 436 RVA: 0x000098BC File Offset: 0x00007ABC
		public static T CreateInstance<T>()
		{
			object obj = AccessTools.CreateInstance(typeof(T));
			if (obj is T)
			{
				return (T)((object)obj);
			}
			return default(T);
		}

		/// <summary>Makes a deep copy of any object</summary>
		/// <typeparam name="T">The type of the instance that should be created; for legacy reasons, this must be a class or interface</typeparam>
		/// <param name="source">The original object</param>
		/// <returns>A copy of the original object but of type T</returns>
		// Token: 0x060001B5 RID: 437 RVA: 0x000098F3 File Offset: 0x00007AF3
		public static T MakeDeepCopy<T>(object source) where T : class
		{
			return AccessTools.MakeDeepCopy(source, typeof(T), null, "") as T;
		}

		/// <summary>Makes a deep copy of any object</summary>
		/// <typeparam name="T">The type of the instance that should be created</typeparam>
		/// <param name="source">The original object</param>
		/// <param name="result">[out] The copy of the original object</param>
		/// <param name="processor">Optional value transformation function (taking a field name and src/dst <see cref="T:HarmonyLib.Traverse" /> instances)</param>
		/// <param name="pathRoot">The optional path root to start with</param>
		// Token: 0x060001B6 RID: 438 RVA: 0x00009915 File Offset: 0x00007B15
		public static void MakeDeepCopy<T>(object source, out T result, Func<string, Traverse, Traverse, object> processor = null, string pathRoot = "")
		{
			result = (T)((object)AccessTools.MakeDeepCopy(source, typeof(T), processor, pathRoot));
		}

		/// <summary>Makes a deep copy of any object</summary>
		/// <param name="source">The original object</param>
		/// <param name="resultType">The type of the instance that should be created</param>
		/// <param name="processor">Optional value transformation function (taking a field name and src/dst <see cref="T:HarmonyLib.Traverse" /> instances)</param>
		/// <param name="pathRoot">The optional path root to start with</param>
		/// <returns>The copy of the original object</returns>
		// Token: 0x060001B7 RID: 439 RVA: 0x00009934 File Offset: 0x00007B34
		public static object MakeDeepCopy(object source, Type resultType, Func<string, Traverse, Traverse, object> processor = null, string pathRoot = "")
		{
			if (source == null || resultType == null)
			{
				return null;
			}
			resultType = Nullable.GetUnderlyingType(resultType) ?? resultType;
			Type type = source.GetType();
			if (type.IsPrimitive)
			{
				return source;
			}
			if (type.IsEnum)
			{
				return Enum.ToObject(resultType, (int)source);
			}
			if (type.IsGenericType && resultType.IsGenericType)
			{
				AccessTools.addHandlerCacheLock.AcquireReaderLock(200);
				try
				{
					FastInvokeHandler handler;
					if (!AccessTools.addHandlerCache.TryGetValue(resultType, out handler))
					{
						MethodInfo methodInfo = AccessTools.FirstMethod(resultType, (MethodInfo m) => m.Name == "Add" && m.GetParameters().Length == 1);
						if (methodInfo != null)
						{
							handler = MethodInvoker.GetHandler(methodInfo, false);
						}
						AccessTools.addHandlerCacheLock.UpgradeToWriterLock(200);
						AccessTools.addHandlerCacheLock.AcquireWriterLock(200);
						try
						{
							AccessTools.addHandlerCache[resultType] = handler;
						}
						finally
						{
							AccessTools.addHandlerCacheLock.ReleaseWriterLock();
						}
					}
					if (handler != null)
					{
						object obj = Activator.CreateInstance(resultType);
						Type type2 = resultType.GetGenericArguments()[0];
						int num = 0;
						foreach (object obj2 in (source as IEnumerable))
						{
							string text = num++.ToString();
							string text2 = ((pathRoot.Length > 0) ? (pathRoot + "." + text) : text);
							object obj3 = AccessTools.MakeDeepCopy(obj2, type2, processor, text2);
							handler(obj, new object[] { obj3 });
						}
						return obj;
					}
				}
				finally
				{
					AccessTools.addHandlerCacheLock.ReleaseReaderLock();
				}
			}
			if (type.IsArray && resultType.IsArray)
			{
				Type elementType = resultType.GetElementType();
				int length = ((Array)source).Length;
				object[] array = Activator.CreateInstance(resultType, new object[] { length }) as object[];
				object[] array2 = source as object[];
				for (int i = 0; i < length; i++)
				{
					string text3 = i.ToString();
					string text4 = ((pathRoot.Length > 0) ? (pathRoot + "." + text3) : text3);
					array[i] = AccessTools.MakeDeepCopy(array2[i], elementType, processor, text4);
				}
				return array;
			}
			string @namespace = type.Namespace;
			if (@namespace == "System" || (@namespace != null && @namespace.StartsWith("System.")))
			{
				return source;
			}
			object obj4 = AccessTools.CreateInstance((resultType == typeof(object)) ? type : resultType);
			Traverse.IterateFields(source, obj4, delegate(string name, Traverse src, Traverse dst)
			{
				string text5 = ((pathRoot.Length > 0) ? (pathRoot + "." + name) : name);
				object obj5 = ((processor != null) ? processor(text5, src, dst) : src.GetValue());
				dst.SetValue(AccessTools.MakeDeepCopy(obj5, dst.GetValueType(), processor, text5));
			});
			return obj4;
		}

		/// <summary>Tests if a type is a struct</summary>
		/// <param name="type">The type</param>
		/// <returns>True if the type is a struct</returns>
		// Token: 0x060001B8 RID: 440 RVA: 0x00009C44 File Offset: 0x00007E44
		public static bool IsStruct(Type type)
		{
			return type != null && (type.IsValueType && !AccessTools.IsValue(type)) && !AccessTools.IsVoid(type);
		}

		/// <summary>Tests if a type is a class</summary>
		/// <param name="type">The type</param>
		/// <returns>True if the type is a class</returns>
		// Token: 0x060001B9 RID: 441 RVA: 0x00009C66 File Offset: 0x00007E66
		public static bool IsClass(Type type)
		{
			return type != null && !type.IsValueType;
		}

		/// <summary>Tests if a type is a value type</summary>
		/// <param name="type">The type</param>
		/// <returns>True if the type is a value type</returns>
		// Token: 0x060001BA RID: 442 RVA: 0x00009C76 File Offset: 0x00007E76
		public static bool IsValue(Type type)
		{
			return type != null && (type.IsPrimitive || type.IsEnum);
		}

		/// <summary>Tests if a type is an integer type</summary>
		/// <param name="type">The type</param>
		/// <returns>True if the type represents some integer</returns>
		// Token: 0x060001BB RID: 443 RVA: 0x00009C90 File Offset: 0x00007E90
		public static bool IsInteger(Type type)
		{
			if (type == null)
			{
				return false;
			}
			TypeCode typeCode = Type.GetTypeCode(type);
			return typeCode - TypeCode.SByte <= 7;
		}

		/// <summary>Tests if a type is a floating point type</summary>
		/// <param name="type">The type</param>
		/// <returns>True if the type represents some floating point</returns>
		// Token: 0x060001BC RID: 444 RVA: 0x00009CB4 File Offset: 0x00007EB4
		public static bool IsFloatingPoint(Type type)
		{
			if (type == null)
			{
				return false;
			}
			TypeCode typeCode = Type.GetTypeCode(type);
			return typeCode - TypeCode.Single <= 2;
		}

		/// <summary>Tests if a type is a numerical type</summary>
		/// <param name="type">The type</param>
		/// <returns>True if the type represents some number</returns>
		// Token: 0x060001BD RID: 445 RVA: 0x00009CD7 File Offset: 0x00007ED7
		public static bool IsNumber(Type type)
		{
			return AccessTools.IsInteger(type) || AccessTools.IsFloatingPoint(type);
		}

		/// <summary>Tests if a type is void</summary>
		/// <param name="type">The type</param>
		/// <returns>True if the type is void</returns>
		// Token: 0x060001BE RID: 446 RVA: 0x00009CE9 File Offset: 0x00007EE9
		public static bool IsVoid(Type type)
		{
			return type == typeof(void);
		}

		/// <summary>Test whether an instance is of a nullable type</summary>
		/// <typeparam name="T">Type of instance</typeparam>
		/// <param name="instance">An instance to test</param>
		/// <returns>True if instance is of nullable type, false if not</returns>
		// Token: 0x060001BF RID: 447 RVA: 0x00009CF8 File Offset: 0x00007EF8
		public static bool IsOfNullableType<T>(T instance)
		{
			return Nullable.GetUnderlyingType(typeof(T)) != null;
		}

		/// <summary>Tests whether a type or member is static, as defined in C#</summary>
		/// <param name="member">The type or member</param>
		/// <returns>True if the type or member is static</returns>
		// Token: 0x060001C0 RID: 448 RVA: 0x00009D0C File Offset: 0x00007F0C
		public static bool IsStatic(MemberInfo member)
		{
			if (member == null)
			{
				throw new ArgumentNullException("member");
			}
			MemberTypes memberType = member.MemberType;
			if (memberType <= MemberTypes.Method)
			{
				switch (memberType)
				{
				case MemberTypes.Constructor:
					break;
				case MemberTypes.Event:
					return AccessTools.IsStatic((EventInfo)member);
				case MemberTypes.Constructor | MemberTypes.Event:
					goto IL_0087;
				case MemberTypes.Field:
					return ((FieldInfo)member).IsStatic;
				default:
					if (memberType != MemberTypes.Method)
					{
						goto IL_0087;
					}
					break;
				}
				return ((MethodBase)member).IsStatic;
			}
			if (memberType == MemberTypes.Property)
			{
				return AccessTools.IsStatic((PropertyInfo)member);
			}
			if (memberType == MemberTypes.TypeInfo || memberType == MemberTypes.NestedType)
			{
				return AccessTools.IsStatic((Type)member);
			}
			IL_0087:
			throw new ArgumentException(string.Format("Unknown member type: {0}", member.MemberType));
		}

		/// <summary>Tests whether a type is static, as defined in C#</summary>
		/// <param name="type">The type</param>
		/// <returns>True if the type is static</returns>
		// Token: 0x060001C1 RID: 449 RVA: 0x00009DBA File Offset: 0x00007FBA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool IsStatic(Type type)
		{
			return type != null && type.IsAbstract && type.IsSealed;
		}

		/// <summary>Tests whether a property is static, as defined in C#</summary>
		/// <param name="propertyInfo">The property</param>
		/// <returns>True if the property is static</returns>
		// Token: 0x060001C2 RID: 450 RVA: 0x00009DD1 File Offset: 0x00007FD1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool IsStatic(PropertyInfo propertyInfo)
		{
			if (propertyInfo == null)
			{
				throw new ArgumentNullException("propertyInfo");
			}
			return propertyInfo.GetAccessors(true)[0].IsStatic;
		}

		/// <summary>Tests whether an event is static, as defined in C#</summary>
		/// <param name="eventInfo">The event</param>
		/// <returns>True if the event is static</returns>
		// Token: 0x060001C3 RID: 451 RVA: 0x00009DEF File Offset: 0x00007FEF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool IsStatic(EventInfo eventInfo)
		{
			if (eventInfo == null)
			{
				throw new ArgumentNullException("eventInfo");
			}
			return eventInfo.GetAddMethod(true).IsStatic;
		}

		/// <summary>Calculates a combined hash code for an enumeration of objects</summary>
		/// <param name="objects">The objects</param>
		/// <returns>The hash code</returns>
		// Token: 0x060001C4 RID: 452 RVA: 0x00009E0C File Offset: 0x0000800C
		public static int CombinedHashCode(IEnumerable<object> objects)
		{
			int num = 352654597;
			int num2 = num;
			int num3 = 0;
			foreach (object obj in objects)
			{
				if (num3 % 2 == 0)
				{
					num = ((num << 5) + num + (num >> 27)) ^ obj.GetHashCode();
				}
				else
				{
					num2 = ((num2 << 5) + num2 + (num2 >> 27)) ^ obj.GetHashCode();
				}
				num3++;
			}
			return num + num2 * 1566083941;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00009E94 File Offset: 0x00008094
		// Note: this type is marked as 'beforefieldinit'.
		static AccessTools()
		{
			Type type = Type.GetType("System.Runtime.InteropServices.RuntimeInformation", false);
			AccessTools.IsNetFrameworkRuntime = ((type != null) ? type.GetProperty("FrameworkDescription").GetValue(null, null).ToString()
				.StartsWith(".NET Framework") : (!AccessTools.IsMonoRuntime));
			Type type2 = Type.GetType("System.Runtime.InteropServices.RuntimeInformation", false);
			AccessTools.IsNetCoreRuntime = type2 != null && type2.GetProperty("FrameworkDescription").GetValue(null, null).ToString()
				.StartsWith(".NET Core");
			AccessTools.addHandlerCache = new Dictionary<Type, FastInvokeHandler>();
			AccessTools.addHandlerCacheLock = new ReaderWriterLock();
		}

		/// <summary>Shortcut for <see cref="T:System.Reflection.BindingFlags" /> to simplify the use of reflections and make it work for any access level</summary>
		// Token: 0x040000A7 RID: 167
		public static readonly BindingFlags all = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.SetField | BindingFlags.GetProperty | BindingFlags.SetProperty;

		/// <summary>Shortcut for <see cref="T:System.Reflection.BindingFlags" /> to simplify the use of reflections and make it work for any access level but only within the current type</summary>
		// Token: 0x040000A8 RID: 168
		public static readonly BindingFlags allDeclared = AccessTools.all | BindingFlags.DeclaredOnly;

		// Token: 0x040000A9 RID: 169
		private static readonly MethodInfo m_PrepForRemoting = AccessTools.Method(typeof(Exception), "PrepForRemoting", null, null) ?? AccessTools.Method(typeof(Exception), "FixRemotingException", null, null);

		// Token: 0x040000AA RID: 170
		private static readonly FastInvokeHandler PrepForRemoting = MethodInvoker.GetHandler(AccessTools.m_PrepForRemoting, false);

		/// <summary>
		///       A cache for the <see cref="M:System.Collections.Generic.ICollection`1.Add(`0)" /> or similar Add methods for different types.
		///       </summary>
		// Token: 0x040000AE RID: 174
		private static readonly Dictionary<Type, FastInvokeHandler> addHandlerCache;

		// Token: 0x040000AF RID: 175
		private static readonly ReaderWriterLock addHandlerCacheLock;

		/// <summary>A readable/assignable reference delegate to an instance field of a class or static field (NOT an instance field of a struct)</summary>
		/// <typeparam name="T">
		///        An arbitrary type if the field is static; otherwise the class that defines the field, or a parent class (including <see cref="T:System.Object" />),
		///        implemented interface, or derived class of this type
		///        </typeparam>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="instance">The runtime instance to access the field (ignored and can be omitted for static fields)</param>
		/// <returns>A readable/assignable reference to the field</returns>
		/// <exception cref="T:System.NullReferenceException">Null instance passed to a non-static field ref delegate</exception>
		/// <exception cref="T:System.InvalidCastException">
		///        Instance of invalid type passed to a non-static field ref delegate
		///        (this can happen if <typeparamref name="T" /> is a parent class or interface of the field's declaring type)
		///        </exception>
		/// <remarks>
		///   <para>
		///        This delegate cannot be used for instance fields of structs, since a struct instance passed to the delegate would be passed by
		///        value and thus would be a copy that only exists within the delegate's invocation. This is fine for a readonly reference,
		///        but makes assignment futile. Use <see cref="T:HarmonyLib.AccessTools.StructFieldRef`2" /> instead.
		///        </para>
		///   <para>
		///        Note that <typeparamref name="T" /> is not required to be the field's declaring type. It can be a parent class (including <see cref="T:System.Object" />),
		///        implemented interface, or a derived class of the field's declaring type ("<c>instanceOfT is FieldDeclaringType</c>" must be possible).
		///        Specifically, <typeparamref name="F" /> must be <see cref="M:System.Type.IsAssignableFrom(System.Type)">assignable from</see> OR to the field's declaring type.
		///        Technically, this allows <c>Nullable</c>, although <c>Nullable</c> is only relevant for structs, and since only static fields of structs
		///        are allowed for this delegate, and the instance passed to such a delegate is ignored, this hardly matters.
		///        </para>
		///   <para>
		///        Similarly, <typeparamref name="F" /> is not required to be the field's field type, unless that type is a non-enum value type.
		///        It can be a parent class (including <c>object</c>) or implemented interface of the field's field type. It cannot be a derived class.
		///        This variance is not allowed for value types, since that would require boxing/unboxing, which is not allowed for ref values.
		///        Special case for enum types: <typeparamref name="F" /> can also be the underlying integral type of the enum type.
		///        Specifically, for reference types, <typeparamref name="F" /> must be <see cref="M:System.Type.IsAssignableFrom(System.Type)">assignable from</see>
		///        the field's field type; for non-enum value types, <typeparamref name="F" /> must be exactly the field's field type; for enum types,
		///        <typeparamref name="F" /> must be either the field's field type or the underyling integral type of that field type.
		///        </para>
		///   <para>
		///        This delegate supports static fields, even those defined in structs, for legacy reasons.
		///        For such static fields, <typeparamref name="T" /> is effectively ignored.
		///        Consider using <see cref="T:HarmonyLib.AccessTools.FieldRef`1" /> (and <c>StaticFieldRefAccess</c> methods that return it) instead for static fields.
		///        </para>
		/// </remarks>
		// Token: 0x0200009E RID: 158
		// (Invoke) Token: 0x060003E7 RID: 999
		public delegate ref F FieldRef<in T, F>(T instance = default(T));

		/// <summary>A readable/assignable reference delegate to an instance field of a struct</summary>
		/// <typeparam name="T">The struct that defines the instance field</typeparam>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <param name="instance">A reference to the runtime instance to access the field</param>
		/// <returns>A readable/assignable reference to the field</returns>
		// Token: 0x0200009F RID: 159
		// (Invoke) Token: 0x060003EB RID: 1003
		public delegate ref F StructFieldRef<T, F>(ref T instance) where T : struct;

		/// <summary>A readable/assignable reference delegate to a static field</summary>
		/// <typeparam name="F">
		///        The type of the field; or if the field's type is a reference type (a class or interface, NOT a struct or other value type),
		///        a type that <see cref="M:System.Type.IsAssignableFrom(System.Type)">is assignable from</see> that type; or if the field's type is an enum type,
		///        either that type or the underlying integral type of that enum type
		///        </typeparam>
		/// <returns>A readable/assignable reference to the field</returns>
		// Token: 0x020000A0 RID: 160
		// (Invoke) Token: 0x060003EF RID: 1007
		public delegate ref F FieldRef<F>();
	}
}
