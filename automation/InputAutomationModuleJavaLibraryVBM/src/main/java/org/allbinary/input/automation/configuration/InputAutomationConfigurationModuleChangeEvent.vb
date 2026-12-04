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

    Public Class InputAutomationConfigurationModuleChangeEvent
        Public f_inputAutomationModuleConfiguration As InputAutomationModuleConfiguration
    

        Public Sub New(ByVal inputAutomationModuleConfiguration_ As InputAutomationModuleConfiguration)
        Me.setInputAutomationModuleConfiguration(inputAutomationModuleConfiguration_)
        End Sub
    

        Public Overridable Overloads Function getInputAutomationModuleConfiguration() As InputAutomationModuleConfiguration
        Return Me.f_inputAutomationModuleConfiguration
        End Function
    

        Public Overloads Sub setInputAutomationModuleConfiguration(ByVal inputAutomationModuleConfiguration_ As InputAutomationModuleConfiguration)
        Me.f_inputAutomationModuleConfiguration = inputAutomationModuleConfiguration_
        End Sub
    End Class

End Namespace

