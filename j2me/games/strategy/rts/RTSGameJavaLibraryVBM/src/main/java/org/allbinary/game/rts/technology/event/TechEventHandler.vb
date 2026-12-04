' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot  
Namespace AllBinary

    Public Class TechEventHandler
        Inherits BasicEventHandler
        Public Shared f_eventHandler As TechEventHandler

        Shared Sub New()
            TechEventHandler.f_eventHandler = New TechEventHandler()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As TechEventHandler
        Return TechEventHandler.f_eventHandler
        End Function
    

        Public Overloads Overrides Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface_ As EventListenerInterface)
        Dim techEventListenerInterface_ As TechEventListenerInterface = (CType(eventListenerInterface_, TechEventListenerInterface))
        techEventListenerInterface_.onTechEvent(eventObject)
        End Sub
    End Class

End Namespace

