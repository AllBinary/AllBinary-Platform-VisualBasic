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

    Public Class AllBinaryMediaManager
        Public Const f_THIS As String = "AllBinaryMediaManagerNoMIPD2"
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function isMuted() As Boolean
        Return False
        End Function
    

        Public Shared Overloads Sub setMuted(ByVal aMuted As Boolean)
        End Sub
    

        Public Shared Overloads Function update() As Boolean
        Return True
        End Function
    

        Public Shared Overloads Sub init(ByVal soundsFactoryInterface_ As SoundsFactoryInterface)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonString As CommonStrings = CommonStrings.getInstance()
        logUtil_.putF(commonString.f_START, AllBinaryMediaManager.f_THIS, commonString.f_INIT)
        ProgressCanvasFactory.getInstance().addNormalPortion(50, "Media Manager")
        Call New Sounds(soundsFactoryInterface_).init()
        End Sub
    

        Public Shared Overloads Sub shutdown(ByVal soundsFactoryInterface_ As SoundsFactoryInterface)
        Call New Sounds(soundsFactoryInterface_).stopAll()
        Call New Sounds(soundsFactoryInterface_).closeAll()
        TsUtil.getInstance().gc()
        End Sub
    

        Public Shared Overloads Function createPlayer(ByVal resource As String) As Player
        If Features.getInstance().isFeature(GameFeatureFactory.getInstance().f_SOUND) Then
            If TsUtil.getInstance().compareTo(resource, Manager.f_TONE_DEVICE_LOCATOR) = 0 Then
                Return Manager.createPlayer(resource)
            Else
                Dim inputStream_ As InputStream = ResourceUtil.getInstance().getResourceAsStream(resource)
                Return MIDPUtil.getInstance().createPlayerFromInputStream(inputStream_, AudioContentTypeDataFactory.getInstance().f_MIME_AUDIO_WAV.getName())
            End If
        Else
            Return NoPlayer.f_NO_PLAYER
        End If
        End Function
    

        Public Shared Overloads Sub playTone(ByVal frequency As Integer, ByVal time As Integer, ByVal volume As Integer)
        If Features.getInstance().isFeature(GameFeatureFactory.getInstance().f_SOUND) Then
            Manager.playTone(frequency, time, volume)
        End If
        End Sub
    End Class

End Namespace

