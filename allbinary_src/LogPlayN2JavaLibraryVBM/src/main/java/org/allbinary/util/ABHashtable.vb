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

    Public Class ABHashtable
        Inherits Hashtable
    

        Public Sub New()
            MyBase.New()
        
        End Sub
    

        Public Overloads Overrides Function size() As Integer
        Return MyBase.size()
        End Function
    

        Public Overloads Overrides Function isEmpty() As Boolean
        Return MyBase.isEmpty()
        End Function
    

        Public Overloads Overrides Function elements() As Enumeration
        Return MyBase.elements()
        End Function
    

        Public Overloads Overrides Function contains(ByVal value As Object) As Boolean
        Return MyBase.contains(value)
        End Function
    

        Public Overloads Overrides Function containsValue(ByVal value As Object) As Boolean
        Return MyBase.containsValue(value)
        End Function
    

        Public Overloads Overrides Function containsKey(ByVal key As Object) As Boolean
        Return MyBase.containsKey(key)
        End Function
    

        Public Overloads Overrides Function [get](ByVal key As Object) As Object
        Return MyBase.[get](key)
        End Function
    

        Public Overloads Overrides Sub clear()
        MyBase.clear()
        End Sub
    

        Public Overloads Overrides Function clone() As Object
        Return MyBase.clone()
        End Function
    

        Public Overrides Function ToString() As String
        Return MyBase.ToString()
        End Function
    

        Public Overrides Function Equals(ByVal obj As Object) As Boolean
        Return MyBase.Equals(obj)
        End Function
    

        Public Overrides Function GetHashCode() As Integer
        Return MyBase.GetHashCode()
        End Function
    End Class

End Namespace

