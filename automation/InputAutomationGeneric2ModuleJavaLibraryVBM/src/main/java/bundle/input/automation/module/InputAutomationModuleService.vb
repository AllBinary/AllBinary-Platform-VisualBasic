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

    Public Class InputAutomationModuleService
        Implements InputAutomationModuleServiceInterface
        Public f_inputAutomationModuleInterfaceArray As InputAutomationModuleFactoryInterface()
    

        Public Sub New(ByVal inputAutomationModuleInterfaceArray As InputAutomationModuleFactoryInterface())
        Me.setInputAutomationModuleInterfaceArray(inputAutomationModuleInterfaceArray)
        End Sub
    

        Public Overridable Overloads Function getInputAutomationModuleInterfaceArray() As InputAutomationModuleFactoryInterface()
        Return Me.f_inputAutomationModuleInterfaceArray
        End Function
    

        Public Overridable Overloads Sub setInputAutomationModuleInterfaceArray(ByVal inputAutomationModuleInterfaceArray As InputAutomationModuleFactoryInterface())
        Me.f_inputAutomationModuleInterfaceArray = inputAutomationModuleInterfaceArray
        End Sub

        Private Function jimpl_InputAutomationModuleServiceInterface_getInputAutomationModuleInterfaceArray_1() As InputAutomationModuleFactoryInterface() Implements InputAutomationModuleServiceInterface.getInputAutomationModuleInterfaceArray
            Return Me.getInputAutomationModuleInterfaceArray()
        End Function
    End Class

End Namespace

