' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class LastDisplayChangeEventHandler
        Inherits BasicEventHandler
        Public Shared f_SINGLETON As LastDisplayChangeEventHandler

        Shared Sub New()
            LastDisplayChangeEventHandler.f_SINGLETON = New LastDisplayChangeEventHandler()
        End Sub
    

        Public Shared Overloads Function getInstance() As LastDisplayChangeEventHandler
        Return LastDisplayChangeEventHandler.f_SINGLETON
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface_ As EventListenerInterface)
        Dim displayChangeEventListener_ As DisplayChangeEventListener = (CType(eventListenerInterface_, DisplayChangeEventListener))
        displayChangeEventListener_.onDisplayChangeEvent(CType(eventObject, DisplayChangeEvent))
        End Sub
    End Class

End Namespace

