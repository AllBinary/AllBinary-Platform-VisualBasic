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

    Public Class BaseCircularPool
        Public f_circularIndexUtil As CircularIndexUtil
        Public f_OBJECT_ARRAY As Object()

        Public Sub New()
            Me.jfields_BaseCircularPool()
        End Sub

        Private Sub jfields_BaseCircularPool()
            Me.f_circularIndexUtil = CircularIndexUtil.f_NULL_CIRCULAR_INDEX_UTIL
            Me.f_OBJECT_ARRAY = NullUtil.getInstance().f_NULL_OBJECT_ARRAY
        End Sub
    

        Public Overridable Overloads Function getNextInstance() As Object
        Dim anyType As Object = Me.f_OBJECT_ARRAY(Me.f_circularIndexUtil.getIndex())
        Me.f_circularIndexUtil.[next]()
        Return anyType
        End Function
    

        Public Overridable Overloads Sub init(ByVal allBinaryObjectFactoryInterface_ As AllBinaryObjectFactoryInterface)
        Me.f_circularIndexUtil.setIndex(0)
        Dim size As Integer = Me.f_circularIndexUtil.getSize()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_OBJECT_ARRAY(index) = allBinaryObjectFactoryInterface_.getInstance()
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal index As Integer) As Object
        Return Me.f_OBJECT_ARRAY(index)
        End Function
    End Class

End Namespace

