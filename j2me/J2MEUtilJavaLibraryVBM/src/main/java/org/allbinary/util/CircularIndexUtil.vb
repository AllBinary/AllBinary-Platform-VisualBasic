' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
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

    Public Class CircularIndexUtil
        Public f_index As Integer
        Public f_lastIndex As Integer
        Public f_size As Integer
        Public Shared f_NULL_CIRCULAR_INDEX_UTIL As CircularIndexUtil

        Shared Sub New()
            CircularIndexUtil.f_NULL_CIRCULAR_INDEX_UTIL = New CircularIndexUtil(0, 0)
        End Sub

        Private Sub jfields_CircularIndexUtil()
            Me.f_index = 0
            Me.f_lastIndex = 0
            Me.f_size = 0
        End Sub
    

        Public Sub New(ByVal index As Integer, ByVal size As Integer)
            Me.jfields_CircularIndexUtil()
        Me.setSize(size)
        Me.setIndex(index)
        End Sub
    

        Public Overridable Overloads Function [next]() As Integer
        If Me.f_index >= Me.f_lastIndex Then
            Me.f_index = 0
        Else
            Me.f_index += 1
        End If
        Return Me.f_index
        End Function
    

        Public Overridable Overloads Function previous() As Integer
        If Me.f_index < 1 Then
            Me.f_index = Me.f_lastIndex
        Else
            Me.f_index -= 1
        End If
        Return Me.f_index
        End Function
    

        Public Overridable Overloads Sub setIndex(ByVal index As Integer)
        If index > Me.f_lastIndex Then
            Return
        End If
        Me.f_index = index
        End Sub
    

        Public Overridable Overloads Function getIndex() As Integer
        Return Me.f_index
        End Function
    

        Public Shared Overloads Function createInstance(ByVal max As Integer) As CircularIndexUtil
        Return New CircularIndexUtil(0, max)
        End Function
    

        Public Shared Overloads Function createInstanceAt(ByVal index As Integer, ByVal max As Integer) As CircularIndexUtil
        Return New CircularIndexUtil(index, max)
        End Function
    

        Public Overridable Overloads Sub setSize(ByVal size As Integer)
        Me.f_size = size
        Me.f_lastIndex = size - 1
        Me.f_index = 0
        End Sub
    

        Public Overridable Overloads Function getSize() As Integer
        Return Me.f_size
        End Function
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append(CommonLabels.getInstance().f_INDEX_LABEL).appendint(Me.f_index).append("lastIndex: ").appendint(Me.f_lastIndex).append("size: ").appendint(Me.f_size))
        End Function
    End Class

End Namespace

