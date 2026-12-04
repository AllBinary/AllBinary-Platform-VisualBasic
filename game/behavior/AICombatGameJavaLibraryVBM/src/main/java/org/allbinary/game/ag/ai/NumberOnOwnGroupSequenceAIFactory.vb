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

    Public Class NumberOnOwnGroupSequenceAIFactory
        Public f_logUtil As LogUtil

        Public Sub New()
            Me.jfields_NumberOnOwnGroupSequenceAIFactory()
        End Sub

        Private Sub jfields_NumberOnOwnGroupSequenceAIFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal hashtable_ As ABHashtable, ByVal artificialIntelligenceInterface_ As ArtificialIntelligenceInterface(), ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput) As ArtificialIntelligenceInterface
        Dim integerArray As Object() = NumberInSameGroupSequence.getInstance().f_NUMBER_ON_SAME_TEAM_SEQUENCE
        Dim list As BasicArrayList = New BasicArrayListD()
        If True Then
        Dim index As Integer = 0
        Do While index < integerArray.Length
            Dim integerCanBeNull As Object = hashtable_.[get](CObj(integerArray(index)))
            If integerCanBeNull Is Nothing Then
                GoTo jbreak1
            End If
            list.add(integerCanBeNull)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Total AI Properties: ")
        stringBuffer.appendint(list.size())
        stringBuffer.append(" == Total AI: ")
        stringBuffer.appendint(artificialIntelligenceInterface_.Length)
        stringBuffer.append(" + 1")
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, commonStrings_.f_GET_INSTANCE)
        If (artificialIntelligenceInterface_.Length - 1) > list.size() Then
            Throw JR.toThrow(New JException("Not enough AI properties."))
        End If
        If (artificialIntelligenceInterface_.Length - 1) < list.size() Then
            Throw JR.toThrow(New JException("Too Many AI properties."))
        End If
        Dim numberOnSameTeam As Object() = New Object((list.size()) - 1) {}
        If True Then
        Dim index As Integer = 0
        Do While index < numberOnSameTeam.Length
            numberOnSameTeam(index) = CObj(list.f_objectArray(index))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return New NumberOnOwnGroupSequenceAI(numberOnSameTeam, artificialIntelligenceInterface_, ownerLayerInterface, gameInput_)
        End Function
    End Class

End Namespace

