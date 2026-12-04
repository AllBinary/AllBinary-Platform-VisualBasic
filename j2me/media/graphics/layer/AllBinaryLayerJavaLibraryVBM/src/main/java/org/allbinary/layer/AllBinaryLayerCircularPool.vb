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

    Public Class AllBinaryLayerCircularPool
        Inherits BaseCircularPool
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub initAllBinaryLayerCircularPool(ByVal allbinaryLayerFactoryInterface_ As AllBinaryLayerFactoryInterface, ByVal total As Integer)
        Me.f_circularIndexUtil = CircularIndexUtil.createInstance(total)
        Me.f_OBJECT_ARRAY = New Object((total) - 1) {}
        If True Then
        Dim localIndex As Integer = 0
        Do While localIndex < total
            Me.f_OBJECT_ARRAY(localIndex) = allbinaryLayerFactoryInterface_.getInstance()
        jcontinue1:
            localIndex += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

