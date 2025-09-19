namespace LibraryWebAPI.Utils;

/// <summary>
/// 
/// </summary>
[AttributeUsage(AttributeTargets.Method| AttributeTargets.Class)]
public  class NoCurrentUserAttribute: Attribute { }
