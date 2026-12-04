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

    Public Class BasicAI
        Inherits ArtificialIntelligence
        Implements GameKeyEventSourceInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_gameKeyEventFactory As GameKeyEventFactory
        Public f_ownerLayerInterface As AllBinaryLayer
        Public f_gameInput As GameInput
        Public f_lastKey As Integer
        Public Shared f_AI_VISITOR As Object
        Public Shared f_ID As Object

        Shared Sub New()
            BasicAI.f_AI_VISITOR = SmallIntegerSingletonFactory.getInstance().getAt(2)
            BasicAI.f_ID = SmallIntegerSingletonFactory.getInstance().getAt(1)
        End Sub

        Private Sub jfields_BasicAI()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_gameKeyEventFactory = GameKeyEventFactory.getInstance()
            Me.f_lastKey = -1
        End Sub
    

        Public Sub New(ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            Me.jfields_BasicAI()
        Me.f_ownerLayerInterface = ownerLayerInterface
        Me.f_gameInput = gameInput_
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Sub processKeyAI(ByVal key As Integer)
        If key <> (-1) Then
            Me.f_gameInput.add(Me.f_gameKeyEventFactory.getInstanceForKey(Me, key))
        End If
        End Sub
    

        Public Overridable Overloads Sub setLastKey(ByVal lastKey As Integer)
        Me.f_lastKey = lastKey
        End Sub
    

        Public Overridable Overloads Function getLastKey() As Integer
        Return Me.f_lastKey
        End Function
    

        Public Overridable Overloads Function getOwnerLayerInterface() As AllBinaryLayer
        Return Me.f_ownerLayerInterface
        End Function
    

        Public Overridable Overloads Function getGameInput() As GameInput
        Return Me.f_gameInput
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return JR.getClass(Me)
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        stringBuffer.append(Me.getName())
        stringBuffer.append(" LastKey: ")
        stringBuffer.append(CanvasUtil.getKeyName(Me.getLastKey()))
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getSourceId() As Integer
        Return 1
        End Function

        Private Function jimpl_GameKeyEventSourceInterface_getSourceId_1() As Integer Implements GameKeyEventSourceInterface.getSourceId
            Return Me.getSourceId()
        End Function
    End Class

End Namespace

