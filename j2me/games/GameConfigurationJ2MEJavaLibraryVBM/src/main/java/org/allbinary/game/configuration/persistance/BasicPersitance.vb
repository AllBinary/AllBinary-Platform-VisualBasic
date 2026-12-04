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

    Public Class BasicPersitance
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_persistanceStrings As PersistanceStrings
        Public f_platformRecordIdUtil As PlatformRecordIdUtil
        Public f_recordId As String
        Public f_valueList As BasicArrayList
        Public f_idList As BasicArrayList

        Private Sub jfields_BasicPersitance()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_persistanceStrings = PersistanceStrings.getInstance()
            Me.f_platformRecordIdUtil = PlatformRecordIdUtil.getInstance()
            Me.f_valueList = New BasicArrayListD()
            Me.f_idList = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal recordId As String)
            Me.jfields_BasicPersitance()
        Me.f_recordId = recordId
        End Sub
    

        Public Overridable Overloads Sub deleteRecoreStore(ByVal abeClientInformation As AbeClientInformationInterface)
        RecordStore.deleteRecordStore(Me.getRecordId(abeClientInformation))
        End Sub
    

        Public Overridable Overloads Sub deleteAll(ByVal abeClientInformation As AbeClientInformationInterface)
        Dim size As Integer = Me.f_idList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim integer_ As Object = CObj(Me.f_idList.f_objectArray(index))
            Me.delete(abeClientInformation, JR.intValue(integer_))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.clear()
        End Sub
    

        Public Overridable Overloads Sub delete(ByVal abeClientInformation As AbeClientInformationInterface, ByVal deleteId As Integer)
        Dim recordStore_ As RecordStore = NullRecordStore.f_NULL_RECORD_STORE
        Try
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_persistanceStrings.f_DELETING_WITH_ID).appendint(deleteId)), Me, Me.f_commonStrings.f_delete_u0)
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
                PreLogUtil.put(Me.f_persistanceStrings.f_CLOSING_RECORDSTORE, Me, Me.f_commonStrings.f_delete_u0)
                recordStore_.closeRecordStore()
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getRecordId(ByVal abeClientInformation As AbeClientInformationInterface) As String
        Return Me.f_platformRecordIdUtil.getRecordId(abeClientInformation, Me.f_recordId)
        End Function
    

        Public Overridable Overloads Function getList() As BasicArrayList
        Return Me.f_valueList
        End Function
    

        Public Overridable Overloads Function getIds() As BasicArrayList
        Return Me.f_idList
        End Function
    

        Public Overridable Overloads Sub clear()
        Me.f_valueList.clear()
        Me.f_idList.clear()
        End Sub
    End Class

End Namespace

