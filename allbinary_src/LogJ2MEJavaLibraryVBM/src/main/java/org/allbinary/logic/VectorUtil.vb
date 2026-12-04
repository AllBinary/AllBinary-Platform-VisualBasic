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

    Public Class VectorUtil
        Public Shared f_instance As VectorUtil

        Shared Sub New()
            VectorUtil.f_instance = New VectorUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As VectorUtil
        Return VectorUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getSize(ByVal anyType As Object) As Integer
        Dim vector_ As Vector = CType(anyType, Vector)
        Return vector_.size()
        End Function
    

        Public Overridable Overloads Function elementAt(ByVal anyType As Object, ByVal index As Integer) As Object
        Dim vector_ As Vector = CType(anyType, Vector)
        Return vector_.elementAt(index)
        End Function
    End Class

End Namespace

