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

    Public Class TransformInfoHttpFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext) As TransformInfoInterface
        Dim logUtil As LogUtil = LogUtil.getInstance()
        Try
            Dim weblisketSession As WeblisketSession = New WeblisketSession(propertiesHashMap, pageContext)
            If Not (StringValidationUtil.getInstance().isEmpty(weblisketSession.getStoreName())) Then
                Dim storeFrontInterface As StoreFrontInterface = StoreFrontFactory.getInstance(weblisketSession.getStoreName())
                If storeFrontInterface IsNot Nothing Then
                    Return CType(New TransformInfoHttpStore(storeFrontInterface, propertiesHashMap, pageContext), TransformInfoInterface)
                Else
                    Throw JR.toThrow(New JException("No StoreFront with: " & JR.str(weblisketSession.getStoreName())))
                End If
            Else
                Return CType(New TransformInfoHttpContext(propertiesHashMap, pageContext), TransformInfoInterface)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim commonStrings As CommonStrings = CommonStrings.getInstance()
                logUtil.put(commonStrings.f_EXCEPTION, "TransformInfoFactory", commonStrings.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

