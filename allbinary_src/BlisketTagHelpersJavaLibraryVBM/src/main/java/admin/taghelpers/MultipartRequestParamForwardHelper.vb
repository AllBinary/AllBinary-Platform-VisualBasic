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

    Public Class MultipartRequestParamForwardHelper
        Public f_logUtil As LogUtil
        Public f_pageContext As PageContext
        Public f_requestMapInterface As RequestMapInterface
        Public f_page As String
        Public f_command As String
        Public f_paramVector As BasicArrayList

        Private Sub jfields_MultipartRequestParamForwardHelper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal parentHelperTag As HelperTag, ByVal page As String, ByVal command As String, ByVal paramVector As BasicArrayList, ByVal pageContext As PageContext)
            Me.jfields_MultipartRequestParamForwardHelper()
        Me.f_pageContext = pageContext
        Me.f_page = page
        Me.f_command = command
        Me.f_paramVector = paramVector
        Me.f_requestMapInterface = InventoryItemViewParentTagHelper.getInstance().getRequestMapInterface(parentHelperTag)
        End Sub
    

        Public Overridable Overloads Sub forward()
        Try
            If Me.shouldForward() Then
                Dim params As String = Me.getParams()
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append(Me.f_page)
                stringBuffer.append(params)
                Me.f_pageContext.forward(JR.toString(stringBuffer))
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "forward()", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function getParams() As String
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim AMP As String = commonSeps_.f_AMPERSAND
        Dim QUESTION As String = commonSeps_.f_QUESTION
        Dim EQUALS As String = commonSeps_.f_EQUALS
        Dim hashMap As HashMap = Me.f_requestMapInterface.getRequestHashMap()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim size As Integer = Me.f_paramVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim key As String = CType(Me.f_paramVector.[get](index), String)
            Dim value As String = CType(hashMap.[get](key), String)
            If index <> 0 Then
                stringBuffer.append(AMP)
            Else
                stringBuffer.append(QUESTION)
            End If
            stringBuffer.append(key)
            stringBuffer.append(EQUALS)
            stringBuffer.append(value)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Function shouldForward() As Boolean
        Dim hashMap As HashMap = Me.f_requestMapInterface.getRequestHashMap()
        Dim requestCommand As String = CType(hashMap.[get](GLOBALS2.f_ADMINCOMMAND), String)
        If StringValidationUtil.getInstance().isEmpty(Me.f_command) OrElse ((Not (StringValidationUtil.getInstance().isEmpty(requestCommand))) AndAlso (JString.compareTo(Me.f_command, requestCommand) = 0)) Then
            Return True
        End If
        Return False
        End Function
    End Class

End Namespace

