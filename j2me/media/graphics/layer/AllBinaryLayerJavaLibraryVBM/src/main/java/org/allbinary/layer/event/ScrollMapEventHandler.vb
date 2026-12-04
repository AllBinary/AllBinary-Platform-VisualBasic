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

    Public Class ScrollMapEventHandler
        Inherits BasicEventHandler
        Public Shared f_SINGLETON As ScrollMapEventHandler

        Shared Sub New()
            ScrollMapEventHandler.f_SINGLETON = New ScrollMapEventHandler()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ScrollMapEventHandler
        Return ScrollMapEventHandler.f_SINGLETON
        End Function
    

        Public Overloads Overrides Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface_ As EventListenerInterface)
        Dim scrollMapEventListenerInterface_ As ScrollMapEventListenerInterface = (CType(eventListenerInterface_, ScrollMapEventListenerInterface))
        scrollMapEventListenerInterface_.onMoveEvent(CType(eventObject, ScrollMapEvent))
        End Sub
    End Class

End Namespace

