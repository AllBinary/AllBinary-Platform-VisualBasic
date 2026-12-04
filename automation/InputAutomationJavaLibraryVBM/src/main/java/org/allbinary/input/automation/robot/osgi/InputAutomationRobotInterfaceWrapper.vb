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

    Public Class InputAutomationRobotInterfaceWrapper
        Public f_inputRobotInterface As InputRobotInterface
    

        Public Sub New(ByVal inputRobotInterface_ As InputRobotInterface)
        Me.setInputRobotInterface(inputRobotInterface_)
        End Sub
    

        Public Overridable Overloads Function getInputRobotInterface() As InputRobotInterface
        Return Me.f_inputRobotInterface
        End Function
    

        Public Overridable Overloads Sub setInputRobotInterface(ByVal inputRobotInterface_ As InputRobotInterface)
        Me.f_inputRobotInterface = inputRobotInterface_
        End Sub
    End Class

End Namespace

