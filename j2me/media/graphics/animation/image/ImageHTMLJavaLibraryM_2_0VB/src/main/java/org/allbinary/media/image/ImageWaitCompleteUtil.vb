' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class ImageWaitCompleteUtil
        Inherits ImageCompleteUtil
        Public f_logUtil As LogUtil
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_allTimeDelayHelper As TimeDelayHelper

        Private Sub jfields_ImageWaitCompleteUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_timeDelayHelper = New TimeDelayHelper(18000)
            Me.f_allTimeDelayHelper = New TimeDelayHelper(120000)
        End Sub
    

        Public Sub New()
            Me.jfields_ImageWaitCompleteUtil()
        End Sub
    

        Public Overloads Overrides Sub waitForImage(ByVal image_ As Image, ByVal name As String)
        Me.f_timeDelayHelper.setStartTimeTNT()
        Me.waitForATime(image_, name, Me.f_timeDelayHelper)
        End Sub
    

        Public Overloads Overrides Sub handleTimeout(ByVal name As String)
        If Me.f_timeDelayHelper.isTimeTNT() Then
            Throw JR.toThrow(New JException("isReady: Timeout Waiting or GameHtmlHasLoadedResourcesProcessor does not have this Image: " & JR.str(name)))
        End If
        End Sub
    

        Public Overloads Sub waitForATime(ByVal image_ As Image, ByVal name As String, ByVal timeDelayHelper_ As TimeDelayHelper)
        Dim playnImage_ As PlaynImage = CType(image_, PlaynImage)
        Dim playnCoreImage As CoreImage = CType(playnImage_.getImage(), CoreImage)
        Do While (Not (playnCoreImage.isReady())) OrElse ((playnCoreImage.width() + playnCoreImage.height()) <= 0)
            If timeDelayHelper_.isTimeTNT() Then
                Throw JR.toThrow(New JException("waitFor: Timeout Waiting or GameHtmlHasLoadedResourcesProcessor does not have this Image: " & JR.str(name)))
            End If
        jcontinue1:
        Loop
        jbreak1:
        If Not (image_.isReady()) Then
            image_.init(image_.getImage())
        End If
        End Sub
    

        Public Overloads Overrides Sub waitForAll()
        Me.f_allTimeDelayHelper.setStartTimeTNT()
        Dim hashtable_ As ABHashtable = GameFeatureImageCacheFactory.getInstance().getHashtableP()
        Dim objectArray As Object() = HashtableUtil.getInstance().getKeysAsArray(hashtable_)
        Dim size As Integer = objectArray.Length
        PreLogUtil.put("Image Total: " & JR.str(size), Me, "waitForAll")
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.waitForATime(CType(hashtable_.[get](objectArray(index)), Image), CType(objectArray(index), String), Me.f_allTimeDelayHelper)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

