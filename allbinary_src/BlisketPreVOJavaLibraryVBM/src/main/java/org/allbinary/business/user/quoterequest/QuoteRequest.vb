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

    Public Class QuoteRequest
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_id As String
        Public f_userName As String
        Public f_projectInfo As String
        Public f_userComments As String
        Public f_budget As String
        Public f_timeFrame As String
        Public f_comments As String

        Private Sub jfields_QuoteRequest()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal userName As String, ByVal request As HttpServletRequest)
            Me.jfields_QuoteRequest()
        Dim quoteRequestData_ As QuoteRequestData = QuoteRequestData.getInstance()
        Me.f_id = New QuoteRequestIdGenerator().getNext()
        Me.setUserName(userName)
        Me.setProjectInfo(CType(request.getParameter(quoteRequestData_.f_PROJECT_INFO), String))
        Me.setUserComments(CType(request.getParameter(quoteRequestData_.f_CUSTOMER_COMMENTS), String))
        Me.setBudget(CType(request.getParameter(quoteRequestData_.f_BUDGET), String))
        Me.setTimeFrame(CType(request.getParameter(quoteRequestData_.f_TIMEFRAME), String))
        Me.setComments(CType(request.getParameter(quoteRequestData_.f_COMMENTS), String))
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
            Me.f_logUtil.putF("Created with: " & JR.str(Me.toHashMap()), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_QuoteRequest()
        Dim quoteRequestData_ As QuoteRequestData = QuoteRequestData.getInstance()
        Me.f_id = CType(hashMap.[get](quoteRequestData_.f_ID), String)
        Me.setUserName(CType(hashMap.[get](UserData.f_USERNAME), String))
        Me.setProjectInfo(CType(hashMap.[get](quoteRequestData_.f_PROJECT_INFO), String))
        Me.setUserComments(CType(hashMap.[get](quoteRequestData_.f_CUSTOMER_COMMENTS), String))
        Me.setBudget(CType(hashMap.[get](quoteRequestData_.f_BUDGET), String))
        Me.setTimeFrame(CType(hashMap.[get](quoteRequestData_.f_TIMEFRAME), String))
        Me.setComments(CType(hashMap.[get](quoteRequestData_.f_COMMENTS), String))
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
            Me.f_logUtil.putF("Created with: " & JR.str(Me.toHashMap()), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Try
            Dim valid As Object = True
            If ((Me.f_userName Is Nothing) OrElse (JString.length(Me.f_userName) < 4)) OrElse (JString.length(Me.f_userName) > 250) Then
                valid = False
            End If
            If ((Me.f_projectInfo Is Nothing) OrElse (JString.length(Me.f_projectInfo) < 0)) OrElse (JString.length(Me.f_projectInfo) > AbSqlData.f_MAXBLOB) Then
                valid = False
            End If
            If ((Me.f_userComments Is Nothing) OrElse (JString.length(Me.f_userComments) < 0)) OrElse (JString.length(Me.f_userComments) > AbSqlData.f_MAXBLOB) Then
                valid = False
            End If
            If ((Me.f_budget Is Nothing) OrElse (JString.length(Me.f_budget) < 0)) OrElse (JString.length(Me.f_budget) > AbSqlData.f_MAXBLOB) Then
                valid = False
            End If
            If ((Me.f_timeFrame Is Nothing) OrElse (JString.length(Me.f_timeFrame) < 0)) OrElse (JString.length(Me.f_timeFrame) > AbSqlData.f_MAXBLOB) Then
                valid = False
            End If
            If ((Me.f_comments Is Nothing) OrElse (JString.length(Me.f_comments) < 0)) OrElse (JString.length(Me.f_comments) > AbSqlData.f_MAXBLOB) Then
                valid = False
            End If
            Return valid
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to validate form", Me, Me.f_commonStrings.f_IS_VALID, e)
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
            If ((Me.f_userName Is Nothing) OrElse (JString.length(Me.f_userName) < 4)) OrElse (JString.length(Me.f_userName) > 250) Then
                stringBuffer.append("Please enter a User Name with more than 4 characters.<br>")
            End If
            If ((Me.f_projectInfo Is Nothing) OrElse (JString.length(Me.f_projectInfo) < 0)) OrElse (JString.length(Me.f_projectInfo) > AbSqlData.f_MAXBLOB) Then
                stringBuffer.append("Please enter Project Info with less than " & JR.str(AbSqlData.f_MAXBLOB) & " characters.<br>")
            End If
            If ((Me.f_userComments Is Nothing) OrElse (JString.length(Me.f_userComments) < 0)) OrElse (JString.length(Me.f_userComments) > AbSqlData.f_MAXBLOB) Then
                stringBuffer.append("Please enter User Comments with less than " & JR.str(AbSqlData.f_MAXBLOB) & " characters.<br>")
            End If
            If ((Me.f_budget Is Nothing) OrElse (JString.length(Me.f_budget) < 0)) OrElse (JString.length(Me.f_budget) > AbSqlData.f_MAXBLOB) Then
                stringBuffer.append("Please enter Budget with less than " & JR.str(AbSqlData.f_MAXBLOB) & " characters.<br>")
            End If
            If ((Me.f_timeFrame Is Nothing) OrElse (JString.length(Me.f_timeFrame) < 0)) OrElse (JString.length(Me.f_timeFrame) > AbSqlData.f_MAXBLOB) Then
                stringBuffer.append("Please enter time frame with less than " & JR.str(AbSqlData.f_MAXBLOB) & " characters.<br>")
            End If
            If ((Me.f_comments Is Nothing) OrElse (JString.length(Me.f_comments) < 0)) OrElse (JString.length(Me.f_comments) > AbSqlData.f_MAXBLOB) Then
                stringBuffer.append("Please enter comments with less than " & JR.str(AbSqlData.f_MAXBLOB) & " characters.<br>")
            End If
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "Error Validating Form"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim values As BasicArrayList = New BasicArrayListD()
        values.add(Me.f_id)
        values.add(Me.f_userName)
        values.add(Me.f_projectInfo)
        values.add(Me.f_userComments)
        values.add(Me.f_budget)
        values.add(Me.f_timeFrame)
        values.add(Me.f_comments)
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
        values.add(time)
        values.add(time)
        Return values
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim quoteRequestData_ As QuoteRequestData = QuoteRequestData.getInstance()
        Dim values As HashMap = StdUtil.getInstance().createHashMap()
        values.put(UserData.f_USERNAME, Me.f_userName)
        values.put(quoteRequestData_.f_PROJECT_INFO, Me.f_projectInfo)
        values.put(quoteRequestData_.f_CUSTOMER_COMMENTS, Me.f_userComments)
        values.put(quoteRequestData_.f_BUDGET, Me.f_budget)
        values.put(quoteRequestData_.f_TIMEFRAME, Me.f_timeFrame)
        values.put(quoteRequestData_.f_COMMENTS, Me.f_comments)
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
        values.put(EntryData.getInstance().f_LASTMODIFIED, time)
        Return values
        End Function
    

        Public Overridable Overloads Sub setUserName(ByVal value As String)
        Me.f_userName = value
        End Sub
    

        Public Overridable Overloads Sub setProjectInfo(ByVal value As String)
        Me.f_projectInfo = value
        End Sub
    

        Public Overridable Overloads Sub setUserComments(ByVal value As String)
        Me.f_userComments = value
        End Sub
    

        Public Overridable Overloads Sub setBudget(ByVal value As String)
        Me.f_budget = value
        End Sub
    

        Public Overridable Overloads Sub setTimeFrame(ByVal value As String)
        Me.f_timeFrame = value
        End Sub
    

        Public Overridable Overloads Sub setComments(ByVal value As String)
        Me.f_comments = value
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        If Me.f_comments Is Nothing Then
        Me.f_comments = stringUtil_.f_EMPTY_STRING
        End If
        End Sub
    

        Public Overridable Overloads Function getUserName() As String
        Return Me.f_userName
        End Function
    

        Public Overridable Overloads Function getProjectInfo() As String
        Return Me.f_projectInfo
        End Function
    

        Public Overridable Overloads Function getUserComments() As String
        Return Me.f_userComments
        End Function
    

        Public Overridable Overloads Function getBudget() As String
        Return Me.f_budget
        End Function
    

        Public Overridable Overloads Function getTimeFrame() As String
        Return Me.f_timeFrame
        End Function
    

        Public Overridable Overloads Function getComments() As String
        Return Me.f_comments
        End Function
    End Class

End Namespace

