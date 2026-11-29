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

    Public Class GPointCircularPool
        Inherits BaseCircularPool
    

        Public Sub New(ByVal size As Integer)
        Me.f_circularIndexUtil = CircularIndexUtil.createInstance(size)
        Me.f_OBJECT_ARRAY = New Object((size) - 1) {}
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            Me.f_OBJECT_ARRAY(index) = CustomGPoint.getInstance3(0, 0)
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

