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

    Public Class InputAutomationRobotUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getChangeEvent(ByVal inputRobotInterface As InputRobotInterface) As InputAutomationRobotChangeEvent
        Dim inputAutomationRobotInterfaceWrapper As InputAutomationRobotInterfaceWrapper = New InputAutomationRobotInterfaceWrapper(inputRobotInterface)
        Dim inputAutomationRobotChangeEvent As InputAutomationRobotChangeEvent = New InputAutomationRobotChangeEvent(inputAutomationRobotInterfaceWrapper)
        Return inputAutomationRobotChangeEvent
        End Function
    End Class

End Namespace

