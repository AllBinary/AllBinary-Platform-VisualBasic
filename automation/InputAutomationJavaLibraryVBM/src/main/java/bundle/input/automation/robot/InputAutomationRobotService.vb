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

    Public Class InputAutomationRobotService
        Implements InputAutomationRobotServiceInterface
        Public f_inputRobotInterfaceArray As InputRobotInterface()
    

        Public Sub New(ByVal inputRobotInterfaceArray As InputRobotInterface())
        Me.setInputRobotInterfaceArray(inputRobotInterfaceArray)
        End Sub
    

        Public Overridable Overloads Function getInputRobotInterfaceArray() As InputRobotInterface()
        Return Me.f_inputRobotInterfaceArray
        End Function
    

        Public Overridable Overloads Sub setInputRobotInterfaceArray(ByVal inputRobotInterfaceArray As InputRobotInterface())
        Me.f_inputRobotInterfaceArray = inputRobotInterfaceArray
        End Sub

        Private Function jimpl_InputAutomationRobotServiceInterface_getInputRobotInterfaceArray_1() As InputRobotInterface() Implements InputAutomationRobotServiceInterface.getInputRobotInterfaceArray
            Return Me.getInputRobotInterfaceArray()
        End Function
    End Class

End Namespace

