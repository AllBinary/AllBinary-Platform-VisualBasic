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

    Public Class AngleIncrementInfoFactory
        Public f_angleIncrementInfo As AngleIncrementInfo()
        Public Shared f_instance As AngleIncrementInfoFactory

        Shared Sub New()
            AngleIncrementInfoFactory.f_instance = New AngleIncrementInfoFactory()
        End Sub

        Public Sub New()
            Me.jfields_AngleIncrementInfoFactory()
        End Sub

        Private Sub jfields_AngleIncrementInfoFactory()
            Me.f_angleIncrementInfo = New AngleIncrementInfo((CInt(AngleFactory.getInstance().f_TOTAL_ANGLE)) - 1) {}
        End Sub
    

        Public Shared Overloads Function getInstance() As AngleIncrementInfoFactory
        Return AngleIncrementInfoFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getAt(ByVal angleIncrement As Short) As AngleIncrementInfo
        Dim halfAngleIncrement As Integer = ((CInt(angleIncrement)) >> 1)
        Dim angleIncrementInfo_ As AngleIncrementInfo = Nothing
        Dim angleIncrementInfoCanBeNull As AngleIncrementInfo = Me.f_angleIncrementInfo(halfAngleIncrement)
        If angleIncrementInfoCanBeNull Is Nothing Then
            angleIncrementInfo_ = New AngleIncrementInfo(angleIncrement)
            Me.f_angleIncrementInfo(halfAngleIncrement) = angleIncrementInfo_
            Return angleIncrementInfo_
        Else
            angleIncrementInfo_ = angleIncrementInfoCanBeNull
        End If
        Return angleIncrementInfo_
        End Function
    End Class

End Namespace

