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

    Public Class TestInputAutomationActionWorker
        Inherits AbstractInputAutomationWorker
        Public f_logUtil As LogUtil
        Public f_sleep As Integer

        Private Sub jfields_TestInputAutomationActionWorker()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal sleep As Integer, ByVal inputAutomationActionInterface_ As InputAutomationActionInterface, ByVal imageComparatorConstraintsInterface_ As ImageComparatorConstraintsInterface, ByVal motionRectangleConstraintsInterface_ As MotionRectangleConstraintsInterface)
            MyBase.New(inputAutomationActionInterface_)
            Me.jfields_TestInputAutomationActionWorker()
        
        Me.f_logUtil.putF("BasicTestAttackWorder", Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_sleep = sleep
        End Sub
    

        Public Overridable Overloads Sub processBetweenWorkers()
        Thread.sleep(2000)
        End Sub
    

        Public Overloads Overrides Sub process()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_PROCESS)
        Dim hashtable_ As ABHashtable = InputRobotFactory.getInstance().[get]()
        Dim [set] As [Set] = hashtable_.keySet()
        Dim inputTypeNameArray As Object() = [set].toArray()
        Dim size As Integer = inputTypeNameArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim inputTypeNameString As String = CType(inputTypeNameArray(index), String)
            Dim robot As InputRobotInterface = CType(hashtable_.[get](inputTypeNameString), InputRobotInterface)
            If Me.f_sleep > 0 Then
                Thread.sleep(Me.f_sleep)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

