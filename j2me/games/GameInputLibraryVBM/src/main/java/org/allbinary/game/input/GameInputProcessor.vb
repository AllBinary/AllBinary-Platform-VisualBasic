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

    Public Class GameInputProcessor
        Public Shared f_instance As GameInputProcessor

        Shared Sub New()
            GameInputProcessor.f_instance = New GameInputProcessor()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameInputProcessor
        Return GameInputProcessor.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub processEvent(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub processReleasedEvent(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub processAnalog(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent, ByVal analogValue As Integer)
        End Sub
    

        Public Overridable Overloads Sub process(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal keyAsInteger As Object)
        End Sub
    

        Public Overridable Overloads Sub processReleased(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal keyAsInteger As Object)
        End Sub
    End Class

End Namespace

