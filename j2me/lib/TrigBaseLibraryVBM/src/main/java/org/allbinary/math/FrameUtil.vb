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

    Public Class FrameUtil
        Public Shared f_instance As FrameUtil

        Shared Sub New()
            FrameUtil.f_instance = New FrameUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As FrameUtil
        Return FrameUtil.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getFrameForAngle(ByVal angle_ As Short, ByVal angleIncrement As Integer) As Integer
        Return Me.adjustAngleToFrameAngle(CInt(angle_)) \ angleIncrement
        End Function
    

        Public Overridable Overloads Function getFrameAngle(ByVal frame As Integer, ByVal angleIncrement As Integer) As Integer
        Dim frameAngle As Integer = (angleIncrement * frame) - 90
        Return Me.adjustAngleToFrameAngle(frameAngle)
        End Function
    

        Public Overridable Overloads Function adjustAngleToFrameAngle(ByVal currentAngle As Integer) As Integer
        Dim angleFactory_ As AngleFactory = AngleFactory.getInstance()
        If currentAngle > 359 Then
            currentAngle = (currentAngle - CInt(angleFactory_.f_TOTAL_ANGLE))
            Do While currentAngle > 359
                currentAngle = (currentAngle - CInt(angleFactory_.f_TOTAL_ANGLE))
            jcontinue1:
            Loop
            jbreak1:
        End If
        If currentAngle < 0 Then
            currentAngle = (currentAngle + CInt(angleFactory_.f_TOTAL_ANGLE))
            Do While currentAngle < 0
                currentAngle = (currentAngle + CInt(angleFactory_.f_TOTAL_ANGLE))
            jcontinue2:
            Loop
            jbreak2:
        End If
        Return currentAngle
        End Function
    End Class

End Namespace

