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

    Public Class KeyValuePersistance
        Inherits BasicPersitance
        Public f_tsUtil As TsUtil

        Private Sub jfields_KeyValuePersistance()
            Me.f_tsUtil = TsUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal recordId As String)
            MyBase.New(recordId)
            Me.jfields_KeyValuePersistance()
        
        End Sub
    

        Public Overridable Overloads Sub loadAll(ByVal abeClientInformation As AbeClientInformationInterface)
        Me.loadAllSize(abeClientInformation, 1)
        End Sub
    

        Public Overridable Overloads Sub loadAllSize(ByVal abeClientInformation As AbeClientInformationInterface, ByVal size As Integer)
        Dim recordStore_ As RecordStore = NullRecordStore.f_NULL_RECORD_STORE
        Try
            recordStore_ = RecordStore.openRecordStore(Me.getRecordId(abeClientInformation), True)
            Dim recordEnum As RecordEnumeration = recordStore_.enumerateRecords(NullRecordFilter.f_NULL_RECORD_FILTER, NullRecordComparator.f_NULL_RECORD_COMPARATOR, True)
            Dim hashtable_ As ABHashtable = Nothing
            Dim name As String = Nothing
            Dim value As String = Nothing
            Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
            Dim stringBuffer As StringMaker = New StringMaker()
            Dim recordAsBytes As SByte() = Nothing
            Dim byteArrayInputStream_ As ByteArrayInputStream = Nothing
            Dim inputStream_ As DataInputStream = Nothing
            Do While recordEnum.hasNextElement()
                Dim id_ As Integer = recordEnum.nextRecordId()
                stringBuffer.delete(0, stringBuffer.length())
                Me.f_logUtil.putF(JR.toString(stringBuffer.append(Me.f_persistanceStrings.f_LOADING_ID).appendint(id_)), Me, Me.f_persistanceStrings.f_LOAD_ALL)
                recordAsBytes = Me.f_tsUtil.getRecord(recordStore_, id_)
                If recordAsBytes IsNot Nothing Then
                    byteArrayInputStream_ = New ByteArrayInputStream(recordAsBytes)
                    inputStream_ = New DataInputStream(byteArrayInputStream_)
                    hashtable_ = New ABHashtable()
                    If True Then
                    Dim index As Integer = 0
                    Do While index < size
                        name = inputStream_.readUTF()
                        inputStream_.readUTF()
                        value = inputStream_.readUTF()
                        hashtable_.put(name, value)
                    jcontinue2:
                        index += 1
                    Loop
                    End If
                    jbreak2:
                    Me.f_valueList.add(hashtable_)
                    Me.f_idList.add(smallIntegerSingletonFactory_.getAt(id_))
                End If
            jcontinue1:
            Loop
            jbreak1:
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
                PreLogUtil.put(Me.f_persistanceStrings.f_CLOSING_RECORDSTORE, Me, Me.f_persistanceStrings.f_LOAD_ALL)
                recordStore_.closeRecordStore()
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub save(ByVal abeClientInformation As AbeClientInformationInterface, ByVal hashtable_ As ABHashtable)
        Dim recordStore_ As RecordStore = NullRecordStore.f_NULL_RECORD_STORE
        Try
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_persistanceStrings.f_SAVING).append(StringUtil.getInstance().toString(hashtable_))), Me, Me.f_commonStrings.f_SAVE)
            recordStore_ = RecordStore.openRecordStore(Me.getRecordId(abeClientInformation), True)
            Dim byteArrayOutputStream_ As ByteArrayOutputStream = New ByteArrayOutputStream()
            Dim outputStream As DataOutputStream = New DataOutputStream(byteArrayOutputStream_)
            Dim value As String = Nothing
            Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
            Dim objectArray As Object() = HashtableUtil.getInstance().getKeysAsArray(hashtable_)
            Dim anyType As Object = Nothing
            Dim size As Integer = objectArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                outputStream.writeUTF(CType(objectArray(index), String))
                outputStream.writeUTF(commonSeps_.f_EQUALS)
                anyType = CObj(objectArray(index))
                value = CType(hashtable_.[get](anyType), String)
                outputStream.writeUTF(value)
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
            Dim tsUtil_ As TsUtil = TsUtil.getInstance()
            Dim savedGameBytes As SByte() = tsUtil_.getByteArray(JR.toString(byteArrayOutputStream_))
            recordStore_.addRecord(savedGameBytes, 0, savedGameBytes.Length)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        Finally
            If recordStore_ IsNot Nothing Then
                PreLogUtil.put(Me.f_persistanceStrings.f_CLOSING_RECORDSTORE, Me, Me.f_commonStrings.f_SAVE)
                recordStore_.closeRecordStore()
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function [get](ByVal index As Integer) As ABHashtable
        Dim hashtable_ As ABHashtable = CType(Me.f_valueList.f_objectArray(index), ABHashtable)
        Return hashtable_
        End Function
    End Class

End Namespace

