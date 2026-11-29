' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class GeologicalResource
        Public f_total As Integer
        Public f_initTotal As Integer
    

        Public Sub New(ByVal initTotal As Integer)
        Me.f_initTotal = initTotal
        Me.init()
        End Sub
    

        Public Overridable Overloads Sub init()
        Me.setTotal(Me.f_initTotal)
        End Sub
    

        Public Overridable Overloads Sub add(ByVal value As Integer)
        Dim max As Integer = JInteger.f_MAX_VALUE
        If (Me.getTotal() + value) > max Then
            Me.setTotal(max)
        Else
            Me.setTotal(Me.getTotal() + value)
        End If
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal value As Integer)
        If (Me.getTotal() - value) < 0 Then
            Me.setTotal(0)
        Else
            Me.setTotal(Me.getTotal() - value)
        End If
        End Sub
    

        Public Overridable Overloads Function getTotal() As Integer
        Return Me.f_total
        End Function
    

        Public Overridable Overloads Sub setTotal(ByVal total As Integer)
        Me.f_total = total
        End Sub
    End Class

End Namespace

