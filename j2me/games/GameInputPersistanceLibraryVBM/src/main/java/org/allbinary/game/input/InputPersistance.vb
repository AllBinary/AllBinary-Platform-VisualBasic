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

    Public Class InputPersistance
        Inherits BasicPersitance
        Public f_tsUtil As TsUtil
        Public f_hashtableUtil As HashtableUtil

        Private Sub jfields_InputPersistance()
            Me.f_tsUtil = TsUtil.getInstance()
            Me.f_hashtableUtil = HashtableUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal name As String)
            MyBase.New(name)
            Me.jfields_InputPersistance()
        
        End Sub
    

        Public Overridable Overloads Sub loadAll(ByVal abeClientInformation As AbeClientInformationInterface)
        Dim recordStore_ As RecordStore = NullRecordStore.f_NULL_RECORD_STORE
        Try
            recordStore_ = RecordStore.openRecordStore(Me.getRecordId(abeClientInformation), True)
            Dim recordEnum As RecordEnumeration = recordStore_.enumerateRecords(NullRecordFilter.f_NULL_RECORD_FILTER, NullRecordComparator.f_NULL_RECORD_COMPARATOR, True)
            Dim gameActionInputId As Long = 0L
            Dim inputId As Long = 0L
            Dim gameActionInput As Input = Nothing
            Dim input_ As Input = Nothing
            Dim hashtable_ As ABHashtable = Nothing
            Dim gameKeyFactory As GameKeyMappingFactory = GameKeyMappingFactory.getInstance()
            Dim stringBuffer As StringMaker = New StringMaker()
            Dim inputFactory_ As InputFactory = InputFactory.getInstance()
            Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
            Dim stdUtil_ As StdUtil = StdUtil.getInstance()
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
                    hashtable_ = stdUtil_.createHashtable()
                    Dim value As Integer = 0
                    Do While inputStream_.available() > 0
                        Dim gameActionInputIdAsString As String = inputStream_.readUTF()
                        value = JInteger.parseInt(gameActionInputIdAsString)
                        gameActionInputId = CLng(value)
                        inputStream_.readUTF()
                        value = JInteger.parseInt(inputStream_.readUTF())
                        inputId = CLng(value)
                        gameActionInput = gameKeyFactory.getGameKey(CInt(gameActionInputId))
                        input_ = inputFactory_.getInstanceById(CInt(inputId))
                        If (JR.same(input_, inputFactory_.f_NO_INPUT)) OrElse (gameActionInput Is Nothing) Then
                            stringBuffer.delete(0, stringBuffer.length())
                            If JR.same(input_, inputFactory_.f_NO_INPUT) Then
                                stringBuffer.append(Me.f_persistanceStrings.f_ERROR_LOADING_ID)
                                stringBuffer.appendlong(inputId)
                                stringBuffer.append(Me.f_persistanceStrings.f_GAME_ACTION_INPUT)
                                stringBuffer.appendlong(gameActionInputId)
                                PreLogUtil.put(JR.toString(stringBuffer), Me, Me.f_persistanceStrings.f_LOAD_ALL)
                            End If
                            If gameActionInput Is Nothing Then
                                stringBuffer.delete(0, stringBuffer.length())
                                stringBuffer.append(Me.f_persistanceStrings.f_ERROR_LOADING)
                                stringBuffer.appendlong(gameActionInputId)
                                stringBuffer.append(Me.f_persistanceStrings.f_ID)
                                stringBuffer.appendlong(inputId)
                                PreLogUtil.put(JR.toString(stringBuffer), Me, Me.f_persistanceStrings.f_LOAD_ALL)
                            End If
                        Else
                        End If
                        hashtable_.put(input_, gameActionInput)
                    jcontinue2:
                    Loop
                    jbreak2:
                    Me.f_valueList.add(hashtable_)
                    Me.f_idList.add(smallIntegerSingletonFactory_.getAt(id_))
                Else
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
            Dim stringBuffer As StringMaker = New StringMaker()
            PreLogUtil.put(JR.toString(stringBuffer.append(Me.f_persistanceStrings.f_SAVING).append(StringUtil.getInstance().toString(hashtable_))), Me, Me.f_commonStrings.f_SAVE)
            recordStore_ = RecordStore.openRecordStore(Me.getRecordId(abeClientInformation), True)
            Dim byteArrayOutputStream_ As ByteArrayOutputStream = New ByteArrayOutputStream()
            Dim outputStream As DataOutputStream = New DataOutputStream(byteArrayOutputStream_)
            Dim gameActionInput As Input = Nothing
            Dim list As BasicArrayList = Nothing
            Dim input_ As Input = Nothing
            Dim savedGameBytes As SByte() = Nothing
            Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
            Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
            Dim inputObjectArray As Object() = Me.f_hashtableUtil.getKeysAsArray(hashtable_)
            Dim size As Integer = inputObjectArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                gameActionInput = CType(inputObjectArray(index), Input)
                list = CType(hashtable_.[get](CObj(inputObjectArray(index))), BasicArrayList)
                If True Then
                Dim index2 As Integer = 0
                Do While index2 < list.size()
                    Dim gameActionInputIdAsString As String = JR.toString(smallIntegerSingletonFactory_.getAt(gameActionInput.getId()))
                    outputStream.writeUTF(gameActionInputIdAsString)
                    outputStream.writeUTF(commonSeps_.f_EQUALS)
                    input_ = CType(list.f_objectArray(index2), Input)
                    Dim inputIdAsString As String = JR.toString(smallIntegerSingletonFactory_.getAt(input_.getId()))
                    outputStream.writeUTF(inputIdAsString)
                jcontinue4:
                    index2 += 1
                Loop
                End If
                jbreak4:
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
            savedGameBytes = byteArrayOutputStream_.toByteArray()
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
    End Class

End Namespace

