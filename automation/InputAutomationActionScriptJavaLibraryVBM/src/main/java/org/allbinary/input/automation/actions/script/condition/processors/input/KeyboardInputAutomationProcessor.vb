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

    Public Class KeyboardInputAutomationProcessor
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub process(ByVal keyActionScriptInputInterface As KeyboardActionScriptInputInterface)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        logUtil_.putF(JR.str(CommonLabels.getInstance().f_START) & JR.str(JR.toString(keyActionScriptInputInterface)), "KeyInputAutomationProcessor", commonStrings_.f_PROCESS)
        Dim inputRobotInterface_ As InputRobotInterface = keyActionScriptInputInterface.getInputRobotInterface()
        Dim integer_ As Object() = keyActionScriptInputInterface.getKeyArray()
        If keyActionScriptInputInterface.getDelayBetweenKeys() = 0 Then
            If True Then
            Dim index As Integer = 0
            Do While index < keyActionScriptInputInterface.getKeyArray().Length
                If keyActionScriptInputInterface.isPress() Then
                    inputRobotInterface_.keyPress(integer_(index))
                End If
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
            Thread.sleep(keyActionScriptInputInterface.getTime())
            If True Then
            Dim index As Integer = keyActionScriptInputInterface.getKeyArray().Length - 1
            Do While index >= 0
                If keyActionScriptInputInterface.isRelease() Then
                    inputRobotInterface_.keyRelease(integer_(index))
                End If
            jcontinue4:
                index -= 1
            Loop
            End If
            jbreak4:
        Else
            If True Then
            Dim index As Integer = 0
            Do While index < keyActionScriptInputInterface.getKeyArray().Length
                If keyActionScriptInputInterface.isPress() Then
                    inputRobotInterface_.keyPress(integer_(index))
                End If
                Thread.sleep(keyActionScriptInputInterface.getTime())
                If keyActionScriptInputInterface.isRelease() Then
                    inputRobotInterface_.keyRelease(integer_(index))
                End If
                Dim timeHelper As TimeDelayHelper = New TimeDelayHelper(keyActionScriptInputInterface.getDelayBetweenKeys())
                Dim toLong As Integer = 0
                Do While (Not (timeHelper.isTimeTNT())) OrElse (toLong > 6000)
                    toLong += 1
                    Thread.sleep(50)
                jcontinue2:
                Loop
                jbreak2:
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        End Sub
    End Class

End Namespace

