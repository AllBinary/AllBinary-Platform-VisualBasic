' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class EnumerationUtil
        Public Shared f_instance As EnumerationUtil

        Shared Sub New()
            EnumerationUtil.f_instance = New EnumerationUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As EnumerationUtil
        Return EnumerationUtil.f_instance
        End Function
    

        Public Overridable Overloads Function hasMoreElements(ByVal enumeration As Enumeration) As Boolean
        Return enumeration.hasMoreElements()
        End Function
    

        Public Overridable Overloads Function nextElement(ByVal enumeration As Enumeration) As Object
        Return enumeration.nextElement()
        End Function
    

        Public Overridable Overloads Function getAsArray(ByVal enumeration As Enumeration) As Object()
        Dim basicArrayList As BasicArrayList = New BasicArrayListD()
        Do While Me.hasMoreElements(enumeration)
            basicArrayList.add(Me.nextElement(enumeration))
        jcontinue1:
        Loop
        jbreak1:
        Return basicArrayList.toArray()
        End Function
    End Class

End Namespace

