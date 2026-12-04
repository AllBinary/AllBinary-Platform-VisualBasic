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

    Public Class HighScoreNamePersistanceSingleton
        Public f_logUtil As LogUtil
        Public f_tsUtil As TsUtil
        Public f_commonStrings As CommonStrings
        Public f_platformRecordIdUtil As PlatformRecordIdUtil
        Public f_RECORD_ID As String
        Public f_name As String
        Public f_nameBasicArrayList As BasicArrayList
        Public Shared f_SINGLETON As HighScoreNamePersistanceSingleton

        Shared Sub New()
            HighScoreNamePersistanceSingleton.f_SINGLETON = New HighScoreNamePersistanceSingleton()
        End Sub

        Public Sub New()
            Me.jfields_HighScoreNamePersistanceSingleton()
        End Sub

        Private Sub jfields_HighScoreNamePersistanceSingleton()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tsUtil = TsUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_platformRecordIdUtil = PlatformRecordIdUtil.getInstance()
            Me.f_RECORD_ID = "_SN"
            Me.f_name = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_nameBasicArrayList = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As HighScoreNamePersistanceSingleton
        Return HighScoreNamePersistanceSingleton.f_SINGLETON
        End Function
    

        Public Overridable Overloads Sub clear()
        Me.f_name = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Overridable Overloads Sub deleteAll(ByVal abeClientInformation As AbeClientInformationInterface, ByVal gameInfo_ As GameInfo)
        Dim size As Integer = Me.f_nameBasicArrayList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim integer_ As Object = CObj(Me.f_nameBasicArrayList.f_objectArray(index))
            Me.delete(abeClientInformation, gameInfo_, JR.intValue(integer_))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.clear()
        End Sub
    

        Public Overloads Function getRecordId(ByVal abeClientInformation As AbeClientInformationInterface) As String
        Return Me.f_platformRecordIdUtil.getRecordId(abeClientInformation, Me.f_RECORD_ID)
        End Function
    

        Public Overridable Overloads Sub delete(ByVal abeClientInformation As AbeClientInformationInterface, ByVal gameInfo_ As GameInfo, ByVal deleteId As Integer)
        Dim recordStore_ As RecordStore = NullRecordStore.f_NULL_RECORD_STORE
        Try
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Deleting: ").appendint(deleteId)), Me, Me.f_commonStrings.f_delete_u0)
            recordStore_ = RecordStore.openRecordStore(Me.getRecordId(abeClientInformation), True)
            recordStore_.deleteRecord(deleteId)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        Finally
            If recordStore_ IsNot Nothing Then
                PreLogUtil.put("Closing RecordStore", Me, Me.f_commonStrings.f_delete_u0)
                recordStore_.closeRecordStore()
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getIds() As BasicArrayList
        Return Me.f_nameBasicArrayList
        End Function
    

        Public Overridable Overloads Function load(ByVal abeClientInformation As AbeClientInformationInterface, ByVal gameInfo_ As GameInfo) As String
        Dim recordStore_ As RecordStore = NullRecordStore.f_NULL_RECORD_STORE
        Try
            If JR.sameString(Me.f_name, StringUtil.getInstance().f_EMPTY_STRING) Then
                Dim LOADING_ID As String = "Loading id: "
                recordStore_ = RecordStore.openRecordStore(Me.getRecordId(abeClientInformation), True)
                Dim recordEnum As RecordEnumeration = recordStore_.enumerateRecords(NullRecordFilter.f_NULL_RECORD_FILTER, NullRecordComparator.f_NULL_RECORD_COMPARATOR, True)
                Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
                Dim recordAsBytes As SByte() = Nothing
                Dim byteArrayInputStream_ As ByteArrayInputStream = Nothing
                Dim inputStream_ As DataInputStream = Nothing
                Do While recordEnum.hasNextElement()
                    Dim id_ As Integer = recordEnum.nextRecordId()
                    Me.f_logUtil.putF(JR.toString(New StringMaker().append(LOADING_ID).appendint(id_)), Me, Me.f_commonStrings.f_LOAD)
                    recordAsBytes = Me.f_tsUtil.getRecord(recordStore_, id_)
                    byteArrayInputStream_ = New ByteArrayInputStream(recordAsBytes)
                    inputStream_ = New DataInputStream(byteArrayInputStream_)
                    Do While inputStream_.available() > 0
                        Me.f_name = inputStream_.readUTF()
                    jcontinue3:
                    Loop
                    jbreak3:
                    Me.f_nameBasicArrayList.add(smallIntegerSingletonFactory_.getAt(id_))
                jcontinue2:
                Loop
                jbreak2:
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.save(abeClientInformation, gameInfo_, Me.f_name)
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonStrings.f_EXCEPTION_LABEL).append(ExceptionUtil.getInstance().getStackTrace(e))), Me, Me.f_commonStrings.f_LOAD)
            Else
                Throw
            End If
        Finally
            Try
                If recordStore_ IsNot Nothing Then
                    PreLogUtil.put("Closing RecordStore", Me, Me.f_commonStrings.f_LOAD)
                    recordStore_.closeRecordStore()
                End If
            Catch jex3 As System.Exception
                Dim jt3 As Object = JR.throwable(jex3)
                If TypeOf jt3 Is RecordStoreException Then
                    Dim e As RecordStoreException = jt3
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_LOAD, e)
                Else
                    Throw
                End If
            End Try
        End Try
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub save(ByVal abeClientInformation As AbeClientInformationInterface, ByVal gameInfo_ As GameInfo, ByVal name As String)
        Dim recordStore_ As RecordStore = NullRecordStore.f_NULL_RECORD_STORE
        Try
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Saving: ").append(name)), Me, Me.f_commonStrings.f_SAVE)
            recordStore_ = RecordStore.openRecordStore(Me.getRecordId(abeClientInformation), True)
            Dim byteArrayOutputStream_ As ByteArrayOutputStream = New ByteArrayOutputStream()
            Dim outputStream As DataOutputStream = New DataOutputStream(byteArrayOutputStream_)
            outputStream.writeUTF(name)
            Dim savedGameBytes As SByte() = byteArrayOutputStream_.toByteArray()
            recordStore_.addRecord(savedGameBytes, 0, savedGameBytes.Length)
            Me.f_name = name
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_SAVE, e)
            Else
                Throw
            End If
        Finally
            Try
                If recordStore_ IsNot Nothing Then
                    PreLogUtil.put("Closing RecordStore", Me, Me.f_commonStrings.f_SAVE)
                    recordStore_.closeRecordStore()
                End If
            Catch jex5 As System.Exception
                Dim jt5 As Object = JR.throwable(jex5)
                If TypeOf jt5 Is RecordStoreException Then
                    Dim e As RecordStoreException = jt5
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_SAVE, e)
                Else
                    Throw
                End If
            End Try
        End Try
        End Sub
    End Class

End Namespace

