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

    Public Class HelperFactory
        Public f_logUtil As LogUtil

        Private Sub jfields_HelperFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_HelperFactory()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal factoryName As String, ByVal className As String, ByVal hashMap As HashMap, ByVal httpServletRequest As HttpServletRequest) As Object
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Try
            Dim params As Object() = New Object((2) - 1) {}
            Dim classes As String() = New String((2) - 1) {}
            Dim abeFactory_ As AbeFactory = AbeFactory.getInstance()
            classes(0) = JR.getClass(hashMap)
            classes(1) = abeFactory_.getClass(abeClientInformation, "javax.servlet.http.HttpServletRequest")
            params(0) = CObj(hashMap)
            params(1) = CObj(httpServletRequest)
            Dim anyType As Object = abeFactory_.getInstance(abeClientInformation, className, classes, params)
            Return anyType
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Dim [error] As String = "Failed To Get Instance Args: HashMap=" & JR.str(JR.toString(hashMap)) & " HttpServletRequest=" & JR.str(httpServletRequest)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                logUtil_.put([error], JR.str(factoryName) & "->HelperFactory", "getInstance(String, String, HashMap, PageContext)", e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed To Get Instance"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                logUtil_.put([error], JR.str(factoryName) & "->HelperFactory", "getInstance(String, String, HashMap, PageContext)", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal factoryName As String, ByVal className As String, ByVal hashMap As HashMap, ByVal pageContext As PageContext) As Object
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Try
            Dim params As Object() = New Object((2) - 1) {}
            Dim classes As String() = New String((2) - 1) {}
            Dim abeFactory_ As AbeFactory = AbeFactory.getInstance()
            classes(0) = JR.getClass(hashMap)
            classes(1) = abeFactory_.getClass(abeClientInformation, "javax.servlet.jsp.PageContext")
            params(0) = CObj(hashMap)
            params(1) = CObj(pageContext)
            Dim anyType As Object = abeFactory_.getInstance(abeClientInformation, className, classes, params)
            Return anyType
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim [error] As String = "Failed To Get Instance Args: HashMap=" & JR.str(JR.toString(hashMap)) & " PageContext=" & JR.str(pageContext)
                logUtil_.put([error], JR.str(factoryName) & "->HelperFactory", "getInstance(String, String, HashMap, PageContext)", e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                logUtil_.put(commonStrings_.f_EXCEPTION, JR.str(factoryName) & "->HelperFactory", "getInstance(String, String, HashMap, PageContext)", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal factoryName As String, ByVal className As String, ByVal hashMap As HashMap, ByVal specialhashMap As HashMap, ByVal pageContext As PageContext) As Object
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Try
            Dim params As Object() = New Object((3) - 1) {}
            Dim classes As String() = New String((3) - 1) {}
            Dim abeFactory_ As AbeFactory = AbeFactory.getInstance()
            classes(0) = JR.getClass(hashMap)
            classes(1) = JR.getClass(specialhashMap)
            classes(2) = abeFactory_.getClass(abeClientInformation, "javax.servlet.jsp.PageContext")
            params(0) = CObj(hashMap)
            params(1) = CObj(specialhashMap)
            params(2) = CObj(pageContext)
            Dim anyType As Object = abeFactory_.getInstance(abeClientInformation, className, classes, params)
            Return anyType
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is LicensingException Then
                Dim e As LicensingException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim [error] As String = "Failed To Get Instance Args: HashMap=" & JR.str(JR.toString(hashMap)) & " PageContext=" & JR.str(pageContext)
                logUtil_.put([error], JR.str(factoryName) & "->HelperFactory", "getInstance(String, String, HashMap, PageContext)", e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                logUtil_.put(commonStrings_.f_EXCEPTION, JR.str(factoryName) & "->HelperFactory", "getInstance(String, String, HashMap, PageContext)", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal factoryName As String, ByVal className As String) As Object
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Try
            Dim anyType As Object = AbeFactory.getInstance().getInstance(abeClientInformation, className)
            Return anyType
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is LicensingException Then
                Dim e As LicensingException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                logUtil_.put(commonStrings_.f_EXCEPTION, JR.str(factoryName) & "->HelperFactory", "getInstance(String, String, HashMap, PageContext)", e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                logUtil_.put(commonStrings_.f_EXCEPTION, JR.str(factoryName) & "->HelperFactory", "getInstance(String, String, HashMap, PageContext)", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

