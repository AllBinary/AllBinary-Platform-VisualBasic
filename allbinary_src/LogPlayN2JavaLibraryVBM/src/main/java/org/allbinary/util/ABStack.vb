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

    Public Class ABStack
        Inherits Stack

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Function push(ByVal item As Object) As Object
        Return MyBase.push(item)
        End Function
    

        Public Overloads Overrides Function pop() As Object
        Return MyBase.pop()
        End Function
    

        Public Overloads Overrides Function peek() As Object
        Return MyBase.peek()
        End Function
    

        Public Overloads Overrides Function empty() As Boolean
        Return MyBase.empty()
        End Function
    

        Public Overloads Overrides Function search(ByVal obj As Object) As Integer
        Return MyBase.search(obj)
        End Function
    

        Public Overloads Overrides Function removeElement(ByVal obj As Object) As Boolean
        Return MyBase.removeElement(obj)
        End Function
    End Class

End Namespace

