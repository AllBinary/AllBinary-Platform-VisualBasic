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

    Public Class AllBinaryEventCircularPool
        Inherits BaseCircularPool
    

        Public Sub New(ByVal max As Integer)
        Me.f_OBJECT_ARRAY = New Object((max) - 1) {}
        Me.f_circularIndexUtil = CircularIndexUtil.createInstance(max)
        End Sub
    

        Public Overridable Overloads Sub initAllBinaryEventCircularPool(ByVal allBinaryEventObjectFactoryInterface_ As AllBinaryEventObjectFactoryInterface)
        Me.f_circularIndexUtil.setIndex(0)
        Dim size As Integer = Me.f_circularIndexUtil.getSize()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_OBJECT_ARRAY(index) = allBinaryEventObjectFactoryInterface_.getInstance()
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

