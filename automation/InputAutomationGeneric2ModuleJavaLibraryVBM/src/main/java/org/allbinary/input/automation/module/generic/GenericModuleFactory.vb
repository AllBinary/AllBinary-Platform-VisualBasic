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

    Public Class GenericModuleFactory
        Inherits AbstractInputAutomationFactory
        Public Shared f_NAME As String

        Shared Sub New()
            GenericModuleFactory.f_NAME = "Generic" & JR.str(InputAutomationModuleData.f_MODULE_NAME_END)
        End Sub
    

        Public Sub New()
            MyBase.New(GenericModuleFactory.f_NAME, New GenericModuleConfigurationJPanel())
        
        End Sub
    

        Public Overloads Overrides Function getInstance() As RunnableInterface
        Dim genericProfile_ As GenericProfile = (CType(Me.getConfigurationJPanel(), GenericModuleConfigurationJPanel)).getSelectedGenericProfile()
        Dim inputAutomationActionInterface_ As InputAutomationActionInterface = CType(New GenericInputAutomationAction(), InputAutomationActionInterface)
        Return CType(New GenericInputAutomationWorker(inputAutomationActionInterface_, genericProfile_, New NoMotionRectangleConstraints(), New NoImageComparatorConstraints()), RunnableInterface)
        End Function
    End Class

End Namespace

