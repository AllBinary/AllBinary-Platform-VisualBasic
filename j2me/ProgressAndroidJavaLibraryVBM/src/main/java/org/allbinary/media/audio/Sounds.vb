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

    Public Class Sounds
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_soundStrings As SoundStrings
        Public f_soundsFactoryInterface As SoundsFactoryInterface

        Private Sub jfields_Sounds()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_soundStrings = SoundStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal soundsFactoryInterface_ As SoundsFactoryInterface)
            Me.jfields_Sounds()
        Me.f_soundsFactoryInterface = soundsFactoryInterface_
        End Sub
    

        Public Overridable Overloads Sub init()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_INIT)
        Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
        Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
        Me.f_soundsFactoryInterface.init()
        Dim soundInterfaceArray As Sound() = Me.f_soundsFactoryInterface.getSoundInterfaceArray()
        Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim indexInteger As Object = Nothing
        Dim indexString As String = Nothing
        Dim stringBuffer As StringMaker = New StringMaker()
        If True Then
        Dim i As Integer = 0
        Do While i < soundInterfaceArray.Length
            Dim soundInterfaceCanBeNull As Sound = soundInterfaceArray(i)
            If soundInterfaceCanBeNull IsNot Nothing Then
                indexInteger = smallIntegerSingletonFactory_.getAt(i)
                indexString = JR.toString(indexInteger)
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(commonLabels_.f_INDEX_LABEL)
                stringBuffer.append(indexString)
                stringBuffer.append(Me.f_soundStrings.f_SOUND)
                stringBuffer.append(JR.getClass(soundInterfaceCanBeNull))
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_INIT)
                soundInterfaceCanBeNull.init()
                progressCanvas_.addNormalPortion(100, JR.toString(New StringMaker().append(Me.f_soundStrings.f_INIT_SOUND).append(indexString)))
            End If
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Me.f_soundsFactoryInterface.setInitialized(True)
        Me.f_logUtil.putF(Me.f_commonStrings.f_END, Me, Me.f_commonStrings.f_INIT)
        End Sub
    

        Public Overridable Overloads Sub stopAll()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_soundStrings.f_STOP_ALL)
        Dim soundInterfaceArray As Sound() = Me.f_soundsFactoryInterface.getSoundInterfaceArray()
        Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
        Dim player_ As Player = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < soundInterfaceArray.Length
            If soundInterfaceArray(index) IsNot Nothing Then
                player_ = soundInterfaceArray(index).getPlayerP()
                If player_ IsNot Nothing Then
                    player_.[stop]()
                    progressCanvas_.addPortion(100, Me.f_soundStrings.f_STOPPING_SOUND, index)
                End If
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub closeAll()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_soundStrings.f_CLOSE_ALL)
        Dim soundInterfaceArray As Sound() = Me.f_soundsFactoryInterface.getSoundInterfaceArray()
        Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
        Dim player_ As Player = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < soundInterfaceArray.Length
            If soundInterfaceArray(index) IsNot Nothing Then
                player_ = soundInterfaceArray(index).getPlayerP()
                If player_ IsNot Nothing Then
                    player_.close()
                    progressCanvas_.addPortion(100, Me.f_soundStrings.f_CLOSING_SOUND, index)
                End If
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        End Sub
    End Class

End Namespace

