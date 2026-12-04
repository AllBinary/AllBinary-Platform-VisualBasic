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

    Public Class PersistentInputMapping
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_enumerationUtil As EnumerationUtil
        Public f_inputMapping As InputToGameKeyMapping
        Public f_inputMappingEventListenerInterface As InputMappingEventListenerInterface
        Public f_inputPersistance As InputPersistance
        Public f_inputMappingEvent As InputMappingEvent
        Public Shared f_instance As Object

        Shared Sub New()
            PersistentInputMapping.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_PersistentInputMapping()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_enumerationUtil = EnumerationUtil.getInstance()
            Me.f_inputMapping = New InputToGameKeyMapping()
            Me.f_inputMappingEventListenerInterface = NullInputMappingEventListener.f_NULL_INPUT_MAPPING_EVENT_LISTENER
            Me.f_inputMappingEvent = New InputMappingEvent(Me)
        End Sub
    

        Public Shared Overloads Function getNullInstance() As PersistentInputMapping
        If JR.same(PersistentInputMapping.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            PersistentInputMapping.f_instance = New PersistentInputMapping(GamePersistanceStrings.getInstance().f_SAVED_INPUT_CONFIGURATION_RECORD_ID)
        End If
        Return CType(PersistentInputMapping.f_instance, PersistentInputMapping)
        End Function
    

        Public Sub New(ByVal name As String)
            Me.jfields_PersistentInputMapping()
        Me.f_inputPersistance = New InputPersistance(name)
        End Sub
    

        Public Overridable Overloads Function getTotalMapped() As Integer
        Return Me.getInputMapping().getHashtable().size()
        End Function
    

        Public Overridable Overloads Function isDefaultNew() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getDefault() As InputToGameKeyMapping
        Return InputToGameKeyMapping.getNullInstance()
        End Function
    

        Public Overridable Overloads Sub setDefault(ByVal abeClientInformation As AbeClientInformationInterface)
        Me.getInputMapping().removeAll()
        Me.getInputMapping().addMapping(Me.getDefault())
        Me.save(abeClientInformation)
        End Sub
    

        Public Overridable Overloads Sub update(ByVal abeClientInformation As AbeClientInformationInterface)
        Me.f_inputPersistance.deleteAll(abeClientInformation)
        Me.save(abeClientInformation)
        End Sub
    

        Public Overridable Overloads Sub save(ByVal abeClientInformation As AbeClientInformationInterface)
        Me.f_inputPersistance.save(abeClientInformation, Me.getInputMapping().getHashtable())
        Me.f_inputMappingEvent.setInputToGameKeyMapping(Me.getInputMapping())
        If Me.getInputMappingEventListenerInterface() IsNot Nothing Then
            Me.getInputMappingEventListenerInterface().onInputMappingEvent(Me.f_inputMappingEvent)
        End If
        End Sub
    

        Public Overridable Overloads Sub init(ByVal abeClientInformation As AbeClientInformationInterface)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_INIT)
        Try
            Me.f_inputPersistance.loadAll(abeClientInformation)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_INIT, e)
            Me.f_inputPersistance.deleteRecoreStore(abeClientInformation)
            Me.setDefault(abeClientInformation)
            Me.f_inputPersistance.loadAll(abeClientInformation)
            Else
                Throw
            End If
        End Try
        Dim list As BasicArrayList = Me.f_inputPersistance.getList()
        Dim totalMappedTo As Integer = 0
        Dim size As Integer = list.size()
        Dim hashtable_ As ABHashtable = Nothing
        Dim enumeration_ As Enumeration = Nothing
        Dim mappedToInput As Input = Nothing
        Dim gameActionInput As Input = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            hashtable_ = CType(list.f_objectArray(index), ABHashtable)
            enumeration_ = hashtable_.keys()
            Do While Me.f_enumerationUtil.hasMoreElements(enumeration_)
                mappedToInput = CType(Me.f_enumerationUtil.nextElement(enumeration_), Input)
                gameActionInput = CType(hashtable_.[get](mappedToInput), Input)
                totalMappedTo += 1
                Me.getInputMapping().add(gameActionInput, mappedToInput)
            jcontinue2:
            Loop
            jbreak2:
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("End - Total Loaded Keys Mapped: ")
        stringBuffer.appendint(Me.getTotalMapped())
        stringBuffer.append(" to: ")
        stringBuffer.appendint(totalMappedTo)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_INIT)
        End Sub
    

        Public Overridable Overloads Sub setInputMappingEventListenerInterface(ByVal inputMappingEventListenerInterface_ As InputMappingEventListenerInterface)
        Me.f_inputMappingEventListenerInterface = inputMappingEventListenerInterface_
        End Sub
    

        Public Overloads Function getInputMappingEventListenerInterface() As InputMappingEventListenerInterface
        Return Me.f_inputMappingEventListenerInterface
        End Function
    

        Public Overridable Overloads Function getInputMapping() As InputToGameKeyMapping
        Return Me.f_inputMapping
        End Function
    

        Public Overridable Overloads Function isDelete(ByVal input_ As Input) As Boolean
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Function isSystemInput(ByVal input_ As Input) As Boolean
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    End Class

End Namespace

