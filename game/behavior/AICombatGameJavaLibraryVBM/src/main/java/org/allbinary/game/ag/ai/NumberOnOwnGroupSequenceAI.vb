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

    Public Class NumberOnOwnGroupSequenceAI
        Inherits SequenceAI
        Public f_numberOnSameTeam As Object()
    

        Public Sub New(ByVal numberOnSameTeam As Object(), ByVal artificialIntelligenceInterface_ As ArtificialIntelligenceInterface(), ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(artificialIntelligenceInterface_, ownerLayerInterface, gameInput_)
        
        Me.f_numberOnSameTeam = numberOnSameTeam
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Dim layerInterface_ As AllBinaryLayer = Me.getOwnerLayerInterface()
        Dim index As Integer = Me.getIndex()
        If Me.f_numberOnSameTeam.Length > index Then
            Dim size As Integer = GroupLayerManagerListener.getInstance().getGroupSizeFromInterface(layerInterface_)
            If Me.f_numberOnSameTeam(index).intValue() > size Then
                Me.[next]()
            End If
        End If
        MyBase.processAI(allBinaryLayerManager_)
        End Sub
    End Class

End Namespace

