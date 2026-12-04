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
    

        Public Shared Overloads Sub process(ByVal mouseActionScriptInputInterface_ As MouseActionScriptInputInterface)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        logUtil_.putF(JR.toString(New StringMaker().append("Start - Processing Mouse Input at: ").append(JR.toString(mouseActionScriptInputInterface_.getPoint())).append(" clicks: ").appendint(mouseActionScriptInputInterface_.getButtonClicks())), "MouseInputAutomationProcessor", commonStrings_.f_PROCESS)
        Dim inputRobotInterface_ As InputRobotInterface = mouseActionScriptInputInterface_.getInputRobotInterface()
        If (mouseActionScriptInputInterface_.getPoint().f_x <> (-1)) AndAlso (mouseActionScriptInputInterface_.getPoint().f_y <> (-1)) Then
            inputRobotInterface_.mouseMove(mouseActionScriptInputInterface_.getPoint())
        End If
        Thread.sleep(mouseActionScriptInputInterface_.getTime())
        If mouseActionScriptInputInterface_.getButtonClicks() <> 0 Then
            inputRobotInterface_.mousePress(mouseActionScriptInputInterface_.getButtonClicks())
            Thread.sleep(mouseActionScriptInputInterface_.getTime())
            inputRobotInterface_.mouseRelease(mouseActionScriptInputInterface_.getButtonClicks())
        End If
        Thread.sleep(mouseActionScriptInputInterface_.getTime())
        End Sub
    End Class

End Namespace

