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
    

        Public Overridable Overloads Sub waitForImage(ByVal image As Image, ByVal name As String)
        Me.f_timeDelayHelper.setStartTime()
        Me.waitForATime(image, name, Me.f_timeDelayHelper)
        End Sub
    

        Public Overridable Overloads Function isReady(ByVal image As Image, ByVal name As String, ByVal timeDelayHelper As TimeDelayHelper) As Boolean
        Dim playnImage As PlaynImage = CType(image, PlaynImage)
        If (Not (playnImage.getImage().isReady())) AndAlso ((playnImage.getImage().width() + playnImage.getImage().height()) = 0) Then
            If timeDelayHelper.isTime() Then
                Throw JR.toThrow(New JException("isReady: Timeout Waiting or GameHtmlHasLoadedResourcesProcessor does not have this Image: " & JR.str(name)))
            End If
            Return False
        End If
        Return True
        End Function
    

        Public Overloads Sub waitForATime(ByVal image As Image, ByVal name As String, ByVal timeDelayHelper As TimeDelayHelper)
        Dim playnImage As PlaynImage = CType(image, PlaynImage)
        Do While (Not (playnImage.getImage().isReady())) AndAlso ((playnImage.getImage().width() + playnImage.getImage().height()) = 0)
            If timeDelayHelper.isTime() Then
                Throw JR.toThrow(New JException("waitFor: Timeout Waiting or GameHtmlHasLoadedResourcesProcessor does not have this Image: " & JR.str(name)))
            End If
        jcontinue1:
        Loop
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub waitForAll()
        Me.f_allTimeDelayHelper.setStartTime()
        Dim hashtable As Hashtable = GameFeatureImageCacheFactory.getInstance().getHashtable()
        Dim objectArray As Object() = HashtableUtil.getInstance().getKeysAsArray(hashtable)
        Dim size As Integer = objectArray.Length
        PreLogUtil.put("Total: " & JR.str(size), Me, "waitForAll")
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.waitForATime(CType(hashtable.[get](objectArray(index)), Image), CType(objectArray(index), String), Me.f_allTimeDelayHelper)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

