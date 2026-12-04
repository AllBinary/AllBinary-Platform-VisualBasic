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

    Public Class BoundsChangeEventHandler
        Inherits BasicEventHandler
        Public Shared f_SINGLETON As BasicEventHandler

        Shared Sub New()
            BoundsChangeEventHandler.f_SINGLETON = New BoundsChangeEventHandler()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicEventHandler
        Return BoundsChangeEventHandler.f_SINGLETON
        End Function
    

        Public Overloads Overrides Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface_ As EventListenerInterface)
        Dim boundsChangeEventListener_ As BoundsChangeEventListener = CType(eventListenerInterface_, BoundsChangeEventListener)
        boundsChangeEventListener_.onBoundsChangeEvent(CType(eventObject, BoundsChangeEvent))
        End Sub
    End Class

End Namespace

