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

    Public Class GameInitializedEventHandler
        Inherits BasicEventHandler
        Public Shared f_gameKeyEventHandler As GameInitializedEventHandler

        Shared Sub New()
            GameInitializedEventHandler.f_gameKeyEventHandler = New GameInitializedEventHandler()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameInitializedEventHandler
        Return GameInitializedEventHandler.f_gameKeyEventHandler
        End Function
    

        Public Overloads Overrides Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface_ As EventListenerInterface)
        Dim gameInitializedListenerInterface_ As GameInitializedListenerInterface = (CType(eventListenerInterface_, GameInitializedListenerInterface))
        gameInitializedListenerInterface_.onGameInitialized(CType(eventObject, GameInitializedEvent))
        End Sub
    End Class

End Namespace

