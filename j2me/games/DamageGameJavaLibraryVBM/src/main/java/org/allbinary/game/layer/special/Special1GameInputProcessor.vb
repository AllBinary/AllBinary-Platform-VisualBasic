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

    Public Class Special1GameInputProcessor
        Inherits SpecialGameInputProcessor
    

        Public Sub New(ByVal collidableDestroyableDamageableLayer_ As CollidableDestroyableDamageableLayer)
            MyBase.New(collidableDestroyableDamageableLayer_)
        
        End Sub
    

        Public Overloads Overrides Sub processEvent(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        Me.f_collidableDestroyableDamageableLayer.special1(allbinaryLayerManager_, gameKeyEvent_)
        End Sub
    End Class

End Namespace

