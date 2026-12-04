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

    Public Class DownloadableItem
        Public f_id As String
        Public f_basicItemId As String
        Public f_enabled As String
        Public f_system As String
        Public f_platform As String
        Public f_specialName As String
        Public f_version As String
        Public f_changes As String
        Public f_licenseFile As String
        Public f_file As String
        Public f_size As Object
        Public f_validTime As Object
        Public f_retries As String
    

        Public Sub New(ByVal id_ As String)
        Dim EMPTY_STRING As String = StringUtil.getInstance().f_EMPTY_STRING
        Me.f_id = New ProductIdGenerator().getNext()
        Me.f_basicItemId = id_
        Me.f_enabled = EntryData.getInstance().f_YES
        Me.f_system = "Java"
        Me.f_platform = "Android"
        Me.f_specialName = EMPTY_STRING
        Me.f_version = EMPTY_STRING
        Me.f_changes = EMPTY_STRING
        Me.f_licenseFile = EMPTY_STRING
        Me.f_file = EMPTY_STRING
        Me.f_size = JLong.valueOf(0)
        Me.f_validTime = JLong.valueOf(0)
        Me.f_retries = EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
        Me.f_id = CType(hashMap.[get](DownloadItemData.f_ID), String)
        Me.f_basicItemId = CType(hashMap.[get](BasicItemData.getInstance().f_ID), String)
        Me.f_enabled = CType(hashMap.[get](EntryData.getInstance().f_ENABLE), String)
        Me.f_system = CType(hashMap.[get](DownloadItemData.f_SYSTEM), String)
        Me.f_platform = CType(hashMap.[get](DownloadItemData.f_PLATFORM), String)
        Me.f_specialName = CType(hashMap.[get](DownloadItemData.f_SPECIAL_NAME), String)
        Me.f_version = CType(hashMap.[get](DownloadItemData.f_VERSION), String)
        Me.f_changes = CType(hashMap.[get](DownloadItemData.f_CHANGES), String)
        Me.f_licenseFile = CType(hashMap.[get](DownloadItemData.f_LICENSE_FILE), String)
        Me.f_file = CType(hashMap.[get](DownloadItemData.f_FILE), String)
        Dim value As String = CType(hashMap.[get](DownloadItemData.f_SIZE), String)
        If Not (StringValidationUtil.getInstance().isEmpty(value)) Then
            Me.f_size = JLong.valueOf(value)
        Else
            Me.f_size = JR.boxLong(0)
        End If
        Dim validTime As String = CType(hashMap.[get](DownloadItemData.f_VALID_TIME), String)
        If Not (StringValidationUtil.getInstance().isEmpty(validTime)) Then
            Me.f_validTime = JLong.valueOf(validTime)
        Else
            Dim totalYears As String = CType(hashMap.[get](DownloadItemData.f_VALID_TIME_YEARS), String)
            Dim totalMonths As String = CType(hashMap.[get](DownloadItemData.f_VALID_TIME_MONTHS), String)
            Dim totalDays As String = CType(hashMap.[get](DownloadItemData.f_VALID_TIME_DAYS), String)
            Dim totalHours As String = CType(hashMap.[get](DownloadItemData.f_VALID_TIME_HOURS), String)
            Dim totalMinutes As String = CType(hashMap.[get](DownloadItemData.f_VALID_TIME_MINUTES), String)
            Dim totalSeconds As String = CType(hashMap.[get](DownloadItemData.f_VALID_TIME_SECONDS), String)
            Dim totalTime As Long = TimeUtil.getInstance().getTotalTime(totalYears, totalMonths, totalDays, totalHours, totalMinutes, totalSeconds)
            Me.f_validTime = JR.boxLong(totalTime)
        End If
        Me.f_retries = CType(hashMap.[get](DownloadItemData.f_RETRIES), String)
        End Sub
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time As String = JR.toString(JR.boxLong(calendar_.getTimeInMillis()))
        Dim values As BasicArrayList = New BasicArrayListD()
        values.add(Me.getId())
        values.add(Me.f_basicItemId)
        values.add(Me.f_enabled)
        values.add(Me.getSpecialName())
        values.add(Me.getVersion())
        values.add(Me.getChanges())
        values.add(Me.getSystem())
        values.add(Me.getPlatform())
        values.add(Me.getLicenseFile())
        values.add(Me.getFile())
        values.add(JR.toString(Me.getSize()))
        values.add(JR.toString(Me.getValidTime()))
        values.add(Me.getRetries())
        values.add(time)
        values.add(time)
        Return values
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim values As HashMap = StdUtil.getInstance().createHashMap()
        values.put(DownloadItemData.f_ID, Me.getId())
        values.put(BasicItemData.getInstance().f_ID, Me.f_basicItemId)
        values.put(EntryData.getInstance().f_ENABLE, Me.f_enabled)
        values.put(DownloadItemData.f_SYSTEM, Me.getSystem())
        values.put(DownloadItemData.f_PLATFORM, Me.getPlatform())
        values.put(DownloadItemData.f_SPECIAL_NAME, Me.getSpecialName())
        values.put(DownloadItemData.f_VERSION, Me.getVersion())
        values.put(DownloadItemData.f_CHANGES, Me.getChanges())
        values.put(DownloadItemData.f_LICENSE_FILE, Me.getLicenseFile())
        values.put(DownloadItemData.f_FILE, Me.getFile())
        values.put(DownloadItemData.f_SIZE, JR.toString(Me.getSize()))
        values.put(DownloadItemData.f_VALID_TIME, JR.toString(Me.getValidTime()))
        values.put(DownloadItemData.f_RETRIES, Me.getRetries())
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
        values.put(EntryData.getInstance().f_LASTMODIFIED, time)
        Return values
        End Function
    

        Public Overridable Overloads Function getId() As String
        Return Me.f_id
        End Function
    

        Public Overridable Overloads Function getSystem() As String
        Return Me.f_system
        End Function
    

        Public Overridable Overloads Function getPlatform() As String
        Return Me.f_platform
        End Function
    

        Public Overridable Overloads Function getSpecialName() As String
        Return Me.f_specialName
        End Function
    

        Public Overridable Overloads Function getVersion() As String
        Return Me.f_version
        End Function
    

        Public Overridable Overloads Function getChanges() As String
        Return Me.f_changes
        End Function
    

        Public Overridable Overloads Function getLicenseFile() As String
        Return Me.f_licenseFile
        End Function
    

        Public Overridable Overloads Function getFile() As String
        Return Me.f_file
        End Function
    

        Public Overridable Overloads Function getSize() As Object
        Return Me.f_size
        End Function
    

        Public Overridable Overloads Function getValidTime() As Object
        Return Me.f_validTime
        End Function
    

        Public Overridable Overloads Function getRetries() As String
        Return Me.f_retries
        End Function
    End Class

End Namespace

