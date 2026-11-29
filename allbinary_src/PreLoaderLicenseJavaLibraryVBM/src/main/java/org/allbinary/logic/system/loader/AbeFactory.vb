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

    Public Class AbeFactory
        Public f_logUtil As LogUtil
        Public f_useCustomLoader As Boolean
        Public Shared f_instance As AbeFactory

        Shared Sub New()
            AbeFactory.f_instance = New AbeFactory()
        End Sub

        Private Sub jfields_AbeFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_useCustomLoader = False
        End Sub
    

        Public Shared Overloads Function getInstance() As AbeFactory
        Return AbeFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AbeFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal className As String) As Object
        Try
            Return Me.getClass(abeClientInformation, className).newInstance()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADERERROR) Then
                Me.f_logUtil.put("Failure for: " & JR.str(className), Me, "getInstance(classname)", e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADERERROR) Then
                Me.f_logUtil.put("Failure for: " & JR.str(className), Me, "getInstance(classname)", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal className As String, ByVal classes As String(), ByVal params As Object()) As Object
        Dim constructor As Constructor = Nothing
        Try
            Dim parent As ClassLoader = WebappClassLoaderInfo.getLoader()
            If Me.f_useCustomLoader Then
                Dim loader As ClassLoader = New AbeClassLoader(parent, AbKeys.getInstance().getKey(abeClientInformation, className))
                Dim [myClass] As String = loader.loadClass(className)
                constructor = [myClass].getConstructor(classes)
                Return constructor.newInstance(params)
            Else
                Dim [myClass] As String = parent.loadClass(className)
                constructor = [myClass].getConstructor(classes)
                Return constructor.newInstance(params)
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADERERROR) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Failure for: ")
                stringBuffer.append(className)
                stringBuffer.append(CommonSeps.getInstance().f_SPACE)
                stringBuffer.append(ConstructorUtil.view(constructor, CommonSeps.getInstance().f_NEW_LINE))
                Me.f_logUtil.put(JR.toString(stringBuffer), Me, "getInstance(className,params)", e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADERERROR) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Failure for: ")
                stringBuffer.append(className)
                stringBuffer.append(CommonSeps.getInstance().f_SPACE)
                stringBuffer.append(ConstructorUtil.view(constructor, CommonSeps.getInstance().f_NEW_LINE))
                Me.f_logUtil.put(JR.toString(stringBuffer), Me, "getInstance(className,params)", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getClass(ByVal abeClientInformation As AbeClientInformationInterface, ByVal className As String) As String
        Try
            Dim parent As ClassLoader = WebappClassLoaderInfo.getLoader()
            If Me.f_useCustomLoader Then
                Dim loader As ClassLoader = New AbeClassLoader(parent, AbKeys.getInstance().getKey(abeClientInformation, className))
                Dim c As String = loader.loadClass(className)
                Return c
            Else
                Dim c As String = parent.loadClass(className)
                Return c
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is LicensingException Then
                Dim e As LicensingException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADERERROR) Then
                Me.f_logUtil.put("Failure for: " & JR.str(className), Me, "getClass(className)", e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADERERROR) Then
                Me.f_logUtil.put("Failure for: " & JR.str(className), Me, "getClass(className)", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

