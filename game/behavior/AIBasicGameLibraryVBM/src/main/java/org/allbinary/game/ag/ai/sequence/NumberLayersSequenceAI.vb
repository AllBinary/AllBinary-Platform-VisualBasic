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

    Public Class NumberLayersSequenceAI
        Inherits SequenceAI
        Public f_numberOfLayersLeft As Integer
    

        Public Sub New(ByVal numberOfEnemiesLeft As Integer, ByVal artificialIntelligenceInterface_ As ArtificialIntelligenceInterface(), ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(artificialIntelligenceInterface_, ownerLayerInterface, gameInput_)
        
        Me.f_numberOfLayersLeft = numberOfEnemiesLeft
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        If Me.getIndex() = 0 Then
            If allBinaryLayerManager_.getSize() < Me.f_numberOfLayersLeft Then
                Me.setIndex(1)
            End If
        End If
        MyBase.processAI(allBinaryLayerManager_)
        End Sub
    End Class

End Namespace

