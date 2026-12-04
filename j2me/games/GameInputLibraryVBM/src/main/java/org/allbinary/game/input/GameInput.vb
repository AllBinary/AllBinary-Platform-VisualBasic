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

    Public Class GameInput
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_gameKeyEventList As BasicArrayList
        Public f_removalGameKeyEventList As BasicArrayList
        Public f_isRemoveDuplicateKeyPresses As Boolean

        Private Sub jfields_GameInput()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal gameKeyEventList As BasicArrayList, ByVal removalGameKeyEventList As BasicArrayList)
            Me.jfields_GameInput()
        Me.f_gameKeyEventList = gameKeyEventList
        Me.f_removalGameKeyEventList = removalGameKeyEventList
        Me.f_isRemoveDuplicateKeyPresses = Features.getInstance().isFeature(InputFeatureFactory.getInstance().f_REMOVE_DUPLICATE_KEY_PRESSES)
        End Sub
    

        Public Overridable Overloads Sub add(ByVal gameKeyEvent_ As GameKeyEvent)
        If Me.f_isRemoveDuplicateKeyPresses AndAlso Me.f_gameKeyEventList.contains(gameKeyEvent_) Then
            Return
        End If
        If gameKeyEvent_ IsNot Nothing Then
            Me.f_gameKeyEventList.add(gameKeyEvent_)
        Else
            Me.f_logUtil.putF("Danger Passed Null GameKeyEvent", Me, Me.f_commonStrings.f_ADD)
        End If
        End Sub
    

        Public Overridable Overloads Sub addForRemoval(ByVal gameKeyEvent_ As GameKeyEvent)
        Me.f_removalGameKeyEventList.add(gameKeyEvent_)
        End Sub
    

        Public Overridable Overloads Function isForRemoval(ByVal gameKeyEvent_ As GameKeyEvent) As Boolean
        Return Me.f_removalGameKeyEventList.contains(gameKeyEvent_)
        End Function
    

        Public Overridable Overloads Sub clear()
        Me.f_gameKeyEventList.clear()
        End Sub
    

        Public Overridable Overloads Sub removeNonAIInputGameKeyEvents()
        Dim list As BasicArrayList = Me.f_gameKeyEventList
        Dim gameKeyEvent_ As GameKeyEvent = Nothing
        If True Then
        Dim index As Integer = list.size()
        Do While (JR.preDec(index)) >= 0
            gameKeyEvent_ = CType(list.f_objectArray(index), GameKeyEvent)
            If gameKeyEvent_.getSourceId() <> 1 Then
                list.removeAt(index)
            End If
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub update()
        Dim removeList As BasicArrayList = Me.f_removalGameKeyEventList
        Dim list As BasicArrayList = Me.f_gameKeyEventList
        Dim size As Integer = removeList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim anyType As Object = removeList.f_objectArray(index)
            If True Then
            Dim index2 As Integer = list.size()
            Do While (JR.preDec(index2)) >= 0
                If JR.same(list.f_objectArray(index2), anyType) Then
                    list.removeAt(index2)
                End If
            jcontinue3:
            Loop
            End If
            jbreak3:
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        removeList.clear()
        End Sub
    

        Public Overridable Overloads Function getRemovalGameKeyEventList() As BasicArrayList
        Return Me.f_removalGameKeyEventList
        End Function
    

        Public Overridable Overloads Function getGameKeyEventList() As BasicArrayList
        Return Me.f_gameKeyEventList
        End Function
    End Class

End Namespace

