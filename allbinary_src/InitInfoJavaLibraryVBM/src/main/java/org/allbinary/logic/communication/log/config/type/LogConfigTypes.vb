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

    Public Class LogConfigTypes
        Public Const f_JSP_ERROR_NO_FUNCTION As String = "in JSP Not In Function"
        Public Shared f_LOGGING As BasicArrayList

        Shared Sub New()
            LogConfigTypes.f_LOGGING = New BasicArrayListD()
        LogConfigTypes.init()
        End Sub
    
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub init()
        Try
            PreLogUtil.put("Initialize LogconfigTypes", "LogConfigTypes", "init()")
            LogConfigTypeFactory.getInstance()
            Dim loggingInitInfo_ As LoggingInitInfo = New LoggingInitInfo()
            Dim logConfigTypeVector As BasicArrayList = loggingInitInfo_.getTypeList()
            PreLogUtil.put("Number Of Log Configs: " & JR.str(loggingInitInfo_.getNumberOfLogConfigs()), "LogConfigTypes", "init()")
            PreLogUtil.put("Number Of Log Config Type Names: " & JR.str(logConfigTypeVector.size()), "LogConfigTypes", "init()")
            LogConfigTypes.f_LOGGING.addAllList(logConfigTypeVector)
            LogConfigTypes.f_LOGGING.add(LogConfigTypeFactory.getInstance().f_NETBEANS_MODULE)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.putSE("Unable to initialize LogConfigTypes", "LogConfigTypes", "init()", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal node_ As Node) As LogConfigType
        Dim nameValueNode As Node = DomSearchHelper.getNode(LogConfigTypeData.getInstance().f_NAME, node_.getChildNodes())
        Dim name As String = DomNodeHelper.getTextNodeValue(nameValueNode)
        Dim descriptionValueNode As Node = DomSearchHelper.getNodeNoThrow(LogConfigTypeData.getInstance().f_DESCRIPTION, node_.getChildNodes())
        If descriptionValueNode IsNot Nothing Then
            Dim description As String = DomNodeHelper.getTextNodeValue(descriptionValueNode)
        End If
        Dim availableLogConfigTypes As BasicArrayList = LogConfigType.f_availableLogConfigTypes
        Dim size As Integer = availableLogConfigTypes.size()
        Dim logConfigType_ As LogConfigType = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            logConfigType_ = CType(availableLogConfigTypes.[get](index), LogConfigType)
            If JString.compareTo(logConfigType_.getName(), name) = 0 Then
                Return logConfigType_
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Throw JR.toThrow(New JException("No Such LogConfigType: " & JR.str(name)))
        End Function
    End Class

End Namespace

