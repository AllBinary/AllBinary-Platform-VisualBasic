' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2026 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot 
'   
Namespace AllBinary

    Public Class ABHashMap
        Inherits HashMap

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Function size() As Integer
        Return MyBase.size()
        End Function
    

        Public Overloads Overrides Function isEmpty() As Boolean
        Return MyBase.isEmpty()
        End Function
    

        Public Overloads Overrides Function [get](ByVal key As Object) As Object
        Return MyBase.[get](key)
        End Function
    

        Public Overloads Overrides Function containsKey(ByVal key As Object) As Boolean
        Return MyBase.containsKey(key)
        End Function
    

        Public Overloads Overrides Function put(ByVal key As Object, ByVal value As Object) As Object
        Return MyBase.put(key, value)
        End Function
    

        Public Overloads Overrides Sub putAll(ByVal map_ As Map)
        MyBase.putAll(map_)
        End Sub
    

        Public Overloads Overrides Function remove(ByVal key As Object) As Object
        Return MyBase.remove(key)
        End Function
    

        Public Overloads Overrides Sub clear()
        MyBase.clear()
        End Sub
    

        Public Overloads Overrides Function containsValue(ByVal value As Object) As Boolean
        Return MyBase.containsValue(value)
        End Function
    

        Public Overloads Overrides Function keySet() As [Set]
        Return MyBase.keySet()
        End Function
    

        Public Overloads Overrides Function entrySet() As [Set]
        Return MyBase.entrySet()
        End Function
    

        Public Overloads Overrides Function getOrDefault(ByVal key As Object, ByVal defaultValue As Object) As Object
        Return MyBase.getOrDefault(key, defaultValue)
        End Function
    

        Public Overloads Overrides Function putIfAbsent(ByVal key As Object, ByVal value As Object) As Object
        Return MyBase.putIfAbsent(key, value)
        End Function
    

        Public Overloads Overrides Function clone() As Object
        Return MyBase.clone()
        End Function
    End Class

End Namespace

