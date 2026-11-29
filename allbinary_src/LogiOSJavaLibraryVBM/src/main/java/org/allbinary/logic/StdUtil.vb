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

    Public Class StdUtil
        Public f_EMPTY_VECTOR As ABVector
        Public f_NULL_TABLE As ABHashtable
        Public f_NULL_MAP As ABHashMap
        Public Shared f_instance As StdUtil

        Shared Sub New()
            StdUtil.f_instance = New StdUtil()
        End Sub

        Public Sub New()
            Me.jfields_StdUtil()
        End Sub

        Private Sub jfields_StdUtil()
            Me.f_EMPTY_VECTOR = Me.createVector()
            Me.f_NULL_TABLE = Me.createHashtable()
            Me.f_NULL_MAP = Me.createHashMap()
        End Sub
    

        Public Shared Overloads Function getInstance() As StdUtil
        Return StdUtil.f_instance
        End Function
    

        Public Overloads Function createStack() As ABStack
        Return New ABStack()
        End Function
    

        Public Overloads Function createVector() As ABVector
        Return New ABVector()
        End Function
    

        Public Overloads Function createHashtable() As ABHashtable
        Return New ABHashtable()
        End Function
    

        Public Overloads Function createHashMap() As ABHashMap
        Return New ABHashMap()
        End Function
    End Class

End Namespace

