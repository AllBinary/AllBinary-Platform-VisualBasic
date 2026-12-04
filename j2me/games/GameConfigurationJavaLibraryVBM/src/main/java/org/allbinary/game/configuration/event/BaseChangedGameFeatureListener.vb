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

    Public Class BaseChangedGameFeatureListener
        Implements GameFeatureListenerInterface
        Public f_logUtil As LogUtil
        Public f_gameFeatureUtil As GameFeatureUtil
        Public f_list As BasicArrayList
        Public f_changed As Boolean

        Public Sub New()
            Me.jfields_BaseChangedGameFeatureListener()
        End Sub

        Private Sub jfields_BaseChangedGameFeatureListener()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_gameFeatureUtil = GameFeatureUtil.getInstance()
            Me.f_list = New BasicArrayListD()
            Me.f_changed = True
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(CommonStrings.getInstance().f_NOT_IMPLEMENTED, Me)
        End Sub
    

        Public Overridable Overloads Sub onGameFeatureChange(ByVal gameFeatureEvent_ As GameFeatureEvent)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_gameFeatureUtil.f_GAME_FEATURE_CHANGED).append(gameFeatureEvent_.getWhatChanged())), Me, Me.f_gameFeatureUtil.f_ON_GAME_FEATURE_CHANGE)
        Me.f_list.add(gameFeatureEvent_.getGameOption())
        Me.setChanged(True)
        End Sub
    

        Public Overridable Overloads Sub add(ByVal gameFeature As Feature)
        Me.f_list.add(gameFeature)
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal gameFeature As Feature)
        Me.f_list.remove(gameFeature)
        End Sub
    

        Public Overridable Overloads Sub setChanged(ByVal initialized As Boolean)
        Me.f_changed = initialized
        If Not (Me.isChanged()) Then
            Me.f_list.clear()
        End If
        End Sub
    

        Public Overridable Overloads Function isChangedFeature(ByVal gameFeature As Feature) As Boolean
        Dim isChanged As Boolean = Me.f_list.contains(gameFeature)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("GameFeature: ")
        stringBuffer.append(StringUtil.getInstance().toString(gameFeature))
        stringBuffer.append(" isFeature: ")
        stringBuffer.appendboolean(Features.getInstance().isFeature(gameFeature))
        stringBuffer.append(" isChanged: ")
        stringBuffer.appendboolean(isChanged)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "isChanged")
        Return isChanged
        End Function
    

        Public Overridable Overloads Function isChanged() As Boolean
        Return Me.f_changed
        End Function

        Private Sub jimpl_GameFeatureListenerInterface_onGameFeatureChange_1(ByVal jp0 As GameFeatureEvent) Implements GameFeatureListenerInterface.onGameFeatureChange
            Me.onGameFeatureChange(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

