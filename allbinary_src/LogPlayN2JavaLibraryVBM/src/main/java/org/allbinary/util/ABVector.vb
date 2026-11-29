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

    Public Class ABVector
        Inherits Vector

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub ensureCapacity(ByVal minCapacity As Integer)
        MyBase.ensureCapacity(minCapacity)
        End Sub
    

        Public Overloads Overrides Function capacity() As Integer
        Return MyBase.capacity()
        End Function
    

        Public Overloads Overrides Function size() As Integer
        Return MyBase.size()
        End Function
    

        Public Overloads Overrides Function isEmpty() As Boolean
        Return MyBase.isEmpty()
        End Function
    

        Public Overloads Overrides Function contains(ByVal obj As Object) As Boolean
        Return MyBase.contains(obj)
        End Function
    

        Public Overloads Overrides Function indexOf(ByVal obj As Object) As Integer
        Return MyBase.indexOf(obj)
        End Function
    

        Public Overloads Overrides Function lastIndexOf(ByVal obj As Object) As Integer
        Return MyBase.lastIndexOf(obj)
        End Function
    

        Public Overloads Overrides Function elementAt(ByVal index As Integer) As Object
        Return MyBase.elementAt(index)
        End Function
    

        Public Overloads Overrides Function firstElement() As Object
        Return MyBase.firstElement()
        End Function
    

        Public Overloads Overrides Function lastElement() As Object
        Return MyBase.lastElement()
        End Function
    

        Public Overloads Overrides Sub setElementAt(ByVal obj As Object, ByVal index As Integer)
        MyBase.setElementAt(obj, index)
        End Sub
    

        Public Overloads Overrides Sub removeElementAt(ByVal index As Integer)
        MyBase.removeElementAt(index)
        End Sub
    

        Public Overloads Overrides Sub addElement(ByVal obj As Object)
        MyBase.addElement(obj)
        End Sub
    

        Public Overloads Overrides Sub insertElementAt(ByVal obj As Object, ByVal index As Integer)
        MyBase.insertElementAt(obj, index)
        End Sub
    

        Public Overloads Overrides Function removeElement(ByVal obj As Object) As Boolean
        Return MyBase.removeElement(obj)
        End Function
    

        Public Overloads Overrides Sub removeAllElements()
        MyBase.removeAllElements()
        End Sub
    

        Public Overridable Overloads Function clone() As Object
        Return MyBase.clone()
        End Function
    

        Public Overridable Overloads Function toArray() As Object()
        Return MyBase.toArray()
        End Function
    

        Public Overridable Overloads Function [set](ByVal index As Integer, ByVal element As Object) As Object
        Return MyBase.[set](index, element)
        End Function
    

        Public Overridable Overloads Function add(ByVal element As Object) As Boolean
        Return MyBase.add(element)
        End Function
    

        Public Overridable Overloads Function remove(ByVal obj As Object) As Boolean
        Return MyBase.remove(obj)
        End Function
    

        Public Overridable Overloads Sub add(ByVal index As Integer, ByVal element As Object)
        MyBase.add(index, element)
        End Sub
    

        Public Overridable Overloads Function remove(ByVal index As Integer) As Object
        Return MyBase.remove(index)
        End Function
    

        Public Overridable Overloads Sub clear()
        MyBase.clear()
        End Sub
    

        Public Overrides Function Equals(ByVal obj As Object) As Boolean
        Return MyBase.Equals(obj)
        End Function
    

        Public Overrides Function GetHashCode() As Integer
        Return MyBase.GetHashCode()
        End Function
    

        Public Overrides Function ToString() As String
        Return MyBase.ToString()
        End Function
    

        Public Overridable Overloads Sub removeRange(ByVal fromIndex As Integer, ByVal toIndex As Integer)
        MyBase.removeRange(fromIndex, toIndex)
        End Sub
    End Class

End Namespace

