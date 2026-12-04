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

    Public Class BasicRandomAIFactory
        Implements ArtificialIntelligenceInterfaceFactoryInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal hashtable_ As ABHashtable, ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput) As ArtificialIntelligenceInterface
        Dim visitor_ As Visitor = CType(hashtable_.[get](CObj(BasicAI.f_AI_VISITOR)), Visitor)
        If visitor_ Is Nothing Then
            Throw JR.toThrow(New JException("No Visitor Provided"))
        End If
        Dim inputProbability_ As InputProbability = CType(hashtable_.[get](CObj(InputProbability.f_INPUT_PROBABILITY)), InputProbability)
        Return New BasicRandomAI(ownerLayerInterface, gameInput_, inputProbability_, visitor_)
        End Function

        Private Function jimpl_ArtificialIntelligenceInterfaceFactoryInterface_getInstance_1(ByVal jp0 As ABHashtable, ByVal jp1 As AllBinaryLayer, ByVal jp2 As GameInput) As ArtificialIntelligenceInterface Implements ArtificialIntelligenceInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1, jp2)
        End Function
    End Class

End Namespace

