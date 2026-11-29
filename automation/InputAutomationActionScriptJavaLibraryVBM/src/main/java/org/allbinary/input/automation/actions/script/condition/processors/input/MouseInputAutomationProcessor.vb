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

    Public Class MouseInputAutomationProcessor
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub process(ByVal mouseActionScriptInputInterface As MouseActionScriptInputInterface)
        Dim logUtil As LogUtil = LogUtil.getInstance()
        Dim commonStrings As CommonStrings = CommonStrings.getInstance()
        logUtil.putF(JR.toString(New StringMaker().append("Start - Processing Mouse Input at: ").append(JR.toString(mouseActionScriptInputInterface.getPoint())).append(" clicks: ").appendint(mouseActionScriptInputInterface.getButtonClicks())), "MouseInputAutomationProcessor", commonStrings.f_PROCESS)
        Dim inputRobotInterface As InputRobotInterface = mouseActionScriptInputInterface.getInputRobotInterface()
        If (mouseActionScriptInputInterface.getPoint().f_x <> (-1)) AndAlso (mouseActionScriptInputInterface.getPoint().f_y <> (-1)) Then
            inputRobotInterface.mouseMove(mouseActionScriptInputInterface.getPoint())
        End If
        Thread.sleep(mouseActionScriptInputInterface.getTime())
        If mouseActionScriptInputInterface.getButtonClicks() <> 0 Then
            inputRobotInterface.mousePress(mouseActionScriptInputInterface.getButtonClicks())
            Thread.sleep(mouseActionScriptInputInterface.getTime())
            inputRobotInterface.mouseRelease(mouseActionScriptInputInterface.getButtonClicks())
        End If
        Thread.sleep(mouseActionScriptInputInterface.getTime())
        End Sub
    End Class

End Namespace

