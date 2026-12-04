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

    Public Class InputMappingEventHandler
        Inherits BasicEventHandler
        Public Shared f_gameKeyEventHandler As InputMappingEventHandler

        Shared Sub New()
            InputMappingEventHandler.f_gameKeyEventHandler = New InputMappingEventHandler()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As InputMappingEventHandler
        Return InputMappingEventHandler.f_gameKeyEventHandler
        End Function
    

        Public Overloads Overrides Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface_ As EventListenerInterface)
        Dim inputMappingEventListenerInterface_ As InputMappingEventListenerInterface = CType(eventListenerInterface_, InputMappingEventListenerInterface)
        inputMappingEventListenerInterface_.onInputMappingEvent(CType(eventObject, InputMappingEvent))
        End Sub
    End Class

End Namespace

