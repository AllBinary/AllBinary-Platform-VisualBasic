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

    Public Class BasicItemValidation
        Inherits Validation
        Public f_logUtil As LogUtil
        Public f_MAXWEIGHT As Integer
        Public f_MAXPRICE As Integer
        Public f_itemInterface As ItemInterface

        Private Sub jfields_BasicItemValidation()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_MAXWEIGHT = 14
            Me.f_MAXPRICE = 14
        End Sub
    

        Public Sub New(ByVal itemInterface_ As ItemInterface)
            Me.jfields_BasicItemValidation()
        Me.f_itemInterface = itemInterface_
        End Sub
    

        Public Overloads Overrides Function isValid() As Object
        Try
            If ((Me.f_itemInterface.getId() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getId()) < 1)) OrElse (JString.length(Me.f_itemInterface.getId()) > AbSqlData.f_MAXNUM) Then
                Return False
            End If
            Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
            If (Me.f_itemInterface.getId() IsNot Nothing) AndAlso (Not (stringValidationUtil_.isNumber(Me.f_itemInterface.getId()))) Then
                Return False
            End If
            If ((Me.f_itemInterface.getNumber() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getNumber()) < 1)) OrElse (JString.length(Me.f_itemInterface.getNumber()) > AbSqlData.f_MAXNUM) Then
                Return False
            End If
            If (Me.f_itemInterface.getNumber() IsNot Nothing) AndAlso (Not (stringValidationUtil_.isNumber(Me.f_itemInterface.getNumber()))) Then
                Return False
            End If
            If ((Me.f_itemInterface.getInBaskets() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getInBaskets()) < 1)) OrElse (JString.length(Me.f_itemInterface.getInBaskets()) > AbSqlData.f_MAXNUM) Then
                Return False
            End If
            If (Me.f_itemInterface.getInBaskets() IsNot Nothing) AndAlso (Not (stringValidationUtil_.isNumber(Me.f_itemInterface.getInBaskets()))) Then
                Return False
            End If
            If ((Me.f_itemInterface.getWeight() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getWeight()) < 1)) OrElse (JString.length(Me.f_itemInterface.getWeight()) > Me.f_MAXWEIGHT) Then
                Return False
            End If
            If (Me.f_itemInterface.getWeight() IsNot Nothing) AndAlso (Not (stringValidationUtil_.isNumber(Me.f_itemInterface.getWeight()))) Then
                Return False
            End If
            If ((Me.f_itemInterface.getEnabled() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getEnabled()) < 1)) OrElse (JString.length(Me.f_itemInterface.getEnabled()) > AbSqlData.f_MAXSTRING) Then
                Return False
            End If
            If ((Me.f_itemInterface.getNewOrUsed() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getNewOrUsed()) < 1)) OrElse (JString.length(Me.f_itemInterface.getNewOrUsed()) > AbSqlData.f_MAXSTRING) Then
                Return False
            End If
            If ((Me.f_itemInterface.getSummary() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getSummary()) < 1)) OrElse (JString.length(Me.f_itemInterface.getSummary()) > AbSqlData.f_MAXSTRING) Then
                Return False
            End If
            If ((Me.f_itemInterface.getDescription() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getDescription()) < 1)) OrElse (JString.length(Me.f_itemInterface.getDescription()) > AbSqlData.f_MAXBLOB) Then
                Return False
            End If
            If ((Me.f_itemInterface.getKeywords() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getKeywords()) < 1)) OrElse (JString.length(Me.f_itemInterface.getKeywords()) > AbSqlData.f_MAXSTRING) Then
                Return False
            End If
            If ((Me.f_itemInterface.getCategory() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getCategory()) < 1)) OrElse (JString.length(Me.f_itemInterface.getCategory()) > AbSqlData.f_MAXSTRING) Then
                Return False
            End If
            If ((Me.f_itemInterface.[getType]() Is Nothing) OrElse (JString.length(Me.f_itemInterface.[getType]()) < 1)) OrElse (JString.length(Me.f_itemInterface.[getType]()) > AbSqlData.f_MAXSTRING) Then
                Return False
            End If
            If (Me.f_itemInterface.getPrice() Is Nothing) OrElse (Not (Me.f_itemInterface.getPrice().isValid())) Then
                Return False
            End If
            If ((Me.f_itemInterface.getCustoms() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getCustoms()) < 1)) OrElse (JString.length(Me.f_itemInterface.getCustoms()) > AbSqlData.f_MAXNUM) Then
                Return False
            End If
            If ((Me.f_itemInterface.getDownloads() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getDownloads()) < 1)) OrElse (JString.length(Me.f_itemInterface.getDownloads()) > AbSqlData.f_MAXNUM) Then
                Return False
            End If
            If ((Me.f_itemInterface.getGroups() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getGroups()) < 1)) OrElse (JString.length(Me.f_itemInterface.getGroups()) > AbSqlData.f_MAXNUM) Then
                Return False
            End If
            If ((Me.f_itemInterface.getOptions() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getOptions()) < 1)) OrElse (JString.length(Me.f_itemInterface.getOptions()) > AbSqlData.f_MAXNUM) Then
                Return False
            End If
            If ((Me.f_itemInterface.getPermissions() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getPermissions()) < 1)) OrElse (JString.length(Me.f_itemInterface.getPermissions()) > AbSqlData.f_MAXNUM) Then
                Return False
            End If
            If ((Me.f_itemInterface.getSpecials() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getSpecials()) < 1)) OrElse (JString.length(Me.f_itemInterface.getSpecials()) > AbSqlData.f_MAXNUM) Then
                Return False
            End If
            Return True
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
    

        Public Overloads Overrides Function validationInfo() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            If ((Me.f_itemInterface.getId() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getId()) < 1)) OrElse (JString.length(Me.f_itemInterface.getId()) > AbSqlData.f_MAXNUM) Then
                stringBuffer.append("Id is invalid. Must be number < " & JR.str(AbSqlData.f_MAXNUM) & " and > 0 digits.<br />")
            End If
            Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
            If (Me.f_itemInterface.getId() IsNot Nothing) AndAlso (Not (stringValidationUtil_.isNumber(Me.f_itemInterface.getId()))) Then
                stringBuffer.append("Id is invalid. Must be > 0.<br />")
            End If
            If ((Me.f_itemInterface.getNumber() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getNumber()) < 1)) OrElse (JString.length(Me.f_itemInterface.getNumber()) > AbSqlData.f_MAXNUM) Then
                stringBuffer.append("Number of items is invalid. Must be number < " & JR.str(AbSqlData.f_MAXNUM) & " and > 0 digits.<br />")
            End If
            If (Me.f_itemInterface.getNumber() IsNot Nothing) AndAlso (Not (stringValidationUtil_.isNumber(Me.f_itemInterface.getNumber()))) Then
                stringBuffer.append("Number of items value is not a valid number.<br />")
            End If
            If ((Me.f_itemInterface.getInBaskets() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getInBaskets()) < 1)) OrElse (JString.length(Me.f_itemInterface.getInBaskets()) > AbSqlData.f_MAXNUM) Then
                stringBuffer.append("Number in baskets is invalid. Must be < " & JR.str(AbSqlData.f_MAXNUM) & " and > 0 digits.<br />")
            End If
            If (Me.f_itemInterface.getInBaskets() IsNot Nothing) AndAlso (Not (stringValidationUtil_.isNumber(Me.f_itemInterface.getInBaskets()))) Then
                stringBuffer.append("In Baskets value is not a valid number.<br />")
            End If
            If ((Me.f_itemInterface.getWeight() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getWeight()) < 1)) OrElse (JString.length(Me.f_itemInterface.getWeight()) > Me.f_MAXWEIGHT) Then
                stringBuffer.append("Weight value is invalid. Must be < " & JR.str(Me.f_MAXWEIGHT) & " and > 0 digits.<br />")
            End If
            If (Me.f_itemInterface.getWeight() IsNot Nothing) AndAlso (Not (stringValidationUtil_.isNumber(Me.f_itemInterface.getWeight()))) Then
                stringBuffer.append("Weight value is not a valid number.<br />")
            End If
            If ((Me.f_itemInterface.getEnabled() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getEnabled()) < 1)) OrElse (JString.length(Me.f_itemInterface.getEnabled()) > AbSqlData.f_MAXSTRING) Then
                stringBuffer.append("For Sale value is invalid. Must be < " & JR.str(AbSqlData.f_MAXSTRING) & " and > 0 characters long.<br />")
            End If
            If ((Me.f_itemInterface.getNewOrUsed() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getNewOrUsed()) < 1)) OrElse (JString.length(Me.f_itemInterface.getNewOrUsed()) > AbSqlData.f_MAXSTRING) Then
                stringBuffer.append("New Or Used value is invalid. Must be < " & JR.str(AbSqlData.f_MAXSTRING) & " and > 0 characters long.<br />")
            End If
            If ((Me.f_itemInterface.getSummary() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getSummary()) < 1)) OrElse (JString.length(Me.f_itemInterface.getSummary()) > AbSqlData.f_MAXSTRING) Then
                stringBuffer.append("Summary value is invalid. Must be < " & JR.str(AbSqlData.f_MAXSTRING) & " and > 0 characters long.<br />")
            End If
            If ((Me.f_itemInterface.getDescription() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getDescription()) < 1)) OrElse (JString.length(Me.f_itemInterface.getDescription()) > AbSqlData.f_MAXBLOB) Then
                stringBuffer.append("Description value is invalid. Must be < " & JR.str(AbSqlData.f_MAXBLOB) & " and > 0 characters long.<br />")
            End If
            If ((Me.f_itemInterface.getKeywords() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getKeywords()) < 1)) OrElse (JString.length(Me.f_itemInterface.getKeywords()) > AbSqlData.f_MAXSTRING) Then
                stringBuffer.append("Keywords value is invalid. Must be < " & JR.str(AbSqlData.f_MAXSTRING) & " and > 0 characters long.<br />")
            End If
            If ((Me.f_itemInterface.getCategory() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getCategory()) < 1)) OrElse (JString.length(Me.f_itemInterface.getCategory()) > AbSqlData.f_MAXSTRING) Then
                stringBuffer.append("Category value is invalid. Must be < " & JR.str(AbSqlData.f_MAXSTRING) & " and > 0 characters long.<br />")
            End If
            If ((Me.f_itemInterface.[getType]() Is Nothing) OrElse (JString.length(Me.f_itemInterface.[getType]()) < 1)) OrElse (JString.length(Me.f_itemInterface.[getType]()) > AbSqlData.f_MAXSTRING) Then
                stringBuffer.append("Type value is invalid. Must be < " & JR.str(AbSqlData.f_MAXSTRING) & " and > 0 characters long.<br />")
            End If
            If (Me.f_itemInterface.getPrice() Is Nothing) OrElse (Not (Me.f_itemInterface.getPrice().isValid())) Then
                stringBuffer.append("Price value is invalid. Must be < " & JR.str(Me.f_MAXPRICE) & " and > 0 in length.<br />")
            End If
            If ((Me.f_itemInterface.getCustoms() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getCustoms()) < 1)) OrElse (JString.length(Me.f_itemInterface.getCustoms()) > AbSqlData.f_MAXNUM) Then
                stringBuffer.append("Custom items value is invalid. Must be number < " & JR.str(AbSqlData.f_MAXNUM) & " and > 0 digits.<br />")
            End If
            If ((Me.f_itemInterface.getDownloads() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getDownloads()) < 1)) OrElse (JString.length(Me.f_itemInterface.getDownloads()) > AbSqlData.f_MAXNUM) Then
                stringBuffer.append("Downloadable item value is invalid. Must be number < " & JR.str(AbSqlData.f_MAXNUM) & " and > 0 digits.<br />")
            End If
            If ((Me.f_itemInterface.getGroups() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getGroups()) < 1)) OrElse (JString.length(Me.f_itemInterface.getGroups()) > AbSqlData.f_MAXNUM) Then
                stringBuffer.append("Group item value is invalid. Must be number < " & JR.str(AbSqlData.f_MAXNUM) & " and > 0 digits.<br />")
            End If
            If ((Me.f_itemInterface.getOptions() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getOptions()) < 1)) OrElse (JString.length(Me.f_itemInterface.getOptions()) > AbSqlData.f_MAXNUM) Then
                stringBuffer.append("Option item value is invalid. Must be number < " & JR.str(AbSqlData.f_MAXNUM) & " and > 0 digits.<br />")
            End If
            If ((Me.f_itemInterface.getPermissions() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getPermissions()) < 1)) OrElse (JString.length(Me.f_itemInterface.getPermissions()) > AbSqlData.f_MAXNUM) Then
                stringBuffer.append("Permission item value is invalid. Must be number < " & JR.str(AbSqlData.f_MAXNUM) & " and > 0 digits.<br />")
            End If
            If ((Me.f_itemInterface.getSpecials() Is Nothing) OrElse (JString.length(Me.f_itemInterface.getSpecials()) < 1)) OrElse (JString.length(Me.f_itemInterface.getSpecials()) > AbSqlData.f_MAXNUM) Then
                stringBuffer.append("Special item value is invalid. Must be number < " & JR.str(AbSqlData.f_MAXNUM) & " and > 0 digits.<br />")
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
    

        Public Overloads Overrides Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overloads Overrides Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    End Class

End Namespace

