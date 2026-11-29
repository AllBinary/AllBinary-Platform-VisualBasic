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

    Public Class UserEmailEventListenerFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal userEmailEventConfigurationInterface As UserEmailEventConfigurationInterface, ByVal userInterface As UserInterface) As UserEmailEventListenerInterface
        Dim params As Object() = New Object((1) - 1) {}
        Dim classes As String() = New String((1) - 1) {}
        classes(0) = "UserInterface"
        params(0) = CObj(userInterface)
        Return CType(AbeFactory.getInstance().getInstance(abeClientInformation, userEmailEventConfigurationInterface.getEventListenerClassPath(), classes, params), UserEmailEventListenerInterface)
        End Function
    End Class

End Namespace

