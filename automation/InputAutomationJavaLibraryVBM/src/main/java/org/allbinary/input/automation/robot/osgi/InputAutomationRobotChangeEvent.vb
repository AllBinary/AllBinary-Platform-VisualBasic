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

    Public Class InputAutomationRobotChangeEvent
        Public f_inputAutomationRobotInterfaceWrapper As InputAutomationRobotInterfaceWrapper
    

        Public Sub New(ByVal inputAutomationRobotInterfaceWrapper_ As InputAutomationRobotInterfaceWrapper)
        Me.setInputAutomationRobotInterfaceWrapper(inputAutomationRobotInterfaceWrapper_)
        End Sub
    

        Public Overridable Overloads Function getInputAutomationRobotInterfaceWrapper() As InputAutomationRobotInterfaceWrapper
        Return Me.f_inputAutomationRobotInterfaceWrapper
        End Function
    

        Public Overridable Overloads Sub setInputAutomationRobotInterfaceWrapper(ByVal inputAutomationRobotInterfaceWrapper_ As InputAutomationRobotInterfaceWrapper)
        Me.f_inputAutomationRobotInterfaceWrapper = inputAutomationRobotInterfaceWrapper_
        End Sub
    End Class

End Namespace

