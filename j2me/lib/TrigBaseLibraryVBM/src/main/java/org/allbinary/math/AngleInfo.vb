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

    Public Class AngleInfo
        Public f_angleIncrementInfo As AngleIncrementInfo
        Public f_angle_u0 As Short
        Public f_frameUtil As FrameUtil
        Public Const f_ANGLE_u5 As String = "Angle: "

        Private Sub jfields_AngleInfo()
            Me.f_angle_u0 = 0
            Me.f_frameUtil = FrameUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal angleIncrement As Short) As AngleInfo
        Return New AngleInfo(AngleIncrementInfoFactory.getInstance().getAt(angleIncrement))
        End Function
    

        Public Sub New(ByVal angleIncrementInfo_ As AngleIncrementInfo)
            Me.jfields_AngleInfo()
        Me.f_angleIncrementInfo = angleIncrementInfo_
        End Sub
    

        Public Overridable Overloads Sub adjustAngle(ByVal frame As Integer)
        Dim newAngle As Integer = (CInt(Me.f_angleIncrementInfo.getAngleIncrement()) * frame) - 90
        Me.setAngle(CShort(Me.f_frameUtil.adjustAngleToFrameAngle(newAngle)))
        End Sub
    

        Public Overridable Overloads Function getAngle() As Short
        Return Me.f_angle_u0
        End Function
    

        Public Overridable Overloads Sub setAngle(ByVal angle As Short)
        Me.f_angle_u0 = angle
        End Sub
    

        Public Overridable Overloads Function getAngleIncrementInfo() As AngleIncrementInfo
        Return Me.f_angleIncrementInfo
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(AngleInfo.f_ANGLE_u5)
        stringBuffer.appendshort(Me.f_angle_u0)
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(StringUtil.getInstance().toString(Me.getAngleIncrementInfo()))
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

