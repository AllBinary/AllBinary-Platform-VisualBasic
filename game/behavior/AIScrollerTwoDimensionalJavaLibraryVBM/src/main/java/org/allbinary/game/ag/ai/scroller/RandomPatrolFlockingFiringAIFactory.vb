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

    Public Class RandomPatrolFlockingFiringAIFactory
        Implements ArtificialIntelligenceInterfaceFactoryInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal hashtable_ As ABHashtable, ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput) As ArtificialIntelligenceInterface
        Dim artificialIntelligenceInterface_ As ArtificialIntelligenceInterface() = New ArtificialIntelligenceInterface((2) - 1) {}
        artificialIntelligenceInterface_(0) = New RandomPatrolAI(hashtable_, ownerLayerInterface, gameInput_)
        artificialIntelligenceInterface_(1) = New TimedFireAI(1800, ownerLayerInterface, gameInput_)
        Return New ArrayAI(artificialIntelligenceInterface_, ownerLayerInterface, gameInput_)
        End Function

        Private Function jimpl_ArtificialIntelligenceInterfaceFactoryInterface_getInstance_1(ByVal jp0 As ABHashtable, ByVal jp1 As AllBinaryLayer, ByVal jp2 As GameInput) As ArtificialIntelligenceInterface Implements ArtificialIntelligenceInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1, jp2)
        End Function
    End Class

End Namespace

