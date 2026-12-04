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

    Public Class BasicDirectionAIHelper
        Public f_name As String
        Public f_angleInfo As AngleInfo
    

        Public Sub New(ByVal name As String, ByVal angleInfo_ As AngleInfo)
        Me.f_name = name
        Me.f_angleInfo = angleInfo_
        End Sub
    

        Public Overloads Function turnAI(ByVal frame As Integer) As Integer
        Dim keyDirection As Integer = -1
        Dim directionAngle As Integer = Me.f_angleInfo.getAngleIncrementInfo().getFrameAngle(frame)
        Dim angle As Short = Me.f_angleInfo.getAngle()
        Dim degrees As Integer = JMath.abs(directionAngle - CInt(angle))
        If degrees < 180 Then
            If angle > directionAngle Then
                keyDirection = Canvas.f_LEFT
            ElseIf angle < directionAngle Then
                keyDirection = Canvas.f_RIGHT
            End If
        Else
            If angle > directionAngle Then
                keyDirection = Canvas.f_RIGHT
            ElseIf angle < directionAngle Then
                keyDirection = Canvas.f_LEFT
            End If
        End If
        Return keyDirection
        End Function
    

        Public Overloads Function getAIKeyPressed(ByVal frame As Object) As Integer
        Dim angle As Short = CShort(Me.f_angleInfo.getAngleIncrementInfo().getFrameAngle(JR.intValue(frame)))
        If Me.f_angleInfo.getAngle() <> angle Then
            Return Me.turnAI(JR.intValue(frame))
        Else
            Return Canvas.f_UP
        End If
        End Function
    

        Public Overridable Overloads Function getAIKeyPressedFromDirection(ByVal geographicMapDirectionData As Direction) As Integer
        Dim keyDirection As Integer = -1
        Dim angleIncrementInfo_ As AngleIncrementInfo = Me.f_angleInfo.getAngleIncrementInfo()
        Dim directionFactory_ As DirectionFactory = DirectionFactory.getInstance()
        If JR.same(geographicMapDirectionData, directionFactory_.f_DOWN) Then
            keyDirection = Me.getAIKeyPressed(angleIncrementInfo_.f_DOWN_FRAME)
        ElseIf JR.same(geographicMapDirectionData, directionFactory_.f_UP) Then
            keyDirection = Me.getAIKeyPressed(angleIncrementInfo_.f_UP_FRAME)
        ElseIf JR.same(geographicMapDirectionData, directionFactory_.f_LEFT) Then
            keyDirection = Me.getAIKeyPressed(angleIncrementInfo_.f_LEFT_FRAME)
        ElseIf JR.same(geographicMapDirectionData, directionFactory_.f_RIGHT) Then
            keyDirection = Me.getAIKeyPressed(angleIncrementInfo_.f_RIGHT_FRAME)
        End If
        Return keyDirection
        End Function
    

        Public Overridable Overloads Function getAngleInfoP() As AngleInfo
        Return Me.f_angleInfo
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    End Class

End Namespace

