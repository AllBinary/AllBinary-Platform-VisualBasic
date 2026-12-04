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

    Public Class SequenceAI
        Inherits ArrayAI
        Public f_index As Integer
        Public Const f_SEQUENCE_AI As String = "Sequence AI"
    

        Public Sub New(ByVal artificialIntelligenceInterfaceArray As ArtificialIntelligenceInterface(), ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(artificialIntelligenceInterfaceArray, ownerLayerInterface, gameInput_)
        
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Me.getArtificialIntelligenceInterface()(Me.f_index).processAI(allBinaryLayerManager_)
        End Sub
    

        Public Overridable Overloads Sub [next]()
        Me.f_index += 1
        Dim artificialIntelligenceInterface_ As ArtificialIntelligenceInterface = Me.getSelectedArtificialIntelligenceInterface()
        If artificialIntelligenceInterface_.getId() = ArtificialIntelligence.f_AI_ID Then
            Dim artificialIntelligenceTransitionInterface_ As ArtificialIntelligenceTransitionInterface = CType(artificialIntelligenceInterface_, ArtificialIntelligenceTransitionInterface)
            artificialIntelligenceTransitionInterface_.transition()
        End If
        End Sub
    

        Public Overridable Overloads Function getIndex() As Integer
        Return Me.f_index
        End Function
    

        Public Overridable Overloads Sub setIndex(ByVal index As Integer)
        Me.f_index = index
        End Sub
    

        Public Overridable Overloads Function getSelectedArtificialIntelligenceInterface() As ArtificialIntelligenceInterface
        Return Me.getArtificialIntelligenceInterface()(Me.f_index)
        End Function
    

        Public Overloads Overrides Function getName() As String
        Return SequenceAI.f_SEQUENCE_AI
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(MyBase.ToString())
        stringBuffer.append(" Selected AI: ")
        stringBuffer.append(StringUtil.getInstance().toString(Me.getSelectedArtificialIntelligenceInterface()))
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

