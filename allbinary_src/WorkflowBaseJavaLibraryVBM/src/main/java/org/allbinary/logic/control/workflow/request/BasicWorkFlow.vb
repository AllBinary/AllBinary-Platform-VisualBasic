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

    Public Class BasicWorkFlow
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_workFlowDoc As Document
        Public f_workFlowName As String
        Public f_storeName As String

        Private Sub jfields_BasicWorkFlow()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_BasicWorkFlow()
        Me.f_workFlowName = StringUtil.getInstance().f_EMPTY_STRING
        Me.f_workFlowDoc = DomDocumentHelper.create()
        Dim workFlowNode As Node = Me.f_workFlowDoc.createElement(WorkFlowData.getInstance().f_WORKFLOW)
        Me.f_workFlowDoc.appendChild(workFlowNode)
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_BasicWorkFlow()
        Dim weblisketSession_ As WeblisketSession = New WeblisketSession(hashMap, pageContext)
        Me.f_storeName = weblisketSession_.getStoreName()
        Dim requestHashMap As HashMap = New RequestParams(pageContext).toHashMap()
        Me.f_workFlowName = CType(requestHashMap.[get](WorkFlowData.getInstance().f_NAME), String)
        Me.f_workFlowDoc = DomDocumentHelper.create(CType(requestHashMap.[get](WorkFlowData.getInstance().f_DATA), String))
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_BasicWorkFlow()
        Me.f_workFlowName = CType(hashMap.[get](WorkFlowData.getInstance().f_NAME), String)
        Me.f_storeName = CType(hashMap.[get](StoreFrontData.getInstance().f_NAME), String)
        Me.f_workFlowDoc = DomDocumentHelper.create(CType(hashMap.[get](WorkFlowData.getInstance().f_DATA), String))
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_workFlowName
        End Function
    

        Public Overridable Overloads Function getStoreName() As String
        Return Me.f_storeName
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return CObj(Me.getName())
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim values As BasicArrayList = New BasicArrayListD()
        values.add(Me.f_workFlowName)
        values.add(Me.f_storeName)
        values.add(XmlDocumentHelper.toString(Me.f_workFlowDoc))
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
        values.add(time)
        values.add(time)
        Return values
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(WorkFlowData.getInstance().f_NAME, Me.f_workFlowName)
        hashMap.put(StoreFrontData.getInstance().f_NAME, Me.f_storeName)
        hashMap.put(WorkFlowData.getInstance().f_DATA, XmlDocumentHelper.toString(Me.f_workFlowDoc))
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
        hashMap.put(EntryData.getInstance().f_LASTMODIFIED, time)
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Try
            Dim hashMap As HashMap = Me.toHashMap()
            Dim keySet As [Set] = hashMap.keySet()
            Dim node_ As Node = document_.createElement(WorkFlowData.getInstance().f_WORKFLOW)
            Dim nameArray As Object() = keySet.toArray()
            Dim size As Integer = nameArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim name As String = CType(nameArray(index), String)
                Dim value As String = CType(hashMap.[get](name), String)
                node_.appendChild(ModDomHelper.createNameValueNodes(document_, name, value))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Return node_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "toXmlNode()", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Try
            Return Me.f_workFlowDoc
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "toXmlDoc()", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function isValid() As Object
        Try
            Dim returnBoolean As Object = True
            If Me.f_workFlowName Is Nothing Then
                returnBoolean = False
            End If
            Return returnBoolean
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to validate", Me, Me.f_commonStrings.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            If Me.f_workFlowName Is Nothing Then
            stringBuffer.append("No WorkFlow name specified.")
            End If
            Return JR.toString(stringBuffer)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "Error Getting Validation Info"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    End Class

End Namespace

