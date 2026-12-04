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

    Public Class ImageCompleteUtil
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_allTimeDelayHelper As TimeDelayHelper
        Public Shared f_instance As ImageCompleteUtil

        Shared Sub New()
            ImageCompleteUtil.f_instance = New ImageCompleteUtil()
        End Sub

        Public Sub New()
            Me.jfields_ImageCompleteUtil()
        End Sub

        Private Sub jfields_ImageCompleteUtil()
            Me.f_timeDelayHelper = New TimeDelayHelper(18000)
            Me.f_allTimeDelayHelper = New TimeDelayHelper(120000)
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageCompleteUtil
        Return ImageCompleteUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub waitForImage(ByVal image_ As Image, ByVal name As String)
        Me.f_timeDelayHelper.setStartTime()
        Me.waitForATime(image_, name, Me.f_timeDelayHelper)
        End Sub
    

        Public Overridable Overloads Function isReady(ByVal image_ As Image, ByVal name As String, ByVal timeDelayHelper_ As TimeDelayHelper) As Boolean
        Dim playnImage_ As PlaynImage = CType(image_, PlaynImage)
        If (Not (playnImage_.getImage().isReady())) AndAlso ((playnImage_.getImage().width() + playnImage_.getImage().height()) = 0) Then
            If timeDelayHelper_.isTime() Then
                Throw JR.toThrow(New JException("isReady: Timeout Waiting or GameHtmlHasLoadedResourcesProcessor does not have this Image: " & JR.str(name)))
            End If
            Return False
        End If
        Return True
        End Function
    

        Public Overloads Sub waitForATime(ByVal image_ As Image, ByVal name As String, ByVal timeDelayHelper_ As TimeDelayHelper)
        Dim playnImage_ As PlaynImage = CType(image_, PlaynImage)
        Do While (Not (playnImage_.getImage().isReady())) AndAlso ((playnImage_.getImage().width() + playnImage_.getImage().height()) = 0)
            If timeDelayHelper_.isTime() Then
                Throw JR.toThrow(New JException("waitFor: Timeout Waiting or GameHtmlHasLoadedResourcesProcessor does not have this Image: " & JR.str(name)))
            End If
        jcontinue1:
        Loop
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub waitForAll()
        Me.f_allTimeDelayHelper.setStartTime()
        Dim hashtable_ As Hashtable = GameFeatureImageCacheFactory.getInstance().getHashtable()
        Dim objectArray As Object() = HashtableUtil.getInstance().getKeysAsArray(hashtable_)
        Dim size As Integer = objectArray.Length
        PreLogUtil.put("Total: " & JR.str(size), Me, "waitForAll")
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

