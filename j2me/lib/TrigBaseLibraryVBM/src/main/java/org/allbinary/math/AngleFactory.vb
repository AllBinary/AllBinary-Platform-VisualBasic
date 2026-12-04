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

    Public Class AngleFactory
        Public f_logUtil As LogUtil
        Public f_TOTAL_ANGLE As Short
        Public f_QUARTER_TOTAL_ANGLE As Short
        Public f_angleArray As Angle()
        Public f_NEGATIVE_ONE As Short
        Public f_NOT_ANGLE As NamedAngle
        Public f_DOWN As NamedAngle
        Public f_UP As NamedAngle
        Public f_LEFT As NamedAngle
        Public f_RIGHT As NamedAngle
        Public f_frameUtil As FrameUtil
        Public Shared f_instance As AngleFactory

        Shared Sub New()
            AngleFactory.f_instance = New AngleFactory()
        End Sub

        Private Sub jfields_AngleFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_TOTAL_ANGLE = 360
            Me.f_QUARTER_TOTAL_ANGLE = 90
            Me.f_angleArray = New Angle((CInt(Me.f_TOTAL_ANGLE)) - 1) {}
            Me.f_NEGATIVE_ONE = -1
            Me.f_NOT_ANGLE = New NamedAngle(Me.f_NEGATIVE_ONE, CommonStrings.getInstance().f_EMPTY)
            Me.f_frameUtil = FrameUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AngleFactory
        Return AngleFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AngleFactory()
        Dim commonPhoneStrings_ As CommonPhoneStrings = CommonPhoneStrings.getInstance()
        Dim total As Short = CShort(Me.f_angleArray.Length)
        Me.f_UP = New NamedAngle(CShort(0), commonPhoneStrings_.f_UP)
        Me.f_angleArray(0) = Me.f_UP
        If True Then
        Dim index As Integer = 1
        Do While index < 90
            Me.f_angleArray(index) = New Angle(CShort(index))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_RIGHT = New NamedAngle(CShort(90), commonPhoneStrings_.f_RIGHT)
        Me.f_angleArray(90) = Me.f_RIGHT
        If True Then
        Dim index As Integer = 91
        Do While index < 180
            Me.f_angleArray(index) = New Angle(CShort(index))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Me.f_DOWN = New NamedAngle(CShort(180), commonPhoneStrings_.f_DOWN)
        Me.f_angleArray(180) = Me.f_DOWN
        If True Then
        Dim index As Integer = 181
        Do While index < 270
            Me.f_angleArray(index) = New Angle(CShort(index))
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Me.f_LEFT = New NamedAngle(CShort(270), commonPhoneStrings_.f_LEFT)
        Me.f_angleArray(270) = Me.f_LEFT
        If True Then
        Dim index As Integer = 271
        Do While index < total
            Me.f_angleArray(index) = New Angle(CShort(index))
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        End Sub
    

        Public Overridable Overloads Function getAt(ByVal index As Integer) As Angle
        Dim adjustedIndex As Integer = Me.f_frameUtil.adjustAngleToFrameAngle(index)
        Return Me.f_angleArray(adjustedIndex)
        End Function
    

        Public Overridable Overloads Function getClosestDirection(ByVal angle_ As Integer) As Angle
        If ((angle_ >= 315) AndAlso (angle_ < 360)) OrElse ((angle_ >= 0) AndAlso (angle_ < 45)) Then
            Return Me.f_UP
        ElseIf (angle_ >= 45) AndAlso (angle_ < 135) Then
            Return Me.f_RIGHT
        ElseIf (angle_ >= 135) AndAlso (angle_ < 225) Then
            Return Me.f_DOWN
        ElseIf (angle_ >= 225) AndAlso (angle_ < 315) Then
            Return Me.f_LEFT
        End If
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getGeneralDirection() As Angle
        Return Me.f_NOT_ANGLE
        End Function
    

        Public Shared Overloads Sub main(ByVal args As String())
        Dim stringMaker_ As StringMaker = New StringMaker()
        Dim angleFactory_ As AngleFactory = AngleFactory.getInstance()
        If True Then
        Dim index As Integer = 0
        Do While index < 360
            stringMaker_.appendint(index).append(CommonSeps.getInstance().f_FORWARD_SLASH).appendshort(angleFactory_.getClosestDirection(index).getValue()).append(CommonSeps.getInstance().f_NEW_LINE)
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        LogUtil.getInstance().putF(JR.toString(stringMaker_), "main", "main")
        End Sub
    End Class

End Namespace

