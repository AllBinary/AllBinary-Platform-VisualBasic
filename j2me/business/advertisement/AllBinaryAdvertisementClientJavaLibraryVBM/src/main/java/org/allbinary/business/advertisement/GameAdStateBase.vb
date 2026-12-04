' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class GameAdStateBase
        Public f_adConfigurationP As AdConfiguration
        Public f_advertisementsP As Advertisements
        Public f_okayToShowAdsP As Boolean

        Private Sub jfields_GameAdStateBase()
            Me.f_advertisementsP = New Advertisements()
        End Sub
    

        Public Sub New(ByVal adConfiguration_ As AdConfiguration)
            Me.jfields_GameAdStateBase()
        Me.f_adConfigurationP = adConfiguration_
        End Sub
    

        Public Overridable Overloads Sub initViewArray(ByVal viewArray As Object())
        End Sub
    

        Public Overridable Overloads Sub onStart(ByVal anyType As Object)
        Me.init()
        End Sub
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Overridable Overloads Function isShowingAtLocation(ByVal location As Integer) As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function isShowingAt() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub show()
        End Sub
    

        Public Overridable Overloads Sub hide()
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub processAdState(ByVal gameState_ As GameState, ByVal gameType_ As GameType)
        End Sub
    

        Public Overridable Overloads Sub processPageAdState()
        End Sub
    

        Public Overridable Overloads Sub playingAdState()
        End Sub
    

        Public Overridable Overloads Sub playingAdStateWH(ByVal width As Integer, ByVal height As Integer)
        End Sub
    

        Public Overridable Overloads Sub notPlayingAdState()
        End Sub
    

        Public Overridable Overloads Sub setGameIsReady(ByVal gameIsReady As Boolean)
        End Sub
    

        Public Overridable Overloads Function isGameIsReady() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getAdvertisements() As Advertisements
        Return Me.f_advertisementsP
        End Function
    

        Public Overridable Overloads Function getAdConfiguration() As AdConfiguration
        Return Me.f_adConfigurationP
        End Function
    

        Public Overridable Overloads Function isOkayToShowPageAd() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub setOkayToShowAds(ByVal okayToShowAds As Boolean)
        Me.f_okayToShowAdsP = okayToShowAds
        End Sub
    

        Public Overridable Overloads Function isOkayToShowAds() As Boolean
        Return Me.f_okayToShowAdsP
        End Function
    

        Public Overridable Overloads Function isEnabled() As Boolean
        Return False
        End Function
    End Class

End Namespace

