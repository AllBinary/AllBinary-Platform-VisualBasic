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

    Public Class DiveAndDirectionalTrackingAIFactory
        Implements ArtificialIntelligenceInterfaceFactoryInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal hashtable_ As ABHashtable, ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput) As ArtificialIntelligenceInterface
        Dim visitorCanBeNull As Object = hashtable_.[get](CObj(BasicAI.f_AI_VISITOR))
        If visitorCanBeNull Is Nothing Then
            visitorCanBeNull = ThrustAIVisitorFactory.getInstance()
        End If
        Dim hashtable2 As ABHashtable = New BasicProbabilityAIDataFactory().getInstance()
        hashtable2.put(BasicAI.f_AI_VISITOR, LastKeyAIVisitorFactory.getInstance())
        Dim artificialIntelligenceInterface_ As ArtificialIntelligenceInterface = New BasicRandomAIFactory().getInstance(hashtable2, ownerLayerInterface, gameInput_)
        Return New DiveAndDirectionalTrackingAI(ownerLayerInterface, artificialIntelligenceInterface_, gameInput_, CType(visitorCanBeNull, Visitor))
        End Function

        Private Function jimpl_ArtificialIntelligenceInterfaceFactoryInterface_getInstance_1(ByVal jp0 As ABHashtable, ByVal jp1 As AllBinaryLayer, ByVal jp2 As GameInput) As ArtificialIntelligenceInterface Implements ArtificialIntelligenceInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1, jp2)
        End Function
    End Class

End Namespace

