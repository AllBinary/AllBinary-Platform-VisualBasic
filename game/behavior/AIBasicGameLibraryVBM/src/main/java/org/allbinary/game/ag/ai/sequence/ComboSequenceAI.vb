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

    Public Class ComboSequenceAI
        Inherits SequenceAI
    

        Public Sub New(ByVal artificialIntelligenceInterface_ As ArtificialIntelligenceInterface(), ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(artificialIntelligenceInterface_, ownerLayerInterface, gameInput_)
        
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Dim artificialIntelligenceInterfaceArray As ArtificialIntelligenceInterface() = Me.getArtificialIntelligenceInterface()
        Dim size As Integer = artificialIntelligenceInterfaceArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.setIndex(index)
            MyBase.processAI(allBinaryLayerManager_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

