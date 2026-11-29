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

    Public Class Advertisements
        Public f_bannerList As BasicArrayList
        Public f_pageList As BasicArrayList
        Public f_myRandomFactory As MyRandomFactory

        Public Sub New()
            Me.jfields_Advertisements()
        End Sub

        Private Sub jfields_Advertisements()
            Me.f_bannerList = New BasicArrayListD()
            Me.f_pageList = New BasicArrayListD()
            Me.f_myRandomFactory = MyRandomFactory.getInstance()
        End Sub
    

        Public Overridable Overloads Sub addPage(ByVal advertisementProcessorInterface As AdvertisementProcessorInterface)
        If Not (Me.f_pageList.contains(advertisementProcessorInterface)) Then
            Me.f_pageList.add(advertisementProcessorInterface)
        End If
        End Sub
    

        Public Overridable Overloads Sub startRandomPage()
        Dim size As Integer = Me.f_pageList.size()
        If size > 0 Then
            Dim random As Integer = Me.f_myRandomFactory.getAbsoluteNextInt(size)
            Dim advertisementProcessorInterface As AdvertisementProcessorInterface = CType(Me.f_pageList.f_objectArray(random), AdvertisementProcessorInterface)
            advertisementProcessorInterface.start()
        End If
        End Sub
    

        Public Overridable Overloads Sub processRandomPage()
        If LockedUtil.getInstance().isLocked() Then
            Dim size As Integer = Me.f_pageList.size()
            If size > 0 Then
                Dim random As Integer = Me.f_myRandomFactory.getAbsoluteNextInt(size)
                Dim advertisementProcessorInterface As AdvertisementProcessorInterface = CType(Me.f_pageList.f_objectArray(random), AdvertisementProcessorInterface)
                advertisementProcessorInterface.process()
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub stopAllPage()
        If True Then
        Dim index As Integer = Me.f_pageList.size()
        Do While (JR.preDec(index)) >= 0
            Dim advertisementProcessorInterface As AdvertisementProcessorInterface = CType(Me.f_pageList.f_objectArray(index), AdvertisementProcessorInterface)
            advertisementProcessorInterface.[stop]()
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub addBanner(ByVal advertisementProcessorInterface As AdvertisementProcessorInterface)
        If Not (Me.f_bannerList.contains(advertisementProcessorInterface)) Then
            Me.f_bannerList.add(advertisementProcessorInterface)
        End If
        End Sub
    

        Public Overridable Overloads Sub startAll()
        If True Then
        Dim index As Integer = Me.f_bannerList.size()
        Do While (JR.preDec(index)) >= 0
            Dim advertisementProcessorInterface As AdvertisementProcessorInterface = CType(Me.f_bannerList.f_objectArray(index), AdvertisementProcessorInterface)
            advertisementProcessorInterface.start()
        jcontinue2:
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub stopAllBanner()
        If True Then
        Dim index As Integer = Me.f_bannerList.size()
        Do While (JR.preDec(index)) >= 0
            Dim advertisementProcessorInterface As AdvertisementProcessorInterface = CType(Me.f_bannerList.f_objectArray(index), AdvertisementProcessorInterface)
            advertisementProcessorInterface.[stop]()
        jcontinue3:
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overridable Overloads Function getBanner(ByVal index As Integer) As AdvertisementProcessorInterface
        Dim advertisementProcessorInterface As AdvertisementProcessorInterface = CType(Me.f_bannerList.f_objectArray(index), AdvertisementProcessorInterface)
        Return advertisementProcessorInterface
        End Function
    

        Public Overridable Overloads Sub stopAll()
        Me.stopAllBanner()
        Me.stopAllPage()
        End Sub
    End Class

End Namespace

