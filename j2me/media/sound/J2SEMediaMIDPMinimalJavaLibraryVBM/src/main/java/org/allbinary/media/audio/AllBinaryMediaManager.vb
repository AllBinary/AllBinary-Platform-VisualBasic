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
        Public Const f_THIS As String = "AllBinaryMediaManagerPC"
        Public Const f_CREATE_PLAYER As String = "createPlayer"
    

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
        If JString.startsWith(resource, Manager.f_TONE_DEVICE_LOCATOR) Then
            Return AllBinaryMediaManager.createPlayerFromInputStream(New ByteArrayInputStream(NullUtil.getInstance().f_NULL_BYTE_ARRAY), AudioContentTypeDataFactory.getInstance().f_MIME_AUDIO_TONE.getName())
        ElseIf Features.getInstance().isFeature(GameFeatureFactory.getInstance().f_SOUND) Then
            Try
                Dim inputStream_ As InputStream = ResourceUtil.getInstance().getResourceAsStream(resource)
                Dim bufferedInputStream As BufferedInputStream = New BufferedInputStream(inputStream_)
                Return New PCClipWavPlayer(bufferedInputStream)
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                Dim commonString As CommonStrings = CommonStrings.getInstance()
                logUtil_.put(commonString.f_EXCEPTION, AllBinaryMediaManager.f_THIS, AllBinaryMediaManager.f_CREATE_PLAYER, e)
                Return NoPlayer.f_NO_PLAYER
                Else
                    Throw
                End If
            End Try
        Else
            Return NoPlayer.f_NO_PLAYER
        End If
        End Function
    

        Public Shared Overloads Function createPlayerFromInputStream(ByVal stream As InputStream, ByVal type As String) As Player
        Throw JR.toThrow(New MediaException("No Impl"))
        End Function
    

        Public Shared Overloads Sub playTone(ByVal frequency As Integer, ByVal time As Integer, ByVal volume As Integer)
        Throw JR.toThrow(New MediaException("No Impl"))
        End Sub
    

        Public Shared Overloads Function isInitialized() As Boolean
        Return True
        End Function
    End Class

End Namespace

