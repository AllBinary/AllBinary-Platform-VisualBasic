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

    Public Class GameFeatureItemStateListener
        Implements ItemStateListener
        Public f_logUtil As LogUtil
        Public f_gameOptionsForm As GameOptionsForm
        Public Shared f_toggleList As BasicArrayList

        Shared Sub New()
            GameFeatureItemStateListener.f_toggleList = New BasicArrayListD()
        End Sub

        Private Sub jfields_GameFeatureItemStateListener()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal gameOptionsForm_ As GameOptionsForm)
            Me.jfields_GameFeatureItemStateListener()
        Me.f_gameOptionsForm = gameOptionsForm_
        Dim gameFeatureFactory_ As GameFeatureFactory = GameFeatureFactory.getInstance()
        GameFeatureItemStateListener.add(gameFeatureFactory_.f_ARTIFICIAL_INTELLEGENCE_PROCESSOR)
        GameFeatureItemStateListener.add(gameFeatureFactory_.f_COLLIDABLE_INTERFACE_LAYER_PROCESSOR)
        GameFeatureItemStateListener.add(gameFeatureFactory_.f_DAMAGE_FLOATERS)
        GameFeatureItemStateListener.add(gameFeatureFactory_.f_DROPPED_ITEMS)
        GameFeatureItemStateListener.add(gameFeatureFactory_.f_GAME_INPUT_LAYER_PROCESSOR)
        GameFeatureItemStateListener.add(gameFeatureFactory_.f_HEALTH_BARS)
        GameFeatureItemStateListener.add(gameFeatureFactory_.f_SOUND)
        GameFeatureItemStateListener.add(gameFeatureFactory_.f_TICKABLE_LAYER_PROCESSOR)
        End Sub
    

        Public Shared Overloads Sub add(ByVal gameFeature_ As GameFeature)
        If Not (GameFeatureItemStateListener.f_toggleList.contains(gameFeature_)) Then
            GameFeatureItemStateListener.f_toggleList.add(gameFeature_)
        End If
        End Sub
    

        Public Overridable Overloads Sub itemStateChanged(ByVal item As LcduiItem)
        Try
            Dim itemLabel As String = item.getLabel()
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_ITEM_LABEL).append(itemLabel)), Me, "itemStateChanged")
            If TypeOf item Is GameConfigurationGauge Then
                GameConfigurationUtil.getInstance().change(Me.f_gameOptionsForm, CType(item, GameConfigurationGauge))
            ElseIf TypeOf item Is ChoiceGroup Then
                Dim gameFeatureUtil_ As GameFeatureUtil = GameFeatureUtil.getInstance()
                If gameFeatureUtil_.isExclusive(itemLabel) Then
                    gameFeatureUtil_.updateExclusiveForChoiceGroup(CType(item, ChoiceGroup))
                Else
                    gameFeatureUtil_.updateMultiple(CType(item, ChoiceGroup))
                End If
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "itemStateChanged", e)
            Else
                Throw
            End If
        End Try
        End Sub

        Private Sub jimpl_ItemStateListener_itemStateChanged_1(ByVal jp0 As LcduiItem) Implements ItemStateListener.itemStateChanged
            Me.itemStateChanged(jp0)
        End Sub
    End Class

End Namespace

