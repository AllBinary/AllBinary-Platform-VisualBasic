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
        Public f_hashtableUtil As HashtableUtil

        Private Sub jfields_InputPersistance()
            Me.f_hashtableUtil = HashtableUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal name As String)
            MyBase.New(name)
            Me.jfields_InputPersistance()
        
        End Sub
    

        Public Overridable Overloads Sub loadAll(ByVal abeClientInformation As AbeClientInformationInterface)
        Dim recordStore As RecordStore = RecordStore.openRecordStore(Me.getRecordId(abeClientInformation), True)
        Dim recordEnum As RecordEnumeration = recordStore.enumerateRecords(NullRecordFilter.f_NULL_RECORD_FILTER, NullRecordComparator.f_NULL_RECORD_COMPARATOR, True)
        Dim hashtable As ABHashtable = Nothing
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim smallIntegerSingletonFactory As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim id As Integer = 0
        Do While recordEnum.hasNextElement()
            id = recordEnum.nextRecordId()
            stringBuffer.delete(0, stringBuffer.length())
            Me.f_logUtil.putF(JR.toString(stringBuffer.append(Me.f_persistanceStrings.f_LOADING_ID).appendint(id)), Me, Me.f_persistanceStrings.f_LOAD_ALL)
            hashtable = StdUtil.getInstance().createHashtable()
            Me.f_valueList.add(hashtable)
            Me.f_idList.add(smallIntegerSingletonFactory.getAt(id))
        jcontinue1:
        Loop
        jbreak1:
        recordStore.closeRecordStore()
        End Sub
    

        Public Overridable Overloads Sub save(ByVal abeClientInformation As AbeClientInformationInterface, ByVal hashtable As ABHashtable)
        PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_persistanceStrings.f_NOT_SAVING).append(StringUtil.getInstance().toString(hashtable))), Me, Me.f_commonStrings.f_SAVE)
        Dim recordStore As RecordStore = RecordStore.openRecordStore(Me.getRecordId(abeClientInformation), True)
        Dim gameActionInput As Input = Nothing
        Dim list As BasicArrayList = Nothing
        Dim input As Input = Nothing
        Dim inputObjectArray As Object() = Me.f_hashtableUtil.getKeysAsArray(hashtable)
        Dim size As Integer = inputObjectArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            gameActionInput = CType(inputObjectArray(index), Input)
            list = CType(hashtable.[get](inputObjectArray(index)), BasicArrayList)
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < list.size()
                input = CType(list.[get](index2), Input)
            jcontinue3:
                index2 += 1
            Loop
            End If
            jbreak3:
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        recordStore.closeRecordStore()
        End Sub
    End Class

End Namespace

